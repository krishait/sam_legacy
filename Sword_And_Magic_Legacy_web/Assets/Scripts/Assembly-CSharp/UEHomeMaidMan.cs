using System.Collections.Generic;
using UEPlayerDef;
using UnityEngine;

public class UEHomeMaidMan
{
	public const int DEFAUT_FREE_OUTWARD = 0;

	public const int DEFAUT_FREE_ACTION = 0;

	public int currentMaidId;

	public int currentOutwardIndex;

	public Dictionary<uint, Dictionary<int, Dictionary<Action_Type, Dictionary<bool, List<int>>>>> unlockMaid = new Dictionary<uint, Dictionary<int, Dictionary<Action_Type, Dictionary<bool, List<int>>>>>();

	public bool Init()
	{
		return true;
	}

	public UEMaid GetCurentMaid()
	{
		UEMaidObjMan maidObjMan = UEGlobal.GetMaidObjMan();
		if (maidObjMan != null)
		{
			return maidObjMan.GetMaid(currentMaidId);
		}
		return null;
	}

	public List<int> GetMidActionIndexList(uint maidTid, int outwardIndex, Action_Type actionType, bool isMan)
	{
		List<int> result = new List<int>();
		if (unlockMaid.ContainsKey(maidTid) && unlockMaid[maidTid] != null && unlockMaid[maidTid].ContainsKey(outwardIndex) && unlockMaid[maidTid][outwardIndex] != null && unlockMaid[maidTid][outwardIndex].ContainsKey(actionType))
		{
			Dictionary<bool, List<int>> dictionary = unlockMaid[maidTid][outwardIndex][actionType];
			if (dictionary != null && dictionary.ContainsKey(isMan) && dictionary[isMan] != null)
			{
				result = dictionary[isMan];
			}
		}
		return result;
	}

	public PLAYER_ACTION GetRandomAction(uint maidTid, int outwardIndex, Action_Type actionType, bool forMan = true)
	{
		List<int> midActionIndexList = GetMidActionIndexList(maidTid, outwardIndex, actionType, forMan);
		if (midActionIndexList != null && midActionIndexList.Count > 0)
		{
			int max = midActionIndexList.Count - 1;
			int index = Random.Range(0, max);
			return (PLAYER_ACTION)midActionIndexList[index];
		}
		return PLAYER_ACTION.ACT_INVALID;
	}

	public bool isMaidHaveBuy(uint maidTid)
	{
		return unlockMaid.ContainsKey(maidTid);
	}

