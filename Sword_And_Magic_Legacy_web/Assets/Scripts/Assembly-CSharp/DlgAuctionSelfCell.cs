using UnityEngine;

public class DlgAuctionSelfCell : MonoBehaviour
{
	public enum MAIL_STATE
	{
		SOLD = 0,
		CANCEL = 1,
		TIMEOUT = 2
	}

	public DlgInventoryItem InventoryItem;

	public DlgButton ItemBtn;

	public GameObject OnSellNode;

	public UILabel OnSell_PriceLabel;

	public UILabel OnSell_TimeLabel;

	public DlgButton OnSell_OffBtn;

	public GameObject TimeOutNode;

	public UILabel TimeOut_PirceLabel;

	public DlgButton TimeOut_ReOpenBtn;

	public GameObject SoldNode;

	public UILabel Sold_PriceLabel;

	public DlgButton Sold_GetBtn;

	public GameObject NoItemNode;

	public UISprite[] diamonds;

	public GameObject LockObj;

	public GameObject NormalObj;

	public DlgButton UnlockBtn;

	public UEAuctionMan.AUCTIONCELL_STATE status;

	private UEAuctionMan.AuctionInfo mAuctionInfo;

	private float BeginTime;

	private UECounter Counter;

	private UEIvtrItem mIvtrItem;

	private int CellIndex;

