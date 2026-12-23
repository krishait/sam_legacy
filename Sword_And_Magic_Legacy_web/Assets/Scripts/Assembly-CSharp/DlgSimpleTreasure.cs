using UnityEngine;

public class DlgSimpleTreasure : DlgChild
{
	public UISprite CashSp;

	public UILabel CashLabel;

	public DlgButton AddBtn;

	private UEHostTreasure mHostTreasure;

	private UECounter mCntFreshInfo;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 500u;
		mCntFreshInfo.Reset();
		if (AddBtn != null)
		{
			AddBtn.SetOnClickCallback(AddBtnOnClickHandler);
		}
		mHostTreasure = UEGlobal.GetHostTreasure();
	}

	public override void OnShow()
	{
		base.OnShow();
		Refresh();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (mCntFreshInfo.IncCounter((uint)cnt))
			{
				Refresh();
				mCntFreshInfo.Reset();
			}
		}
	}

	private void Refresh()
	{
		if (mHostTreasure == null)
		{
			mHostTreasure = UEGlobal.GetHostTreasure();
		}
		if (mHostTreasure == null)
		{
			return;
		}
		if (mHostTreasure.BindCash > 0)
		{
			if (CashSp != null)
			{
				UEUITools.SetSpriteName(CashSp, "common_ico_diamond_blue");
			}
			if (CashLabel != null)
			{
				CashLabel.text = mHostTreasure.GetBindCashStr();
			}
		}
		else
		{
			if (CashSp != null)
			{
				UEUITools.SetSpriteName(CashSp, "common_ico_diamond_gold");
			}
			if (CashLabel != null)
			{
				CashLabel.text = mHostTreasure.GetCashStr();
			}
		}
	}

	private void AddBtnOnClickHandler()
	{
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE))
		{
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
			}
		}
	}
}
