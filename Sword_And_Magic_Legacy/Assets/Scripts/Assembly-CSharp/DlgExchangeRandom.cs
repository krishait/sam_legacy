using System.Collections.Generic;

public class DlgExchangeRandom : DlgPanel
{
	public DlgScrollView ExchangeView;

	public DlgButton RefreshBtn;

	public UILabel RefreshCostLabel;

	public DlgSimpleGridView RefreshStateView;

	private List<int> mCurItemIds = new List<int>();

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.RandomShop, false);
		}
		if (RefreshBtn != null)
		{
			RefreshBtn.SetOnClickCallback(RefreshBtnOnClick);
		}
	}

	private void RefreshBtnOnClick()
	{
		if (UEGlobal.GetExchangeRandomMan() != null)
		{
			long unbindcost = 0L;
			if (UEGlobal.GetHostTreasure().CheckCash(UEGlobal.GetExchangeRandomMan().GetRefreshCostCash(), ref unbindcost, true, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("EXCHANGE_RANDOM_REFRESH_COST_CASH"), UEGlobal.GetExchangeRandomMan().GetRefreshCostCash()), string.Empty, CallbackBuy);
			}
		}
	}

	private void CallbackBuy(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.RefreshRandomStore(UEGlobal.GetExchangeRandomMan().GetRandomStroeID());
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		Refresh(false);
	}

	public void Refresh(bool updateOnly)
	{
		if (UEGlobal.GetExchangeRandomMan() == null)
		{
			return;
		}
		if (RefreshCostLabel != null)
		{
			RefreshCostLabel.text = UEGlobal.GetExchangeRandomMan().GetRefreshCostCash().ToString();
		}
		mCurItemIds = UEGlobal.GetExchangeRandomMan().GetRandomStoreItems();
		if (ExchangeView != null && mCurItemIds != null)
		{
			if (updateOnly && mCurItemIds.Count == ExchangeView.GetCellCount())
			{
				ExchangeView.UpdateViewOnly();
			}
			else
			{
				ExchangeView.Init(mCurItemIds.Count, ExchangeViewCreate);
				ExchangeView.UpdateView(0);
			}
		}
		if (RefreshStateView != null)
		{
			RefreshStateView.Init();
			RefreshStateView.UpdateView();
		}
	}

	private void ExchangeViewCreate(DlgGridCell cell, int index)
	{
		DlgExchangeRandomItem component = cell.GetComponent<DlgExchangeRandomItem>();
		if (component != null)
		{
			DATA_TYPE dt;
			ITEM_EXCHANGE_CONFIG iTEM_EXCHANGE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mCurItemIds[index], ID_SPACE.ID_SPACE_CONFIG, out dt) as ITEM_EXCHANGE_CONFIG;
			if (iTEM_EXCHANGE_CONFIG != null)
			{
				component.SetData(null, iTEM_EXCHANGE_CONFIG);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCurItemIds = null;
	}
}