	public void Init(int index)
	{
		CellIndex = index;
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(UnlockClickHandler);
		}
		Refresh();
	}

	public void SetAuctionInfo(UEAuctionMan.AuctionInfo auctionInfo)
	{
		mAuctionInfo = auctionInfo;
		status = auctionInfo.state;
		Counter = new UECounter();
		Counter.period = 1000u;
		Counter.pause = false;
		BeginTime = UETimeUtil.GetMilliSecond();
		if (OnSell_PriceLabel != null)
		{
			OnSell_PriceLabel.text = auctionInfo.Price.ToString();
		}
		if (TimeOut_PirceLabel != null)
		{
			TimeOut_PirceLabel.text = auctionInfo.Price.ToString();
		}
		if (TimeOut_ReOpenBtn != null)
		{
			TimeOut_ReOpenBtn.SetOnClickCallback(ReOpenClickHandler);
		}
		if (Sold_PriceLabel != null)
		{
			Sold_PriceLabel.text = auctionInfo.SoldCash.ToString();
		}
		if (diamonds != null)
		{
			for (int i = 0; i < diamonds.Length; i++)
			{
				if (diamonds[i] != null)
				{
					diamonds[i].atlas = UEGlobal.GetAtlasMan().GetAltas(UIAtlasMan.AtlasType.Main);
					if (UEDistrictConf.IsAuctionGetBindCash())
					{
						diamonds[i].spriteName = "common_ico_diamond_blue";
					}
					else
					{
						diamonds[i].spriteName = "common_ico_diamond_gold";
					}
				}
			}
		}
		if (OnSell_TimeLabel != null && UEGlobal.GetGame() != null)
		{
			OnSell_TimeLabel.text = UIUtility.FormatCounterTime((int)auctionInfo.EndTime - UEGlobal.GetGame().GetServGMTTime(), -1);
		}
		if (OnSell_OffBtn != null && UEGlobal.GetGame() != null)
		{
			OnSell_OffBtn.SetOnClickCallback(OffBtnClickHandler);
		}
		if (InventoryItem != null)
		{
			if (status == UEAuctionMan.AUCTIONCELL_STATE.SOLD)
			{
				mIvtrItem = UEIvtrItem.CreateItem(auctionInfo.SoldItemId, 0u, (int)auctionInfo.Count);
				InventoryItem.SetItem(mIvtrItem);
			}
			else if (auctionInfo.Item != null)
			{
				mIvtrItem = UEIvtrItem.CreateItem((uint)auctionInfo.Item.id, (uint)auctionInfo.Item.expire_date, auctionInfo.Item.total_count, auctionInfo.Item.data.buffer);
				InventoryItem.SetItem(mIvtrItem);
			}
		}
		if (ItemBtn != null)
		{
			ItemBtn.SetOnClickCallback(ItemClickHandler);
		}
		if (Sold_GetBtn != null)
		{
			Sold_GetBtn.SetOnClickCallback(GetAwardClickHandler);
		}
		Refresh();
	}

	private void ItemClickHandler()
	{
		if (mIvtrItem != null && status != UEAuctionMan.AUCTIONCELL_STATE.LOCK && status != UEAuctionMan.AUCTIONCELL_STATE.NOITEM)
		{
			UIUtility.ShowIvtrItemHover(mIvtrItem);
		}
	}

	protected void Update()
	{
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (Counter == null || status != UEAuctionMan.AUCTIONCELL_STATE.SELL || UEGlobal.GetGame() == null || mAuctionInfo == null || !Counter.IncCounter(cnt))
		{
			return;
		}
		Counter.Reset();
		if (OnSell_TimeLabel != null)
		{
			int num = (int)mAuctionInfo.EndTime - UEGlobal.GetGame().GetServGMTTime();
			if (num < 0)
			{
				num = 0;
			}
			OnSell_TimeLabel.text = UIUtility.FormatCounterTime(num);
		}
	}

	public void Refresh()
	{
		bool flag = false;
		bool active = false;
		bool active2 = false;
		bool active3 = false;
		bool active4 = false;
		bool active5 = false;
		switch (status)
		{
		case UEAuctionMan.AUCTIONCELL_STATE.LOCK:
			flag = true;
			break;
		case UEAuctionMan.AUCTIONCELL_STATE.NOITEM:
			active5 = true;
			break;
		case UEAuctionMan.AUCTIONCELL_STATE.SELL:
			active = true;
			active2 = true;
			break;
		case UEAuctionMan.AUCTIONCELL_STATE.OFF:
			active = true;
			active4 = true;
			break;
		case UEAuctionMan.AUCTIONCELL_STATE.SOLD:
			active = true;
			active3 = true;
			break;
		}
		if (LockObj != null && NormalObj != null)
		{
			LockObj.SetActive(flag);
			NormalObj.SetActive(!flag);
		}
		if (InventoryItem != null)
		{
			InventoryItem.gameObject.SetActive(active);
		}
		if (OnSellNode != null)
		{
			OnSellNode.SetActive(active2);
		}
		if (SoldNode != null)
		{
			SoldNode.SetActive(active3);
		}
		if (TimeOutNode != null)
		{
			TimeOutNode.SetActive(active4);
		}
		if (NoItemNode != null)
		{
			NoItemNode.SetActive(active5);
		}
	}

	public void UnlockClickHandler()
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (auctionMan != null && hostTreasure != null)
		{
			int num = CellIndex + 1 - UEGlobal.GetAuctionMan().HostBarlock;
			int unlockCash = auctionMan.GetUnlockCash(CellIndex);
			if (num > 0 && num < 255)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("AUCTION_UNLOCK_TIP"), unlockCash, num), string.Empty, UnlockAuction, unlockCash, (byte)num);
			}
		}
	}

	private void UnlockAuction(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.CANCLE || status != UEAuctionMan.AUCTIONCELL_STATE.LOCK)
		{
			return;
		}
		int num = (int)info1;
		byte bars = (byte)info2;
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (auctionMan != null && hostTreasure != null)
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(num, ref unbindcost, true, true))
			{
				UEC2SCmd.AuctionOpen_Unlock(bars);
			}
		}
	}

	private void OffBtnClickHandler()
	{
		if (mAuctionInfo != null)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("AUCTION_CLOSE"), UEGlobal.GetString("AUCTION_TITLE"), AuctionClose, mAuctionInfo.AuctionId);
		}
	}

	private void AuctionClose(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.CANCLE && status == UEAuctionMan.AUCTIONCELL_STATE.SELL)
		{
			uint auctionId = (uint)info1;
			UEC2SDlv.AucionClose(auctionId);
		}
	}

	public void AuctionCloseRe(ushort mailId)
	{
		status = UEAuctionMan.AUCTIONCELL_STATE.OFF;
		if (mAuctionInfo != null)
		{
			mAuctionInfo.MailId = mailId;
		}
		Refresh();
	}

	private void ReOpenClickHandler()
	{
		if (mAuctionInfo != null)
		{
			DlgAuctionSellSetting dlgAuctionSellSetting = UEGlobal.GetUIMan().OpenDialog<DlgAuctionSellSetting>();
			if (dlgAuctionSellSetting != null)
			{
				dlgAuctionSellSetting.SetAuctionItem(mIvtrItem, 0, 0, true, mAuctionInfo.MailId);
			}
		}
	}

	private void GetAwardClickHandler()
	{
		if (mAuctionInfo != null)
		{
			UEC2SCmd.AuctionPutBag(mAuctionInfo.MailId);
		}
	}

	public void AuctionClearInfo()
	{
		status = UEAuctionMan.AUCTIONCELL_STATE.NOITEM;
		mAuctionInfo = null;
		Refresh();
	}

	public uint GetAuctionId()
	{
		if (mAuctionInfo != null)
		{
			return mAuctionInfo.AuctionId;
		}
		return 0u;
	}

	public ushort GetMailId()
	{
		if (mAuctionInfo != null)
		{
			return mAuctionInfo.MailId;
		}
		return 0;
	}
}
