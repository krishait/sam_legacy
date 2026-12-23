using System.Collections.Generic;
using UnityEngine;

public class DlgAuctionSell : DlgPanel
{
	public struct AuctionItem
	{
		public UEIvtrItem Item;

		public int Slot;

		public int BagIndex;
	}

	public DlgGridView AuctionView;

	public DlgScrollView BagView;

	public List<AuctionItem> BagItemList = new List<AuctionItem>();

	public List<DlgAuctionSelfCell> AuctionCellList = new List<DlgAuctionSelfCell>();

	public GameObject NoItemFlag;

	private float PreRefreshTime;

	private float RefreshSpan = 10000f;

	private int TOTALCELL = 16;

	public override void OnInit()
	{
		base.OnInit();
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			TOTALCELL = specialIDConfig.auction_cell_max_num;
		}
		AuctionCellList.Clear();
		if (AuctionView != null)
		{
			AuctionView.Init(TOTALCELL, AuctionCellCreate);
			AuctionView.UpdateView();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UEC2SDlv.AuctionOpenSelfShop();
		UpdateBagView();
	}

	public void SetAuctionInfo(List<UEAuctionMan.AuctionInfo> auctions)
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			auctionMan.AuctionList = auctions;
		}
		RefreshAuctionCell();
		PreRefreshTime = UETimeUtil.GetMilliSecond();
	}

	private void RefreshAuctionCell()
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < AuctionCellList.Count; i++)
		{
			if (i < auctionMan.HostBarlock)
			{
				AuctionCellList[i].status = UEAuctionMan.AUCTIONCELL_STATE.NOITEM;
			}
			if (AuctionCellList[i].status != UEAuctionMan.AUCTIONCELL_STATE.LOCK)
			{
				if (num < auctionMan.AuctionList.Count)
				{
					AuctionCellList[i].SetAuctionInfo(auctionMan.AuctionList[num]);
					num++;
				}
				else
				{
					AuctionCellList[i].AuctionClearInfo();
				}
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
	}

	public void AuctionOpen(UEAuctionMan.AuctionInfo info)
	{
		RefreshAuctionCell();
	}

	public void AuctionReOpen(UEAuctionMan.AuctionInfo info)
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan == null)
		{
			return;
		}
		for (int i = 0; i < auctionMan.AuctionList.Count; i++)
		{
			if (auctionMan.AuctionList[i].state == UEAuctionMan.AUCTIONCELL_STATE.OFF && auctionMan.AuctionList[i].MailId == info.MailId)
			{
				auctionMan.AuctionList[i] = info;
				break;
			}
		}
		auctionMan.CheckHaveSoldAuciton();
		RefreshAuctionCell();
	}

	public void AuctionClose(uint auctionid, ushort mailId)
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan == null)
		{
			return;
		}
		for (int i = 0; i < auctionMan.AuctionList.Count; i++)
		{
			if (auctionMan.AuctionList[i].AuctionId == auctionid)
			{
				auctionMan.AuctionList[i].MailId = mailId;
				auctionMan.AuctionList[i].state = UEAuctionMan.AUCTIONCELL_STATE.OFF;
				UEGrowthyMan.SendGrowthyAuctionEvent(GROWTHY_AUCTION_TAG.CANCEL, (int)auctionMan.AuctionList[i].SoldItemId, UEDataUtil.GetItemName(auctionMan.AuctionList[i].SoldItemId), (int)auctionMan.AuctionList[i].Price);
				break;
			}
		}
		RefreshAuctionCell();
	}

	public void AuctionPutBag(ushort mailId)
	{
		RefreshAuctionCell();
	}

	private void AuctionCellCreate(DlgGridCell cell, int index)
	{
		DlgAuctionSelfCell component = cell.GetComponent<DlgAuctionSelfCell>();
		if (!(component != null))
		{
			return;
		}
		component.Init(index);
		AuctionCellList.Add(component);
		if (UEGlobal.GetAuctionMan() != null)
		{
			if (UEGlobal.GetAuctionMan().HostBarlock > index)
			{
				component.status = UEAuctionMan.AUCTIONCELL_STATE.NOITEM;
			}
			else
			{
				component.status = UEAuctionMan.AUCTIONCELL_STATE.LOCK;
			}
		}
		component.Refresh();
	}

	private void AuctionCellSelect(DlgGridCell cell, int index)
	{
	}

	public void UpdateBagView()
	{
		BagItemList.Clear();
		FilterBagItem(IVTR_TYPE.IVTR_NORMAL_PACK);
		FilterBagItem(IVTR_TYPE.IVTR_EQUIP_PACK);
		FilterBagItem(IVTR_TYPE.IVTR_MINION_PACK);
		BagView.Init(BagItemList.Count, BagViewCellCreate, BagViewCellSelect);
		BagView.SetOnLongPressCallback(BagViewCellLongPress);
		BagView.UpdateView();
		if (NoItemFlag != null)
		{
			NoItemFlag.SetActive(BagItemList.Count == 0);
		}
	}

	private void FilterBagItem(IVTR_TYPE type)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(type);
		if (hostPack == null)
		{
			return;
		}
		int size = hostPack.GetSize();
		for (int i = 0; i < size; i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null && item.CanBeAuctioned())
			{
				AuctionItem item2 = new AuctionItem
				{
					Item = item,
					Slot = i,
					BagIndex = (int)type
				};
				BagItemList.Add(item2);
			}
		}
	}

	private void BagViewCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			component.SetItem(BagItemList[index].Item);
		}
	}

	private void BagViewCellSelect(DlgGridCell cell, int index)
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null && auctionMan.AuctionList.Count >= TOTALCELL)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_SLOT_FULL"));
			return;
		}
		DlgAuctionSellSetting dlgAuctionSellSetting = UEGlobal.GetUIMan().OpenDialog<DlgAuctionSellSetting>();
		dlgAuctionSellSetting.SetAuctionItem(BagItemList[index].Item, BagItemList[index].BagIndex, BagItemList[index].Slot, false, 0);
	}

	private void BagViewCellLongPress(DlgGridCell cell, int index)
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null && auctionMan.AuctionList.Count >= TOTALCELL)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_SLOT_FULL"));
		}
		else
		{
			UIUtility.ShowIvtrItemHover(BagItemList[index].Item);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		BagItemList = null;
		AuctionCellList = null;
	}
}
