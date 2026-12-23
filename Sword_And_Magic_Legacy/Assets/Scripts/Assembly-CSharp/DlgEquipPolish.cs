using System.Collections.Generic;
using UnityEngine;

public class DlgEquipPolish : DlgPanel
{
	public class PolishAddonProps
	{
		public AddonProp addprop;

		public int OriginalIndex;
	}

	public struct PackEquipType
	{
		public UEIvtrEquip IvtrEquip;

		public int index;
	}

	public DlgSimpleGridView EquipView;

	public DlgGemEquipItem SelectEquipItem;

	public DlgButton SelectEquipBtn;

	public UILabel NameLabel;

	public GameObject BaptizeRoot;

	public DlgButton ChangeBtn;

	public UILabel NotRefineTip;

	public DlgSimpleTabView tabview;

	public GameObject MaterialRoot;

	public DlgInventoryItem MaterialItem;

	public DlgButton MaterialBtn;

	public UILabel HaveLabel;

	public UILabel NeedLabel;

	public DlgButton AddBtn;

	public DlgButton BaptizeBtn;

	public GameObject PackRoot;

	public DlgScrollView PackView;

	public GameObject NoPackEquipFlag;

	public DlgButton PackBtn;

	public GameObject NoEquipRoot;

	public DlgButton PreviewLinkBtn;

	public string SucessEffect = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private List<PackEquipType> mPackEquip;

	private List<PolishAddonProps> polishAddonpros = new List<PolishAddonProps>();

	private IVTR_TYPE mSelectPackType;

	private int mEquipSelectIndex = 1;

	private UEIvtrEquip mSelectIvtrEquip;

	private bool isShowPackView;

	private int AniGroupId = 3;

	public override void OnInit()
	{
		base.OnInit();
		if (ChangeBtn != null)
		{
			ChangeBtn.SetOnClickCallback(ShowPackEquip);
		}
		if (PackBtn != null)
		{
			PackBtn.SetOnClickCallback(ShowRefineRoot);
		}
		if (BaptizeBtn != null)
		{
			BaptizeBtn.SetOnClickCallback(RefineClickHandler);
		}
		if (SelectEquipBtn != null)
		{
			SelectEquipBtn.SetOnClickCallback(SelectEquipHover);
		}
		if (MaterialBtn != null)
		{
			MaterialBtn.SetOnClickCallback(MaterialHover);
		}
		if (PreviewLinkBtn != null)
		{
			PreviewLinkBtn.SetOnClickCallback(PreviewOnClick);
		}
		UpDateAllItem();
	}

	private void UpDateAllItem()
	{
		if (EquipView != null)
		{
			EquipView.Init(EquipmentCellCreate, EquipmentCellSelect);
			EquipView.UpdateView(0);
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack == null || !(PackView != null))
		{
			return;
		}
		mPackEquip = GetMatchEquips(hostPack.GetAllSlotItems());
		if (mPackEquip.Count == 0)
		{
			if (NoPackEquipFlag != null)
			{
				NoPackEquipFlag.SetActive(true);
			}
			PackView.Show(false);
			return;
		}
		if (NoPackEquipFlag != null)
		{
			NoPackEquipFlag.SetActive(false);
		}
		PackView.Show(true);
		mPackEquip.Sort(Compare);
		PackView.Init(mPackEquip.Count, PackCellCreate, PackCellSelect);
		PackView.UpdateView();
	}

