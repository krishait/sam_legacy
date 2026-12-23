using GNET.Rpcdata;
using UnityEngine;

public class DlgAuctionFilterCell : MonoBehaviour
{
	public DlgButton ItemBtn;

	public DlgInventoryItem InventoryItem;

	public UILabel LevelLabel;

	public UILabel PriceLabel;

	public GameObject TimeOutSoon;

	public UILabel SellerLabel;

	public uint AuctionId;

	private AuctionDetail mDetailInfo;

	private UEIvtrItem mIvtrItem;

	private int TimeSoon = 1800;

	private UECounter mCounter = new UECounter();

	public void SetAuctionInfo(AuctionDetail detail)
	{
		mCounter.period = 1000u;
		mCounter.pause = false;
		mDetailInfo = detail;
		AuctionId = detail.info.auction_id;
		if (PriceLabel != null)
		{
			PriceLabel.text = detail.info.price.ToString();
		}
		mIvtrItem = UEIvtrItem.CreateItem((uint)detail.item.id, (uint)detail.item.expire_date, detail.item.total_count, detail.item.data.buffer);
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(mIvtrItem);
		}
		if (mIvtrItem != null && LevelLabel != null)
		{
			if (mIvtrItem is UEIvtrEquip)
			{
				LevelLabel.gameObject.SetActive(true);
				LevelLabel.text = UEGlobal.GetString("LEVEL") + (mIvtrItem as UEIvtrEquip).GetLevelRequirement();
			}
			else
			{
				LevelLabel.gameObject.SetActive(false);
			}
		}
		if (ItemBtn != null)
		{
			ItemBtn.SetOnClickCallback(InventoryClickHandler);
		}
		if (SellerLabel != null)
		{
			SellerLabel.text = UEDataUtil.UnmarshalString(detail.info.role_name);
		}
		CheckTime();
	}

	protected void update()
	{
		if (mCounter != null)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mCounter.IncCounter(cnt))
			{
				mCounter.Reset();
				CheckTime();
			}
		}
	}

	private void CheckTime()
	{
		if (mDetailInfo != null && mDetailInfo.info != null && !(TimeOutSoon == null))
		{
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			if (mDetailInfo.info.end_time - servGMTTime <= TimeSoon)
			{
				TimeOutSoon.SetActive(true);
			}
			else
			{
				TimeOutSoon.SetActive(false);
			}
		}
	}

	private void InventoryClickHandler()
	{
		if (mIvtrItem != null)
		{
			UIUtility.ShowIvtrItemHover(mIvtrItem);
		}
	}

	public void Buy()
	{
		string format = UEGlobal.GetString("AUCTION_BUY");
		int num = (int)mDetailInfo.info.price * InventoryItem.IvtrItem.Count;
		string arg = string.Format(UEGlobal.GetString("NOTYFY_ITEM_MUL"), InventoryItem.IvtrItem.Name, InventoryItem.IvtrItem.Count);
		string text = string.Format(format, num, arg);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, UEGlobal.GetString("AUCTION_TITLE"), BuyComfirm, AuctionId, num);
	}

	private void BuyComfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			uint auction_id = (uint)info1;
			int num = (int)info2;
			long unbindcost = 0L;
			if (UEGlobal.GetHostTreasure() == null || UEGlobal.GetHostTreasure().CheckCash(num, ref unbindcost, false, true))
			{
				UEC2SCmd.AuctionBuy(auction_id);
			}
		}
	}
}
