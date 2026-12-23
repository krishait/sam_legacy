using UEWelfare;
using UnityEngine;

public class DlgWelfareContiLogin_NA : DlgWelfareBase
{
	public DlgSimpleGridView LoginView;

	public UILabel LeftTimeLabel;

	public GameObject[] Btnstate;

	public UISprite silverCardIcon;

	public UISprite goldenCardIcon;

	public UISprite diamondCardIcon;

	public UILabel silverDescLabel;

	public UILabel goldDescLabel;

	public UILabel diamondDescLabel;

	public GameObject AwardAccepted;

	public UILabel TimeLeftLabel;

	public DlgButton BtnBuy;

	public DlgButton BtnUpGrade;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		ProcessBtnState();
		ProcessCardIcon();
		ProcessDescLabel();
		if (mActivity != null && !(AwardAccepted == null))
		{
			if (mActivity.HasUngetedAward())
			{
				AwardAccepted.SetActive(false);
			}
			else
			{
				AwardAccepted.SetActive(true);
			}
			if (LoginView != null)
			{
				LoginView.Init(OnInitLoginCell);
			}
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		if (BtnBuy != null)
		{
			BtnBuy.SetOnClickCallback(BtnGoToChargeDlg);
		}
		if (BtnUpGrade != null)
		{
			BtnUpGrade.SetOnClickCallback(BtnGoToChargeDlg);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		TickLeftTime();
	}

	private void OnInitLoginCell(DlgGridCell cell, int index)
	{
		DlgWelfareContiLoginCell dlgWelfareContiLoginCell = cell as DlgWelfareContiLoginCell;
		if (dlgWelfareContiLoginCell != null && index >= 0 && index < mActivity.GetAwards().Count)
		{
			dlgWelfareContiLoginCell.Init(mActivity.GetAwards()[index]);
		}
	}

	private void ProcessBtnState()
	{
		if (UEGlobal.GetWelfareMan() != null)
		{
			switch (UEGlobal.GetWelfareMan().GetSpecialMonthCardOwned())
			{
			case WelfareCardType.Invalid:
				ShowBtnState(0);
				break;
			case WelfareCardType.SilverMonthCard:
			case WelfareCardType.GoldMonthCard:
				ShowBtnState(1);
				break;
			case WelfareCardType.DiamondMonthCard:
				ShowBtnState(2);
				break;
			}
		}
	}

	private void ShowBtnState(int state)
	{
		for (int i = 0; i < Btnstate.Length; i++)
		{
			Btnstate[i].SetActive(false);
		}
		for (int j = 0; j < Btnstate.Length; j++)
		{
			if (j == state)
			{
				Btnstate[j].SetActive(true);
				break;
			}
		}
	}

	private void ProcessCardIcon()
	{
		if (silverCardIcon == null || goldenCardIcon == null || diamondCardIcon == null)
		{
			return;
		}
		silverCardIcon.enabled = false;
		goldenCardIcon.enabled = false;
		diamondCardIcon.enabled = false;
		if (UEGlobal.GetWelfareMan() != null)
		{
			switch (UEGlobal.GetWelfareMan().GetSpecialMonthCardOwned())
			{
			case WelfareCardType.SilverMonthCard:
				silverCardIcon.enabled = true;
				break;
			case WelfareCardType.GoldMonthCard:
				goldenCardIcon.enabled = true;
				break;
			case WelfareCardType.DiamondMonthCard:
				diamondCardIcon.enabled = true;
				break;
			}
		}
	}

	private void ProcessDescLabel()
	{
		if (!(silverDescLabel == null) && !(goldDescLabel == null) && !(diamondDescLabel == null) && UEGlobal.GetWelfareMan() != null)
		{
			silverDescLabel.text = string.Format(UEGlobal.GetString("WELFARE_ACCEPT_AWARD_RATIO"), UEGlobal.GetWelfareMan().getExtraAwardRatio(WelfareCardType.SilverMonthCard));
			goldDescLabel.text = string.Format(UEGlobal.GetString("WELFARE_ACCEPT_AWARD_RATIO"), UEGlobal.GetWelfareMan().getExtraAwardRatio(WelfareCardType.GoldMonthCard));
			diamondDescLabel.text = string.Format(UEGlobal.GetString("WELFARE_ACCEPT_AWARD_RATIO"), UEGlobal.GetWelfareMan().getExtraAwardRatio(WelfareCardType.DiamondMonthCard));
		}
	}

	private void TickLeftTime()
	{
		if (TimeLeftLabel != null && mActivity != null)
		{
			int num = -1;
			num = UETimeUtil.GetOneDayTotalSeconds() - UETimeUtil.GetTodayPassSeconds(true);
			if (num > 0)
			{
				TimeLeftLabel.text = UIUtility.TimeToString(num);
			}
			else
			{
				TimeLeftLabel.text = string.Empty;
			}
		}
	}

	private void BtnGoToChargeDlg()
	{
		DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
		if (dlgChargeMain != null)
		{
			dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
		}
	}
}