	public void GetMaidCost(uint maidTid, out int OnlyHomeCoin, out int OnlyCash, out int HomeCoinFirst)
	{
		OnlyHomeCoin = 0;
		OnlyCash = 0;
		HomeCoinFirst = 0;
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		MAID_CONFIG mAID_CONFIG = dataMan.GetData(maidTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MAID_CONFIG;
		if (mAID_CONFIG != null)
		{
			if (mAID_CONFIG.maid_buy_type == 0)
			{
				OnlyHomeCoin = mAID_CONFIG.price;
			}
			else if (mAID_CONFIG.maid_buy_type == 1)
			{
				OnlyCash = mAID_CONFIG.price;
			}
			else if (mAID_CONFIG.maid_buy_type == 2)
			{
				HomeCoinFirst = mAID_CONFIG.price;
			}
		}
	}

	public bool isMaidCanBuy(uint maidTid, bool notify = false)
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return false;
		}
		int OnlyHomeCoin = 0;
		int OnlyCash = 0;
		int HomeCoinFirst = 0;
		GetMaidCost(maidTid, out OnlyHomeCoin, out OnlyCash, out HomeCoinFirst);
		int num = 0;
		if (UEGlobal.GetHostPackSet() != null)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		}
		long unbindcost = 0L;
		if (num >= OnlyHomeCoin + HomeCoinFirst)
		{
			return hostTreasure.CheckCash(OnlyCash, ref unbindcost, false, notify);
		}
		if (num >= OnlyHomeCoin)
		{
			return hostTreasure.CheckCash(OnlyCash + HomeCoinFirst - num, ref unbindcost, false, notify);
		}
		if (notify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_MAID_BUY_ERR_COIN"));
		}
		return false;
	}

	public Dictionary<int, Dictionary<Action_Type, Dictionary<bool, List<int>>>> GetInitOutWardDefautAction(uint maidTid, uint outward)
	{
		Dictionary<int, Dictionary<Action_Type, Dictionary<bool, List<int>>>> dictionary = new Dictionary<int, Dictionary<Action_Type, Dictionary<bool, List<int>>>>();
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			MAID_CONFIG mAID_CONFIG = dataMan.GetData(maidTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MAID_CONFIG;
			if (mAID_CONFIG != null && mAID_CONFIG.outward != null && mAID_CONFIG.outward.Length > outward && mAID_CONFIG.outward[outward] != null && mAID_CONFIG.outward[outward].welcome_host != null && mAID_CONFIG.outward[outward].welcome_host.Length > 0 && mAID_CONFIG.outward[outward].welcome_host[0] != null && mAID_CONFIG.outward[outward].rest_host != null && mAID_CONFIG.outward[outward].rest_host.Length > 0 && mAID_CONFIG.outward[outward].rest_host[0] != null && mAID_CONFIG.outward[outward].welcome_hostess != null && mAID_CONFIG.outward[outward].welcome_hostess.Length > 0 && mAID_CONFIG.outward[outward].welcome_hostess[0] != null && mAID_CONFIG.outward[outward].rest_hostess != null && mAID_CONFIG.outward[outward].rest_hostess.Length > 0 && mAID_CONFIG.outward[outward].rest_hostess[0] != null)
			{
				Dictionary<Action_Type, Dictionary<bool, List<int>>> dictionary2 = new Dictionary<Action_Type, Dictionary<bool, List<int>>>();
				Dictionary<bool, List<int>> dictionary3 = new Dictionary<bool, List<int>>();
				List<int> list = new List<int>();
				list.Add(mAID_CONFIG.outward[outward].welcome_host[0].tid);
				dictionary3.Add(true, list);
				List<int> list2 = new List<int>();
				list2.Add(mAID_CONFIG.outward[outward].welcome_hostess[0].tid);
				dictionary3.Add(false, list2);
				dictionary2.Add(Action_Type.Welcom, dictionary3);
				Dictionary<bool, List<int>> dictionary4 = new Dictionary<bool, List<int>>();
				List<int> list3 = new List<int>();
				list3.Add(mAID_CONFIG.outward[outward].rest_host[0].tid);
				dictionary4.Add(true, list3);
				List<int> list4 = new List<int>();
				list4.Add(mAID_CONFIG.outward[outward].rest_hostess[0].tid);
				dictionary4.Add(false, list4);
				dictionary2.Add(Action_Type.Rest, dictionary4);
				dictionary.Add(0, dictionary2);
			}
		}
		return dictionary;
	}

	public void AddMaid(uint Tid)
	{
		if (unlockMaid.ContainsKey(Tid))
		{
			unlockMaid[Tid] = GetInitOutWardDefautAction(Tid, 0u);
		}
		else
		{
			unlockMaid.Add(Tid, GetInitOutWardDefautAction(Tid, 0u));
		}
	}

	public void OnMsgHomeGetMaidRe(UEGSS2CHomeGetMaidRe cmd)
	{
		if (cmd.tid > 0)
		{
			AddMaid((uint)cmd.tid);
		}
	}

	public void ActiveMaid(int Index, uint Tid)
	{
		MaidInfo maidInfo = new MaidInfo();
		maidInfo.Mid = Index;
		maidInfo.Tid = Tid;
		maidInfo.outwardIndex = 0;
		UEGlobal.GetMaidObjMan().ActiveNewMaid(maidInfo);
	}

	public void OnMsgHomeActiveMaidRe(UEGSS2CHomeActiveMaidRe cmd)
	{
		if (cmd.tid > 0)
		{
			ActiveMaid(cmd.index, (uint)cmd.tid);
		}
	}
}
