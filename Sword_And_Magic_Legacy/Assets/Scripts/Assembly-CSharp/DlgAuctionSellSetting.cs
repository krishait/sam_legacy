using UnityEngine;

public class DlgAuctionSellSetting : DlgPanel
{
	private const uint HOUR_72_TIME = 259200u;

	public DlgInventoryItem InventoryItem;

	public DlgButton ItemBtn;

	public DlgButton PriceReduceBtn;

	public UIInput PriceInput;

	public DlgButton PriceAddBtn;

	public DlgButton CountReduceBtn;

	public UIInput CountInput;

	public DlgButton CountAddBtn;

	public DlgButton PriceMinBtn;

	public DlgButton PriceMaxBtn;

	public UISlider PriceSlider;

	public UILabel CostPercentLabel;

	public UILabel CostNumLabel;

	public UILabel SellCostLabel;

	public GameObject AuctionNode;

	public DlgButton AuctionBtn;

	public UILabel TotalPriceLabel;

	public GameObject ReAuctionNode;

	public DlgButton ReAuctionBtn;

	public DlgButton PutBagBtn;

	public UILabel ReTotalPriceLabel;

	public UISprite[] diamonds;

	private uint mPriceTopLimit;

	private uint mPriceLowLimit;

	private uint mPriceSection;

	private UEIvtrItem mItem;

	private int mItemSlot;

	private int mBagIndex;

	private int mSellCount;

	private uint mPrice;

	private int mSellCost;

	private ushort mMailId;

