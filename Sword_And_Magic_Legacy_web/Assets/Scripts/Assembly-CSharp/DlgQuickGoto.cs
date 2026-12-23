using UnityEngine;

public class DlgQuickGoto : DlgChild
{
	public DlgButton QuickGotoBtn;

	public UILabel QuickGotoItemNum;

	public GameObject ItemObj;

	public GameObject CashObj;

	public string EffectName;

	public Transform EffectNode;

	private UECounter mSlowTickCounter;

	private const int SLOW_TICK_FRAME_INTERNAL = 200;

	public override void OnInit()
	{
		base.OnInit();
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = 200u;
		if (QuickGotoBtn != null)
		{
			QuickGotoBtn.SetOnClickCallback(QuickGotoBtnOnClick);
		}
		Refresh();
	}

	private void QuickGotoBtnOnClick()
	{
		UEQuickGoto quickGoto = UEGlobal.GetQuickGoto();
		if (quickGoto == null)
		{
			return;
		}
		if (quickGoto.GetQuickGotoItemNum() >= UEQuickGoto.EVERY_GOTO_ITEM_NUM)
		{
			quickGoto.QuickGoto(true);
		}
		else if (UEDistrictConf.IsQuickGoToUseCash() && UEGlobal.GetHostTreasure() != null && UEDataUtil.GetSpecialIDConfig() != null)
		{
			long unbindcost = 0L;
			if (UEGlobal.GetHostTreasure().CheckCash(UEDataUtil.GetSpecialIDConfig().quick_goto_cash, ref unbindcost, true, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("QUICK_GOTO_COST_CASH"), UEDataUtil.GetSpecialIDConfig().quick_goto_cash), string.Empty, CallbackBuy);
			}
		}
	}

	private void CallbackBuy(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEQuickGoto quickGoto = UEGlobal.GetQuickGoto();
			if (quickGoto != null)
			{
				quickGoto.QuickGoto(false);
			}
		}
	}

	private void Refresh()
	{
		UEQuickGoto quickGoto = UEGlobal.GetQuickGoto();
		if (quickGoto != null && QuickGotoBtn != null && QuickGotoBtn.IsShow())
		{
			ShowItem(!UEDistrictConf.IsQuickGoToUseCash() || quickGoto.GetQuickGotoItemNum() >= UEQuickGoto.EVERY_GOTO_ITEM_NUM);
			if (QuickGotoItemNum != null)
			{
				QuickGotoItemNum.text = quickGoto.GetQuickGotoItemNum().ToString() + "/" + UEQuickGoto.EVERY_GOTO_ITEM_NUM;
			}
		}
	}

	private void ShowItem(bool isShowItem)
	{
		if (ItemObj != null)
		{
			ItemObj.SetActive(isShowItem);
		}
		if (CashObj != null)
		{
			CashObj.SetActive(!isShowItem);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		Refresh();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mSlowTickCounter != null)
		{
			mSlowTickCounter.IncCounter((uint)(Time.deltaTime * 1000f));
			if (mSlowTickCounter.IsFull())
			{
				mSlowTickCounter.Reset();
				CheckShowBtn();
				Refresh();
			}
		}
	}

	private void CheckShowBtn()
	{
		UEQuickGoto quickGoto = UEGlobal.GetQuickGoto();
		if (quickGoto == null || !(QuickGotoBtn != null))
		{
			return;
		}
		if (quickGoto.CheckCanQuickGoto())
		{
			if (!QuickGotoBtn.IsShow())
			{
				UEGlobal.GetUIMan().AddEffect(EffectName, EffectNode);
			}
			QuickGotoBtn.Show(true);
		}
		else
		{
			QuickGotoBtn.Show(false);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}
}
