using System.Collections.Generic;

public class DlgItemHover : DlgPanel
{
	public enum From
	{
		ItemPack = 0,
		Other = 1
	}

	public UEIvtrItem IvtrItem;

	private From mFrom;

	private UIDataIvtrItem mItemData;

	private int mPackIndex;

	public void Init(UEIvtrItem item, From from, int packIndex = -1)
	{
		mFrom = from;
		mPackIndex = packIndex;
		UpdateItem(item, mPackIndex);
	}

	public void UpdateItem(UEIvtrItem item, int packIndex)
	{
		mPackIndex = packIndex;
		IvtrItem = item;
		List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
		UIDataIvtrItem itemData = null;
		for (int i = 0; i < lstIvtrItem.Count; i++)
		{
			if (lstIvtrItem[i].tid == item.Tid)
			{
				itemData = lstIvtrItem[i];
			}
		}
		mItemData = itemData;
		DlgItemHoverMsg dialog = GetDialog<DlgItemHoverMsg>();
		if (dialog != null)
		{
			dialog.Init(IvtrItem, itemData);
		}
		DlgItemHoverOperation dialog2 = GetDialog<DlgItemHoverOperation>();
		if (dialog2 != null)
		{
			dialog2.Init(IvtrItem, mPackIndex);
			dialog2.Show(mFrom == From.ItemPack);
		}
		DlgItemHoverLink dialog3 = GetDialog<DlgItemHoverLink>();
		if (dialog3 != null)
		{
			dialog3.Init(IvtrItem, itemData);
		}
	}
}
