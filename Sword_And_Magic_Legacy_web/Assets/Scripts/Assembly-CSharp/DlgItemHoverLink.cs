using System.Collections.Generic;
using UnityEngine;

public class DlgItemHoverLink : DlgChild
{
	public DlgSimpleGridView GetWayView;

	public DlgSimpleGridView UseWayWiew;

	public DlgButton PropPreviewBtn;

	public DlgButton SkillPreviewBtn;

	public GameObject PreviewObj;

	private UEIvtrItem mItem;

	private UIDataIvtrItem mItemData;

	private UIDataEquipRefinePreview mEquipPreviewData;

	public override void OnInit()
	{
		base.OnInit();
		if (PropPreviewBtn != null)
		{
			PropPreviewBtn.SetOnClickCallback(PropPreviewBtnOnClick);
		}
		if (SkillPreviewBtn != null)
		{
			SkillPreviewBtn.SetOnClickCallback(SkillPreviewBtnBtnOnClick);
		}
	}

	private void PropPreviewBtnOnClick()
	{
		DlgEquipHoverPropPreview dlgEquipHoverPropPreview = UEGlobal.GetUIMan().OpenDialog<DlgEquipHoverPropPreview>();
		if (dlgEquipHoverPropPreview != null && mItem != null)
		{
			UEIvtrEquip uEIvtrEquip = mItem as UEIvtrEquip;
			if (uEIvtrEquip != null)
			{
				dlgEquipHoverPropPreview.ShowEquipProp(uEIvtrEquip, true);
			}
		}
	}

	private void SkillPreviewBtnBtnOnClick()
	{
		if (mEquipPreviewData != null)
		{
			DlgEquipHoverPropPreview dlgEquipHoverPropPreview = UEGlobal.GetUIMan().OpenDialog<DlgEquipHoverPropPreview>();
			if (dlgEquipHoverPropPreview != null)
			{
				dlgEquipHoverPropPreview.ShowSkills(mEquipPreviewData.GetSkills());
			}
		}
	}

	public void Init(UEIvtrItem item, UIDataIvtrItem itemData)
	{
		mItemData = itemData;
		mItem = item;
		if (GetWayView != null)
		{
			GetWayView.Show(itemData != null);
		}
		if (UseWayWiew != null)
		{
			UseWayWiew.Show(itemData != null);
		}
		if (itemData != null)
		{
			if (GetWayView != null)
			{
				GetWayView.Init(OnInitGetWayCell, OnSelectGetWayCell);
			}
			if (UseWayWiew != null)
			{
				UseWayWiew.Init(OnInitUseWayCell, OnSelectUseWayCell);
			}
		}
		if (item == null || !item.IsEquipment())
		{
			return;
		}
		UEIvtrEquip uEIvtrEquip = item as UEIvtrEquip;
		List<UIDataEquipRefinePreview> lstEquipRefinePreview = UIDataUtil.GetLstEquipRefinePreview();
		if (lstEquipRefinePreview != null)
		{
			for (int i = 0; i < lstEquipRefinePreview.Count; i++)
			{
				if (lstEquipRefinePreview[i] != null && lstEquipRefinePreview[i].id == item.Tid)
				{
					mEquipPreviewData = lstEquipRefinePreview[i];
					break;
				}
			}
		}
		bool flag = false;
		bool flag2 = false;
		if (mEquipPreviewData != null)
		{
			flag2 = mEquipPreviewData.GetSkills() != null && mEquipPreviewData.GetSkills().Count > 0;
		}
		if (uEIvtrEquip != null)
		{
			List<REFINE_ADDON_CONFIG> equipAllBaseRefineAddonConfigs = uEIvtrEquip.GetEquipAllBaseRefineAddonConfigs();
			if (equipAllBaseRefineAddonConfigs != null && equipAllBaseRefineAddonConfigs.Count > 0)
			{
				flag = true;
			}
		}
		if (flag || flag2)
		{
			if (PreviewObj != null)
			{
				PreviewObj.SetActive(true);
			}
			if (PropPreviewBtn != null)
			{
				PropPreviewBtn.Show(flag);
			}
			if (SkillPreviewBtn != null)
			{
				SkillPreviewBtn.Show(flag2);
			}
		}
		else
		{
			if (PreviewObj != null)
			{
				PreviewObj.SetActive(false);
			}
			if (SkillPreviewBtn != null)
			{
				SkillPreviewBtn.Show(false);
			}
			if (PropPreviewBtn != null)
			{
				PropPreviewBtn.Show(false);
			}
		}
	}

	private void OnInitGetWayCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (!(cellComponent == null))
		{
			switch (index)
			{
			case 0:
				cellComponent.text = mItemData.getWayDesc1;
				break;
			case 1:
				cellComponent.text = mItemData.getWayDesc2;
				break;
			case 2:
				cellComponent.text = mItemData.getWayDesc3;
				break;
			case 3:
				cellComponent.text = mItemData.getWayDesc4;
				break;
			}
			cell.Show(!string.IsNullOrEmpty(cellComponent.text) && !cellComponent.text.Contains("null"));
		}
	}

	private void OnSelectGetWayCell(DlgGridCell cell, int index)
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_CHILD"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_CHILD"));
			return;
		}
		int id = -1;
		switch (index)
		{
		case 0:
			id = mItemData.getWay1;
			break;
		case 1:
			id = mItemData.getWay2;
			break;
		case 2:
			id = mItemData.getWay3;
			break;
		case 3:
			id = mItemData.getWay4;
			break;
		}
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(id, mItemData.tid.ToString());
		}
	}

	private void OnInitUseWayCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (!(cellComponent == null))
		{
			switch (index)
			{
			case 0:
				cellComponent.text = mItemData.useWayDesc1;
				break;
			case 1:
				cellComponent.text = mItemData.useWayDesc2;
				break;
			}
			cell.Show(!string.IsNullOrEmpty(cellComponent.text) && !cellComponent.text.Contains("null"));
		}
	}

	private void OnSelectUseWayCell(DlgGridCell cell, int index)
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_CHILD"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_CHILD"));
			return;
		}
		int id = -1;
		switch (index)
		{
		case 0:
			id = mItemData.useWay1;
			break;
		case 1:
			id = mItemData.useWay2;
			break;
		}
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(id, mItemData.tid.ToString());
		}
	}
}
