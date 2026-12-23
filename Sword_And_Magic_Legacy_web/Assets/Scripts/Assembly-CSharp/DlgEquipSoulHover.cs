using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgEquipSoulHover : DlgPanel
{
	public enum From
	{
		ItemPack = 0,
		Other = 1
	}

	public UEIvtrEquipSoul IvtrSoul;

	public GameObject PreivewNode;

	public DlgButton PreviewCloseBtn;

	public DlgScrollView BaseView;

	public DlgScrollView AddonView;

	private From mFrom;

	private UIDataIvtrItem mItemData;

	private int mPackIndex;

	private List<REFINE_ADDON_CONFIG> mBasePropLst;

	private List<REFINE_ADDON_CONFIG> mAddonPropLst;

	public override void OnInit()
	{
		base.OnInit();
		if (PreviewCloseBtn != null)
		{
			PreviewCloseBtn.SetOnClickCallback(PreviewCloseOnClick);
		}
	}

	public void Init(UEIvtrEquipSoul soul, From from, int packIndex = -1)
	{
		mFrom = from;
		mPackIndex = packIndex;
		UpdateItem(soul, mPackIndex);
	}

	public void UpdateItem(UEIvtrEquipSoul soul, int packIndex)
	{
		mPackIndex = packIndex;
		IvtrSoul = soul;
		List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
		UIDataIvtrItem itemData = null;
		for (int i = 0; i < lstIvtrItem.Count; i++)
		{
			if (lstIvtrItem[i].tid == IvtrSoul.Tid)
			{
				itemData = lstIvtrItem[i];
			}
		}
		mItemData = itemData;
		DlgEquipSoulHoverMsg dialog = GetDialog<DlgEquipSoulHoverMsg>();
		if (dialog != null)
		{
			dialog.Init(IvtrSoul);
		}
		DlgEquipSoulHoverOperation dialog2 = GetDialog<DlgEquipSoulHoverOperation>();
		if (dialog2 != null)
		{
			dialog2.Init(IvtrSoul, mPackIndex);
			dialog2.Show(mFrom == From.ItemPack);
		}
		DlgItemHoverLink dialog3 = GetDialog<DlgItemHoverLink>();
		if (dialog3 != null)
		{
			dialog3.Init(IvtrSoul, itemData);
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
		if (IvtrSoul != null)
		{
			mAddonPropLst = IvtrSoul.GetAllAddonPropLst();
			if (mAddonPropLst != null && AddonView != null)
			{
				AddonView.Init(mAddonPropLst.Count, PropCellCreate);
				AddonView.UpdateView();
			}
			mBasePropLst = IvtrSoul.GetAllBasePropLst();
			if (mBasePropLst != null && BaseView != null)
			{
				BaseView.Init(mBasePropLst.Count, BasePropCellCreate);
				BaseView.UpdateView();
			}
		}
	}

	private void PropCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(UEGlobal.GetString("PROP_COLOR_NAME"), GetTypeDesc(mAddonPropLst[index])));
			stringBuilder.Append(GetValueDesc(mAddonPropLst[index]));
			cellComponent.text = stringBuilder.ToString();
		}
	}

	private void BasePropCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(UEGlobal.GetString("PROP_COLOR_NAME"), GetTypeDesc(mBasePropLst[index])));
			stringBuilder.Append(GetValueDesc(mBasePropLst[index]));
			cellComponent.text = stringBuilder.ToString();
		}
	}

	private string GetTypeDesc(REFINE_ADDON_CONFIG addonConf)
	{
		if (addonConf != null && addonConf.desc_text != 0 && UEGlobal.GetDataMan() != null)
		{
			return UEGlobal.GetDataMan().GetTextByID(addonConf.desc_text);
		}
		return UEGlobal.GetString("ADDON_TYPE_" + addonConf.prop_type);
	}

	private string GetValueDesc(REFINE_ADDON_CONFIG addonConf)
	{
		if (addonConf == null)
		{
			return string.Empty;
		}
		if (UEGlobal.IsMasterOrResist((int)addonConf.prop_type))
		{
			if (addonConf.low == addonConf.high)
			{
				return UEGlobal.GetMasterOrResistFloat((int)addonConf.low) + "%";
			}
			return UEGlobal.GetMasterOrResistFloat((int)addonConf.low) + "% ~ " + UEGlobal.GetMasterOrResistFloat((int)addonConf.high) + "%";
		}
		if (addonConf.diff == 0)
		{
			if (addonConf.low == addonConf.high)
			{
				return addonConf.low.ToString();
			}
			return addonConf.low + "~" + addonConf.high;
		}
		if (addonConf.low == addonConf.high)
		{
			return (addonConf.low * 100f).ToString("0.##") + "%";
		}
		return (addonConf.low * 100f).ToString("0.##") + "% ~ " + (addonConf.high * 100f).ToString("0.##") + "%";
	}
}
