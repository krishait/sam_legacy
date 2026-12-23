using System.Collections.Generic;

public class DlgExchangeCell : DlgFoldingScrollCell
{
	public DlgGridView SubScrollView;

	public UILabel NameLabel;

	public UISprite ItemSprite;

	private List<UIDataExchange> mDataList = new List<UIDataExchange>();

	private DlgExchange dlgExchange;

	public void Init(int index, UIDataExchange data, List<UIDataExchange> subDataList)
	{
		dlgExchange = UEGlobal.GetUIMan().GetDialog<DlgExchange>();
		mDataList = subDataList;
		if (NameLabel != null)
		{
			NameLabel.text = data.name;
		}
		if (ItemSprite != null)
		{
			UEUITools.SetSpriteName(ItemSprite, data.icon);
		}
	}

	public void CreateSubScrollview(int index)
	{
		if (SubScrollView != null)
		{
			if (mDataList == null)
			{
				SubScrollView.Init(0, OnCreatCell, OnSelectCell);
				SubScrollView.UpdateView();
			}
			else
			{
				SubScrollView.Init(mDataList.Count, OnCreatCell, OnSelectCell);
				SubScrollView.UpdateView(0);
			}
		}
	}

	public void OnCreatCell(DlgGridCell cell, int index)
	{
		DlgExchangeGridCell component = cell.GetComponent<DlgExchangeGridCell>();
		if (component != null && mDataList != null)
		{
			component.Init(index, mDataList[index]);
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (dlgExchange == null)
		{
			return;
		}
		dlgExchange.mCurSelectConf = mDataList[index];
		dlgExchange.mItemList.Clear();
		dlgExchange.mCurItemIds.Clear();
		DATA_TYPE dt;
		EXCHANGE_STORE_CONFIG eXCHANGE_STORE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mDataList[index].shop_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as EXCHANGE_STORE_CONFIG;
		if (eXCHANGE_STORE_CONFIG == null)
		{
			return;
		}
		if (eXCHANGE_STORE_CONFIG.id == (uint)dlgExchange.FullExpExChangeId && UEGlobal.GetRedPointMan() != null)
		{
			UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.FullExpExchange, false);
		}
		for (int i = 0; i < eXCHANGE_STORE_CONFIG.store_items.Length; i++)
		{
			if (eXCHANGE_STORE_CONFIG.store_items[i].item_id > 0)
			{
				ITEM_EXCHANGE_CONFIG iTEM_EXCHANGE_CONFIG = UEGlobal.GetDataMan().GetData((uint)eXCHANGE_STORE_CONFIG.store_items[i].item_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as ITEM_EXCHANGE_CONFIG;
				if (iTEM_EXCHANGE_CONFIG != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().IsMeetProfMask(iTEM_EXCHANGE_CONFIG.prof_mask))
				{
					dlgExchange.mCurItemIds.Add(eXCHANGE_STORE_CONFIG.store_items[i].item_id);
				}
			}
		}
		dlgExchange.mTotalPage = ((dlgExchange.mCurItemIds.Count % dlgExchange.mPageItems != 0) ? (dlgExchange.mCurItemIds.Count / dlgExchange.mPageItems + 1) : (dlgExchange.mCurItemIds.Count / dlgExchange.mPageItems));
		dlgExchange.mCurPage = 1;
		dlgExchange.UpdateExchangeView();
		dlgExchange.UpdateLimitItem();
	}

	public void SelectCell(int index)
	{
		if (SubScrollView != null)
		{
			SubScrollView.SelectCell(index);
		}
	}
}
