using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEPlayerMan : UEManager
{
	private Dictionary<long, UEElsePlayer> mDictPlayers = new Dictionary<long, UEElsePlayer>();

	private Dictionary<long, long> mDictUKPlayers = new Dictionary<long, long>();

	private List<UEElsePlayer> mLstMapPlayers = new List<UEElsePlayer>();

	private List<UEElsePlayer> mLstIncreaseDisPlayers = new List<UEElsePlayer>();

	private List<long> mLstUnknownPlayerQuery = new List<long>();

	private List<long> mLstRemove = new List<long>();

	private UECounter mCntQueryUnknown;

	private const int VIS_MAX_COUNT = 256;

	private UEElsePlayer[] mVisPlayers = new UEElsePlayer[256];

	public GameObject ServantParent { get; private set; }

	public GameObject FollowingParent { get; private set; }

	public UEPlayerMan(UEWorld world)
		: base(world)
	{
		base.idManger = 0;
		mCntQueryUnknown = new UECounter();
		mCntQueryUnknown.period = 10000u;
		base.ManObj = UEMonoTools.NewGameObject("ElsePlayers");
		ServantParent = UEMonoTools.NewGameObject("Servants");
		FollowingParent = UEMonoTools.NewGameObject("Followings");
		Object.DontDestroyOnLoad(base.ManObj);
		Object.DontDestroyOnLoad(ServantParent);
		Object.DontDestroyOnLoad(FollowingParent);
	}

	public override void Tick(uint deltime)
	{
		UpdatePlayerInRange(deltime);
		UpdateDistancePlayerMap();
		UpdateUnknownElsePlayers();
		mLstRemove.Clear();
		Dictionary<long, UEElsePlayer>.Enumerator enumerator = mDictPlayers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEElsePlayer value = enumerator.Current.Value;
			if (value != null)
			{
				if (value.DistToHostH > 500f)
				{
					mLstRemove.Add(value.CID);
				}
				else
				{
					value.Tick(deltime);
				}
			}
		}
		for (int i = 0; i < mLstRemove.Count; i++)
		{
			ElsePlayerLeave(mLstRemove[i], false, false);
		}
		mLstRemove.Clear();
	}

	public override bool OnEnterWorld(UEWorld uEWorld)
	{
		base.OnEnterWorld(uEWorld);
		return true;
	}

	public override bool OnLeaveWorld()
	{
		base.OnLeaveWorld();
		if (null != ServantParent)
		{
			UEMonoTools.Destroy(ServantParent);
			ServantParent = null;
		}
		if (null != FollowingParent)
		{
			UEMonoTools.Destroy(FollowingParent);
			FollowingParent = null;
		}
		List<long> list = new List<long>(mDictPlayers.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			UEElsePlayer value = null;
			mDictPlayers.TryGetValue(list[i], out value);
			if (value != null)
			{
				value.Destroy();
			}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.PlayerMan = null;
		}
		mDictUKPlayers.Clear();
		mDictUKPlayers = null;
		mLstMapPlayers.Clear();
		mLstMapPlayers = null;
		mLstIncreaseDisPlayers.Clear();
		mLstIncreaseDisPlayers = null;
		mLstUnknownPlayerQuery = null;
		mLstRemove = null;
		mDictPlayers.Clear();
		mDictPlayers = null;
		list.Clear();
		list = null;
		mVisPlayers = null;
		return true;
	}

	public UEElsePlayer GetElsePlayer(long cid, uint bornStamp = 0u, bool onlyAlive = false)
	{
		UEElsePlayer value = null;
		mDictPlayers.TryGetValue(cid, out value);
		if (value == null)
		{
			return null;
		}
		if (bornStamp != 0 && value.BornStamp != bornStamp)
		{
			return null;
		}
		if (onlyAlive && value.IsDead())
		{
			return null;
		}
		return value;
	}

	public UEPlayer GetPlayer(long cid, uint bornStamp = 0u, bool onlyAlive = false)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.CID == cid)
		{
			if (onlyAlive && hostPlayer.IsDead())
			{
				return null;
			}
			return hostPlayer;
		}
		return GetElsePlayer(cid, bornStamp, onlyAlive);
	}

	public UEElsePlayer ElsePlayerEnter(InfoPlayer info, bool born)
	{
		if (mDictUKPlayers.ContainsKey(info.cid))
		{
			mDictUKPlayers.Remove(info.cid);
		}
		UEElsePlayer elsePlayer = GetElsePlayer(info.cid);
		if (elsePlayer != null)
		{
			elsePlayer.Init(info, born, true);
			// Claude: Animus state is not part of the player info; ask the server (S2C 382 answers if active)
			elsePlayer.AnimusId = 0u;
			UEC2SCmd.ActiveGeneralGrowth(3, 0, 0, info.cid);
			return elsePlayer;
		}
		if ((elsePlayer = CreateElsePlayer(info, born)) == null)
		{
			UELogMan.LogError("UEPlayerMan.ElsePlayerEnter failed to create player:" + info.cid);
			return null;
		}
		mDictPlayers.Add(info.cid, elsePlayer);
		UEC2SCmd.ActiveGeneralGrowth(3, 0, 0, info.cid);
		return elsePlayer;
	}

	public UEElsePlayer CreateElsePlayer(InfoPlayer info, bool born)
	{
		UEElsePlayer uEElsePlayer = new UEElsePlayer(this);
		if (uEElsePlayer == null)
		{
			return null;
		}
		uEElsePlayer.SetParent(base.ManObj.transform);
		uEElsePlayer.BornStamp = base.masterWorld.GetBornStamp();
		if (!uEElsePlayer.Init(info, born, false))
		{
			UELogMan.LogError("UEPlayerMan::CreateElsePlayer Error!");
			return null;
		}
		return uEElsePlayer;
	}

	public UEElsePlayer SeekOutElsePlayer(long cid)
	{
		if (cid == UEGlobal.GetHostPlayerID())
		{
			return null;
		}
		UEElsePlayer value = null;
		mDictPlayers.TryGetValue(cid, out value);
		return value;
	}

	public void ElsePlayerDisappear(long cid)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && cid == hostPlayer.GetSelTarget())
		{
			hostPlayer.SetInvisibleTarget(cid);
		}
		ElsePlayerLeave(cid, false);
	}

	public void ElsePlayerLeave(long cid, bool exit, bool updatemaplist = true)
	{
		UEElsePlayer elsePlayer = GetElsePlayer(cid);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (elsePlayer != null)
		{
			if (hostPlayer != null && elsePlayer.CID == hostPlayer.GetSelTarget())
			{
				hostPlayer.UNSelectTarget();
			}
			if (updatemaplist)
			{
				RemovePlayerFromMap(elsePlayer);
			}
			elsePlayer.MapIndex = -1;
			if (exit)
			{
				elsePlayer.PlayLeaveWorldEffect();
			}
			elsePlayer.Release();
			mDictPlayers.Remove(cid);
		}
	}

	public override bool RayTrace(UERayTrace pTraceInfo)
	{
		bool result = false;
		Dictionary<long, UEElsePlayer>.Enumerator enumerator = mDictPlayers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEElsePlayer value = enumerator.Current.Value;
			if (!value.IsHide() && value.CanSelect() && value.RayTrace(pTraceInfo))
			{
				result = true;
			}
		}
		return result;
	}

	private void RemovePlayerFromMap(UEElsePlayer player)
	{
		if (player == null)
		{
			return;
		}
		int mapIndex = player.MapIndex;
		if (mapIndex < 0 || mapIndex >= mLstMapPlayers.Count)
		{
			return;
		}
		UEElsePlayer uEElsePlayer = mLstMapPlayers[mapIndex];
		if (uEElsePlayer == player)
		{
			int num = mLstMapPlayers.Count - 1;
			if (mLstMapPlayers.Count > 1 && mapIndex != num)
			{
				uEElsePlayer = mLstMapPlayers[num];
				mLstMapPlayers[mapIndex] = uEElsePlayer;
				uEElsePlayer.MapIndex = mapIndex;
				mLstMapPlayers.RemoveAt(num);
			}
			else
			{
				mLstMapPlayers.RemoveAt(mapIndex);
			}
		}
	}

	private void UpdatePlayerInRange(uint deltime)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEConfig config = UEGlobal.GetConfig();
		if (hostPlayer == null || !hostPlayer.IsResReady(UEMODEL_TYPE.ENTITY) || config == null)
		{
			return;
		}
		int num = 0;
		int playerMaxShowNum = SamClientSettings.GetPlayerMaxShowNum(UEGlobal.GetConfig().SysSet.PlayerMaxShowNum);
		Dictionary<long, UEElsePlayer>.Enumerator enumerator = mDictPlayers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEElsePlayer value = enumerator.Current.Value;
			if (value == null)
			{
				continue;
			}
			if (value.DistToHostH > 500f)
			{
				value.Visible = false;
				continue;
			}
			if (value.IsHide())
			{
				value.Visible = false;
				continue;
			}
			if (AddToMapList(value))
			{
				value.MapIndex = mLstMapPlayers.Count - 1;
			}
			if (num < 256 && playerMaxShowNum > 0)
			{
				mVisPlayers[num++] = value;
			}
			else
			{
				value.Visible = false;
			}
		}
		if (num <= 0)
		{
			return;
		}
		UEObjectUtil.QuickSort(mVisPlayers, UEObjectUtil.playerVisibleComparer, 0, num);
		for (int i = 0; i < num; i++)
		{
			UEElsePlayer uEElsePlayer = mVisPlayers[i];
			if (uEElsePlayer != null)
			{
				uEElsePlayer.Visible = i < playerMaxShowNum;
			}
		}
	}

	private bool AddToMapList(UEElsePlayer player)
	{
		for (int i = 0; i < mLstMapPlayers.Count; i++)
		{
			if (mLstMapPlayers[i] == player)
			{
				return false;
			}
		}
		mLstMapPlayers.Add(player);
		return true;
	}

	public override void OnLoadCenterChanged()
	{
		base.OnLoadCenterChanged();
		mLstMapPlayers.Clear();
	}

	private void UpdateUnknownElsePlayers()
	{
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		if (mCntQueryUnknown.IncCounter(realTickTime))
		{
			mCntQueryUnknown.Reset();
			if (mDictUKPlayers.Count > 0)
			{
				mLstUnknownPlayerQuery.Clear();
				mLstUnknownPlayerQuery.AddRange(mDictUKPlayers.Values);
				UEC2SCmd.CmdQueryObjectInfo(mLstUnknownPlayerQuery.ToArray());
				mDictUKPlayers.Clear();
			}
		}
	}

	private void UpdateDistancePlayerMap()
	{
		mLstIncreaseDisPlayers.Clear();
		Dictionary<long, UEElsePlayer>.Enumerator enumerator = mDictPlayers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			mLstIncreaseDisPlayers.Add(enumerator.Current.Value);
		}
		for (int i = 0; i < mLstIncreaseDisPlayers.Count - 1; i++)
		{
			for (int j = 0; j < mLstIncreaseDisPlayers.Count - 1 - i; j++)
			{
				if (mLstIncreaseDisPlayers[j].DistToHostH > mLstIncreaseDisPlayers[j + 1].DistToHostH)
				{
					UEElsePlayer value = mLstIncreaseDisPlayers[j];
					mLstIncreaseDisPlayers[j] = mLstIncreaseDisPlayers[j + 1];
					mLstIncreaseDisPlayers[j + 1] = value;
				}
			}
		}
	}

	public UEElsePlayer GetCanCureFriendPlayer()
	{
		if (mLstIncreaseDisPlayers.Count <= 0)
		{
			return null;
		}
		for (int i = 0; i < mLstIncreaseDisPlayers.Count; i++)
		{
			UEElsePlayer uEElsePlayer = mLstIncreaseDisPlayers[i];
			if (uEElsePlayer != null && uEElsePlayer.IsDying() && !uEElsePlayer.CureParam.isBeingCured && !uEElsePlayer.IsDead() && uEElsePlayer.DistToHostH <= 2f)
			{
				return uEElsePlayer;
			}
		}
		return null;
	}

	public Dictionary<long, UEElsePlayer> GetPlayerDict()
	{
		return mDictPlayers;
	}

	public List<UEElsePlayer> GetMapPlayer()
	{
		return mLstMapPlayers;
	}
}
