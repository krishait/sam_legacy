using UnityEngine;

public class DlgHomeDecoration : DlgPanel
{
	public DlgCheckBox switchCameraBtn;

	public DlgButton SpecCloseBtn;

	public DlgButton livableBtn;

	public GameObject livableBtnHighLight;

	public DlgButton storeBtn;

	public GameObject storeBtnHighLight;

	public DlgButton shopBtn;

	public GameObject shopBtnHighLight;

	public DlgButton MaidBtn;

	public GameObject MaidBtnHighLight;

	public DlgButton ShoppingCartBtn;

	public GameObject ShoppingCartBtnHighLight;

	public GameObject[] HighLightObjects;

	public DlgButton RotateBtn;

	public DlgButton DeleteBtn;

	public GameObject NormalNode;

	public UILabel tryNumLabel;

	public DlgButton infoButton;

	public UILabel selectedFurnitureLabel;

	public UILabel state_haveBuy_Label;

	public UILabel state_needBuy_Label;

	public UILabel state_needCompose_Label;

	public UILabel FurnitureLivableLabel;

	public GameObject CoinBuyNode;

	public DlgInventoryItem CoinItem;

	public DlgButton CoinItemBtn;

	public UISprite CashSprite;

	public UILabel priceLabel;

	public DlgButton AddLinkBtn;

	public int linkId = 187;

	public DlgButton BuyBtn;

	public GameObject CashComplementTip;

	public GameObject ComposeAndUpgradeNode;

	public DlgGridView mGridView;

	public UISprite composeIcon;

	public GameObject ComposeNode;

	public DlgButton ComposeBtn;

	public UILabel CostNumLabel;

	public GameObject UpgradeNode;

	public DlgButton UpgradeBtn;

	public GameObject ForbidInHouseNode;

	public GameObject FuctionAddVital;

	private UECounter mCounter = new UECounter();

	private FURNITURE_CONFIG mConfig;

	private bool isComposeAnimation;

	private bool playEffectOnce;

	public int TweenID = 2;

	private UECounter mEffectCounter = new UECounter();

	public Transform EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public int effectTime = 800;

	private UECounter mComposeCounter = new UECounter();

