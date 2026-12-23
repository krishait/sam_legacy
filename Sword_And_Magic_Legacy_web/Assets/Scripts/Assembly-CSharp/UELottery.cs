using System.Collections.Generic;

public class UELottery
{
	public enum ResultType
	{
		IvtrItem = 0,
		Servant = 1,
		Money = 2,
		BindCash = 3
	}

	public enum FUND_TYPE
	{
		MONEY = 0,
		CASH = 1,
		JUSTICE = 2,
		HONOR = 3,
		MONEY_MOUNT = 4,
		CASH_MOUNT = 5,
		CAMPA = 6,
		CAMPB = 7,
		MEDAL_BINDCASH = 8,
		MEDAL_CASH = 9,
		COUNT = 10
	}

	public enum COST_ID
	{
		CASH = -3,
		MONEY = -2,
		BINGCASH = -1
	}

	public enum DRAW_TYPE
	{
		ONE_TIME = 0,
		TEN_TIME = 1
	}

	public class LotteryResultChatInfo
	{
		public string Msg;

		public UEIvtrItem Item;
	}

	public class ServantAwardInfo
	{
		public UEHostServant.ServantItem Servant;

		public int Count;

		public UEGSS2CLuckyDrawResult.Item Item;
	}

	public class LotteryFreeInfo
	{
		public int LeftFreeNum;

		private int mCoolTime;

		private UECounter mCounter = new UECounter();

		public int CoolTime
		{
			get
			{
				return mCoolTime;
			}
			set
			{
				mCoolTime = value;
				mCounter.period = (uint)(mCoolTime * 1000);
				mCounter.Reset();
			}
		}

		public int GetleftSecond()
		{
			if (mCoolTime <= 0 || mCounter.period < mCounter.counter)
			{
				return 0;
			}
			return (int)((mCounter.period - mCounter.counter) / 1000);
		}

		public bool IsFull()
		{
			return mCounter.IsFull();
		}

		public bool IncCounter(uint cnt)
		{
			return mCounter.IncCounter(cnt);
		}
	}

	public UEGSS2CLuckyDrawResult.Item[] ResultItems;

	public List<ServantAwardInfo> WaitShowServant = new List<ServantAwardInfo>();

	public List<LotteryResultChatInfo> ResultChatInfos = new List<LotteryResultChatInfo>();

	private FUND_TYPE mLastDrawFundType;

	private DRAW_TYPE mLastDrawType;

	private LotteryFreeInfo[] mFreeInfo = new LotteryFreeInfo[10];

	public LOTTERY_CONFIG GetLotteryConf(FUND_TYPE fundType)
	{
		LOTTERY_CONFIG result = null;
		switch (fundType)
		{
		case FUND_TYPE.MONEY:
			result = UEDataUtil.GetMoneyLotteryConfig();
			break;
		case FUND_TYPE.CASH:
			result = UEDataUtil.GetDiamondLotteryConfig();
			break;
		case FUND_TYPE.JUSTICE:
			result = UEDataUtil.GetJusticeLotteryConfig();
			break;
		case FUND_TYPE.HONOR:
			result = UEDataUtil.GetHonorLotteryConfig();
			break;
		case FUND_TYPE.MONEY_MOUNT:
			result = UEDataUtil.GetMountLotteryConfig();
			break;
		case FUND_TYPE.CASH_MOUNT:
			result = UEDataUtil.GetCashMountLotteryConfig();
			break;
		case FUND_TYPE.CAMPA:
			result = UEDataUtil.GetCampALotteryConfig();
			break;
		case FUND_TYPE.CAMPB:
			result = UEDataUtil.GetCampBLotteryConfig();
			break;
		case FUND_TYPE.MEDAL_BINDCASH:
			result = UEDataUtil.GetMedalBindCashLotteryConfig();
			break;
		case FUND_TYPE.MEDAL_CASH:
			result = UEDataUtil.GetMedalCashLotteryConfig();
			break;
		}
		return result;
	}

	public LotteryFreeInfo GetFreeInfo(FUND_TYPE fundType)
	{
		if (mFreeInfo != null && fundType >= FUND_TYPE.MONEY && (int)fundType < mFreeInfo.Length)
		{
			if (mFreeInfo[(int)fundType] == null)
			{
				mFreeInfo[(int)fundType] = new LotteryFreeInfo();
			}
			return mFreeInfo[(int)fundType];
		}
		return null;
	}

	public List<LOTTERY_CONFIG.Award> GetLotteryAwardShow(FUND_TYPE fundType, int num = 4)
	{
		List<LOTTERY_CONFIG.Award> list = new List<LOTTERY_CONFIG.Award>();
		LOTTERY_CONFIG lotteryConf = GetLotteryConf(fundType);
		if (lotteryConf != null && lotteryConf.awards != null && lotteryConf.awards.Length >= num)
		{
			for (int i = 0; i < num; i++)
			{
				list.Add(lotteryConf.awards[i]);
			}
		}
		return list;
	}

