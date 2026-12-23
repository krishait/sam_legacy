using UEEngine;

public class DlgEquipHoverOperation : DlgChild
{
	public DlgButton PreviousBtn;

	public DlgButton NextBtn;

	public DlgButton DecompseBtn;

	public DlgButton PutOnBtn;

	public DlgButton SwitchBtn;

	public DlgButton AuctionBtn;

	private int mEquipPackSlot = -1;

	private int mEquipmentSlot = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (PreviousBtn != null)
		{
			PreviousBtn.SetOnClickCallback(PreviousBtnOnClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(NextBtnOnClick);
		}
		if (DecompseBtn != null)
		{
			DecompseBtn.SetOnClickCallback(DecompseBtnOnClick);
		}
		if (PutOnBtn != null)
		{
			PutOnBtn.SetOnClickCallback(PutOnBtnOnClick);
		}
		if (SwitchBtn != null)
		{
			SwitchBtn.SetOnClickCallback(SwitchBtnOnClick);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.SetOnClickCallback(AuctionBtnOnClick);
		}
	}

	private void PreviousBtnOnClick()
	{
		if (SwitchBtn != null)
		{
			SwitchBtn.GetComponent<DlgCheckBox>().SetDefaultChecked();
		}
		DlgEquipHoverCompare dialog = base.ParentPanel.GetDialog<DlgEquipHoverCompare>();
		if (dialog != null)
		{
			dialog.ToggleShow();
		}
		ChooseNearItem(false);
	}

	private void NextBtnOnClick()
	{
		if (SwitchBtn != null)
		{
			SwitchBtn.GetComponent<DlgCheckBox>().SetDefaultChecked();
		}
		DlgEquipHoverCompare dialog = base.ParentPanel.GetDialog<DlgEquipHoverCompare>();
		if (dialog != null)
		{
			dialog.ToggleShow();
		}
		ChooseNearItem(true);
	}

	public void SetEquipPackSlot(int slot, int slotEquipment)
	{
		mEquipPackSlot = slot;
		mEquipmentSlot = slotEquipment;
	}

	private void ChooseNearItem(bool isNext)
	{
		DlgEquipHover dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipHover>();
		if (!(dialog != null))
		{
			return;
		}
		UEInventory hostEquipPack = UEGlobal.GetHostEquipPack();
		if (hostEquipPack == null)
		{
			return;
		}
		int newSlot;
		UEIvtrItem nearItemBySlot = hostEquipPack.GetNearItemBySlot(mEquipPackSlot, isNext, out newSlot);
		if (nearItemBySlot == null)
		{
			return;
		}
		if (nearItemBySlot.IsEquipment())
		{
			UEIvtrEquip uEIvtrEquip = nearItemBySlot as UEIvtrEquip;
			if (uEIvtrEquip != null)
			{
				EQUIPMENT_SLOT equipSlot = uEIvtrEquip.GetEquipSlot();
				dialog.Init(uEIvtrEquip, DlgEquipHover.From.EquipPack, equipSlot, newSlot);
			}
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog<DlgEquipHover>();
			UIUtility.ShowIvtrItemHover(nearItemBySlot, DlgEquipHover.From.EquipPack, EQUIPMENT_SLOT.INVALID, newSlot);
		}
	}

	private UEIvtrItem GetNearItem(bool isNext)
	{
		DlgEquipHover dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipHover>();
		if (dialog != null)
		{
			UEInventory hostEquipPack = UEGlobal.GetHostEquipPack();
			int newSlot;
			if (hostEquipPack != null)
			{
				return hostEquipPack.GetNearItemBySlot(mEquipPackSlot, isNext, out newSlot);
			}
		}
		return null;
	}

	public void UpdateBtn()
	{
		if (PreviousBtn != null && PreviousBtn.IsShow())
		{
			PreviousBtn.SetEnable(GetNearItem(false) != null);
		}
		if (NextBtn != null && NextBtn.IsShow())
		{
			NextBtn.SetEnable(GetNearItem(true) != null);
		}
		if (PutOnBtn != null && PutOnBtn.IsShow())
		{
			PutOnBtn.SetEnable(CanPutOn());
		}
	}

	public void ShowPutOn()
	{
		if (PreviousBtn != null)
		{
			PreviousBtn.Show(false);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(false);
		}
		if (DecompseBtn != null)
		{
			DecompseBtn.Show(false);
		}
		if (SwitchBtn != null)
		{
			SwitchBtn.Show(true);
		}
		if (PutOnBtn != null)
		{
			PutOnBtn.Show(true);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(false);
		}
	}

