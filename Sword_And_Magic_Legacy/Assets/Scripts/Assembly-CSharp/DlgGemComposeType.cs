using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgGemComposeType : MonoBehaviour
{
	private struct GEM_ESSENCE_INFO
	{
		public UEGemComposeConf.GemComposeInfo composeInfo;

		public GEM_ESSENCE essence;
	}

	public UILabel TypeLabel;

	public UISprite TypeIcon;

	public DlgGridView GemView;

	private UEGemComposeConf.GemTypeInfo mTypeInfo;

	private Action<UEGemComposeConf.GemComposeInfo> mSelectGemAction;

	private List<GEM_ESSENCE_INFO> mShowInfo = new List<GEM_ESSENCE_INFO>();

	public void SetInfo(UEGemComposeConf.GemTypeInfo typeInfo, Action<UEGemComposeConf.GemComposeInfo> action, int showLevel)
	{
		mTypeInfo = typeInfo;
		mSelectGemAction = action;
		if (TypeLabel != null)
		{
			TypeLabel.text = typeInfo.name;
		}
		if (TypeIcon != null)
		{
			UEUITools.SetSpriteName(TypeIcon, CommonUtility.GetFileName(typeInfo.icon));
		}
		if (!(GemView != null))
		{
			return;
		}
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		mShowInfo.Clear();
		for (int i = 0; i < typeInfo.Gems.Count; i++)
		{
			DATA_TYPE dt;
			GEM_ESSENCE gEM_ESSENCE = UEGlobal.GetDataMan().GetData(mTypeInfo.Gems[i].id, ID_SPACE.ID_SPACE_ESSENCE, out dt) as GEM_ESSENCE;
			if (gEM_ESSENCE != null && gEM_ESSENCE.inlay_lvl_lmt <= hostPlayerLevel)
			{
				GEM_ESSENCE_INFO item = new GEM_ESSENCE_INFO
				{
					composeInfo = typeInfo.Gems[i],
					essence = gEM_ESSENCE
				};
				mShowInfo.Add(item);
			}
		}
		GemView.Init(mShowInfo.Count, GemCellCreate, GemCellSelect);
		GemView.UpdateView();
	}

	private void GemCellCreate(DlgGridCell cell, int index)
	{
		SetNameInfo(index);
		UISprite cellComponent = cell.GetCellComponent<UISprite>(1);
		if (cellComponent != null)
		{
			UEUITools.SetSpriteName(cellComponent, CommonUtility.GetFileName(mShowInfo[index].composeInfo.icon));
		}
	}

	private void SetNameInfo(int index)
	{
		if (index < 0 || index >= mShowInfo.Count || GemView == null)
		{
			return;
		}
		DlgGridCell cell = GemView.GetCell(index);
		if (cell == null)
		{
			return;
		}
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent == null)
		{
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (hostPack != null)
		{
			int itemTotalNum = hostPack.GetItemTotalNum(mShowInfo[index].composeInfo.matrrialGemId);
			DATA_TYPE dt;
			GEM_ESSENCE gEM_ESSENCE = UEGlobal.GetDataMan().GetData(mShowInfo[index].composeInfo.matrrialGemId, ID_SPACE.ID_SPACE_ESSENCE, out dt) as GEM_ESSENCE;
			int num = 0;
			if (gEM_ESSENCE != null && gEM_ESSENCE.compose_need_essence != 0)
			{
				num = itemTotalNum / gEM_ESSENCE.compose_need_essence;
			}
			if (num == 0)
			{
				cellComponent.text = mShowInfo[index].composeInfo.name;
			}
			else
			{
				cellComponent.text = string.Format(UEGlobal.GetString("GEM_COMPOSE_NAME"), mShowInfo[index].composeInfo.name, num);
			}
		}
	}

	private void GemCellSelect(DlgGridCell cell, int index)
	{
		if (mSelectGemAction != null)
		{
			mSelectGemAction(mShowInfo[index].composeInfo);
		}
	}

	public void SelectDefault()
	{
		if (mSelectGemAction != null && GemView != null)
		{
			GemView.SelectCell(0);
		}
	}

	public void RefreshInfo()
	{
		if (GemView != null)
		{
			for (int i = 0; i < GemView.GetCellCount(); i++)
			{
				SetNameInfo(i);
			}
		}
	}

	private void OnDestroy()
	{
		mSelectGemAction = null;
		mShowInfo.Clear();
		mShowInfo = null;
	}
}
