using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgMedalHover : DlgPanel
{
	public class PreviewProp
	{
		public AddonProp prop;

		public float max;

		public float min;

		public string GetDesc()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(GetTypeDesc(prop.type));
			stringBuilder.Append(":");
			stringBuilder.Append(GetValueToString(min));
			stringBuilder.Append("~");
			stringBuilder.Append(GetValueToString(max));
			return stringBuilder.ToString();
		}

		public string GetValueToString(float value)
		{
			if (UEGlobal.IsMasterOrResist((int)prop.type))
			{
				return UEGlobal.GetMasterOrResistFloat((int)value) + "%";
			}
			if (prop.isInt)
			{
				return ((int)value/*cast due to constrained. prefix*/).ToString();
			}
			return (value * 100f).ToString("0.##") + "%";
		}

		private string GetTypeDesc(uint type)
		{
			return UEGlobal.GetString("ADDON_TYPE_" + type);
		}
	}

	public enum From
	{
		ItemPack = 0,
		Other = 1
	}

	public UEIvtrMedal IvtrMedal;

	public GameObject PreivewNode;

	public DlgButton PreviewCloseBtn;

	public DlgScrollView BaseView;

	public DlgScrollView AddonView;

	private From mFrom;

	private UIDataIvtrItem mItemData;

	private int mPackIndex;

	private List<AddonProp> mBasePropLst;

	private List<AddonProp> mAddonPropLst;

	private List<PreviewProp> mPreviewProps = new List<PreviewProp>();

	public override void OnInit()
	{
		base.OnInit();
		if (PreviewCloseBtn != null)
		{
			PreviewCloseBtn.SetOnClickCallback(PreviewCloseOnClick);
		}
	}

	public void Init(UEIvtrMedal medal, From from, int packIndex = -1)
	{
		mFrom = from;
		mPackIndex = packIndex;
		UpdateItem(medal, mPackIndex);
	}

	public void UpdateItem(UEIvtrMedal medal, int packIndex)
	{
		mPackIndex = packIndex;
		IvtrMedal = medal;
		List<UIDataIvtrItem> lstIvtrItem = UIDataUtil.GetLstIvtrItem();
		UIDataIvtrItem itemData = null;
		for (int i = 0; i < lstIvtrItem.Count; i++)
		{
			if (lstIvtrItem[i].tid == IvtrMedal.Tid)
			{
				itemData = lstIvtrItem[i];
			}
		}
		mItemData = itemData;
		DlgMedalHoverMsg dialog = GetDialog<DlgMedalHoverMsg>();
		if (dialog != null)
		{
			dialog.Init(IvtrMedal);
		}
		DlgMedalHoverOperation dialog2 = GetDialog<DlgMedalHoverOperation>();
		if (dialog2 != null)
		{
			dialog2.Init(IvtrMedal, mPackIndex);
			dialog2.Show(mFrom == From.ItemPack);
		}
		DlgItemHoverLink dialog3 = GetDialog<DlgItemHoverLink>();
		if (dialog3 != null)
		{
			dialog3.Init(IvtrMedal, itemData);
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
		if (IvtrMedal == null)
		{
			return;
		}
		mAddonPropLst = IvtrMedal.GetAllStorageAddonProps();
		Dictionary<uint, PreviewProp> previewProp = GetPreviewProp(mAddonPropLst);
		mPreviewProps.Clear();
		foreach (KeyValuePair<uint, PreviewProp> item in previewProp)
		{
			if (item.Value != null)
			{
				mPreviewProps.Add(item.Value);
			}
		}
		if (mPreviewProps != null && AddonView != null)
		{
			AddonView.Init(mPreviewProps.Count, PropCellCreate);
			AddonView.UpdateView();
		}
		mBasePropLst = IvtrMedal.BaseAddonProp;
		if (mBasePropLst != null && BaseView != null)
		{
			BaseView.Init(mBasePropLst.Count, BasePropCellCreate);
			BaseView.UpdateView();
		}
	}

	private Dictionary<uint, PreviewProp> GetPreviewProp(List<AddonProp> addonProps)
	{
		Dictionary<uint, PreviewProp> dictionary = new Dictionary<uint, PreviewProp>();
		PreviewProp value = new PreviewProp();
		for (int i = 0; i < addonProps.Count; i++)
		{
			dictionary.TryGetValue(addonProps[i].type, out value);
			if (value != null)
			{
				float num = ((!addonProps[i].isInt) ? addonProps[i].floatValue : ((float)addonProps[i].intValue));
				if (num > value.max)
				{
					value.max = num;
				}
				if (num < value.min)
				{
					value.min = num;
				}
			}
			else
			{
				float num2 = ((!addonProps[i].isInt) ? addonProps[i].floatValue : ((float)addonProps[i].intValue));
				value = new PreviewProp();
				value.prop = addonProps[i];
				value.max = num2;
				value.min = num2;
				dictionary.Add(addonProps[i].type, value);
			}
		}
		return dictionary;
	}

	private void PropCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mPreviewProps[index].GetDesc();
		}
	}

	private void BasePropCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mBasePropLst[index].GetDesc();
		}
	}
}
