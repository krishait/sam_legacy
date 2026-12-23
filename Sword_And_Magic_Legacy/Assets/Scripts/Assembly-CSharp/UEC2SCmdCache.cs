using System.Collections.Generic;
using UnityEngine;

public class UEC2SCmdCache
{
	private static UEC2SCmdCache mInstance = new UEC2SCmdCache();

	private long mLastSelTarget;

	private long mLastGatherMatter;

	private bool mCachedGetExtProp;

	private int mSystemCastSkillCount;

	private uint mSystemCastSkillTimer;

	private int mTotalCastSkillCount;

	private uint mTotalCastSkillTimer;

	private List<int> mListLastLearnSkillID = new List<int>();

	private Dictionary<int, bool> mDictGetIvtrData = new Dictionary<int, bool>();

	private Dictionary<int, UECounter> mDictCmdCounter = new Dictionary<int, UECounter>();

	public UEC2SCmdCache()
	{
		UECounter value = new UECounter
		{
			period = 100u
		};
		mDictCmdCounter.Add(2, value);
		UECounter uECounter = new UECounter();
		uECounter.period = 100u;
		uECounter.Reset(true);
		mDictCmdCounter.Add(9, uECounter);
		UECounter uECounter2 = new UECounter();
		uECounter2.period = 200u;
		uECounter2.Reset(true);
		mDictCmdCounter.Add(100, uECounter2);
		UECounter uECounter3 = new UECounter();
		uECounter3.period = 1000u;
		uECounter3.Reset(true);
		mDictCmdCounter.Add(32, uECounter3);
		UECounter uECounter4 = new UECounter();
		uECounter4.period = 2000u;
		uECounter4.Reset(true);
		mDictCmdCounter.Add(33, uECounter4);
		UECounter uECounter5 = new UECounter();
		uECounter5.period = 1000u;
		uECounter5.Reset(true);
		mDictCmdCounter.Add(19, uECounter5);
		UECounter value2 = new UECounter
		{
			period = 100u
		};
		mDictCmdCounter.Add(50, value2);
		UECounter value3 = new UECounter
		{
			period = 5000u
		};
		mDictCmdCounter.Add(59, value3);
	}

	public static UEC2SCmdCache GetInstance()
	{
		return mInstance;
	}

	public void RemoveAllCmds()
	{
		mCachedGetExtProp = false;
		UECounter value = null;
		mDictCmdCounter.TryGetValue(33, out value);
		value.Reset(true);
	}