	public int GetRequireLevel(FUND_TYPE fundType)
	{
		LOTTERY_CONFIG lotteryConf = GetLotteryConf(fundType);
		if (lotteryConf != null)
		{
			return lotteryConf.require_level;
		}
		return 0;
	}

	public bool CheckPlayerLevel(FUND_TYPE fundType)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level >= GetRequireLevel(fundType))
		{
			return true;
		}
		return false;
	}

	public void Tick(uint deltaTime)
	{
		int num = 10;
		for (int i = 0; i < num; i++)
		{
			LotteryFreeInfo freeInfo = GetFreeInfo((FUND_TYPE)i);
			if (freeInfo != null)
			{
				freeInfo.IncCounter(deltaTime);
			}
		}
	}

	public bool CanFreeLuckyLottery()
	{
		if (IsFreeNow(FUND_TYPE.MONEY) && CheckPlayerLevel(FUND_TYPE.MONEY))
		{
			return true;
		}
		if (IsFreeNow(FUND_TYPE.CASH) && CheckPlayerLevel(FUND_TYPE.CASH))
		{
			return true;
		}
		if (IsFreeNow(FUND_TYPE.HONOR) && CheckPlayerLevel(FUND_TYPE.HONOR))
		{
			return true;
		}
		if (IsFreeNow(FUND_TYPE.JUSTICE) && CheckPlayerLevel(FUND_TYPE.JUSTICE))
		{
			return true;
		}
		return false;
	}

	public bool CanFreeLottery()
	{
		int num = 10;
		for (int i = 0; i < num; i++)
		{
			FUND_TYPE fundType = (FUND_TYPE)i;
			if (IsFreeNow(fundType) && CheckPlayerLevel(fundType))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanFreeLotteryMount()
	{
		if ((IsFreeNow(FUND_TYPE.MONEY_MOUNT) && CheckPlayerLevel(FUND_TYPE.MONEY_MOUNT)) || (IsFreeNow(FUND_TYPE.CASH_MOUNT) && CheckPlayerLevel(FUND_TYPE.CASH_MOUNT)))
		{
			return true;
		}
		return false;
	}

	public int GetLeftSecond(FUND_TYPE fundType)
	{
		LotteryFreeInfo freeInfo = GetFreeInfo(fundType);
		if (freeInfo != null)
		{
			return freeInfo.GetleftSecond();
		}
		return 0;
	}

	public bool RequestLuckyDraw(FUND_TYPE fundType, DRAW_TYPE drawType)
	{
		if (drawType == DRAW_TYPE.ONE_TIME)
		{
			if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(1, 1, 1, true))
			{
				return false;
			}
		}
		else if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(3, 3, 3, true))
		{
			return false;
		}
		int requireLevel = GetRequireLevel(fundType);
		if (UEGlobal.GetPlayerLevel() < requireLevel)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LOTTERY_LESS_LV"), requireLevel));
			return false;
		}
		if (IsFreeNow(fundType) && drawType == DRAW_TYPE.ONE_TIME)
		{
			mLastDrawFundType = fundType;
			mLastDrawType = drawType;
			UEC2SCmd.CmdLuckyDraw((int)fundType, (int)drawType);
			return true;
		}
		LOTTERY_CONFIG lotteryConf = GetLotteryConf(fundType);
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null || lotteryConf == null)
		{
			return false;
		}
		long unbindcost = 0L;
		bool flag = false;
		int cost = GetCost(fundType, drawType);
		if (lotteryConf.cost_id == -1)
		{
			if (!hostTreasure.CheckCash(cost, ref unbindcost, true, true))
			{
				return false;
			}
			flag = true;
		}
		else if (lotteryConf.cost_id == -3)
		{
			if (!hostTreasure.CheckCash(cost, ref unbindcost, false, true))
			{
				return false;
			}
			flag = true;
		}
		else if (lotteryConf.cost_id == -2)
		{
			if (!hostTreasure.CheckMoney(cost, true))
			{
				return false;
			}
		}
		else
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)lotteryConf.cost_id) : 0);
			if (num < cost)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LOTTERY_LESS_ITEM"));
				return false;
			}
		}
		mLastDrawFundType = fundType;
		mLastDrawType = drawType;
		if (flag && UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_LOTTERY"), cost);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
			{
				if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.CmdLuckyDraw((int)info1, (int)info2);
				}
			}, (int)fundType, (int)drawType);
		}
		else
		{
			UEC2SCmd.CmdLuckyDraw((int)fundType, (int)drawType);
		}
		return true;
	}

	public bool RequestDrawAgain()
	{
		return UEGlobal.GetLottery().RequestLuckyDraw(mLastDrawFundType, mLastDrawType);
	}

	public FUND_TYPE GetLastFunType()
	{
		return mLastDrawFundType;
	}

	public DRAW_TYPE GetLastDrawType()
	{
		return mLastDrawType;
	}

	public bool IsFreeNow(FUND_TYPE fundType)
	{
		if (!IsFreeLotteryType(fundType))
		{
			return false;
		}
		LotteryFreeInfo freeInfo = GetFreeInfo(fundType);
		if (freeInfo != null && freeInfo.LeftFreeNum > 0 && freeInfo.IsFull())
		{
			return true;
		}
		return false;
	}

	public int GetFreeLeftTime(FUND_TYPE fundType)
	{
		LotteryFreeInfo freeInfo = GetFreeInfo(fundType);
		if (freeInfo != null)
		{
			return freeInfo.LeftFreeNum;
		}
		return 0;
	}

	public int GetMaxFreeTime(FUND_TYPE fundType)
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return 0;
		}
		switch (fundType)
		{
		case FUND_TYPE.MONEY:
			return (int)specialIDConfig.free_lottery_perday;
		case FUND_TYPE.CASH:
			return 1;
		case FUND_TYPE.MONEY_MOUNT:
			return (int)specialIDConfig.free_mount_perDay;
		case FUND_TYPE.CASH_MOUNT:
			return 1;
		default:
			return 0;
		}
	}

	public bool IsFreeLotteryType(FUND_TYPE fundType)
	{
		switch (fundType)
		{
		case FUND_TYPE.MONEY:
			return true;
		case FUND_TYPE.CASH:
			return true;
		case FUND_TYPE.MONEY_MOUNT:
			return true;
		case FUND_TYPE.CASH_MOUNT:
			return true;
		default:
			return false;
		}
	}

	public int GetFreeCoolDownTime(FUND_TYPE fundType)
	{
		LotteryFreeInfo freeInfo = GetFreeInfo(fundType);
		if (freeInfo != null)
		{
			return freeInfo.GetleftSecond();
		}
		return 0;
	}

	public string GetCostItemIcon(FUND_TYPE fundType, DRAW_TYPE drawType)
	{
		LOTTERY_CONFIG lotteryConf = GetLotteryConf(fundType);
		if (lotteryConf != null)
		{
			if (lotteryConf.cost_id == -1)
			{
				return "common_ico_diamond_blue";
			}
			if (lotteryConf.cost_id == -2)
			{
				return "common_ico_gold";
			}
			if (lotteryConf.cost_id == -3)
			{
				return "common_ico_diamond_gold";
			}
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)lotteryConf.cost_id, 0u, 1);
			if (uEIvtrItem != null)
			{
				return uEIvtrItem.GetIconName();
			}
		}
		return null;
	}

	public int GetCost(FUND_TYPE fundType, DRAW_TYPE drawType)
	{
		LOTTERY_CONFIG lotteryConf = GetLotteryConf(fundType);
		if (lotteryConf != null)
		{
			if (drawType == DRAW_TYPE.ONE_TIME)
			{
				return lotteryConf.cost_one_time;
			}
			return lotteryConf.cost_ten_time;
		}
		return -1;
	}

	public int GetAgainCost()
	{
		return GetCost(mLastDrawFundType, mLastDrawType);
	}

	public void On_GSCmd_LuckyDrawResult(UEGSS2CLuckyDrawResult cmd)
	{
		UELottery lottery = UEGlobal.GetLottery();
		if (lottery != null)
		{
			LotteryFreeInfo freeInfo = lottery.GetFreeInfo((FUND_TYPE)cmd.fund_type);
			if (freeInfo != null)
			{
				freeInfo.CoolTime = cmd.next_free_timestamp;
				freeInfo.LeftFreeNum = cmd.free_single_draw_times;
			}
		}
		ResultItems = cmd.items;
		DlgLottery dialog = UEGlobal.GetUIMan().GetDialog<DlgLottery>();
		if (dialog != null)
		{
			dialog.ShowLotteryResult();
		}
	}

	public int GetMoneyFreeMaxTimes()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			return (int)specialIDConfig.free_lottery_perday;
		}
		return -1;
	}

	public int GetMountFreeMaxTimes()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			return (int)specialIDConfig.free_mount_perDay;
		}
		return -1;
	}

	public int GetCashMountFreeMaxTimes()
	{
		return 0;
	}

	public int GetItemIndex(UEGSS2CLuckyDrawResult.Item award)
	{
		if (award == null)
		{
			return -1;
		}
		if (ResultItems != null)
		{
			for (int i = 0; i < ResultItems.Length; i++)
			{
				if (award.count == ResultItems[i].count && award.id == ResultItems[i].id && award.index == ResultItems[i].index)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public void ShowResultChatInfo()
	{
		for (int i = 0; i < ResultChatInfos.Count; i++)
		{
			UEGlobal.AddChatMessage(ResultChatInfos[i].Msg, UENetDef.ChatChannel.WORLD, -1L, null, 0, 0, ResultChatInfos[i].Item, -1L);
		}
		ResultChatInfos.Clear();
	}

	public void ClearResultChatInfo()
	{
		ResultChatInfos.Clear();
	}
}
