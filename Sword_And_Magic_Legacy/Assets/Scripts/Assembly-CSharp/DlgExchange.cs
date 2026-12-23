using System.Collections.Generic;
using UnityEngine;

public class DlgExchange : DlgPanel
{
	public DlgFoldingScrollView TypeView;

	public DlgScrollView ExchangeView;

	public UILabel LabelMoney;

	public DlgButton AddMoneyBtn;

	public DlgButton PrePageBtn;

	public DlgButton NextPageBtn;

	public UILabel PageLabel;

	private List<UIDataExchange> mConfig;

	private List<UIDataExchange> mConfigRoot = new List<UIDataExchange>();

	private Dictionary<int, List<UIDataExchange>> mConfigSub = new Dictionary<int, List<UIDataExchange>>();

	public UIDataExchange mCurSelectConf;

	private List<DlgExchangeType> mTypeList = new List<DlgExchangeType>();

	public List<DlgExchangeItem> mItemList = new List<DlgExchangeItem>();

	public List<int> mCurItemIds = new List<int>();

	public UISprite limitItemIcon;

	public UILabel limitItemText;

	public GameObject LimitObject;

	public int mPageItems = 20;

	public int mTotalPage;

	public int mCurPage;

	public int FullExpExChangeId = 8965;

	public override void OnInit()
	{
		base.OnInit();
		mConfig = UIDataUtil.GetLstExchange();
		int num = 0;
		int num2 = -1;
		int num3 = -1;
		for (int i = 0; i < mConfig.Count; i++)
		{
			num2 = mConfig[i].type;
			num3 = mConfig[i].fromIndex;
			if (num2 == 1)
			{
				List<UIDataExchange> value;
				if (mConfigSub.TryGetValue(num3, out value))
				{
					value.Add(mConfig[i]);
					continue;
				}
				mConfigSub[num3] = new List<UIDataExchange>();
				mConfigSub[num3].Add(mConfig[i]);
			}
		}
		for (int j = 0; j < mConfig.Count; j++)
		{
			if (mConfig[j].type == 0 && mConfigSub.ContainsKey(mConfig[j].id))
			{
				mConfigRoot.Add(mConfig[j]);
				num++;
			}
		}
		if (TypeView != null && mConfig != null)
		{
			TypeView.Init(num, TypeViewCreate, TypeViewSelect);
			TypeView.UpdateView(0);
		}
		if (AddMoneyBtn != null)
		{
			AddMoneyBtn.SetOnClickCallback(MoneyAddOnClick);
		}
		if (PrePageBtn != null)
		{
			PrePageBtn.SetOnClickCallback(PrePageClick);
		}
		if (NextPageBtn != null)
		{
			NextPageBtn.SetOnClickCallback(NextPageClick);
		}
		DisplayMoney();
		UpdateLimitItem();
	}

	public override void OnShow()
	{
		base.OnShow();
		Refresh();
	}

	private void TypeViewCreate(DlgGridCell item, int index)
	{
		if (item != null)
		{
			int id = mConfigRoot[index].id;
			DlgExchangeCell component = item.GetComponent<DlgExchangeCell>();
			if (component != null)
			{
				if (mConfigSub.ContainsKey(id))
				{
					component.Init(index, mConfigRoot[index], mConfigSub[id]);
					component.CreateSubScrollview(index);
				}
				else
				{
					component.Init(index, mConfigRoot[index], null);
				}
			}
		}
		DlgExchangeType component2 = item.GetComponent<DlgExchangeType>();
		if (component2 != null)
		{
			component2.SetConfig(mConfig[index]);
			mTypeList.Add(component2);
		}
	}

	private void TypeViewSelect(DlgGridCell cell, int index)
	{
		if (index < 0 || index >= mConfigRoot.Count)
		{
			return;
		}
		int id = mConfigRoot[index].id;
		if (mConfigSub.ContainsKey(id))
		{
			DlgExchangeCell dlgExchangeCell = cell as DlgExchangeCell;
			if (dlgExchangeCell != null)
			{
				dlgExchangeCell.SelectCell(0);
			}
		}
	}

