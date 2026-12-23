public class DlgLeagueCreate : DlgPanel
{
	public UIInput NameInput;

	public UILabel CostMoneyLabel;

	public UILabel CostCashLabel;

	public DlgButton MoneyCreateBtn;

	public DlgButton CashCreateBtn;

	public override void OnInit()
	{
		base.OnInit();
		MoneyCreateBtn.SetOnClickCallback(MoneyCreateBtnOnClick);
		CashCreateBtn.SetOnClickCallback(CashCreateBtnOnClick);
		if (UEGlobal.GetLeagueMan() != null)
		{
			CostMoneyLabel.text = UEGlobal.GetLeagueMan().GetCreateLeagueCostMoney().ToString();
			CostCashLabel.text = UEGlobal.GetLeagueMan().GetCreateLeagueCostCash().ToString();
		}
	}

	private void MoneyCreateBtnOnClick()
	{
		if (UEGlobal.GetLeagueMan() != null && FightingStateCheck())
		{
			string leagueName = UEUITools.RemoveNewLine(NameInput.value);
			if (CheckInput() && UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(UEGlobal.GetLeagueMan().GetCreateLeagueCostMoney(), true))
			{
				UEC2SCmd.CreateLeague(leagueName, false);
			}
		}
	}

	private void CashCreateBtnOnClick()
	{
		if (UEGlobal.GetLeagueMan() == null || !FightingStateCheck())
		{
			return;
		}
		string text = UEUITools.RemoveNewLine(NameInput.value);
		if (!CheckInput() || UEGlobal.GetHostTreasure() == null)
		{
			return;
		}
		long num = UEGlobal.GetLeagueMan().GetCreateLeagueCostCash();
		long unbindcost = 0L;
		if (!UEGlobal.GetHostTreasure().CheckCash(num, ref unbindcost, false, true))
		{
			return;
		}
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text2 = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_CREATELEAGUE"), num);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text2, string.Empty, (DlgMsgBox.MB_BUTTON witchBtn, object info1, object info2, object info3) =>
			{
				if (witchBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.CreateLeague((string)info1, true);
				}
			}, text);
		}
		else
		{
			UEC2SCmd.CreateLeague(text, true);
		}
	}

	private bool CheckInput()
	{
		if (NameInput == null || string.IsNullOrEmpty(NameInput.value))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_CREATE_NO_NAME"));
			return false;
		}
		if (!UEGlobal.CheckNameBadWords(NameInput.value))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME"));
			return false;
		}
		if (UEGlobal.GetLeagueMan() == null)
		{
			return false;
		}
		if (!UEGlobal.GetLeagueMan().CheckNameNum(NameInput.value))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME"));
			return false;
		}
		if (!UIUtility.CheckPlayerLevel(UEGlobal.GetLeagueMan().GetCreateLeagueRequireLevel()))
		{
			return false;
		}
		return true;
	}

	private bool FightingStateCheck()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (hostPlayer.Fighting)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_OP_CREATE_IN_FIGHTING"));
			return false;
		}
		return true;
	}
}
