using UnityEngine;

public class DlgMaid : DlgPanel
{
	public int maidTidValet = 10071;

	public int outwardValetIndex;

	public DlgMaidDemoPlayer maidValet;

	public GameObject HaveBuyNodeValet;

	public DlgButton UseBtnValet;

	public GameObject HaveUsedNodeValet;

	public GameObject BuyNodeValet;

	public DlgInventoryItem CoinItemValet;

	public DlgButton CoinItemBtnValet;

	public UISprite CashSpriteValet;

	public UILabel priceLabelValet;

	public DlgButton AddLinkBtnValet;

	public int linkIdValet;

	public DlgButton BuyBtnValet;

	public GameObject CashComplementTipValet;

	public UILabel needlivabelLabelValet;

	public int maidTidWoman = 10070;

	public int outwardWomanIndex;

	public DlgMaidDemoPlayer maidWoman;

	public GameObject HaveBuyNodeWoman;

	public DlgButton UseBtnWoman;

	public GameObject HaveUsedNodeWoman;

	public GameObject BuyNodeWoman;

	public DlgInventoryItem CoinItemWoman;

	public DlgButton CoinItemBtnWoman;

	public UISprite CashSpriteWoman;

	public UILabel priceLabelWoman;

	public DlgButton AddLinkBtnWoman;

	public int linkIdWoman;

	public DlgButton BuyBtnWoman;

	public GameObject CashComplementTipWoman;

	public UILabel needlivabelLabelWoman;

