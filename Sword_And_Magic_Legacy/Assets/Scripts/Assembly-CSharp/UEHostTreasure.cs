using UEEngine;

public class UEHostTreasure
{
	public int ReturnIntegral;

	private long mMoney = -1L;

	private long mMoneyCapacity = -1L;

	private long mCash = -1L;

	private long mBindCash = -1L;

	public long Money
	{
		get
		{
			return mMoney;
		}
		set
		{
			mMoney = value;
		}
	}

	public long MoneyCapacity
	{
		get
		{
			return mMoneyCapacity;
		}
		set
		{
			mMoneyCapacity = value;
		}
	}

	public long BindCash
	{
		get
		{
			return mBindCash;
		}
		set
		{
			mBindCash = value;
		}
	}

	public long Cash
	{
		get
		{
			return mCash;
		}
		set
		{
			mCash = value;
		}
	}

	public int CurVital { get; set; }

	public int VitalBuyTimes { get; set; }

	public bool MoneyDeal(long money)
	{
		Money += money;
		return Money >= 0 && Money <= MoneyCapacity;
	}

	public long GetTotalCash(bool includebind = true)
	{
		if (includebind)
		{
			return Cash + BindCash;
		}
		return Cash;
	}

	public string GetMoneyStr()
	{
		if (Money >= 1000000)
		{
			return string.Format(UEGlobal.GetString("MATH_MILLION"), Money / 10000);
		}
		return Money.ToString();
	}

	public string GetBindCashStr()
	{
		if (BindCash >= 1000000)
		{
			return string.Format(UEGlobal.GetString("MATH_MILLION"), BindCash / 10000);
		}
		return BindCash.ToString();
	}

	public string GetCashStr()
	{
		if (Cash >= 1000000)
		{
			return string.Format(UEGlobal.GetString("MATH_MILLION"), Cash / 10000);
		}
		return Cash.ToString();
	}

	public string GetTotalCashStr()
	{
		long totalCash = GetTotalCash();
		if (totalCash >= 1000000)
		{
			return string.Format(UEGlobal.GetString("MATH_MILLION"), totalCash / 10000);
		}
		return totalCash.ToString();
	}

	public string GetVitalStr(bool onlycur = false)
	{
		if (onlycur)
		{
			return CurVital.ToString();
		}
		LEVEL_VITAL_MAX_CONFIG vitalMaxConfig = UEDataUtil.GetVitalMaxConfig();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (vitalMaxConfig != null && hostPlayer != null)
		{
			int num = ((hostPlayer.Level - 1 >= 0 && hostPlayer.Level - 1 < vitalMaxConfig.max_vital.Length) ? vitalMaxConfig.max_vital[hostPlayer.Level - 1] : 0);
			return string.Format("{0}/{1}", CurVital, num);
		}
		return "-/-";
	}

	public bool CheckMoney(long money, bool notify = false)
	{
		if (Money < 0)
		{
			UELogMan.LogError("Fatal Error !!! CheckMoney Error, Money < 0, Player Money == " + Money);
		}
		if (money <= 0)
		{
			return true;
		}
		if (Money < money)
		{
			if (notify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_MONEY"));
			}
			return false;
		}
		return true;
	}

	public bool CheckCash(long needcash, ref long unbindcost, bool includebind = true, bool notify = false)
	{
		if (BindCash < 0)
		{
			UELogMan.LogError("Fatal Error !!! CheckBindCash Error, BindCash < 0, BindCash == " + BindCash);
		}
		if (Cash < 0)
		{
			UELogMan.LogError("Fatal Error !!! CheckBindCash Error, Cash < 0, Cash == " + Cash);
		}
		if (needcash <= 0)
		{
			return true;
		}
		unbindcost = 0L;
		if (includebind)
		{
			if (BindCash >= needcash)
			{
				unbindcost = 0L;
				return true;
			}
			if (Cash + BindCash >= needcash)
			{
				unbindcost = needcash - BindCash;
				return true;
			}
			if (notify)
			{
				if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE))
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_CASH"));
				}
				else
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("NORMAL_GOLD_AND_BIND_NOT_ENOUGH")), string.Empty, CallbackGoTo);
				}
			}
		}
		else
		{
			if (Cash >= needcash)
			{
				unbindcost = needcash;
				return true;
			}
			if (notify)
			{
				if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE))
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_CASH"));
				}
				else
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("NORMAL_GOLD_NOT_ENOUGH")), string.Empty, CallbackGoTo);
				}
			}
		}
		return false;
	}

	public bool CheckBindCash(long bindcash)
	{
		if (BindCash < 0)
		{
			UELogMan.LogError("Fatal Error !!! CheckBindCash Error, BindCash < 0, BindCash == " + BindCash);
		}
		if (bindcash <= 0)
		{
			return true;
		}
		if (BindCash < bindcash)
		{
			return false;
		}
		return true;
	}

	protected void CallbackGoTo(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE) && btn == DlgMsgBox.MB_BUTTON.OK)
		{
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
			}
		}
	}
}