	public void UpdateExchangeView()
	{
		if (mTotalPage == 0)
		{
			if (PageLabel != null)
			{
				PageLabel.text = "0/0";
			}
			if (ExchangeView != null)
			{
				ExchangeView.Clear();
			}
			return;
		}
		int num = mCurItemIds.Count - (mCurPage - 1) * mPageItems;
		if (num > mPageItems)
		{
			num = mPageItems;
		}
		if (ExchangeView != null)
		{
			ExchangeView.Init(num, ExChangeViewCreate);
			ExchangeView.UpdateView();
		}
		if (PageLabel != null)
		{
			PageLabel.text = mCurPage + "/" + mTotalPage;
		}
	}

	private void ExChangeViewCreate(DlgGridCell cell, int index)
	{
		DlgExchangeItem component = cell.GetComponent<DlgExchangeItem>();
		if (component != null)
		{
			int index2 = (mCurPage - 1) * mPageItems + index;
			DATA_TYPE dt;
			ITEM_EXCHANGE_CONFIG iTEM_EXCHANGE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mCurItemIds[index2], ID_SPACE.ID_SPACE_CONFIG, out dt) as ITEM_EXCHANGE_CONFIG;
			if (iTEM_EXCHANGE_CONFIG != null)
			{
				component.SetData(mCurSelectConf, iTEM_EXCHANGE_CONFIG);
			}
			mItemList.Add(component);
		}
	}

	private void ExChangeViewSelect(int index)
	{
		DlgGridCell cell = ExchangeView.GetCell(index);
		if (cell != null)
		{
			DlgExchangeItem component = cell.GetComponent<DlgExchangeItem>();
			if (component != null)
			{
				component.SelectCell();
			}
		}
	}

	public void Refresh()
	{
		for (int i = 0; i < mTypeList.Count; i++)
		{
			mTypeList[i].Refresh();
		}
		for (int j = 0; j < mItemList.Count; j++)
		{
			mItemList[j].Refresh();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		DisplayMoney();
	}

	public void DisplayMoney()
	{
		if (LabelMoney != null && UEGlobal.GetHostTreasure() != null)
		{
			LabelMoney.text = UEGlobal.GetHostTreasure().GetMoneyStr();
		}
	}

	private void MoneyAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	private void PrePageClick()
	{
		if (mCurPage > 1)
		{
			mCurPage--;
			UpdateExchangeView();
		}
	}

	private void NextPageClick()
	{
		if (mTotalPage > mCurPage)
		{
			mCurPage++;
			UpdateExchangeView();
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (string.IsNullOrEmpty(str) || mConfig == null || TypeView == null)
		{
			return;
		}
		string[] array = str.Split(',');
		if (array.Length <= 0)
		{
			return;
		}
		int result = 0;
		int.TryParse(array[0], out result);
		for (int i = 0; i < mConfig.Count; i++)
		{
			if (mConfig[i].shop_tid != result)
			{
				continue;
			}
			int fromIndex = mConfig[i].fromIndex;
			for (int j = 0; j < mConfigRoot.Count; j++)
			{
				if (mConfigRoot[j].id == fromIndex)
				{
					TypeView.UpdateView(j);
					TypeView.ScrollToCell(j);
				}
			}
			List<UIDataExchange> value;
			mConfigSub.TryGetValue(fromIndex, out value);
			if (value == null)
			{
				continue;
			}
			for (int k = 0; k < value.Count; k++)
			{
				if (value[k].shop_tid == result)
				{
					DlgExchangeCell dlgExchangeCell = TypeView.GetCell(fromIndex - 1) as DlgExchangeCell;
					if (dlgExchangeCell != null)
					{
						dlgExchangeCell.SelectCell(k);
					}
				}
			}
		}
		if (array.Length > 1)
		{
			int result2 = 0;
			int.TryParse(array[1], out result2);
			SelectItem(result2);
		}
	}

	private void SelectItem(int itemId)
	{
		if (itemId <= 0)
		{
			return;
		}
		int num = -1;
		ITEM_EXCHANGE_CONFIG iTEM_EXCHANGE_CONFIG = null;
		for (int i = 0; i < mCurItemIds.Count; i++)
		{
			DATA_TYPE dt;
			iTEM_EXCHANGE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mCurItemIds[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as ITEM_EXCHANGE_CONFIG;
			if (iTEM_EXCHANGE_CONFIG != null && iTEM_EXCHANGE_CONFIG.item_id == itemId)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			mCurPage = num / mPageItems + 1;
			UpdateExchangeView();
			if (ExchangeView != null)
			{
				ExChangeViewSelect(num % mPageItems);
				ExchangeView.ScrollToCell(num % mPageItems);
			}
		}
	}

	public void SelectShop(int shopTid)
	{
		int num = 0;
		if (!(TypeView != null) || mConfig == null)
		{
			return;
		}
		for (int i = 0; i < mConfig.Count; i++)
		{
			if (mConfig[i] == null || mConfig[i].shop_tid != shopTid)
			{
				continue;
			}
			num = mConfig[i].fromIndex;
			for (int j = 0; j < mConfigRoot.Count; j++)
			{
				if (mConfigRoot[j].id == num)
				{
					TypeView.UpdateView(j);
					TypeView.ScrollToCell(j);
				}
			}
			List<UIDataExchange> list = mConfigSub[num];
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].shop_tid == shopTid)
				{
					DlgExchangeCell dlgExchangeCell = TypeView.GetCell(num - 1) as DlgExchangeCell;
					if (dlgExchangeCell != null)
					{
						dlgExchangeCell.SelectCell(k);
					}
				}
			}
			break;
		}
	}

	public DlgGridCell GetShop(int shopTid)
	{
		int num = 0;
		if (TypeView != null && mConfig != null)
		{
			for (int i = 0; i < mConfig.Count; i++)
			{
				if (mConfig[i] == null || mConfig[i].shop_tid != shopTid)
				{
					continue;
				}
				num = mConfig[i].fromIndex;
				List<UIDataExchange> list = mConfigSub[num];
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].shop_tid == shopTid)
					{
						DlgExchangeCell dlgExchangeCell = TypeView.GetCell(num - 1) as DlgExchangeCell;
						if (dlgExchangeCell != null)
						{
							return dlgExchangeCell;
						}
					}
				}
			}
		}
		return null;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mConfig = null;
		mTypeList = null;
		mItemList = null;
		mCurItemIds = null;
	}

	public void UpdateLimitItem()
	{
		if (mCurSelectConf == null)
		{
			if (LimitObject != null)
			{
				LimitObject.SetActive(false);
			}
			return;
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		UEHostUser hostUser = UEGlobal.GetHostUser();
		DATA_TYPE dt;
		EXCHANGE_STORE_CONFIG eXCHANGE_STORE_CONFIG = UEGlobal.GetDataMan().GetData((uint)mCurSelectConf.shop_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as EXCHANGE_STORE_CONFIG;
		if (dataMan == null || hostUser == null || eXCHANGE_STORE_CONFIG == null)
		{
			if (LimitObject != null)
			{
				LimitObject.SetActive(false);
			}
			return;
		}
		DAILY_EXCHANGE_LIMIT_ITEM_CONFIG dAILY_EXCHANGE_LIMIT_ITEM_CONFIG = dataMan.GetData((uint)eXCHANGE_STORE_CONFIG.daily_limit_item_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as DAILY_EXCHANGE_LIMIT_ITEM_CONFIG;
		UEDailyExchangeLimitMan exchangeLimitMan = hostUser.ExchangeLimitMan;
		if (dAILY_EXCHANGE_LIMIT_ITEM_CONFIG != null && exchangeLimitMan != null)
		{
			DATA_ESSENCE dATA_ESSENCE = dataMan.GetData((uint)dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.item_tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as DATA_ESSENCE;
			if (dATA_ESSENCE != null && LimitObject != null)
			{
				int result;
				int result2;
				if (exchangeLimitMan.GetItemRestTimes((uint)dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.item_tid, out result) && exchangeLimitMan.GetItemTotalTimes((uint)dAILY_EXCHANGE_LIMIT_ITEM_CONFIG.item_tid, out result2))
				{
					if (limitItemText != null)
					{
						limitItemText.gameObject.SetActive(true);
						limitItemText.text = result + "/" + result2;
						if (limitItemIcon != null)
						{
							UEUITools.SetSpriteName(limitItemIcon, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
							LimitObject.SetActive(true);
						}
						else
						{
							LimitObject.SetActive(false);
						}
					}
					else
					{
						LimitObject.SetActive(false);
					}
				}
				else
				{
					limitItemText.gameObject.SetActive(false);
				}
			}
			else if (LimitObject != null)
			{
				LimitObject.SetActive(false);
			}
		}
		else if (LimitObject != null)
		{
			LimitObject.SetActive(false);
		}
	}
}
