using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UENPCMan : UEManager
{
	private Dictionary<long, UENPC> mDictNPC = new Dictionary<long, UENPC>();

	private Dictionary<long, UENPC> mDictDisappearNPC = new Dictionary<long, UENPC>();

	private Dictionary<long, long> mDictUnknownNPC = new Dictionary<long, long>();

	private List<UENPC> mLstMapNPC = new List<UENPC>();

	private List<long> mLstUnknownNPCQuery = new List<long>();

	private UECounter mCntQueryUnknown;

	private List<long> mLstRemove = new List<long>();

	private const int VIS_MAX_COUNT = 256;

	private object[] mVisMonsters = new object[256];

	public UENPCMan(UEWorld world)
		: base(world)
	{
		base.idManger = 1;
		mCntQueryUnknown = new UECounter();
		mCntQueryUnknown.period = 10000u;
		base.ManObj = UEMonoTools.NewGameObject("NPCs");
		Object.DontDestroyOnLoad(base.ManObj);
	}

	public override void Tick(uint deltime)
	{
		UpdateNPCInRange(deltime);
		mLstRemove.Clear();
		Dictionary<long, UENPC>.Enumerator enumerator = mDictNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UENPC value = enumerator.Current.Value;
			if (value == null)
			{
				continue;
			}
			if (value.ShouldDisappear())
			{
				mLstRemove.Add(enumerator.Current.Key);
				continue;
			}
			value.Tick(deltime);
			if (value.DistToHostH > 500f)
			{
				mLstRemove.Add(enumerator.Current.Key);
			}
		}
		for (int i = 0; i < mLstRemove.Count; i++)
		{
			NPCLeave(mLstRemove[i]);
		}
		mLstRemove.Clear();
		enumerator = mDictDisappearNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UENPC value2 = enumerator.Current.Value;
			if (value2 != null)
			{
				if (enumerator.Current.Value.ShouldDisappear())
				{
					mLstRemove.Add(enumerator.Current.Key);
					value2.Release();
				}
				else
				{
					value2.Tick(deltime);
				}
			}
		}
		for (int j = 0; j < mLstRemove.Count; j++)
		{
			mDictDisappearNPC.Remove(mLstRemove[j]);
		}
		UpdateUnknownNPCs();
	}

	public override bool OnEnterWorld(UEWorld uEWorld)
	{
		base.OnEnterWorld(uEWorld);
		return true;
	}

	public override bool OnLeaveWorld()
	{
		Dictionary<long, UENPC>.Enumerator enumerator = mDictNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.Release();
			}
		}
		enumerator = mDictDisappearNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.Release();
			}
		}
		mDictNPC.Clear();
		mDictNPC = null;
		mDictDisappearNPC.Clear();
		mDictDisappearNPC = null;
		mDictUnknownNPC.Clear();
		mDictUnknownNPC = null;
		mLstMapNPC.Clear();
		mLstMapNPC = null;
		mLstUnknownNPCQuery = null;
		mLstRemove = null;
		mVisMonsters = null;
		return base.OnLeaveWorld();
	}

	public UENPC GetNPCByTid(uint tid)
	{
		Dictionary<long, UENPC>.Enumerator enumerator = mDictNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.TID == tid)
			{
				return enumerator.Current.Value;
			}
		}
		return null;
	}

	public UENPC GetNPC(long nid, uint bornStamp = 0u, bool onlyAlive = false)
	{
		UENPC value = null;
		mDictNPC.TryGetValue(nid, out value);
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

	public UENPC GetNPCFromAll(long nid)
	{
		UENPC value = GetNPC(nid);
		if (value != null)
		{
			return value;
		}
		mDictDisappearNPC.TryGetValue(nid, out value);
		return value;
	}

	public UENPC SeekOutNPC(long nid)
	{
		UENPC value = null;
		mDictNPC.TryGetValue(nid, out value);
		return value;
	}

	public string GetNPCName(long nid)
	{
		return string.Empty;
	}

	public List<UENPC> GetMiniMapNPCList()
	{
		return mLstMapNPC;
	}

	public bool NPCEnter(InfoNPC info, bool born, bool infochange = false)
	{
		UENPC nPC = GetNPC(info.nid);
		UEGSS2CNPCInfo0 uEGSS2CNPCInfo = null;
		List<BuffInfo> list = null;
		List<byte> list2 = null;
		if (nPC != null)
		{
			uEGSS2CNPCInfo = nPC.GenNPCInfo0();
			list = nPC.GetBuffListCopy();
			list2 = new List<byte>();
			nPC.Release();
		}
		mDictNPC.Remove(info.nid);
		if (mDictUnknownNPC.ContainsKey(info.nid))
		{
			mDictUnknownNPC.Remove(info.nid);
		}
		if ((nPC = CreateNPC(info)) == null)
		{
			UELogMan.LogError("UENPCMan.NPCEnter failed to create NPC:" + info.tid);
			return false;
		}
		nPC.BornInSight = born;
		nPC.InfoChange = infochange;
		if (uEGSS2CNPCInfo != null)
		{
			nPC.SetNPCInfo0(uEGSS2CNPCInfo);
		}
		if (list != null)
		{
			nPC.SetBuffInfo(list);
		}
		if (list2 != null)
		{
			nPC.SetNewBuffVisualStates(list2);
		}
		mDictNPC.Add(info.nid, nPC);
		return true;
	}

	public UENPC CreateNPC(InfoNPC info)
	{
		UENPC uENPC = null;
		switch (UEGlobal.GetDataMan().GetDataType(info.tid, ID_SPACE.ID_SPACE_CONFIG))
		{
		case DATA_TYPE.DT_MONSTER_CONFIG:
			uENPC = new UENPCMonster(this);
			break;
		case DATA_TYPE.DT_NPC_CONFIG:
			uENPC = new UENPCServer(this);
			break;
		default:
			UELogMan.LogError("Wrong npc template id: " + info.tid);
			break;
		}
		if (uENPC == null)
		{
			return null;
		}
		uENPC.SetParent(base.ManObj.transform);
		uENPC.BornStamp = base.masterWorld.GetBornStamp();
		if (!uENPC.Init(info))
		{
			UELogMan.LogError("UENPCMan::CreateNPC Error!");
			return null;
		}
		return uENPC;
	}

	public void NPCDisappear(long nid, bool insight = false)
	{
		UENPC nPC = GetNPC(nid);
		if (nPC != null)
		{
			UENPC.DISAPPEAR_TYPE dISAPPEAR_TYPE = UENPC.DISAPPEAR_TYPE.NORMAL;
			dISAPPEAR_TYPE = ((!insight) ? UENPC.DISAPPEAR_TYPE.FADEOUT : (nPC.IsDead() ? UENPC.DISAPPEAR_TYPE.DISSORVE : UENPC.DISAPPEAR_TYPE.FADEOUT));
			nPC.Disappear(dISAPPEAR_TYPE);
		}
	}

	public void NPCLeave(long nid, bool upMMList = true)
	{
		UENPC nPC = GetNPC(nid);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (nPC != null && hostPlayer != null)
		{
			if (upMMList)
			{
				RemoveNPCFromMap(nPC);
			}
			nPC.MapIndex = -1;
			if (nPC.NID == hostPlayer.GetSelTarget())
			{
				hostPlayer.UNSelectTarget();
			}
			nPC.Release();
			mDictNPC.Remove(nid);
		}
	}

	private void RemoveNPCFromMap(UENPC npc)
	{
		if (npc == null)
		{
			return;
		}
		int mapIndex = npc.MapIndex;
		if (mapIndex < 0 || mapIndex >= mLstMapNPC.Count)
		{
			return;
		}
		UENPC uENPC = mLstMapNPC[mapIndex];
		if (uENPC == npc)
		{
			int num = mLstMapNPC.Count - 1;
			if (mLstMapNPC.Count > 1 && mapIndex != num)
			{
				uENPC = mLstMapNPC[num];
				mLstMapNPC[mapIndex] = uENPC;
				uENPC.MapIndex = mapIndex;
				mLstMapNPC.RemoveAt(num);
			}
			else
			{
				mLstMapNPC.RemoveAt(mapIndex);
			}
		}
	}

	private void UpdateNPCInRange(uint deltime)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEConfig config = UEGlobal.GetConfig();
		if (hostPlayer == null || !hostPlayer.IsResReady(UEMODEL_TYPE.ENTITY) || config == null)
		{
			return;
		}
		int num = 0;
		int num2 = config.SysSet.NPCMaxShowNum;
		if (UEPlayerUtil.IsHostInPVEInstance())
		{
			UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
			if (clientSpecialConf != null)
			{
				switch (config.SysSet.GeneralLevel)
				{
				case 0:
					if (clientSpecialConf.lowLevelPVEDungeonNpcNumFactor > 0f)
					{
						num2 = (int)((float)num2 * clientSpecialConf.lowLevelPVEDungeonNpcNumFactor);
					}
					break;
				case 1:
					if (clientSpecialConf.middleLevelPVEDungeonNpcNumFactor > 0f)
					{
						num2 = (int)((float)num2 * clientSpecialConf.middleLevelPVEDungeonNpcNumFactor);
					}
					break;
				case 2:
					if (clientSpecialConf.highLevelPVEDungeonNpcNumFactor > 0f)
					{
						num2 = (int)((float)num2 * clientSpecialConf.highLevelPVEDungeonNpcNumFactor);
					}
					break;
				}
			}
		}
		mLstMapNPC.Clear();
		Dictionary<long, UENPC>.Enumerator enumerator = mDictNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UENPC value = enumerator.Current.Value;
			if (value != null)
			{
				if (value.IsHide())
				{
					value.Visible = false;
				}
				else if (num < 256 && num2 > 0)
				{
					mVisMonsters[num++] = value;
				}
				else
				{
					value.Visible = false;
				}
			}
		}
		if (num <= 0)
		{
			return;
		}
		UEObjectUtil.QuickSort(mVisMonsters, UEObjectUtil.npcVisibleComparer, 0, num);
		for (int i = 0; i < num; i++)
		{
			UENPC uENPC = mVisMonsters[i] as UENPC;
			if (uENPC != null)
			{
				uENPC.Visible = i < num2;
			}
		}
	}

	private void UpdateUnknownNPCs()
	{
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		if (mCntQueryUnknown.IncCounter(realTickTime))
		{
			mCntQueryUnknown.Reset();
			if (mDictUnknownNPC.Count > 0)
			{
				mLstUnknownNPCQuery.Clear();
				mLstUnknownNPCQuery.AddRange(mDictUnknownNPC.Values);
				UEC2SCmd.CmdQueryObjectInfo(mLstUnknownNPCQuery.ToArray());
				mLstUnknownNPCQuery.Clear();
			}
		}
	}

	public bool HaveEnemyNPCAround(float radius)
	{
		Dictionary<long, long>.Enumerator enumerator = mDictUnknownNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UENPC nPC = GetNPC(enumerator.Current.Value);
			if (nPC != null && !nPC.IsDead() && nPC.DistToHost <= radius)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnLoadCenterChanged()
	{
		base.OnLoadCenterChanged();
		mLstMapNPC.Clear();
	}

	public override bool RayTrace(UERayTrace trace)
	{
		bool result = false;
		Dictionary<long, UENPC>.Enumerator enumerator = mDictNPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UENPC value = enumerator.Current.Value;
			if (!value.IsHide() && value.CanSelect() && value.RayTrace(trace))
			{
				result = true;
			}
		}
		return result;
	}

	public Dictionary<long, UENPC> GetNpcDict()
	{
		return mDictNPC;
	}

	public UENPC FindNearestNPC(List<uint> idList, bool needalive = false, bool needmonster = false, bool needserv = false, bool needcansel = false)
	{
		Dictionary<long, UENPC>.Enumerator enumerator = mDictNPC.GetEnumerator();
		float num = 9000000f;
		UENPC result = null;
		while (enumerator.MoveNext())
		{
			UENPC value = enumerator.Current.Value;
			if (value != null && idList.Contains(value.TID) && (!needalive || !value.IsDead()) && (!needmonster || value.IsMonsterNPC()) && (!needserv || value.IsServerNPC()) && (!needcansel || value.CanSelectByTab()) && !(value.DistToHost > num))
			{
				num = value.DistToHost;
				result = value;
			}
		}
		return result;
	}
}
