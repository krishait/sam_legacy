using GNET.Rpcdata;
using UnityEngine;

public class DlgAuctionCell : MonoBehaviour
{
	public enum AUCTIONCELL_STATE
	{
		LOCK = 0,
		NOITEM = 1,
		SELL = 2,
		OFF = 3,
		SOLD = 4
	}

	public DlgInventoryItem InventoryItem;

	public GameObject OnSellNode;

	public UILabel OnSell_PriceLabel;

	public UILabel OnSell_TimeLabel;

	public GameObject TimeOutNode;

	public UILabel TimeOut_PirceLabel;

	public GameObject SoldNode;

	public UILabel Sold_PriceLabel;

	public DlgButton Sold_GetBtn;

	public AUCTIONCELL_STATE status;

	public uint AuctionId { get; set; }

	public void SetAuctionInfo(AuctionDetail detail)
	{
		status = AUCTIONCELL_STATE.SELL;
		if (OnSell_PriceLabel != null)
		{
			OnSell_PriceLabel.text = detail.info.price.ToString();
		}
		if (TimeOut_PirceLabel != null)
		{
			TimeOut_PirceLabel.text = detail.info.price.ToString();
		}
		if (Sold_PriceLabel != null)
		{
			Sold_PriceLabel.text = detail.info.price.ToString();
		}
		if (InventoryItem != null)
		{
			UEIvtrItem item = UEIvtrItem.CreateItem((uint)detail.item.id, (uint)detail.item.expire_date, detail.item.total_count, detail.item.data.buffer);
			InventoryItem.SetItem(item);
		}
		Refresh();
	}

	public void Refresh()
	{
		switch (status)
		{
		case AUCTIONCELL_STATE.NOITEM:
			InventoryItem.gameObject.SetActive(false);
			OnSellNode.SetActive(false);
			SoldNode.SetActive(false);
			TimeOutNode.SetActive(false);
			break;
		case AUCTIONCELL_STATE.SELL:
			InventoryItem.gameObject.SetActive(true);
			OnSellNode.SetActive(true);
			SoldNode.SetActive(false);
			TimeOutNode.SetActive(false);
			break;
		}
	}
}