	public int ComposeTime = 3000;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mCounter.Reset(true);
		mEffectCounter = new UECounter();
		mEffectCounter.period = (uint)effectTime;
		mEffectCounter.Reset();
		mComposeCounter = new UECounter();
		mComposeCounter.period = (uint)ComposeTime;
		mComposeCounter.Reset();
		if (livableBtn != null)
		{
			livableBtn.SetOnClickCallback(livableBtnOnclick);
		}
		if (storeBtn != null)
		{
			storeBtn.SetOnClickCallback(StoreBtnOnclick);
		}
		if (shopBtn != null)
		{
			shopBtn.SetOnClickCallback(ShopBtnOnclick);
		}
		if (RotateBtn != null)
		{
			RotateBtn.SetOnClickCallback(RotateBtnOnclick);
		}
		if (MaidBtn != null)
		{
			MaidBtn.SetOnClickCallback(MaidBtnOnclick);
		}
		if (ShoppingCartBtn != null)
		{
			ShoppingCartBtn.SetOnClickCallback(ShoppingCartBtnOnclick);
		}
		if (DeleteBtn != null)
		{
			DeleteBtn.SetOnClickCallback(DeleteBtnOnclick);
		}
		if (switchCameraBtn != null)
		{
			switchCameraBtn.SetOnClickCallback(switchCameraBtnOnclick);
		}
		if (SpecCloseBtn != null)
		{
			SpecCloseBtn.SetOnClickCallback(SpecCloseBtnOnclick);
		}
		if (BuyBtn != null)
		{
			BuyBtn.SetOnClickCallback(BuyBtnOnclick);
		}
		if (AddLinkBtn != null)
		{
			AddLinkBtn.SetOnClickCallback(AddLinkBtnOnclick);
		}
		if (infoButton != null)
		{
			infoButton.SetOnClickCallback(InfoBtnOnclick);
		}
		if (ComposeBtn != null)
		{
			ComposeBtn.SetOnClickCallback(ComposeBtnOnclick);
		}
		if (CoinItem != null)
		{
			CoinItem.SetItem(2523u);
		}
		if (CoinItemBtn != null)
		{
			CoinItemBtn.SetOnClickCallback(CoinItemBtnOnclick);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(UpgradeBtnOnclick);
		}
		HideAllHightLightObj();
		isComposeAnimation = false;
		playEffectOnce = false;
		UEUITools.ResetTween(this, TweenID, true);
		Refresh();
	}

	public bool IsComposeAnimation()
	{
		return isComposeAnimation;
	}

	public void PlayComposeAnim()
	{
		mEffectCounter.Reset();
		mComposeCounter.Reset();
		playEffectOnce = false;
		UEUITools.ResetTween(this, TweenID, true, true);
		isComposeAnimation = true;
		UEUITools.PlayTween(base.gameObject, TweenID);
	}

	private void OnInitGridCell(DlgGridCell cell, int cellIndex)
	{
		DlgHomeComposeCell dlgHomeComposeCell = cell as DlgHomeComposeCell;
		if (dlgHomeComposeCell != null)
		{
			dlgHomeComposeCell.Init(mConfig, cellIndex);
		}
	}

	private void OnSelectGridCell(DlgGridCell cell, int cellIndex)
	{
		if (mConfig == null || mConfig.mixture == null || mConfig.mixture.Length <= cellIndex || mConfig.mixture[cellIndex] < 0)
		{
			return;
		}
		uint tid = 0u;
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (homeFunitureUpgradeMan != null)
		{
			if (homeFunitureUpgradeMan.CanUpgradeBase(mConfig.id))
			{
				FURNITURE_UPGRADE_CONFIG.UpgradeConfig.FurnitureCost upgradeCost = homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id);
				tid = upgradeCost.cost[cellIndex].tid;
			}
			else
			{
				tid = (uint)mConfig.mixture[cellIndex];
			}
		}
		UIUtility.ShowIvtrItemHover(tid);
	}

	public void PlayEffect()
	{
		UEGlobal.AddUIEffect(EffectPath, EffectNode);
	}

	protected override void Tick()
	{
		base.Tick();
		if (isComposeAnimation)
		{
			if (!playEffectOnce && mEffectCounter != null)
			{
				mEffectCounter.IncCounter(UEGlobal.GetRealTickTime());
				if (mEffectCounter.IsFull())
				{
					playEffectOnce = true;
					PlayEffect();
					mEffectCounter.Reset();
				}
			}
			if (mComposeCounter != null)
			{
				mComposeCounter.IncCounter(UEGlobal.GetRealTickTime());
				if (mComposeCounter.IsFull())
				{
					UEUITools.ResetTween(this, TweenID, true, true);
					Refresh();
					isComposeAnimation = false;
					mComposeCounter.Reset();
				}
			}
		}
		else if (mCounter != null)
		{
			mCounter.IncCounter(UEGlobal.GetRealTickTime());
			if (mCounter.IsFull())
			{
				Refresh();
				mCounter.Reset();
			}
		}
	}

	public void Refresh()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (homeCellMan == null || homelandMan == null || furnitureMan == null || homelandMan.GetCurrentHouseXML() == null || homeFunitureUpgradeMan == null)
		{
			return;
		}
		if (tryNumLabel != null)
		{
			tryNumLabel.text = string.Format(UEGlobal.GetString("HOME_DECORATION_TRYING_NUM"), furnitureMan.GetmPreviewHomeFurnitureDicNum());
		}
		UEHomeFurnitureObjBase currentSelectFurnitureForUI = homeCellMan.GetCurrentSelectFurnitureForUI();
		if (currentSelectFurnitureForUI == null)
		{
			if (NormalNode != null && ComposeAndUpgradeNode != null && CoinBuyNode != null && ForbidInHouseNode != null && UpgradeNode != null)
			{
				NormalNode.SetActive(false);
				CoinBuyNode.SetActive(false);
				ForbidInHouseNode.SetActive(false);
				FuctionAddVital.SetActive(false);
				ComposeAndUpgradeNode.SetActive(false);
				ComposeNode.SetActive(false);
				UpgradeNode.SetActive(false);
			}
			return;
		}
		uint tID = currentSelectFurnitureForUI.TID;
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		mConfig = dataMan.GetData(tID, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (mConfig == null)
		{
			return;
		}
		if (RotateBtn != null)
		{
			RotateBtn.Show(!currentSelectFurnitureForUI.isSingleFixed() && homeCellMan.CurrrentSelectFurnitureId > 0);
		}
		bool flag = homeFunitureUpgradeMan.CanUpgradeBase(mConfig.id);
		if (state_haveBuy_Label != null && state_needBuy_Label != null && state_needCompose_Label != null && CoinBuyNode != null && ComposeAndUpgradeNode != null && UpgradeNode != null)
		{
			if (currentSelectFurnitureForUI.isBuy)
			{
				state_haveBuy_Label.gameObject.SetActive(true);
				state_needBuy_Label.gameObject.SetActive(false);
				state_needCompose_Label.gameObject.SetActive(false);
				ComposeAndUpgradeNode.SetActive(false);
				ComposeNode.SetActive(false);
				CoinBuyNode.SetActive(false);
				UpgradeNode.SetActive(false);
			}
			else
			{
				state_haveBuy_Label.gameObject.SetActive(false);
				state_needBuy_Label.gameObject.SetActive(false);
				state_needCompose_Label.gameObject.SetActive(false);
				if (flag)
				{
					ComposeAndUpgradeNode.SetActive(true);
					ComposeNode.SetActive(false);
					UpgradeNode.SetActive(true);
					CoinBuyNode.SetActive(false);
				}
				else
				{
					ComposeAndUpgradeNode.SetActive(true);
					UpgradeNode.SetActive(false);
					ComposeNode.SetActive(mConfig.buy_type == 3);
					CoinBuyNode.SetActive(mConfig.buy_type == 0 || mConfig.buy_type == 1 || mConfig.buy_type == 2);
					if (mConfig.buy_type == 3)
					{
						state_needBuy_Label.gameObject.SetActive(false);
						state_needCompose_Label.gameObject.SetActive(true);
					}
					else
					{
						state_needBuy_Label.gameObject.SetActive(true);
						state_needCompose_Label.gameObject.SetActive(false);
					}
				}
			}
		}
		if (ForbidInHouseNode != null)
		{
			ForbidInHouseNode.SetActive(!homeCellMan.CanPutFurnitureInCurrentHouseForUI());
		}
		if (FuctionAddVital != null)
		{
			FuctionAddVital.SetActive(mConfig.furniture_interact_event == 1);
		}
		if (state_needCompose_Label != null)
		{
			state_needCompose_Label.text = string.Format(UEGlobal.GetString("HOME_DECORATION_NEED_LIVABLE"), mConfig.need_livable);
			state_needCompose_Label.color = ((!(homelandMan.GetHostHomeLivable() < (float)mConfig.need_livable)) ? Color.green : Color.red);
			state_needCompose_Label.gameObject.SetActive(mConfig.need_livable > 0);
		}
		if (composeIcon != null)
		{
			UEUITools.SetSpriteName(composeIcon, UIUtility.GetIconName(mConfig.icon_id));
		}
		int num = 0;
		if (UEGlobal.GetHostPackSet() != null)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		}
		if (NormalNode != null)
		{
			NormalNode.SetActive(true);
		}
		if (selectedFurnitureLabel != null)
		{
			selectedFurnitureLabel.text = mConfig.name;
		}
		if (FurnitureLivableLabel != null)
		{
			FurnitureLivableLabel.text = string.Format(UEGlobal.GetString("HOME_DECORATION_LIVABLE"), mConfig.livable_value);
		}
		if (CashSprite != null && CashComplementTip != null && CoinItem != null && priceLabel != null)
		{
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null)
			{
				priceLabel.text = mConfig.price.ToString();
				if (mConfig.buy_type == 0)
				{
					CoinItem.gameObject.SetActive(true);
					CashSprite.gameObject.SetActive(false);
					CashComplementTip.gameObject.SetActive(false);
					priceLabel.color = ((num >= mConfig.price) ? Color.green : Color.red);
				}
				else if (mConfig.buy_type == 1)
				{
					CoinItem.gameObject.SetActive(false);
					CashSprite.gameObject.SetActive(true);
					CashComplementTip.gameObject.SetActive(false);
					long unbindcost = 0L;
					bool flag2 = hostTreasure.CheckCash(mConfig.price, ref unbindcost, false);
					priceLabel.color = ((!flag2) ? Color.red : Color.green);
				}
				else if (mConfig.buy_type == 2)
				{
					CoinItem.gameObject.SetActive(true);
					CashSprite.gameObject.SetActive(false);
					CashComplementTip.gameObject.SetActive(true);
					long unbindcost2 = 0L;
					bool flag3 = false;
					flag3 = mConfig.price <= num || hostTreasure.CheckCash(mConfig.price - num, ref unbindcost2, false);
					priceLabel.color = ((!flag3) ? Color.red : Color.green);
				}
			}
		}
		if (mGridView != null)
		{
			int cellCount = 0;
			if (flag)
			{
				if (homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id) != null && homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id).cost != null)
				{
					cellCount = homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id).cost.Length;
				}
			}
			else
			{
				cellCount = GetMixtureNum();
			}
			mGridView.Init(cellCount, OnInitGridCell, OnSelectGridCell);
			mGridView.UpdateView();
		}
		if (CostNumLabel != null)
		{
			CostNumLabel.text = mConfig.mixture_price.ToString();
			CostNumLabel.color = ((num >= mConfig.mixture_price) ? Color.green : Color.red);
		}
	}

	private int GetMixtureNum()
	{
		int num = 0;
		for (int i = 0; i < mConfig.mixture.Length; i++)
		{
			if (mConfig.mixture[i] > 0)
			{
				num++;
			}
		}
		return num;
	}

	public void InfoBtnOnclick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgFurnitureExplain>();
	}

	public void ComposeBtnOnclick()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan != null && homeCellMan.CanCurrentFurinitureCompose(true))
		{
			homeCellMan.OnComposeCurrentFuriniture();
		}
	}

	public void UpgradeBtnOnclick()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan != null)
		{
			homeCellMan.OnUpgradeCurrentFuriniture();
		}
	}

	public void AddLinkBtnOnclick()
	{
		if (mConfig == null)
		{
			return;
		}
		if (mConfig.buy_type == 1)
		{
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
			}
		}
		else if ((mConfig.buy_type == 0 || mConfig.buy_type == 2) && UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(linkId, string.Empty);
		}
	}

	public void BuyBtnOnclick()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan != null)
		{
			homeCellMan.OnBuyCurrentFuriniture();
		}
	}

	public void DeleteBtnOnclick()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan != null)
		{
			homeCellMan.OnDeleteFuriniture();
		}
	}

	public void SpecCloseBtnOnclick()
	{
		if (UEGlobal.GetFurnitureMan() != null && UEGlobal.GetFurnitureMan().GetmPreviewHomeFurnitureDicNum() > 0)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_DECORATION_QUIT_TIP"), string.Empty, CallbackClose);
		}
		else
		{
			Close();
		}
	}

	public void CallbackClose(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			Close();
		}
	}

	private void HideAllHightLightObj()
	{
		for (int i = 0; i < HighLightObjects.Length; i++)
		{
			if (HighLightObjects[i] != null)
			{
				HighLightObjects[i].SetActive(false);
			}
		}
	}

	public void MaidBtnOnclick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureStore>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureShop>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomePoint>();
		DlgMaidMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMaidMain>();
		if (dialog != null)
		{
			dialog.Close();
			if (MaidBtnHighLight != null)
			{
				MaidBtnHighLight.SetActive(false);
			}
			return;
		}
		UEGlobal.GetUIMan().OpenDialog<DlgMaidMain>();
		HideAllHightLightObj();
		if (MaidBtnHighLight != null)
		{
			MaidBtnHighLight.SetActive(true);
		}
	}

	public void livableBtnOnclick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureStore>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureShop>();
		DlgHomePoint dialog = UEGlobal.GetUIMan().GetDialog<DlgHomePoint>();
		if (dialog != null)
		{
			dialog.Close();
			if (livableBtnHighLight != null)
			{
				livableBtnHighLight.SetActive(false);
			}
			return;
		}
		UEGlobal.GetUIMan().OpenDialog<DlgHomePoint>();
		HideAllHightLightObj();
		if (livableBtnHighLight != null)
		{
			livableBtnHighLight.SetActive(true);
		}
	}

	public void ShoppingCartBtnOnclick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureStore>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureShop>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomePoint>();
		DlgShoppingCartMain dialog = UEGlobal.GetUIMan().GetDialog<DlgShoppingCartMain>();
		if (dialog != null)
		{
			dialog.Close();
			if (ShoppingCartBtnHighLight != null)
			{
				ShoppingCartBtnHighLight.SetActive(false);
			}
			return;
		}
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan == null)
		{
			return;
		}
		if (furnitureMan.GetmPreviewHomeFurnitureDicNum() == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_SHOPPINGCART_EMPTY"));
			return;
		}
		UEGlobal.GetUIMan().OpenDialog<DlgShoppingCartMain>();
		HideAllHightLightObj();
		if (ShoppingCartBtnHighLight != null)
		{
			ShoppingCartBtnHighLight.SetActive(true);
		}
	}

	public void StoreBtnOnclick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureShop>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomePoint>();
		DlgHomeFurnitureStore dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeFurnitureStore>();
		if (dialog != null)
		{
			dialog.Close();
			if (storeBtnHighLight != null)
			{
				storeBtnHighLight.SetActive(false);
			}
			return;
		}
		dialog = UEGlobal.GetUIMan().OpenDialog<DlgHomeFurnitureStore>();
		if (dialog != null)
		{
			dialog.Init();
		}
		HideAllHightLightObj();
		if (storeBtnHighLight != null)
		{
			storeBtnHighLight.SetActive(true);
		}
	}

	public void ShopBtnOnclick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureStore>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomePoint>();
		DlgHomeFurnitureShop dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeFurnitureShop>();
		if (dialog != null)
		{
			dialog.Close();
			if (shopBtnHighLight != null)
			{
				shopBtnHighLight.SetActive(false);
			}
			return;
		}
		dialog = UEGlobal.GetUIMan().OpenDialog<DlgHomeFurnitureShop>();
		if (dialog != null)
		{
			dialog.Init();
		}
		HideAllHightLightObj();
		if (shopBtnHighLight != null)
		{
			shopBtnHighLight.SetActive(true);
		}
	}

	public void RotateBtnOnclick()
	{
		if (UEGlobal.GetHomeCellMan() != null)
		{
			UEGlobal.GetHomeCellMan().OnRotateFuriniture();
		}
	}

	public void CoinItemBtnOnclick()
	{
		UIUtility.ShowIvtrItemHover(2523u);
	}

	public override void OnClose()
	{
		base.OnClose();
		SpecialClose();
	}

	public override void Close()
	{
		base.Close();
		SpecialClose();
	}

	public void SpecialClose()
	{
		if (UEGlobal.GetCamCtrlMan() != null)
		{
			UEGlobal.GetCamCtrlMan().SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.GAME, true);
			UEGlobal.GetCamCtrlMan().GetGameCamCtrl().Reset();
		}
		EasyTouch.SetCustomPickHandler(null);
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan != null && UEGlobal.GetFurnitureMan() != null)
		{
			homeCellMan.FurnitureMoveEnd();
			UEHomeFurnitureNormal uEHomeFurnitureNormal = UEGlobal.GetFurnitureMan().GetFurnitureObj(homeCellMan.NeedDeleteFurnitureId) as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null)
			{
				if (uEHomeFurnitureNormal.isBuy && uEHomeFurnitureNormal.isLegal())
				{
					UEC2SCmd.PutFurniture(uEHomeFurnitureNormal.MID, (int)uEHomeFurnitureNormal.dirType, uEHomeFurnitureNormal.CellX, uEHomeFurnitureNormal.CellZ, true, (int)uEHomeFurnitureNormal.TID);
				}
				else
				{
					UEGlobal.GetFurnitureMan().DeleteFurnitureByIndex(uEHomeFurnitureNormal.MID);
					UEC2SCmd.PutFurniture(uEHomeFurnitureNormal.MID, 0, 0, 0, false, (int)uEHomeFurnitureNormal.TID);
				}
			}
			homeCellMan.NeedDeleteFurnitureId = -1;
			homeCellMan.RecoverSelectFurnitureForUI();
			UEGlobal.GetFurnitureMan().DeleteDelayFurniture();
			UEGlobal.GetFurnitureMan().ReleasePreviewHomeFurniture();
			UEGlobal.GetFurnitureMan().ResetIllLegalFurniture();
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			homelandMan.ResetAllHomeGiftHigh();
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.ShowHead(true);
			hostPlayer.ResetPos();
		}
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureStore>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomeFurnitureShop>();
		UEGlobal.GetUIMan().CloseDialog<DlgHomePoint>();
		UEC2SCmd.EndDecoration();
	}

	public void switchCameraBtnOnclick()
	{
		if (UEGlobal.GetCamCtrlMan() != null)
		{
			UEHomeCamCtrl curCtrlAsHome = UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome();
			if (curCtrlAsHome != null)
			{
				curCtrlAsHome.ChangeState();
				switchCameraBtn.SetChecked(!curCtrlAsHome.is3DState());
			}
		}
	}
}