	public void ShowSwitch()
	{
		if (PreviousBtn != null)
		{
			PreviousBtn.Show(false);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(false);
		}
		if (DecompseBtn != null)
		{
			DecompseBtn.Show(false);
		}
		if (PutOnBtn != null)
		{
			PutOnBtn.Show(false);
		}
		if (SwitchBtn != null)
		{
			SwitchBtn.Show(true);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(false);
		}
	}

	public void ShowAll()
	{
		if (PreviousBtn != null)
		{
			PreviousBtn.Show(true);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(true);
		}
		if (DecompseBtn != null)
		{
			DecompseBtn.Show(true);
		}
		if (PutOnBtn != null)
		{
			PutOnBtn.Show(true);
		}
		if (SwitchBtn != null)
		{
			SwitchBtn.Show(true);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(true);
		}
	}

	public void ShowAllButAuction()
	{
		if (PreviousBtn != null)
		{
			PreviousBtn.Show(true);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(true);
		}
		if (DecompseBtn != null)
		{
			DecompseBtn.Show(true);
		}
		if (PutOnBtn != null)
		{
			PutOnBtn.Show(true);
		}
		if (SwitchBtn != null)
		{
			SwitchBtn.Show(true);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(false);
		}
	}

	public void ShowPutOnAndDecompse()
	{
		if (PreviousBtn != null)
		{
			PreviousBtn.Show(false);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(false);
		}
		if (DecompseBtn != null)
		{
			DecompseBtn.Show(true);
		}
		if (PutOnBtn != null)
		{
			PutOnBtn.Show(true);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(false);
		}
		if (SwitchBtn != null)
		{
			SwitchBtn.Show(true);
		}
	}

	private void DecompseBtnOnClick()
	{
		if (UEGlobal.GetLinkOperateMan() != null && UEGlobal.GetLinkOperateMan().LinkOperate(UELinkOperateMan.LinkID.Decompose))
		{
			DlgEquipHover dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipHover>();
			UEGlobal.GetUIMan().CloseDialog<DlgEquipHover>();
			DlgEquipForge dialog2 = UEGlobal.GetUIMan().GetDialog<DlgEquipForge>();
			if (dialog2 != null)
			{
				dialog2.ShowDecompose(dialog.CurEquip);
			}
		}
	}

	private bool CanPutOn()
	{
		DlgEquipHoverCompare dialog = base.ParentPanel.GetDialog<DlgEquipHoverCompare>();
		if (dialog != null && dialog.CurItem != null && mEquipPackSlot >= 0 && dialog.CurItem.IsEquipment())
		{
			UEIvtrEquip curItem = dialog.CurItem;
			if (curItem != null)
			{
				return curItem.CanEquipPutOnBase(false);
			}
		}
		return false;
	}

	private void PutOnBtnOnClick()
	{
		DlgEquipHoverCompare dialog = base.ParentPanel.GetDialog<DlgEquipHoverCompare>();
		if (!(dialog != null) || dialog.CurItem == null)
		{
			return;
		}
		if (mEquipPackSlot >= 0)
		{
			if (dialog.CurItem.Use(IVTR_TYPE.IVTR_EQUIP_PACK, mEquipPackSlot, mEquipmentSlot))
			{
				UEGlobal.GetUIMan().CloseDialog<DlgEquipHover>();
			}
		}
		else
		{
			UELogMan.LogError("mEquipPackSlot == " + mEquipPackSlot);
		}
	}

	private void SwitchBtnOnClick()
	{
		DlgEquipHoverCompare dialog = base.ParentPanel.GetDialog<DlgEquipHoverCompare>();
		if (dialog != null)
		{
			dialog.ToggleShow();
		}
		DlgItemHoverLink dialog2 = base.ParentPanel.GetDialog<DlgItemHoverLink>();
		if (dialog2 != null)
		{
			dialog2.ToggleShow();
		}
	}

	private void AuctionBtnOnClick()
	{
		DlgAuctionMain dlgAuctionMain = UEGlobal.GetUIMan().OpenDialog<DlgAuctionMain>();
		if (dlgAuctionMain != null)
		{
			dlgAuctionMain.SelectTabView(true);
		}
	}
}