	private void EquipmentCellCreate(DlgGridCell cell, int index)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
		DlgGemEquipItem component = cell.GetComponent<DlgGemEquipItem>();
		if (component != null && hostPack != null)
		{
			UEIvtrItem item = hostPack.GetItem(index);
			component.SetItem(item);
		}
	}

	private void EquipmentCellSelect(DlgGridCell cell, int index)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
		mSelectPackType = IVTR_TYPE.IVTR_EQUIPMENT;
		mEquipSelectIndex = index;
		mSelectIvtrEquip = hostPack.GetItem(index) as UEIvtrEquip;
		if (PackView != null)
		{
			PackView.UnSelectCell();
		}
		isShowPackView = false;
		SetPolishAddonprops();
		RefreshUI();
		RefreshSlotUI();
	}

	private void PackCellCreate(DlgGridCell cell, int index)
	{
		DlgGemEquipItem component = cell.GetComponent<DlgGemEquipItem>();
		if (component != null && mPackEquip != null && mPackEquip.Count > index && index >= 0)
		{
			component.SetItem(mPackEquip[index].IvtrEquip);
		}
	}

	private void PackCellSelect(DlgGridCell cell, int index)
	{
		if (mPackEquip != null && mPackEquip.Count > index)
		{
			mSelectPackType = IVTR_TYPE.IVTR_EQUIP_PACK;
			mEquipSelectIndex = mPackEquip[index].index;
			mSelectIvtrEquip = mPackEquip[index].IvtrEquip;
			if (EquipView != null)
			{
				EquipView.UnSelectCell();
			}
			SetPolishAddonprops();
			isShowPackView = false;
			RefreshUI();
			RefreshSlotUI();
		}
	}

	private void SetPolishAddonprops()
	{
		if (mSelectIvtrEquip == null)
		{
			return;
		}
		polishAddonpros.Clear();
		for (int i = 0; i < mSelectIvtrEquip.GetRefineAddonProps().Count; i++)
		{
			if (mSelectIvtrEquip.GetRefineAddonProps()[i].type != 64)
			{
				PolishAddonProps polishAddonProps = new PolishAddonProps();
				polishAddonProps.addprop = mSelectIvtrEquip.GetRefineAddonProps()[i];
				polishAddonProps.OriginalIndex = i;
				polishAddonpros.Add(polishAddonProps);
			}
		}
	}

	private int GetEquipCanPolishNum()
	{
		return polishAddonpros.Count;
	}

	public int GetPolishAddonpropsIndex()
	{
		if (tabview.GetSelectedCell() != null)
		{
			int index = tabview.GetSelectedCell().Index;
			if (index < polishAddonpros.Count)
			{
				return polishAddonpros[index].OriginalIndex;
			}
		}
		return -1;
	}

	private void RefreshUI()
	{
		if (NameLabel != null)
		{
			NameLabel.text = ((mSelectIvtrEquip != null) ? mSelectIvtrEquip.Name : string.Empty);
		}
		if (SelectEquipItem != null)
		{
			SelectEquipItem.SetItem(mSelectIvtrEquip);
		}
		if (PackRoot != null)
		{
			PackRoot.SetActive(isShowPackView);
		}
		if (ChangeBtn != null)
		{
			ChangeBtn.Show(!isShowPackView);
		}
		if (BaptizeRoot != null)
		{
			BaptizeRoot.SetActive(!isShowPackView);
		}
		if (mSelectIvtrEquip != null)
		{
			if (NoEquipRoot != null)
			{
				NoEquipRoot.SetActive(false);
			}
			if (GetEquipCanPolishNum() == 0)
			{
				if (NotRefineTip != null)
				{
					NotRefineTip.gameObject.SetActive(true);
				}
				if (MaterialRoot != null)
				{
					MaterialRoot.SetActive(false);
				}
				return;
			}
			if (NotRefineTip != null)
			{
				NotRefineTip.gameObject.SetActive(false);
			}
			if (MaterialRoot != null)
			{
				MaterialRoot.SetActive(true);
			}
			if (mSelectIvtrEquip.DBEssence == null)
			{
				return;
			}
			uint random_all_id = mSelectIvtrEquip.DBEssence.random_all_id;
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(random_all_id) : 0);
			if (MaterialItem != null)
			{
				MaterialItem.SetItem(random_all_id);
			}
			if (HaveLabel != null)
			{
				HaveLabel.text = num.ToString();
			}
			if (NeedLabel != null)
			{
				NeedLabel.text = mSelectIvtrEquip.DBEssence.random_all_num.ToString();
				if (num >= mSelectIvtrEquip.DBEssence.random_all_num)
				{
					NeedLabel.color = Color.green;
				}
				else
				{
					NeedLabel.color = Color.red;
				}
			}
		}
		else
		{
			if (NoEquipRoot != null)
			{
				NoEquipRoot.SetActive(true);
			}
			if (BaptizeRoot != null)
			{
				BaptizeRoot.SetActive(false);
			}
		}
	}

	private void OnCreateTab(DlgGridCell item, int index)
	{
		DlgEquipPolishCell dlgEquipPolishCell = item as DlgEquipPolishCell;
		if (dlgEquipPolishCell != null && tabview != null && mSelectIvtrEquip != null && mSelectIvtrEquip.DynaData != null)
		{
			if (index < polishAddonpros.Count)
			{
				dlgEquipPolishCell.Init(polishAddonpros[index], tabview, mSelectIvtrEquip.GetHavePolish());
			}
			else
			{
				dlgEquipPolishCell.Init(null, tabview, mSelectIvtrEquip.GetHavePolish());
			}
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (tabview != null && mSelectIvtrEquip != null && mSelectIvtrEquip.DynaData != null)
		{
			for (int i = 0; i < polishAddonpros.Count; i++)
			{
				DlgEquipPolishCell dlgEquipPolishCell = tabview.GetCell(i) as DlgEquipPolishCell;
				if (dlgEquipPolishCell != null)
				{
					dlgEquipPolishCell.Init(polishAddonpros[i], tabview, mSelectIvtrEquip.GetHavePolish());
				}
			}
		}
		if (BaptizeBtn != null)
		{
			BaptizeBtn.SetEnable(tabview.GetSelectedCell() != null);
		}
	}

	private void RefreshSlotUI(bool playTween = false)
	{
		if (mSelectIvtrEquip == null || tabview == null)
		{
			return;
		}
		tabview.Show(GetEquipCanPolishNum() != 0);
		tabview.Init(OnCreateTab, OnSelectTab);
		if (mSelectIvtrEquip.GetHavePolish() >= 0 && polishAddonpros != null)
		{
			for (int i = 0; i < polishAddonpros.Count; i++)
			{
				if (polishAddonpros[i] != null && polishAddonpros[i].OriginalIndex == mSelectIvtrEquip.GetHavePolish())
				{
					tabview.UpdateView(i);
				}
			}
		}
		else
		{
			tabview.UpdateView(0);
		}
		if (BaptizeBtn != null)
		{
			BaptizeBtn.SetEnable(tabview.GetSelectedCell() != null);
		}
		if (playTween)
		{
			UEUITools.ResetTween(SelectEquipItem, AniGroupId, true);
			UEUITools.PlayTween(SelectEquipItem, AniGroupId);
			if (SelectEquipItem != null)
			{
				UEGlobal.AddUIEffect(SucessEffect, SelectEquipItem.transform);
			}
			int index = 1;
			DlgEquipPolishCell dlgEquipPolishCell = tabview.GetCell(index) as DlgEquipPolishCell;
			if (dlgEquipPolishCell != null)
			{
				dlgEquipPolishCell.PlayAni();
			}
		}
	}

	private void ShowPackEquip()
	{
		isShowPackView = true;
		if (BaptizeRoot != null)
		{
			BaptizeRoot.SetActive(false);
		}
		if (PackRoot != null)
		{
			PackRoot.SetActive(true);
		}
		if (ChangeBtn != null)
		{
			ChangeBtn.Show(false);
		}
		if (NoEquipRoot != null)
		{
			NoEquipRoot.SetActive(false);
		}
	}

	private void ShowRefineRoot()
	{
		isShowPackView = false;
		if (PackRoot != null)
		{
			PackRoot.SetActive(false);
		}
		if (ChangeBtn != null)
		{
			ChangeBtn.Show(true);
		}
		if (NoEquipRoot != null)
		{
			NoEquipRoot.SetActive(mSelectIvtrEquip == null);
		}
		if (BaptizeRoot != null)
		{
			BaptizeRoot.SetActive(mSelectIvtrEquip != null);
		}
	}

	private List<PackEquipType> GetMatchEquips(List<UEIvtrItem> items)
	{
		List<PackEquipType> list = new List<PackEquipType>();
		if (items == null)
		{
			return list;
		}
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i] == null || !(items[i] is UEIvtrEquip))
			{
				continue;
			}
			UEIvtrEquip uEIvtrEquip = items[i] as UEIvtrEquip;
			if (!uEIvtrEquip.CanEquippedToHost())
			{
				continue;
			}
			int num = uEIvtrEquip.GetRefineAddonProps().Count;
			for (int j = 0; j < uEIvtrEquip.GetRefineAddonProps().Count; j++)
			{
				if (uEIvtrEquip.GetRefineAddonProps()[j].type == 64)
				{
					num--;
				}
			}
			if (num > 0)
			{
				list.Add(new PackEquipType
				{
					IvtrEquip = uEIvtrEquip,
					index = i
				});
			}
		}
		return list;
	}

	private int Compare(PackEquipType equipType1, PackEquipType equipType2)
	{
		UEIvtrEquip ivtrEquip = equipType1.IvtrEquip;
		UEIvtrEquip ivtrEquip2 = equipType2.IvtrEquip;
		if (ivtrEquip == null || ivtrEquip2 == null)
		{
			return 0;
		}
		if (ivtrEquip.GetEquipmentLevel() > ivtrEquip2.GetEquipmentLevel())
		{
			return -1;
		}
		if (ivtrEquip.GetEquipmentLevel() < ivtrEquip2.GetEquipmentLevel())
		{
			return 1;
		}
		if (ivtrEquip.Quality > ivtrEquip2.Quality)
		{
			return -1;
		}
		if (ivtrEquip.Quality < ivtrEquip2.Quality)
		{
			return 1;
		}
		return 0;
	}

	private void RefineClickHandler()
	{
		if (mSelectIvtrEquip != null && CanRefine())
		{
			if (mSelectIvtrEquip.GetHavePolish() < 0)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("EQUIP_POLISH_TIP"), string.Empty, RefineConfirm, mSelectPackType, mEquipSelectIndex);
			}
			else
			{
				DoRefineConfirm();
			}
		}
	}

	private void RefineConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			IVTR_TYPE iVTR_TYPE = (IVTR_TYPE)info1;
			int num = (int)info2;
			if (iVTR_TYPE == mSelectPackType && num == mEquipSelectIndex)
			{
				DoRefineConfirm();
			}
		}
	}

	private void DoRefineConfirm()
	{
		if (!CanRefine() || GetEquipCanPolishNum() <= 0)
		{
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(mSelectPackType);
		UEIvtrEquip uEIvtrEquip = ((hostPack == null) ? null : (hostPack.GetItem(mEquipSelectIndex) as UEIvtrEquip));
		if (uEIvtrEquip == null || mSelectIvtrEquip == null || uEIvtrEquip.Tid != mSelectIvtrEquip.Tid)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_POLISH_ERRO_DIRTY"));
			UpDateAllItem();
		}
		else if (mSelectIvtrEquip.GetHavePolish() < 0)
		{
			if (GetPolishAddonpropsIndex() >= 0)
			{
				UEC2SCmd.RefineEquip(mSelectPackType, mEquipSelectIndex, GetPolishAddonpropsIndex(), 1);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_POLISH_ERR_UNSELECT"));
			}
		}
		else
		{
			UEC2SCmd.RefineEquip(mSelectPackType, mEquipSelectIndex, mSelectIvtrEquip.GetHavePolish(), 1);
		}
	}

	private bool CanRefine()
	{
		if (mSelectIvtrEquip == null)
		{
			return false;
		}
		if (mSelectIvtrEquip.DBEssence == null)
		{
			return false;
		}
		uint random_all_id = mSelectIvtrEquip.DBEssence.random_all_id;
		int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(random_all_id) : 0);
		int random_all_num = (int)mSelectIvtrEquip.DBEssence.random_all_num;
		if (random_all_num > num)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_POLISH_NOTENOUGH_MATERIAL"));
			return false;
		}
		return true;
	}

	public void RefineResult(UEGSS2CRefineResult cmd)
	{
		if (cmd.packType == 1 && mPackEquip != null && PackView != null)
		{
			for (int i = 0; i < mPackEquip.Count; i++)
			{
				if (mPackEquip[i].index != (int)cmd.index)
				{
					continue;
				}
				DlgGridCell cell = PackView.GetCell(i);
				if (cell != null)
				{
					DlgGemEquipItem component = cell.GetComponent<DlgGemEquipItem>();
					if (component != null)
					{
						component.SetItem(mPackEquip[i].IvtrEquip);
					}
				}
			}
		}
		if (cmd.packType == 3)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
			UEIvtrItem item = ((hostPack == null) ? null : hostPack.GetItem((int)cmd.index));
			if (EquipView != null)
			{
				DlgGridCell cell2 = EquipView.GetCell((int)cmd.index);
				if (cell2 != null)
				{
					DlgGemEquipItem component2 = cell2.GetComponent<DlgGemEquipItem>();
					if (component2 != null)
					{
						component2.SetItem(item);
					}
				}
			}
		}
		SetPolishAddonprops();
		RefreshUI();
		RefreshSlotUI(true);
	}

	private void SelectEquipHover()
	{
		if (mSelectIvtrEquip != null)
		{
			UIUtility.ShowIvtrItemHover(mSelectIvtrEquip);
		}
	}

	private void MaterialHover()
	{
		if (mSelectIvtrEquip != null && mSelectIvtrEquip.DBEssence != null)
		{
			uint random_all_id = mSelectIvtrEquip.DBEssence.random_all_id;
			UIUtility.ShowIvtrItemHover(random_all_id);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mPackEquip = null;
		polishAddonpros = null;
	}

	private void PreviewOnClick()
	{
		if (mSelectIvtrEquip == null || tabview == null)
		{
			return;
		}
		int havePolish = mSelectIvtrEquip.GetHavePolish();
		DlgGridCell selectedCell = tabview.GetSelectedCell();
		int num = -1;
		if (selectedCell != null)
		{
			num = tabview.GetSelectedCell().Index;
		}
		PolishAddonProps polishAddonProps = null;
		AddonProp addonProp = null;
		UEIvtrEquipDynaData.RefineAddOn refineAddOn = null;
		int num2 = -1;
		if (polishAddonpros != null && ((num >= 0 && num < polishAddonpros.Count) || (havePolish >= 0 && havePolish < polishAddonpros.Count)))
		{
			polishAddonProps = polishAddonpros[num];
			if (havePolish >= 0 && (polishAddonProps == null || polishAddonProps.OriginalIndex != havePolish))
			{
				polishAddonProps = null;
				for (int i = 0; i < polishAddonpros.Count; i++)
				{
					if (polishAddonpros[i] != null && polishAddonpros[i].OriginalIndex == havePolish)
					{
						polishAddonProps = polishAddonpros[i];
						break;
					}
				}
			}
			if (polishAddonProps != null)
			{
				addonProp = polishAddonProps.addprop;
				num2 = polishAddonProps.OriginalIndex;
				if (mSelectIvtrEquip.DynaData != null && mSelectIvtrEquip.DynaData.refine_addon != null && num2 >= 0 && num2 < mSelectIvtrEquip.DynaData.refine_addon.Length)
				{
					refineAddOn = mSelectIvtrEquip.DynaData.refine_addon[num2];
				}
				if (refineAddOn != null && addonProp != null && num2 >= 0)
				{
					if (addonProp.refineAddonConf == null || refineAddOn.id != addonProp.refineAddonConf.id)
					{
						addonProp = null;
						refineAddOn = null;
						num2 = -1;
					}
				}
				else
				{
					addonProp = null;
					refineAddOn = null;
					num2 = -1;
				}
			}
			else
			{
				addonProp = null;
				refineAddOn = null;
				num2 = -1;
			}
		}
		DlgEquipHoverPropPreview dlgEquipHoverPropPreview = UEGlobal.GetUIMan().OpenDialog<DlgEquipHoverPropPreview>();
		if (dlgEquipHoverPropPreview != null)
		{
			if (addonProp == null || refineAddOn == null || num2 < 0)
			{
				dlgEquipHoverPropPreview.ShowEquipProp(mSelectIvtrEquip, true);
			}
			else
			{
				dlgEquipHoverPropPreview.ShowEquipProp(mSelectIvtrEquip, false, addonProp, refineAddOn);
			}
		}
	}
}