	public void Tick(uint deltime)
	{
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		Dictionary<int, UECounter>.Enumerator enumerator = mDictCmdCounter.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Value.IncCounter(realTickTime);
		}
		if (mCachedGetExtProp)
		{
			UECounter value = null;
			mDictCmdCounter.TryGetValue(33, out value);
			if (value != null && value.IsFull())
			{
				value.Reset();
				_CmdGetExtProp();
				mCachedGetExtProp = false;
			}
		}
		if (mDictGetIvtrData.Count <= 0)
		{
			return;
		}
		UECounter value2 = null;
		mDictCmdCounter.TryGetValue(19, out value2);
		if (value2 != null && value2.IsFull())
		{
			value2.Reset();
			Dictionary<int, bool>.Enumerator enumerator2 = mDictGetIvtrData.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				_CmdGetInventoryData(enumerator2.Current.Key);
			}
			mDictGetIvtrData.Clear();
		}
	}

	public bool CmdSelectTarget(long idTarget)
	{
		UECounter value = null;
		mDictCmdCounter.TryGetValue(2, out value);
		if (mLastSelTarget != idTarget || value.IsFull())
		{
			value.Reset();
			_CmdSelectTarget(idTarget);
			mLastSelTarget = idTarget;
			return true;
		}
		return false;
	}

	private void _CmdSelectTarget(long idTarget)
	{
		UEGSC2SSelectTarget uEGSC2SSelectTarget = UEGSCmd.CreateC2SCmd(2) as UEGSC2SSelectTarget;
		uEGSC2SSelectTarget.idTarget = idTarget;
		UEC2SCmd.SendGSCmd(uEGSC2SSelectTarget);
	}

	public void CmdLearnSkill(int skillId, bool isUnlock, bool useContribute)
	{
		UECounter value = null;
		mDictCmdCounter.TryGetValue(50, out value);
		if (value.IsFull() || !mListLastLearnSkillID.Contains(skillId))
		{
			if (value.IsFull())
			{
				mListLastLearnSkillID.Clear();
			}
			value.Reset();
			_CmdLearnSkill(skillId, isUnlock, useContribute);
			mListLastLearnSkillID.Add(skillId);
		}
	}

	public void _CmdLearnSkill(int skillId, bool isUnlock, bool useContribute)
	{
		UEGSC2SLearnSkill uEGSC2SLearnSkill = UEGSCmd.CreateC2SCmd(50) as UEGSC2SLearnSkill;
		uEGSC2SLearnSkill.skill_id = (ushort)skillId;
		uEGSC2SLearnSkill.is_unLock = (byte)(isUnlock ? 1u : 2u);
		uEGSC2SLearnSkill.is_useContribute = (byte)(useContribute ? 1u : 0u);
		UEC2SCmd.SendGSCmd(uEGSC2SLearnSkill);
	}

	public int CmdCastSkill(bool bFromUser, ushort skill, long targetId, Vector3 pos, Vector3 dir, bool isIgnoreInnerCnt, int qteLevel)
	{
		uint milliSecond = UETimeUtil.GetMilliSecond();
		bool flag = false;
		if (bFromUser)
		{
			if (!isIgnoreInnerCnt)
			{
				UECounter value = null;
				mDictCmdCounter.TryGetValue(9, out value);
				if (value != null && value.IsFull())
				{
					flag = true;
					value.Reset();
				}
			}
			else
			{
				flag = true;
			}
		}
		else
		{
			UECounter value2 = null;
			mDictCmdCounter.TryGetValue(9, out value2);
			if (value2 != null && (value2.pause || value2.IsFull()))
			{
				flag = true;
				if (!value2.pause)
				{
					value2.pause = true;
					value2.Reset();
				}
			}
			mSystemCastSkillCount++;
			if (milliSecond > mSystemCastSkillTimer + 500)
			{
				if ((long)(mSystemCastSkillCount * 1000) > 5000L)
				{
					flag = false;
					value2.period = 400u;
					value2.Reset();
					value2.pause = false;
				}
				mSystemCastSkillCount = 0;
				mSystemCastSkillTimer = milliSecond;
			}
		}
		if (flag)
		{
			mTotalCastSkillCount++;
			if (milliSecond > mTotalCastSkillTimer + 3000)
			{
				mTotalCastSkillTimer = milliSecond;
				mTotalCastSkillCount = 0;
			}
			_CmdCastSkill(skill, targetId, pos, dir, qteLevel);
			return 1;
		}
		return 2;
	}

	private void _CmdCastSkill(ushort skillId, long targetId, Vector3 pos, Vector3 dir, int qteLevel)
	{
		UEGSC2SCastSkill uEGSC2SCastSkill = UEGSCmd.CreateC2SCmd(9) as UEGSC2SCastSkill;
		uEGSC2SCastSkill.skill_id = skillId;
		uEGSC2SCastSkill.target_id = targetId;
		uEGSC2SCastSkill.pos = pos;
		uEGSC2SCastSkill.dir = dir;
		uEGSC2SCastSkill.qteLevel = (byte)qteLevel;
		UEC2SCmd.SendGSCmd(uEGSC2SCastSkill);
	}

	public void CmdCureFriendPlayer(long idPlayer)
	{
		UECounter value = null;
		mDictCmdCounter.TryGetValue(100, out value);
		if (value != null && value.IsFull())
		{
			UEGSC2SCureFriendPlayer uEGSC2SCureFriendPlayer = UEGSCmd.CreateC2SCmd(100) as UEGSC2SCureFriendPlayer;
			uEGSC2SCureFriendPlayer.idPlayer = idPlayer;
			UEC2SCmd.SendGSCmd(uEGSC2SCureFriendPlayer);
			value.Reset();
		}
	}

	private void _CmdGetInventoryData(int package)
	{
		UEGSC2SGetInventoryData uEGSC2SGetInventoryData = UEGSCmd.CreateC2SCmd(19) as UEGSC2SGetInventoryData;
		uEGSC2SGetInventoryData.location = (byte)package;
		UEC2SCmd.SendGSCmd(uEGSC2SGetInventoryData);
	}

	public void CmdGetInventoryData(int package)
	{
		bool value = false;
		if (mDictGetIvtrData != null && !mDictGetIvtrData.TryGetValue(package, out value))
		{
			mDictGetIvtrData.Add(package, true);
		}
	}

	public void CmdGatherMatter(long mid, uint taskid, uint taskid2)
	{
		UECounter value = null;
		mDictCmdCounter.TryGetValue(32, out value);
		if (mLastGatherMatter != mid || value.IsFull())
		{
			value.Reset();
			UEGSC2SGatherMatter uEGSC2SGatherMatter = UEGSCmd.CreateC2SCmd(32) as UEGSC2SGatherMatter;
			uEGSC2SGatherMatter.mid = mid;
			uEGSC2SGatherMatter.task_id = taskid;
			uEGSC2SGatherMatter.task_id_2 = taskid2;
			UEC2SCmd.SendGSCmd(uEGSC2SGatherMatter);
			mLastGatherMatter = mid;
		}
	}

	private void _CmdGetExtProp()
	{
		UEGSC2SGetExtProp gsCmd = UEGSCmd.CreateC2SCmd(33) as UEGSC2SGetExtProp;
		UEC2SCmd.SendGSCmd(gsCmd);
	}

	public void CmdGetExtProp()
	{
		if (!mCachedGetExtProp)
		{
			UECounter value = null;
			mDictCmdCounter.TryGetValue(33, out value);
			if (!value.IsFull())
			{
				mCachedGetExtProp = true;
				return;
			}
			value.Reset();
			_CmdGetExtProp();
		}
	}

	public void CmdCacheClearFatigue()
	{
		UECounter value = null;
		mDictCmdCounter.TryGetValue(59, out value);
		if (value != null && value.IsFull())
		{
			value.Reset();
			UEGSC2SClearFatigue gsCmd = UEGSCmd.CreateC2SCmd(59) as UEGSC2SClearFatigue;
			UEC2SCmd.SendGSCmd(gsCmd);
		}
	}
}