	public override void OnInit()
	{
		base.OnInit();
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
		if (PriceReduceBtn != null)
		{
			PriceReduceBtn.SetKeepPressTickCallback(PriceReduceHandler);
			PriceReduceBtn.SetOnClickCallback(PriceReduceHandler);
		}
		if (PriceAddBtn != null)
		{
			PriceAddBtn.SetKeepPressTickCallback(PriceAddHandler);
			PriceAddBtn.SetOnClickCallback(PriceAddHandler);
		}
		if (CountAddBtn != null)
		{
			CountAddBtn.SetKeepPressTickCallback(CountAddHandler);
			CountAddBtn.SetOnClickCallback(CountAddHandler);
		}
		if (CountReduceBtn != null)
		{
			CountReduceBtn.SetKeepPressTickCallback(CountReduceHandler);
			CountReduceBtn.SetOnClickCallback(CountReduceHandler);
		}
		if (PriceMinBtn != null)
		{
			PriceMinBtn.SetOnClickCallback(PriceMinHandler);
		}
		if (PriceMaxBtn != null)
		{
			PriceMaxBtn.SetOnClickCallback(PriceMaxHandler);
		}
		if (PriceInput != null)
		{
			PriceInput.onChange.Add(new EventDelegate(PriceInputHandler));
		}
		if (CountInput != null)
		{
			CountInput.onChange.Add(new EventDelegate(CountInputHandler));
		}
		if (AuctionBtn != null)
		{
			AuctionBtn.SetOnClickCallback(DoAuction);
		}
		if (PriceSlider != null)
		{
			PriceSlider.onChange.Add(new EventDelegate(PriceSliderChange));
		}
		if (ReAuctionBtn != null)
		{
			ReAuctionBtn.SetOnClickCallback(ReAuctionHandler);
		}
		if (PutBagBtn != null)
		{
			PutBagBtn.SetOnClickCallback(PutBagHandler);
		}
		if (ItemBtn != null)
		{
			ItemBtn.SetOnClickCallback(ShowHoverHandler);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (CostPercentLabel != null && UEGlobal.GetAuctionMan() != null)
		{
			CostPercentLabel.text = UEGlobal.GetAuctionMan().GetTax() * 100f + "%";
		}
	}

	public void SetAuctionItem(UEIvtrItem item, int bagIndex = 0, int slot = 0, bool isReOpen = false, ushort mailId = 0)
	{
		mItem = item;
		mItemSlot = slot;
		mBagIndex = bagIndex;
		mMailId = mailId;
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(item);
		}
		uint expireDate = item.ExpireDate;
		DATA_TYPE dt;
		DATA_ESSENCE dATA_ESSENCE = UEGlobal.GetGame().DataMan.GetData(item.Tid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as DATA_ESSENCE;
		if (dATA_ESSENCE != null)
		{
			mPriceTopLimit = dATA_ESSENCE.item_prop.auction_price_max;
			mPriceLowLimit = dATA_ESSENCE.item_prop.auction_price_min;
			mPriceSection = mPriceTopLimit - mPriceLowLimit;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			mSellCost = specialIDConfig.auction_deposit_fee[item.Quality];
		}
		mSellCount = item.Count;
		mPrice = mPriceLowLimit;
		ResetPriceOrCount();
		if (AuctionNode != null)
		{
			AuctionNode.SetActive(!isReOpen);
		}
		if (ReAuctionNode != null)
		{
			ReAuctionNode.SetActive(isReOpen);
		}
		if (isReOpen)
		{
			if (CountAddBtn != null)
			{
				CountAddBtn.SetEnable(false);
			}
			if (CountReduceBtn != null)
			{
				CountReduceBtn.SetEnable(false);
			}
			if (CountInput != null)
			{
				CountInput.enabled = false;
			}
		}
		else
		{
			if (CountAddBtn != null)
			{
				CountAddBtn.SetEnable(true);
			}
			if (CountReduceBtn != null)
			{
				CountReduceBtn.SetEnable(true);
			}
			if (CountInput != null)
			{
				CountInput.enabled = true;
			}
		}
	}

	public void DoAuction()
	{
		if (mPrice < mPriceLowLimit || mPrice > mPriceTopLimit)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("AUCTION_PRICE_SECTION"), mPriceLowLimit, mPriceTopLimit));
			return;
		}
		int num = mSellCost * mSellCount;
		if (UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(num, true))
		{
			UEInventory hostPack = UEGlobal.GetHostPack((IVTR_TYPE)mBagIndex);
			UEIvtrItem uEIvtrItem = ((hostPack != null) ? hostPack.GetItem(mItemSlot) : null);
			if (uEIvtrItem == null || uEIvtrItem.Tid != mItem.Tid || uEIvtrItem.Count < mSellCount)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_PACK_ERRO"));
				Close();
			}
			else
			{
				UEC2SCmd.AuctionOpen(mItem.Tid, mBagIndex, (uint)mItemSlot, (uint)mSellCount, mPrice);
			}
		}
	}

	private void PriceInputHandler()
	{
		uint result;
		uint.TryParse(PriceInput.value, out result);
		if (result > mPriceTopLimit)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_PRICE_LIMIT"));
			result = mPriceTopLimit;
		}
		mPrice = result;
		ResetPriceOrCount();
	}

	private void CountInputHandler()
	{
		int result;
		int.TryParse(CountInput.value, out result);
		if (result < 1)
		{
			result = 1;
		}
		if (mItem != null && result > mItem.Count)
		{
			result = mItem.Count;
		}
		mSellCount = result;
		ResetPriceOrCount();
	}

	private void PriceReduceHandler()
	{
		if (mPrice <= mPriceLowLimit)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_PRICE_LIMIT"));
			return;
		}
		mPrice--;
		ResetPriceOrCount();
	}

	private void PriceAddHandler()
	{
		if (mPrice >= mPriceTopLimit)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("AUCTION_PRICE_LIMIT"));
			return;
		}
		mPrice++;
		ResetPriceOrCount();
	}

	private void CountAddHandler()
	{
		if (mItem == null || mSellCount < mItem.Count)
		{
			mSellCount++;
			ResetPriceOrCount();
		}
	}

	private void CountReduceHandler()
	{
		if (mSellCount > 1)
		{
			mSellCount--;
			ResetPriceOrCount();
		}
	}

	private void PriceMinHandler()
	{
		mPrice = mPriceLowLimit;
		ResetPriceOrCount();
	}

	private void PriceMaxHandler()
	{
		if (mItem != null)
		{
			mPrice = mPriceTopLimit;
			ResetPriceOrCount();
		}
	}

	private void PriceSliderChange()
	{
		mPrice = (uint)((float)mPriceLowLimit + (float)mPriceSection * PriceSlider.value + 0.5f);
		ResetPriceOrCount();
	}

	private void ResetPriceOrCount()
	{
		if (CountInput != null)
		{
			CountInput.Set(mSellCount.ToString(), false);
		}
		if (PriceInput != null)
		{
			PriceInput.Set(mPrice.ToString(), false);
		}
		if (mItem != null && PriceSlider != null)
		{
			float num = 0f;
			num = ((mPrice >= mPriceLowLimit) ? ((float)(mPrice - mPriceLowLimit)) : 0f);
			if (mPriceSection != 0)
			{
				PriceSlider.Set(num / (float)mPriceSection, false);
			}
		}
		if (TotalPriceLabel != null)
		{
			TotalPriceLabel.text = (mSellCount * mPrice).ToString();
		}
		if (ReTotalPriceLabel != null)
		{
			ReTotalPriceLabel.text = (mSellCount * mPrice).ToString();
		}
		int num2 = 0;
		if (UEGlobal.GetAuctionMan() != null && CostNumLabel != null)
		{
			float num3 = mSellCount * mPrice;
			float tax = UEGlobal.GetAuctionMan().GetTax();
			float f = num3 * tax;
			num2 = Mathf.FloorToInt(f);
			CostNumLabel.text = num2.ToString();
		}
		if (SellCostLabel != null)
		{
			SellCostLabel.text = (mSellCount * mSellCost).ToString();
		}
	}

	private void ReAuctionHandler()
	{
		if (mPrice < mPriceLowLimit || mPrice > mPriceTopLimit)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("AUCTION_PRICE_SECTION"), mPriceLowLimit, mPriceTopLimit));
		}
		else if (UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(mSellCost, true))
		{
			UEC2SCmd.AuctionReOpen(mMailId, mItem.Tid, (uint)mSellCount, mPrice);
		}
	}

	private void PutBagHandler()
	{
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null && mItem != null)
		{
			IVTR_TYPE packType = hostPackSet.GetPackType(mItem.Tid);
			int normalreq = 0;
			int equipreq = 0;
			int servantreq = 0;
			switch (packType)
			{
			case IVTR_TYPE.IVTR_NORMAL_PACK:
				normalreq = 1;
				break;
			case IVTR_TYPE.IVTR_EQUIP_PACK:
				equipreq = 1;
				break;
			case IVTR_TYPE.IVTR_MINION_PACK:
				servantreq = 1;
				break;
			}
			if (!hostPackSet.CheckPackRoom(normalreq, equipreq, servantreq, true))
			{
				return;
			}
		}
		UEC2SCmd.AuctionPutBag(mMailId);
	}

	private void ShowHoverHandler()
	{
		if (mItem != null)
		{
			UIUtility.ShowIvtrItemHover(mItem);
		}
	}
}
