using System.Collections.Generic;
using UnityEngine;

public class DlgServantEquipHover : DlgPanel
{
	public enum From
	{
		ItemPack = 0,
		Other = 1
	}

	public UEIvtrServantEquip ServantEquip;

	public GameObject PreivewNode;

	public DlgButton PreviewCloseBtn;

	public DlgScrollView AddonView;

	public DlgScrollView SuitView;

	private From mFrom;

	private UIDataIvtrItem mItemData;

	private int mPackIndex;

	private uint mServantId;

	private List<UEIvtrServantEquip.ServantAddon> mAddonPropLst;

	private List<UEIvtrServantEquip.SuitAddon> mSuitAddonPropLst;

	public override void OnInit()
	{
		base.OnInit();
		if (PreviewCloseBtn != null)
		{
			PreviewCloseBtn.SetOnClickCallback(PreviewCloseOnClick);
		}
	}

	public void Init(UEIvtrServantEquip servantEquip, From from, int packIndex = -1, uint servantId = 0u)
	{
		mFrom = from;
		mPackIndex = packIndex;
		mServantId = servantId;
		UpdateItem(servantEquip, mPackIndex);
	}

	public void UpdateItem(UEIvtrServantEquip servantEquip, int packIndex)
	{
		mPackIndex = packIndex;
		ServantEquip = servantEquip;
		List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
		UIDataIvtrItem itemData = null;
		for (int i = 0; i < lstIvtrItem.Count; i++)
		{
			if (lstIvtrItem[i].tid == ServantEquip.Tid)
			{
				itemData = lstIvtrItem[i];
			}
		}
		mItemData = itemData;
		DlgServantEquipHoverMsg dialog = GetDialog<DlgServantEquipHoverMsg>();
		if (dialog != null)
		{
			dialog.Init(ServantEquip, mServantId);
		}
		DlgServantEquipHoverOperation dialog2 = GetDialog<DlgServantEquipHoverOperation>();
		if (dialog2 != null)
		{
			dialog2.Init(ServantEquip, mPackIndex);
			dialog2.Show(mFrom == From.ItemPack);
		}
		DlgItemHoverLink dialog3 = GetDialog<DlgItemHoverLink>();
		if (dialog3 != null)
		{
			dialog3.Init(ServantEquip, itemData);
		}
		if (PreivewNode != null)
		{
			PreivewNode.SetActive(false);
		}
	}

	private void PreviewCloseOnClick()
	{
		if (PreivewNode != null)
		{
			PreivewNode.SetActive(false);
		}
	}

	public void ShowPreview()
	{
		if (PreivewNode != null)
		{
			PreivewNode.SetActive(true);
		}
		if (ServantEquip != null)
		{
			mAddonPropLst = ServantEquip.ServantAddons;
			if (mAddonPropLst != null && AddonView != null)
			{
				AddonView.Init(mAddonPropLst.Count, PropCellCreate);
				AddonView.UpdateView();
			}
			mSuitAddonPropLst = ServantEquip.SuitAddons;
			if (mSuitAddonPropLst != null && SuitView != null)
			{
				SuitView.Init(mSuitAddonPropLst.Count, SuitPropCellCreate);
				SuitView.UpdateView();
			}
		}
	}

	private void PropCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mAddonPropLst[index].GetDesc();
		}
	}

	private void SuitPropCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mSuitAddonPropLst[index].GetDesc();
		}
	}
}