	private UECounter mCounter = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mCounter.Reset(true);
		if (maidValet != null)
		{
			MaidInfo maidInfo = new MaidInfo();
			maidInfo.outwardIndex = outwardValetIndex;
			maidInfo.Tid = (uint)maidTidValet;
			maidInfo.Mid = maidTidValet;
			maidValet.Init(maidInfo);
		}
		if (CoinItemValet != null)
		{
			CoinItemValet.SetItem(2523u);
		}
		if (CoinItemBtnValet != null)
		{
			CoinItemBtnValet.SetOnClickCallback(CoinItemBtnOnclick);
		}
		if (AddLinkBtnValet != null)
		{
			AddLinkBtnValet.SetOnClickCallback(AddLinkBtnValetOnclick);
		}
		if (BuyBtnValet != null)
		{
			BuyBtnValet.SetOnClickCallback(BuyMaidBtnValetOnlcik);
		}
		if (UseBtnValet != null)
		{
			UseBtnValet.SetOnClickCallback(UseBtnValetOnclick);
		}
		if (maidWoman != null)
		{
			MaidInfo maidInfo2 = new MaidInfo();
			maidInfo2.outwardIndex = outwardWomanIndex;
			maidInfo2.Tid = (uint)maidTidWoman;
			maidInfo2.Mid = maidTidWoman;
			maidWoman.Init(maidInfo2);
		}
		if (CoinItemWoman != null)
		{
			CoinItemWoman.SetItem(2523u);
		}
		if (CoinItemBtnWoman != null)
		{
			CoinItemBtnWoman.SetOnClickCallback(CoinItemBtnOnclick);
		}
		if (AddLinkBtnWoman != null)
		{
			AddLinkBtnWoman.SetOnClickCallback(AddLinkBtnWomanOnclick);
		}
		if (BuyBtnWoman != null)
		{
			BuyBtnWoman.SetOnClickCallback(BuyMaidBtnWomanOnlcik);
		}
		if (UseBtnWoman != null)
		{
			UseBtnWoman.SetOnClickCallback(UseBtnWomanOnclick);
		}
	}

	public void UseBtnValetOnclick()
	{
		UEC2SCmd.HomeActiveMaid(maidTidValet);
	}

	public void UseBtnWomanOnclick()
	{
		UEC2SCmd.HomeActiveMaid(maidTidWoman);
	}

	public void BuyMaidBtnValetOnlcik()
	{
		if (UEGlobal.GetHomeMaidMan() != null && UEGlobal.GetHomeMaidMan().isMaidCanBuy((uint)maidTidValet, true))
		{
			UEC2SCmd.HomeBuyMaid(maidTidValet);
		}
	}

	public void BuyMaidBtnWomanOnlcik()
	{
		if (UEGlobal.GetHomeMaidMan() != null && UEGlobal.GetHomeMaidMan().isMaidCanBuy((uint)maidTidWoman, true))
		{
			UEC2SCmd.HomeBuyMaid(maidTidWoman);
		}
	}

	public void AddLinkBtnValetOnclick()
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		MAID_CONFIG mAID_CONFIG = dataMan.GetData((uint)maidTidValet, ID_SPACE.ID_SPACE_CONFIG, out dt) as MAID_CONFIG;
		if (mAID_CONFIG == null || mAID_CONFIG == null)
		{
			return;
		}
		if (mAID_CONFIG.maid_buy_type == 1)
		{
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
			}
		}
		else if ((mAID_CONFIG.maid_buy_type == 0 || mAID_CONFIG.maid_buy_type == 2) && UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(linkIdValet, string.Empty);
		}
	}

	public void AddLinkBtnWomanOnclick()
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		MAID_CONFIG mAID_CONFIG = dataMan.GetData((uint)maidTidWoman, ID_SPACE.ID_SPACE_CONFIG, out dt) as MAID_CONFIG;
		if (mAID_CONFIG == null || mAID_CONFIG == null)
		{
			return;
		}
		if (mAID_CONFIG.maid_buy_type == 1)
		{
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
			}
		}
		else if ((mAID_CONFIG.maid_buy_type == 0 || mAID_CONFIG.maid_buy_type == 2) && UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(linkIdWoman, string.Empty);
		}
	}

	public void CoinItemBtnOnclick()
	{
		UIUtility.ShowIvtrItemHover(2523u);
	}

	public void Refresh()
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		UEHomeMaidMan homeMaidMan = UEGlobal.GetHomeMaidMan();
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (dataMan == null || homeMaidMan == null || homelandMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		MAID_CONFIG mAID_CONFIG = dataMan.GetData((uint)maidTidValet, ID_SPACE.ID_SPACE_CONFIG, out dt) as MAID_CONFIG;
		if (mAID_CONFIG == null)
		{
			return;
		}
		MAID_CONFIG mAID_CONFIG2 = dataMan.GetData((uint)maidTidWoman, ID_SPACE.ID_SPACE_CONFIG, out dt) as MAID_CONFIG;
		if (mAID_CONFIG2 == null)
		{
			return;
		}
		int num = 0;
		if (UEGlobal.GetHostPackSet() != null)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		}
		uint num2 = 0u;
		if (homeMaidMan.GetCurentMaid() != null)
		{
			num2 = homeMaidMan.GetCurentMaid().Tid;
		}
		if (HaveBuyNodeValet != null && UseBtnValet != null && HaveUsedNodeValet != null && BuyNodeValet != null)
		{
			if (homeMaidMan.isMaidHaveBuy((uint)maidTidValet))
			{
				HaveBuyNodeValet.SetActive(true);
				BuyNodeValet.SetActive(false);
				HaveUsedNodeValet.SetActive(num2 == maidTidValet);
				UseBtnValet.gameObject.SetActive(num2 != maidTidValet);
			}
			else
			{
				HaveBuyNodeValet.SetActive(false);
				BuyNodeValet.SetActive(true);
			}
		}
		if (HaveBuyNodeWoman != null && UseBtnWoman != null && HaveUsedNodeWoman != null && BuyNodeWoman != null)
		{
			if (homeMaidMan.isMaidHaveBuy((uint)maidTidWoman))
			{
				HaveBuyNodeWoman.SetActive(true);
				BuyNodeWoman.SetActive(false);
				HaveUsedNodeWoman.SetActive(num2 == maidTidWoman);
				UseBtnWoman.gameObject.SetActive(num2 != maidTidWoman);
			}
			else
			{
				HaveBuyNodeWoman.SetActive(false);
				BuyNodeWoman.SetActive(true);
			}
		}
		if (CashSpriteValet != null && CashComplementTipValet != null && CoinItemValet != null && priceLabelValet != null && needlivabelLabelValet != null)
		{
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null)
			{
				priceLabelValet.text = mAID_CONFIG.price.ToString();
				needlivabelLabelValet.text = string.Format(UEGlobal.GetString("HOME_MAID_NEED_LIVABLE"), mAID_CONFIG.need_livable);
				needlivabelLabelValet.color = ((!(homelandMan.GetHostHomeLivable() < (float)mAID_CONFIG.need_livable)) ? Color.green : Color.red);
				if (mAID_CONFIG.maid_buy_type == 0)
				{
					CoinItemValet.gameObject.SetActive(true);
					CashSpriteValet.gameObject.SetActive(false);
					CashComplementTipValet.gameObject.SetActive(false);
					priceLabelValet.color = ((num >= mAID_CONFIG.price) ? Color.green : Color.red);
				}
				else if (mAID_CONFIG.maid_buy_type == 1)
				{
					CoinItemValet.gameObject.SetActive(false);
					CashSpriteValet.gameObject.SetActive(true);
					CashComplementTipValet.gameObject.SetActive(false);
					long unbindcost = 0L;
					bool flag = hostTreasure.CheckCash(mAID_CONFIG.price, ref unbindcost, false);
					priceLabelValet.color = ((!flag) ? Color.red : Color.green);
				}
				else if (mAID_CONFIG.maid_buy_type == 2)
				{
					CoinItemValet.gameObject.SetActive(true);
					CashSpriteValet.gameObject.SetActive(false);
					CashComplementTipValet.gameObject.SetActive(true);
					long unbindcost2 = 0L;
					bool flag2 = false;
					flag2 = mAID_CONFIG.price <= num || hostTreasure.CheckCash(mAID_CONFIG.price - num, ref unbindcost2, false);
					priceLabelValet.color = ((!flag2) ? Color.red : Color.green);
				}
			}
		}
		if (!(CashSpriteWoman != null) || !(CashComplementTipWoman != null) || !(CoinItemWoman != null) || !(priceLabelWoman != null) || !(needlivabelLabelWoman != null))
		{
			return;
		}
		UEHostTreasure hostTreasure2 = UEGlobal.GetHostTreasure();
		if (hostTreasure2 != null)
		{
			priceLabelWoman.text = mAID_CONFIG2.price.ToString();
			needlivabelLabelWoman.text = string.Format(UEGlobal.GetString("HOME_MAID_NEED_LIVABLE"), mAID_CONFIG2.need_livable);
			needlivabelLabelWoman.color = ((!(homelandMan.GetHostHomeLivable() < (float)mAID_CONFIG2.need_livable)) ? Color.green : Color.red);
			if (mAID_CONFIG2.maid_buy_type == 0)
			{
				CoinItemWoman.gameObject.SetActive(true);
				CashSpriteWoman.gameObject.SetActive(false);
				CashComplementTipWoman.gameObject.SetActive(false);
				priceLabelWoman.color = ((num >= mAID_CONFIG2.price) ? Color.green : Color.red);
			}
			else if (mAID_CONFIG2.maid_buy_type == 1)
			{
				CoinItemWoman.gameObject.SetActive(false);
				CashSpriteWoman.gameObject.SetActive(true);
				CashComplementTipWoman.gameObject.SetActive(false);
				long unbindcost3 = 0L;
				bool flag3 = hostTreasure2.CheckCash(mAID_CONFIG2.price, ref unbindcost3, false);
				priceLabelWoman.color = ((!flag3) ? Color.red : Color.green);
			}
			else if (mAID_CONFIG2.maid_buy_type == 2)
			{
				CoinItemWoman.gameObject.SetActive(true);
				CashSpriteWoman.gameObject.SetActive(false);
				CashComplementTipWoman.gameObject.SetActive(true);
				long unbindcost4 = 0L;
				bool flag4 = false;
				flag4 = mAID_CONFIG2.price <= num || hostTreasure2.CheckCash(mAID_CONFIG2.price - num, ref unbindcost4, false);
				priceLabelWoman.color = ((!flag4) ? Color.red : Color.green);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null)
		{
			mCounter.IncCounter(UEGlobal.GetTickTime());
			if (mCounter.IsFull())
			{
				Refresh();
				mCounter.Reset();
			}
		}
	}
}
