using UnityEngine;

public class DlgItemHoverOperation : DlgChild
{
	public DlgButton PreviousBtn;

	public DlgButton NextBtn;

	public DlgButton SellBtn;

	public DlgButton AuctionBtn;

	public DlgButton BindButton;

	public DlgButton useItemBtn;

	private int mPackIndex;

	private UEIvtrItem mItem;

	private UECounter mCounter;

	public DlgItemHoverOperation()
	{
		mPackIndex = -1;
		mItem = null;
	}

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
		if (SellBtn != null)
		{
			SellBtn.SetOnClickCallback(SellBtnOnClick);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.SetOnClickCallback(AuctionBtnOnClick);
		}
		if (BindButton != null)
		{
			BindButton.SetOnClickCallback(BindButtonOnClick);
		}
		if (useItemBtn != null)
		{
			useItemBtn.SetOnClickCallback(UseButtonOnClick);
		}
		mCounter = new UECounter();
		mCounter.period = 300u;
	}

	public void Init(UEIvtrItem ivtrItem, int packIndex = -1)
	{
		mPackIndex = packIndex;
		mItem = ivtrItem;
		if (SellBtn != null)
		{
			SellBtn.Show(ivtrItem.CanBeSold());
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(ivtrItem.CanBeAuctioned() && !UEGlobal.IsLimited(30));
		}
		if (BindButton != null)
		{
			BindButton.Show(!ivtrItem.IsBind());
		}
		if (PreviousBtn != null && PreviousBtn.IsShow())
		{
			PreviousBtn.SetEnable(GetNearItem(false) != null);
		}
		if (NextBtn != null && NextBtn.IsShow())
		{
			NextBtn.SetEnable(GetNearItem(true) != null);
		}
		RefreshUseBtn();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			RefreshUseBtn();
		}
	}

	private void RefreshUseBtn()
	{
		if (!(useItemBtn != null))
		{
			return;
		}
		bool flag = false;
		if (mItem.ClassID == IVTR_ITEMCLASS.ICID_ITEM_TASKTRIGGER)
		{
			UEIvtrItemTaskTrigger uEIvtrItemTaskTrigger = mItem as UEIvtrItemTaskTrigger;
			IVTR_TYPE packType;
			int slot;
			if (UEGlobal.GetHostPackSet().FindItem(mItem.Tid, out packType, out slot) && uEIvtrItemTaskTrigger != null && uEIvtrItemTaskTrigger.CanUse(packType, mPackIndex, false) && mPackIndex >= 0)
			{
				flag = true;
			}
		}
		if (useItemBtn.IsShow() != flag)
		{
			useItemBtn.Show(flag);
		}
	}

	private void PreviousBtnOnClick()
	{
		ChooseNearItem(false);
	}

	private void NextBtnOnClick()
	{
		ChooseNearItem(true);
	}

	private void ChooseNearItem(bool isNext)
	{
		DlgItemHover dialog = UEGlobal.GetUIMan().GetDialog<DlgItemHover>();
		if (!(dialog != null))
		{
			return;
		}
		DlgInventory dialog2 = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
		if (!(dialog2 != null))
		{
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(dialog2.CurPackType);
		if (hostPack == null || mPackIndex < 0)
		{
			return;
		}
		int newSlot;
		UEIvtrItem nearItemBySlot = hostPack.GetNearItemBySlot(mPackIndex, isNext, out newSlot, true);
		mPackIndex = newSlot;
		if (nearItemBySlot != null)
		{
			if (nearItemBySlot.IsEquipment())
			{
				UEGlobal.GetUIMan().CloseDialog<DlgItemHover>();
				UIUtility.ShowIvtrItemHover(nearItemBySlot, DlgEquipHover.From.EquipPack, EQUIPMENT_SLOT.INVALID, newSlot);
			}
			else if (nearItemBySlot.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL)
			{
				UEGlobal.GetUIMan().CloseDialog<DlgItemHover>();
				UIUtility.ShowIvtrItemHover(nearItemBySlot, DlgEquipHover.From.EquipPack, EQUIPMENT_SLOT.INVALID, newSlot);
			}
			else if (nearItemBySlot.ClassID == IVTR_ITEMCLASS.ICID_MILITARY_MEDAL)
			{
				UEGlobal.GetUIMan().CloseDialog<DlgItemHover>();
				UIUtility.ShowIvtrItemHover(nearItemBySlot, DlgEquipHover.From.EquipPack, EQUIPMENT_SLOT.INVALID, newSlot);
			}
			else
			{
				dialog.UpdateItem(nearItemBySlot, newSlot);
			}
		}
	}

	private UEIvtrItem GetNearItem(bool isNext)
	{
		DlgItemHover dialog = UEGlobal.GetUIMan().GetDialog<DlgItemHover>();
		if (dialog != null)
		{
			DlgInventory dialog2 = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
			if (dialog2 != null)
			{
				UEInventory hostPack = UEGlobal.GetHostPack(dialog2.CurPackType);
				int newSlot;
				if (hostPack != null)
				{
					return hostPack.GetNearItemBySlot(mPackIndex, isNext, out newSlot, true);
				}
			}
		}
		return null;
	}

	public void ShowBtn()
	{
		if (PreviousBtn != null)
		{
			PreviousBtn.Show(false);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(false);
		}
		if (SellBtn != null)
		{
			SellBtn.Show(false);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(true);
		}
		if (BindButton != null)
		{
			BindButton.Show(true);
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
		if (SellBtn != null)
		{
			SellBtn.Show(true);
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.Show(true);
		}
		if (BindButton != null)
		{
			BindButton.Show(true);
		}
	}

	private void SellBtnOnClick()
	{
		if (UEGlobal.GetHostPackSet() != null)
		{
			IVTR_TYPE packType;
			int slot;
			UEGlobal.GetHostPackSet().FindItem(mItem.Tid, out packType, out slot);
			if (UEGlobal.GetHostPack(packType) != null)
			{
				int itemNumBySlot = UEGlobal.GetHostPack(packType).GetItemNumBySlot(mPackIndex);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("ITEM_HOVER_SELL"), mItem.SellPrice * itemNumBySlot, mItem.Name, itemNumBySlot), string.Empty, OnConfirmSell, mItem.Tid, mPackIndex);
			}
		}
	}

	private void OnConfirmSell(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		if (mItem.IsEquipment())
		{
			UEC2SCmd.CmdItemToMoney(IVTR_TYPE.IVTR_EQUIP_PACK, (int)info2, (uint)info1, UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK).GetItemNumBySlot((int)info2));
		}
		else
		{
			IVTR_TYPE packType;
			int slot;
			UEGlobal.GetHostPackSet().FindItem((uint)info1, out packType, out slot);
			switch (packType)
			{
			case IVTR_TYPE.IVTR_MINION_PACK:
				UEC2SCmd.CmdItemToMoney(IVTR_TYPE.IVTR_MINION_PACK, (int)info2, (uint)info1, UEGlobal.GetHostPack(IVTR_TYPE.IVTR_MINION_PACK).GetItemNumBySlot((int)info2));
				break;
			case IVTR_TYPE.IVTR_NORMAL_PACK:
				UEC2SCmd.CmdItemToMoney(IVTR_TYPE.IVTR_NORMAL_PACK, (int)info2, (uint)info1, UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemNumBySlot((int)info2));
				break;
			case IVTR_TYPE.IVTR_EQUIP_PACK:
				UEC2SCmd.CmdItemToMoney(IVTR_TYPE.IVTR_EQUIP_PACK, (int)info2, (uint)info1, UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK).GetItemNumBySlot((int)info2));
				break;
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgItemHover>();
		UEGlobal.GetUIMan().CloseDialog<DlgEquipHover>();
	}

	private void AuctionBtnOnClick()
	{
		DlgAuctionMain dlgAuctionMain = UEGlobal.GetUIMan().OpenDialog<DlgAuctionMain>();
		if (dlgAuctionMain != null)
		{
			dlgAuctionMain.SelectTabView(true);
		}
	}

	private void BindButtonOnClick()
	{
		if (mPackIndex >= 0)
		{
			DlgInventory dialog = UEGlobal.GetUIMan().GetDialog<DlgInventory>();
			if (dialog != null)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("BIND_CHECK")), string.Empty, CallbackBuy, (byte)dialog.CurPackType, (ushort)mPackIndex);
			}
		}
	}

	protected void CallbackBuy(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK && info1 != null && info2 != null)
		{
			byte location = (byte)info1;
			ushort num = (ushort)info2;
			if (num >= 0)
			{
				UEC2SCmd.BindItem(location, num);
			}
		}
	}

	private void UseButtonOnClick()
	{
		if (mPackIndex < 0 || mItem.ClassID != IVTR_ITEMCLASS.ICID_ITEM_TASKTRIGGER)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		IVTR_TYPE packType;
		int slot;
		if (hostPackSet == null || !hostPackSet.FindItem(mItem.Tid, out packType, out slot))
		{
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(packType);
		if (hostPack == null)
		{
			return;
		}
		int itemNumBySlot = hostPack.GetItemNumBySlot(mPackIndex);
		UEIvtrItemTaskTrigger uEIvtrItemTaskTrigger = mItem as UEIvtrItemTaskTrigger;
		if (uEIvtrItemTaskTrigger != null && uEIvtrItemTaskTrigger.CanUse(packType, mPackIndex))
		{
			uEIvtrItemTaskTrigger.Use(packType, mPackIndex);
			if (itemNumBySlot <= 1)
			{
				UEGlobal.GetUIMan().CloseDialog<DlgItemHover>();
			}
		}
	}
}
