using System.Collections.Generic;

public class UEHostCoolTime
{
	public enum LongCoolDownCdType
	{
		CD_TYPE_DAY = 0,
		CD_TYPE_WEEK = 1,
		CD_TYPE_MONTH = 2,
		CD_TYPE_FOREVER = 3
	}

	public class CoolTime
	{
		public int CurTime;

		public int MaxTime;
	}

	public class LongCoolDown
	{
		public int Id;

		public ushort Cd_type;

		public ushort Exchange_Count;

		public int timestamp;
	}

	private CoolTime[] mArrNormalCT = new CoolTime[100];

	private CoolTime[] mArrNormalCTLocal = new CoolTime[1];

	private Dictionary<int, CoolTime> mDictSkillCT;

	private UECounter mLongCounter;

	private List<int> removeList = new List<int>();

	public Dictionary<int, LongCoolDown> LongCoolDownMap { get; set; }

	public UEHostCoolTime()
	{
		mDictSkillCT = new Dictionary<int, CoolTime>();
		mLongCounter = new UECounter();
		mLongCounter.period = 1000u;
		InitLocalCoolTime();
		Clear();
	}

	private void InitLocalCoolTime()
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf == null)
		{
			return;
		}
		int num = 0;
		if (clientSpecialConf.Local_CoolTime_Period != null)
		{
			num = clientSpecialConf.Local_CoolTime_Period.Length;
		}
		for (int i = 0; i < mArrNormalCTLocal.Length; i++)
		{
			mArrNormalCTLocal[i] = new CoolTime();
			if (i < num)
			{
				mArrNormalCTLocal[i].CurTime = 0;
				mArrNormalCTLocal[i].MaxTime = clientSpecialConf.Local_CoolTime_Period[i];
			}
			else
			{
				mArrNormalCTLocal[i].CurTime = 0;
				mArrNormalCTLocal[i].MaxTime = 0;
			}
		}
	}

	public void Clear()
	{
		for (int i = 0; i < 100; i++)
		{
			mArrNormalCT[i] = new CoolTime();
			mArrNormalCT[i].CurTime = 0;
			mArrNormalCT[i].MaxTime = 0;
		}
		mDictSkillCT.Clear();
	}

	public bool Tick(uint deltime)
	{
		int realTickTime = (int)UEGlobal.GetGame().RealTickTime;
		for (int i = 0; i < 100; i++)
		{
			if (mArrNormalCT[i].CurTime > 0)
			{
				mArrNormalCT[i].CurTime -= realTickTime;
				if (mArrNormalCT[i].CurTime < 0)
				{
					mArrNormalCT[i].CurTime = 0;
				}
			}
		}
		for (int j = 0; j < 1; j++)
		{
			if (mArrNormalCTLocal[j].CurTime > 0)
			{
				mArrNormalCTLocal[j].CurTime -= realTickTime;
				if (mArrNormalCTLocal[j].CurTime < 0)
				{
					mArrNormalCTLocal[j].CurTime = 0;
				}
			}
		}
		Dictionary<int, CoolTime>.Enumerator enumerator = mDictSkillCT.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CoolTime value = enumerator.Current.Value;
			if (value != null && value.CurTime > 0)
			{
				value.CurTime -= realTickTime;
				if (value.CurTime <= 0)
				{
					value.CurTime = 0;
				}
			}
		}
		if (mLongCounter.IncCounter((uint)realTickTime))
		{
			mLongCounter.Reset();
			TickLongCoolDown();
		}
		return true;
	}

	public void TickLongCoolDown()
	{
		if (LongCoolDownMap == null || UEGlobal.GetGame() == null)
		{
			return;
		}
		int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
		Dictionary<int, LongCoolDown>.Enumerator enumerator = LongCoolDownMap.GetEnumerator();
		removeList.Clear();
		while (enumerator.MoveNext())
		{
			LongCoolDown value = enumerator.Current.Value;
			switch ((LongCoolDownCdType)value.Cd_type)
			{
			case LongCoolDownCdType.CD_TYPE_DAY:
				if (!UETimeUtil.InSameDay(value.timestamp, servGMTTime, true))
				{
					removeList.Add(enumerator.Current.Key);
				}
				break;
			case LongCoolDownCdType.CD_TYPE_WEEK:
				if (!UETimeUtil.InSameWeek(value.timestamp, servGMTTime, true))
				{
					removeList.Add(enumerator.Current.Key);
				}
				break;
			case LongCoolDownCdType.CD_TYPE_MONTH:
				if (!UETimeUtil.InSameMonth(value.timestamp, servGMTTime, true))
				{
					removeList.Add(enumerator.Current.Key);
				}
				break;
			}
		}
		for (int i = 0; i < removeList.Count; i++)
		{
			LongCoolDownMap.Remove(removeList[i]);
		}
	}

	public CoolTime GetLocalCoolTime(int local_ct_id)
	{
		if (mArrNormalCTLocal != null && local_ct_id >= 0 && local_ct_id < mArrNormalCTLocal.Length && mArrNormalCTLocal[local_ct_id] != null)
		{
			return mArrNormalCTLocal[local_ct_id];
		}
		return null;
	}

	public void ResetLocalCoolTime(int local_ct_id)
	{
		if (mArrNormalCTLocal != null && local_ct_id >= 0 && local_ct_id < mArrNormalCTLocal.Length && mArrNormalCTLocal[local_ct_id] != null)
		{
			mArrNormalCTLocal[local_ct_id].CurTime = mArrNormalCTLocal[local_ct_id].MaxTime;
		}
	}

	public void SetCoolTime(int ctIdx, int curtime, int maxtime)
	{
		if (ctIdx <= 0)
		{
			return;
		}
		if (ctIdx < 100)
		{
			mArrNormalCT[ctIdx].CurTime = curtime;
			mArrNormalCT[ctIdx].MaxTime = maxtime;
		}
		if (ctIdx >= 1024)
		{
			if (!mDictSkillCT.ContainsKey(ctIdx - 1024))
			{
				mDictSkillCT.Add(ctIdx - 1024, new CoolTime());
			}
			mDictSkillCT[ctIdx - 1024].CurTime = curtime;
			mDictSkillCT[ctIdx - 1024].MaxTime = maxtime;
		}
	}

	public CoolTime GetCoolTime(int ctIdx)
	{
		if (ctIdx <= 0)
		{
			return null;
		}
		if (ctIdx < 100)
		{
			return mArrNormalCT[ctIdx];
		}
		if (ctIdx >= 1024)
		{
			CoolTime value = null;
			mDictSkillCT.TryGetValue(ctIdx - 1024, out value);
			return value;
		}
		return null;
	}

	public CoolTime GetSkillCT(int idSkill)
	{
		SkillExpTypes.SKILL_ESSENCE essence = UESkill.GetEssence(idSkill);
		if (essence == null)
		{
			return null;
		}
		return GetCoolTime(essence.cooldown_id + 1024);
	}

	public float GetSkillCTPercent(int idSkill)
	{
		CoolTime skillCT = GetSkillCT(idSkill);
		if (skillCT == null)
		{
			return 0f;
		}
		float num = 0f;
		if (skillCT.CurTime > 0)
		{
			float num2 = 0f;
			num2 = ((skillCT.MaxTime == 0) ? 0f : ((skillCT.CurTime != skillCT.MaxTime) ? ((float)skillCT.CurTime / (float)skillCT.MaxTime) : 1f));
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public void MsgLongCoolDownData(UEGSS2CLongCoolDown cmd)
	{
		LongCoolDownMap = new Dictionary<int, LongCoolDown>();
		for (int i = 0; i < cmd.cools.Count; i++)
		{
			LongCoolDown longCoolDown = new LongCoolDown();
			longCoolDown.Id = cmd.cools[i].id;
			longCoolDown.Cd_type = cmd.cools[i].cd_type;
			longCoolDown.Exchange_Count = cmd.cools[i].limit_count;
			longCoolDown.timestamp = cmd.cools[i].timestamp;
			LongCoolDownMap[longCoolDown.Id] = longCoolDown;
		}
	}

	public void SetLongCoolDown(UEGSS2CSetLongCoolDown cmd)
	{
		LongCoolDown value;
		LongCoolDownMap.TryGetValue(cmd.id, out value);
		if (value == null)
		{
			value = new LongCoolDown();
			value.Id = cmd.id;
			LongCoolDownMap[cmd.id] = value;
		}
		value.Cd_type = cmd.cd_type;
		value.Exchange_Count = cmd.limit_count;
		value.timestamp = cmd.timestamp;
	}
}
