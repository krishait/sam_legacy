using System.Collections.Generic;
using UnityEngine;

public class DlgGemSlotRefine : DlgPanel
{
	public struct PackEquipType
	{
		public UEIvtrEquip IvtrEquip;

		public int index;
	}

	public DlgSimpleGridView EquipView;

	public DlgGemEquipItem SelectEquipItem;

	public DlgButton SelectEquipBtn;

	public UILabel NameLabel;

	public GameObject RefineRoot;

	public DlgButton ChangeBtn;

	public UILabel NotRefineTip;

	public DlgGridView GemSlotView;

	public GameObject MaterialRoot;

	public DlgInventoryItem MaterialItem;

	public DlgButton MaterialBtn;

	public UILabel HaveLabel;

	public UILabel NeedLabel;

	public DlgButton AddBtn;

	public DlgButton RefineBtn;

	public GameObject PackRoot;

	public DlgScrollView PackView;

	public GameObject NoPackEquipFlag;

	public DlgButton PackBtn;

	public GameObject NoEquipRoot;

	private List<PackEquipType> mPackEquip;

	private IVTR_TYPE mSelectPackType;

	private int mSelectIndex = 1;

	private UEIvtrEquip mSelectIvtrEquip;

	private bool isShowPackView;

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
		if (RefineBtn != null)
		{
			RefineBtn.SetOnClickCallback(RefineClickHandler);
		}
		if (SelectEquipBtn != null)
		{
			SelectEquipBtn.SetOnClickCallback(SelectEquipHover);
		}
		if (MaterialBtn != null)
		{
			MaterialBtn.SetOnClickCallback(MaterialHover);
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
		mSelectIndex = index;
		mSelectIvtrEquip = hostPack.GetItem(index) as UEIvtrEquip;
		if (PackView != null)
		{
			PackView.UnSelectCell();
		}
		isShowPackView = false;
		RefreshUI();
		InitGemSlot();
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
			mSelectIndex = mPackEquip[index].index;
			mSelectIvtrEquip = mPackEquip[index].IvtrEquip;
			if (EquipView != null)
			{
				EquipView.UnSelectCell();
			}
			isShowPackView = false;
			RefreshUI();
			InitGemSlot();
		}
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
		if (RefineRoot != null)
		{
			RefineRoot.SetActive(!isShowPackView);
		}
		if (mSelectIvtrEquip != null)
		{
			if (NoEquipRoot != null)
			{
				NoEquipRoot.SetActive(false);
			}
			int refineIndex = mSelectIvtrEquip.GetRefineIndex(64);
			if (refineIndex == -1)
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
			uint refine_slot_id = mSelectIvtrEquip.DBEssence.refine_slot_id;
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(refine_slot_id) : 0);
			if (MaterialItem != null)
			{
				MaterialItem.SetItem(refine_slot_id);
			}
			if (HaveLabel != null)
			{
				HaveLabel.text = num.ToString();
			}
			if (NeedLabel != null)
			{
				NeedLabel.text = mSelectIvtrEquip.DBEssence.refine_slot_num.ToString();
				if (num >= mSelectIvtrEquip.DBEssence.refine_slot_num)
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
			if (RefineRoot != null)
			{
				RefineRoot.SetActive(false);
			}
		}
	}

	private void InitGemSlot()
	{
		if (mSelectIvtrEquip != null && !(GemSlotView == null))
		{
			int refineIndex = mSelectIvtrEquip.GetRefineIndex(64);
			if (refineIndex == -1)
			{
				GemSlotView.Show(false);
				return;
			}
			GemSlotView.Show(true);
			GemSlotView.Init((int)mSelectIvtrEquip.MaxGemSlotNum, GemSlotCellCrate);
			GemSlotView.UpdateView();
		}
	}

	private void GemSlotCellCrate(DlgGridCell cell, int index)
	{
		DlgGemSlotCell dlgGemSlotCell = cell as DlgGemSlotCell;
		if (dlgGemSlotCell != null)
		{
			dlgGemSlotCell.SetSate(index < mSelectIvtrEquip.GetSlotNum(), false);
		}
	}

	private void RefreshGemSlot()
	{
		if (GemSlotView == null)
		{
			return;
		}
		int cellCount = GemSlotView.GetCellCount();
		for (int i = 0; i < cellCount; i++)
		{
			DlgGemSlotCell dlgGemSlotCell = GemSlotView.GetCell(i) as DlgGemSlotCell;
			if (dlgGemSlotCell != null)
			{
				dlgGemSlotCell.SetSate(i < mSelectIvtrEquip.GetSlotNum(), true);
			}
		}
	}

	private void ShowPackEquip()
	{
		isShowPackView = true;
		if (RefineRoot != null)
		{
			RefineRoot.SetActive(false);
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
		if (RefineRoot != null)
		{
			RefineRoot.SetActive(mSelectIvtrEquip != null);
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
			if (uEIvtrEquip.CanEquippedToHost())
			{
				int refineIndex = uEIvtrEquip.GetRefineIndex(64);
				if (refineIndex >= 0)
				{
					list.Add(new PackEquipType
					{
						IvtrEquip = uEIvtrEquip,
						index = i
					});
				}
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
			int nowGemNum = mSelectIvtrEquip.GetNowGemNum();
			if (nowGemNum > 0)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("GEM_REFINE_UNLAY"), UEGlobal.GetString("GEM_REFINE_TITLE"), UnlayConfirm, mSelectIndex);
			}
			else if (!mSelectIvtrEquip.IsBind())
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("GEM_REFINE_BIND"), UEGlobal.GetString("GEM_REFINE_TITLE"), RefineBindConfirm, mSelectPackType, mSelectIndex);
			}
			else
			{
				DoRefineConfirm();
			}
		}
	}

	private void UnlayConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int index = (int)info1;
			DlgGemMain dialog = UEGlobal.GetUIMan().GetDialog<DlgGemMain>();
			if (dialog != null)
			{
				dialog.ShowChild(DlgGemMain.GEM_CHILD.GEM_INLAY);
			}
			DlgGemInlay dialog2 = UEGlobal.GetUIMan().GetDialog<DlgGemInlay>();
			if (dialog2 != null)
			{
				dialog2.SelectEquip(index);
			}
		}
	}

	private void RefineBindConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			IVTR_TYPE iVTR_TYPE = (IVTR_TYPE)info1;
			int num = (int)info2;
			if (iVTR_TYPE == mSelectPackType && num == mSelectIndex)
			{
				DoRefineConfirm();
			}
		}
	}

	private void DoRefineConfirm()
	{
		if (!CanRefine())
		{
			return;
		}
		int refineIndex = mSelectIvtrEquip.GetRefineIndex(64);
		if (refineIndex >= 0)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(mSelectPackType);
			UEIvtrEquip uEIvtrEquip = ((hostPack == null) ? null : (hostPack.GetItem(mSelectIndex) as UEIvtrEquip));
			if (uEIvtrEquip == null || mSelectIvtrEquip == null || uEIvtrEquip.Tid != mSelectIvtrEquip.Tid || uEIvtrEquip.GetRefineIndex(64) != refineIndex)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GEM_REFINE_ERRO_DIRTY"));
				UpDateAllItem();
			}
			else
			{
				UEC2SCmd.RefineEquip(mSelectPackType, mSelectIndex, refineIndex);
			}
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
		int refineIndex = mSelectIvtrEquip.GetRefineIndex(64);
		if (refineIndex == -1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GEM_REFINE_NO_RFEINE"));
			return false;
		}
		if (mSelectIvtrEquip.GetSlotNum() >= (int)mSelectIvtrEquip.MaxGemSlotNum)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GEM_REFINE_MAX_SLOT"));
			return false;
		}
		uint refine_slot_id = mSelectIvtrEquip.DBEssence.refine_slot_id;
		int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(refine_slot_id) : 0);
		int refine_slot_num = (int)mSelectIvtrEquip.DBEssence.refine_slot_num;
		if (refine_slot_num > num)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GEM_REFINE_NOTENOUGH_MATERIAL"));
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
		RefreshUI();
		RefreshGemSlot();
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
			uint refine_slot_id = mSelectIvtrEquip.DBEssence.refine_slot_id;
			UIUtility.ShowIvtrItemHover(refine_slot_id);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mPackEquip = null;
	}
}
