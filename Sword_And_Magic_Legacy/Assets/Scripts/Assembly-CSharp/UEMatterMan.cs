using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEMatterMan : UEManager
{
	private Dictionary<long, UEMatter> mDictMatter = new Dictionary<long, UEMatter>();

	private List<UEMatter> mLstMapMatter = new List<UEMatter>();

	private List<long> mLstRemove = new List<long>();

	private List<UEMatterPickFly> mLstPickFly = new List<UEMatterPickFly>();

	public UEMatterMan(UEWorld world)
		: base(world)
	{
		base.idManger = 2;
		base.ManObj = UEMonoTools.NewGameObject("Matters");
		Object.DontDestroyOnLoad(base.ManObj);
	}

	public Dictionary<long, UEMatter> GetMatterDict()
	{
		return mDictMatter;
	}

	private void TickPickFlyInfo(uint deltime)
	{
		for (int i = 0; i < mLstPickFly.Count && mLstPickFly[i] != null; i++)
		{
			if (mLstPickFly[i].Tick(deltime))
			{
				mLstPickFly[i].Release();
				int num = mLstPickFly.Count - 1;
				if (mLstPickFly.Count > 1 && i != num)
				{
					UEMatterPickFly value = mLstPickFly[num];
					mLstPickFly[i] = value;
					mLstPickFly.RemoveAt(num);
					i--;
				}
				else
				{
					mLstPickFly.RemoveAt(i);
				}
			}
		}
	}

	public override void Tick(uint deltime)
	{
		UpdateMatterInRanges(deltime);
		mLstRemove.Clear();
		Dictionary<long, UEMatter>.Enumerator enumerator = mDictMatter.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMatter value = enumerator.Current.Value;
			if (value != null)
			{
				if (value.ShouldRemove)
				{
					mLstRemove.Add(enumerator.Current.Key);
				}
				else
				{
					value.Tick(deltime);
				}
				if (value.DistToHostH > 500f)
				{
					mLstRemove.Add(enumerator.Current.Key);
				}
			}
		}
		for (int i = 0; i < mLstRemove.Count; i++)
		{
			MatterLeave(mLstRemove[i]);
		}
		mLstRemove.Clear();
		TickPickFlyInfo(deltime);
	}

	private void UpdateMatterInRanges(uint deltime)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEConfig config = UEGlobal.GetConfig();
		if (hostPlayer == null || !hostPlayer.IsResReady(UEMODEL_TYPE.ENTITY) || config == null)
		{
			return;
		}
		mLstMapMatter.Clear();
		Dictionary<long, UEMatter>.Enumerator enumerator = mDictMatter.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMatter value = enumerator.Current.Value;
			if (value == null)
			{
				continue;
			}
			bool flag = value.DistToHostH <= config.SysSet.MatterViewRadius;
			if (flag && value.IsMine())
			{
				UEMatterMine uEMatterMine = value as UEMatterMine;
				if (uEMatterMine != null && uEMatterMine.MineConf != null)
				{
					if (uEMatterMine.MineConf.hide_when_uncollectable != 0 && uEMatterMine.GatherCheck(false, 152u) != 0)
					{
						flag = false;
					}
					if (uEMatterMine.MineConf.home_type == 1 && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
					{
						flag = false;
					}
				}
			}
			value.Visible = flag;
			if (value.DistToHostH <= config.SysSet.SevNPCViewRadius && !value.IsHide())
			{
				value.MapIndex = mLstMapMatter.Count;
				mLstMapMatter.Add(value);
			}
			else
			{
				value.MapIndex = -1;
			}
		}
	}

	public override bool OnEnterWorld(UEWorld uEWorld)
	{
		base.OnEnterWorld(uEWorld);
		return true;
	}

	public override bool OnLeaveWorld()
	{
		base.OnLeaveWorld();
		Dictionary<long, UEMatter>.Enumerator enumerator = mDictMatter.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.Release();
			}
		}
		for (int i = 0; i < mLstPickFly.Count; i++)
		{
			mLstPickFly[i].Release();
			mLstPickFly[i] = null;
		}
		mDictMatter.Clear();
		mDictMatter = null;
		mLstMapMatter.Clear();
		mLstMapMatter = null;
		mLstRemove.Clear();
		mLstRemove = null;
		mLstPickFly.Clear();
		mLstPickFly = null;
		return true;
	}

	public UEMatter GetMatter(long mid, uint bornStamp = 0u)
	{
		UEMatter value = null;
		mDictMatter.TryGetValue(mid, out value);
		if (value == null)
		{
			return null;
		}
		if (bornStamp != 0 && bornStamp != value.BornStamp)
		{
			return null;
		}
		return value;
	}

	public string GetMatterName(long mid)
	{
		return string.Empty;
	}

	public bool MatterEnter(InfoMatter info, bool born)
	{
		UEMatter matter = GetMatter(info.mid);
		if (matter != null)
		{
			matter.Reset();
			return true;
		}
		if ((matter = CreateMatter(info, born)) == null)
		{
			UELogMan.LogError("UEMatterMan.MatterEnter failed to create Matter:" + info.mid);
			return false;
		}
		mDictMatter.Add(info.mid, matter);
		return true;
	}

	public UEMatter CreateMatter(InfoMatter info, bool born)
	{
		UEMatter uEMatter = null;
		switch (info.type)
		{
		case 2:
			uEMatter = new UEMatterItem(this);
			break;
		case 16:
			uEMatter = new UEMatterMoney(this);
			break;
		case 0:
			uEMatter = new UEMatterMine(this);
			break;
		case 1:
			uEMatter = new UEMatterDynObj(this);
			break;
		default:
			UELogMan.LogError("Wrong mattet type: " + info.type);
			break;
		}
		if (uEMatter == null)
		{
			return null;
		}
		uEMatter.SetParent(base.ManObj.transform);
		uEMatter.BornStamp = base.masterWorld.GetBornStamp();
		uEMatter.BornInSight = born;
		if (!uEMatter.Init(info))
		{
			UELogMan.LogError("UEMatterMan::CreateMatter Error!");
			return null;
		}
		return uEMatter;
	}

	public void MatterDisappear(long mid)
	{
		UEMatter matter = GetMatter(mid);
		if (matter == null)
		{
			return;
		}
		UEMatterMine uEMatterMine = matter as UEMatterMine;
		if (uEMatterMine != null)
		{
			MINE_CONFIG mineConf = uEMatterMine.MineConf;
			if (mineConf != null && mineConf.mine_action != string.Empty && mineConf.mine_action != null)
			{
				matter.PlaySkillAction(mineConf.mine_action);
				matter.Disappear(UEMatter.DISAPPEAR_TYPE.FADEOUT);
				return;
			}
		}
		matter.Disappear();
	}

	public void MatterLeave(long mid)
	{
		UEMatter matter = GetMatter(mid);
		if (matter != null && matter != null)
		{
			RemoveMatterFromMap(matter);
			matter.MapIndex = -1;
			matter.Release();
			mDictMatter.Remove(mid);
		}
	}

	public void MatterPickup(long mid, long cid)
	{
		UEMatter matter = GetMatter(mid);
		if (matter != null)
		{
			UEMatterPickFly uEMatterPickFly = new UEMatterPickFly(cid, matter.PickFlyEffect, matter.PickHitEffectPath);
			if (matter.IsMoney())
			{
				uEMatterPickFly.MoneyAmount = matter.MatterInfo.money;
			}
			mLstPickFly.Add(uEMatterPickFly);
			matter.PickFlyEffect = null;
			matter.Disappear();
		}
	}

	private void RemoveMatterFromMap(UEMatter matter)
	{
		if (matter == null)
		{
			return;
		}
		int mapIndex = matter.MapIndex;
		if (mapIndex < 0 || mapIndex > mLstMapMatter.Count)
		{
			return;
		}
		UEMatter uEMatter = mLstMapMatter[mapIndex];
		if (uEMatter == matter)
		{
			int num = mLstMapMatter.Count - 1;
			if (mLstMapMatter.Count > 1 && mapIndex != num)
			{
				uEMatter = mLstMapMatter[num];
				mLstMapMatter[mapIndex] = uEMatter;
				uEMatter.MapIndex = mapIndex;
				mLstMapMatter.RemoveAt(num);
			}
			else
			{
				mLstMapMatter.RemoveAt(mapIndex);
			}
		}
	}

	public UEMatterMine FindNearestGatherableMine(bool keeping, uint checkmask = uint.MaxValue)
	{
		UEMatterMine uEMatterMine = null;
		Dictionary<long, UEMatter>.Enumerator enumerator = mDictMatter.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMatter value = enumerator.Current.Value;
			if (value != null && value.IsMine() && value.GatherCheck(keeping, checkmask) == 0 && (uEMatterMine == null || value.DistToHost < uEMatterMine.DistToHost))
			{
				uEMatterMine = value as UEMatterMine;
			}
		}
		return uEMatterMine;
	}

	public UEMatterMine FindNearestMine(uint tid, bool needcangather = false)
	{
		UEMatterMine result = null;
		float num = 999f;
		Dictionary<long, UEMatter>.Enumerator enumerator = mDictMatter.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMatter value = enumerator.Current.Value;
			if (value != null && value.TID == tid && value.IsMine() && value.Visible)
			{
				UEMatterMine uEMatterMine = value as UEMatterMine;
				if ((!needcangather || uEMatterMine.GatherCheck(false, 4294967294u) == 0) && uEMatterMine.DistToHost < num)
				{
					result = uEMatterMine;
					num = uEMatterMine.DistToHost;
				}
			}
		}
		return result;
	}
}
