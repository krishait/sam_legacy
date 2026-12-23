using UEEngine;
using UnityEngine;

public class DlgHomeAuctionFilterBuy : DlgPanel
{
	public enum HouseBuyState
	{
		NotInit = -1,
		MyIndoorType = 0,
		CanBuy = 1,
		CanUpdate = 2,
		CanNotBuy = 3,
		SoldOut = 4,
		Count = 5
	}

	public DlgButton help_Btn;

	public UILabel homeCash_Label;

	public DlgButton homeCash_Button;

	public UISprite homeCash_Sprite;

	private UECounter fresh_counter;

	private const int FRESH_PERIOD = 1000;

	public UILabel houseLeftNum_Label;

	private UECounter refreshCounter;

	private const int DATA_FRESH_PERIOD = 10000;

	public DlgButton preType_Btn;

	public DlgButton nextType_Btn;

	public UILabel houseType_Label;

	public DlgSimpleTabView homeType_TabView;

	public string[] texturePath_Str;

	public UITexture houseType_Texture;

	public GameObject[] houseType_Nodes;

	public GameObject myIndoor_Node;

	public GameObject canNotBuy_Node;

	public GameObject canBuy_Node;

	public GameObject soldOut_Node;

	public GameObject forInSell_Node;

	public DlgButton canBuy_Btn;

	public DlgButton canUpgrade_Btn;

	public UILabel priceCanBuy_Label;

	public UILabel priceCompCanUpdate_Label;

	public UILabel priceOriCanUpdate_Label;

	private int[] indoorTids;

	private int selected_hometype_index;

	private int pre_selected_index;

	private int houseNum;

	private HouseBuyState buyState;

	private int finalPrice;

	private int targetType;

	private int textureHigh;

	private int texturewidth;

	private string indoorTypeName;

	public override void OnInit()
	{
		base.OnInit();
		fresh_counter = new UECounter();
		fresh_counter.period = 1000u;
		fresh_counter.Reset();
		fresh_counter.pause = false;
		if (homeCash_Button != null)
		{
			homeCash_Button.SetOnClickCallback(OnHomeCashButtionClick);
		}
		DATA_TYPE dt;
		DATA_ESSENCE dATA_ESSENCE = (DATA_ESSENCE)UEGlobal.GetDataMan().GetData(2523u, ID_SPACE.ID_SPACE_ESSENCE, out dt);
		if (dATA_ESSENCE != null && homeCash_Sprite != null)
		{
			UEUITools.SetSpriteName(homeCash_Sprite, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
		}
		UpdateHomeCashInfo();
		refreshCounter = new UECounter();
		refreshCounter.pause = false;
		refreshCounter.period = 10000u;
		refreshCounter.Reset();
		if (houseLeftNum_Label != null)
		{
			houseLeftNum_Label.text = string.Empty;
		}
		if (homeType_TabView != null)
		{
			homeType_TabView.Init(OnSelectPageCallback);
			homeType_TabView.UpdateView(0);
		}
		if (preType_Btn != null)
		{
			preType_Btn.gameObject.SetActive(false);
			preType_Btn.SetOnClickCallback(OnPreTypeBtnClick);
		}
		if (nextType_Btn != null)
		{
			nextType_Btn.gameObject.SetActive(false);
			nextType_Btn.SetOnClickCallback(OnNextTypeBtnClick);
		}
		if (houseType_Label != null)
		{
			houseType_Label.text = string.Empty;
		}
		if (myIndoor_Node != null)
		{
			myIndoor_Node.gameObject.SetActive(false);
		}
		if (canNotBuy_Node != null)
		{
			canNotBuy_Node.gameObject.SetActive(false);
		}
		if (canBuy_Node != null)
		{
			canBuy_Node.gameObject.SetActive(false);
		}
		if (soldOut_Node != null)
		{
			soldOut_Node.gameObject.SetActive(false);
		}
		if (forInSell_Node != null)
		{
			forInSell_Node.gameObject.SetActive(false);
		}
		if (canBuy_Btn != null)
		{
			canBuy_Btn.gameObject.SetActive(false);
			canBuy_Btn.SetOnClickCallback(OnBuyBtnClick);
		}
		if (canUpgrade_Btn != null)
		{
			canUpgrade_Btn.gameObject.SetActive(false);
			canUpgrade_Btn.SetOnClickCallback(OnUpdateBtnClick);
		}
		if (help_Btn != null)
		{
			help_Btn.SetOnClickCallback(OnHelpBtnClickCallBack);
		}
		if (priceCanBuy_Label != null)
		{
			priceCanBuy_Label.text = string.Empty;
		}
		if (priceCompCanUpdate_Label != null)
		{
			priceCompCanUpdate_Label.text = string.Empty;
		}
		if (priceOriCanUpdate_Label != null)
		{
			priceOriCanUpdate_Label.text = string.Empty;
		}
		houseNum = 0;
		selected_hometype_index = 0;
		buyState = HouseBuyState.NotInit;
		indoorTids = UEGlobal.GetClientSpecialConf().indoorTypeTids;
		if (houseType_Texture != null)
		{
			textureHigh = houseType_Texture.height;
			texturewidth = houseType_Texture.width;
		}
		ReFresh();
		RefreshTypeBtn();
		AskRreshAllHouseInfo();
	}

	public void AskRreshAllHouseInfo()
	{
		UEC2SCmd.HomeInventoryQuery();
	}

	public void SetHomeAllHouseData(UEGSS2CHomeInvertoryQueryRe cmd)
	{
		if (cmd != null)
		{
			if (refreshCounter != null)
			{
				refreshCounter.pause = false;
			}
			houseNum = cmd.num;
			if (houseLeftNum_Label != null)
			{
				houseLeftNum_Label.text = string.Format(UEGlobal.GetString("HOME_NORMAL_HOUSE_LEFT_NUM"), cmd.num);
			}
			ReFresh();
		}
	}

	public void ReFresh()
	{
		int num = -1;
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			num = homelandMan.GetHostInDoorType();
		}
		if (num < 0 && houseNum > 0)
		{
			buyState = HouseBuyState.CanBuy;
			SetCanBuy();
		}
		else if (selected_hometype_index == num)
		{
			buyState = HouseBuyState.MyIndoorType;
			SetMyIndoor();
		}
		else if (houseNum <= 0)
		{
			buyState = HouseBuyState.SoldOut;
			SetSoldOut();
		}
		else if (selected_hometype_index > num)
		{
			buyState = HouseBuyState.CanUpdate;
			SetCanUpdate();
		}
		else if (selected_hometype_index < num)
		{
			buyState = HouseBuyState.CanNotBuy;
			SetCanNotBuy();
		}
		ReFreshInfo();
		RefreshTextrue();
	}

	private void SetSoldOut()
	{
		if (myIndoor_Node != null)
		{
			myIndoor_Node.gameObject.SetActive(false);
		}
		if (canNotBuy_Node != null)
		{
			canNotBuy_Node.gameObject.SetActive(false);
		}
		if (canBuy_Node != null)
		{
			canBuy_Node.gameObject.SetActive(true);
		}
		if (soldOut_Node != null)
		{
			soldOut_Node.gameObject.SetActive(true);
		}
		if (forInSell_Node != null)
		{
			forInSell_Node.gameObject.SetActive(false);
		}
		if (canUpgrade_Btn != null)
		{
			canUpgrade_Btn.gameObject.SetActive(false);
		}
		if (canBuy_Btn != null)
		{
			canBuy_Btn.gameObject.SetActive(false);
		}
	}

	private void SetCanBuy()
	{
		if (myIndoor_Node != null)
		{
			myIndoor_Node.gameObject.SetActive(false);
		}
		if (canNotBuy_Node != null)
		{
			canNotBuy_Node.gameObject.SetActive(false);
		}
		if (canBuy_Node != null)
		{
			canBuy_Node.gameObject.SetActive(true);
		}
		if (soldOut_Node != null)
		{
			soldOut_Node.gameObject.SetActive(false);
		}
		if (forInSell_Node != null)
		{
			forInSell_Node.gameObject.SetActive(true);
		}
		if (canUpgrade_Btn != null)
		{
			canUpgrade_Btn.gameObject.SetActive(false);
		}
		if (canBuy_Btn != null)
		{
			canBuy_Btn.gameObject.SetActive(true);
		}
		RefreshPrice();
	}

	private void SetCanNotBuy()
	{
		if (myIndoor_Node != null)
		{
			myIndoor_Node.gameObject.SetActive(false);
		}
		if (canNotBuy_Node != null)
		{
			canNotBuy_Node.gameObject.SetActive(true);
		}
		if (canBuy_Node != null)
		{
			canBuy_Node.gameObject.SetActive(false);
		}
		if (soldOut_Node != null)
		{
			soldOut_Node.gameObject.SetActive(false);
		}
		if (forInSell_Node != null)
		{
			forInSell_Node.gameObject.SetActive(false);
		}
		if (canUpgrade_Btn != null)
		{
			canUpgrade_Btn.gameObject.SetActive(false);
		}
		if (canBuy_Btn != null)
		{
			canBuy_Btn.gameObject.SetActive(false);
		}
	}

	private void SetCanUpdate()
	{
		if (myIndoor_Node != null)
		{
			myIndoor_Node.gameObject.SetActive(false);
		}
		if (canNotBuy_Node != null)
		{
			canNotBuy_Node.gameObject.SetActive(false);
		}
		if (canBuy_Node != null)
		{
			canBuy_Node.gameObject.SetActive(true);
		}
		if (soldOut_Node != null)
		{
			soldOut_Node.gameObject.SetActive(false);
		}
		if (forInSell_Node != null)
		{
			forInSell_Node.gameObject.SetActive(true);
		}
		if (canUpgrade_Btn != null)
		{
			canUpgrade_Btn.gameObject.SetActive(true);
		}
		if (canBuy_Btn != null)
		{
			canBuy_Btn.gameObject.SetActive(false);
		}
		RefreshPrice();
	}

	private void SetMyIndoor()
	{
		if (myIndoor_Node != null)
		{
			myIndoor_Node.gameObject.SetActive(true);
		}
		if (canNotBuy_Node != null)
		{
			canNotBuy_Node.gameObject.SetActive(false);
		}
		if (canBuy_Node != null)
		{
			canBuy_Node.gameObject.SetActive(false);
		}
		if (soldOut_Node != null)
		{
			soldOut_Node.gameObject.SetActive(false);
		}
		if (forInSell_Node != null)
		{
			forInSell_Node.gameObject.SetActive(false);
		}
		if (canUpgrade_Btn != null)
		{
			canUpgrade_Btn.gameObject.SetActive(false);
		}
		if (canBuy_Btn != null)
		{
			canBuy_Btn.gameObject.SetActive(false);
		}
	}

	private void ReFreshInfo()
	{
		if (houseType_Nodes != null)
		{
			for (int i = 0; i < houseType_Nodes.Length; i++)
			{
				if (houseType_Nodes[i] != null)
				{
					if (i == selected_hometype_index)
					{
						houseType_Nodes[i].gameObject.SetActive(true);
					}
					else
					{
						houseType_Nodes[i].gameObject.SetActive(false);
					}
				}
			}
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			INDOOR_CONFIG iNDOOR_CONFIG = dataMan.GetData((uint)indoorTids[selected_hometype_index], ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
			if (houseType_Label != null && iNDOOR_CONFIG != null)
			{
				indoorTypeName = UEGlobal.GetString("HOME_TYPE_" + selected_hometype_index);
				houseType_Label.text = indoorTypeName;
			}
		}
	}

	private void RefreshPrice()
	{
		switch (buyState)
		{
		case HouseBuyState.CanBuy:
		{
			DATA_TYPE dt2;
			INDOOR_CONFIG iNDOOR_CONFIG2 = UEGlobal.GetDataMan().GetData((uint)indoorTids[selected_hometype_index], ID_SPACE.ID_SPACE_CONFIG, out dt2) as INDOOR_CONFIG;
			finalPrice = iNDOOR_CONFIG2.price;
			targetType = iNDOOR_CONFIG2.home_type;
			if (iNDOOR_CONFIG2 != null && priceCanBuy_Label != null)
			{
				priceCanBuy_Label.text = iNDOOR_CONFIG2.price.ToString();
			}
			break;
		}
		case HouseBuyState.CanUpdate:
		{
			DATA_TYPE dt;
			INDOOR_CONFIG iNDOOR_CONFIG = UEGlobal.GetDataMan().GetData((uint)indoorTids[selected_hometype_index], ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
			INDOOR_CONFIG hostInDoorTemplate = UEGlobal.GetHomelandMan().GetHostInDoorTemplate();
			finalPrice = Mathf.RoundToInt((float)iNDOOR_CONFIG.price - (float)hostInDoorTemplate.price * hostInDoorTemplate.priceCompensate);
			targetType = iNDOOR_CONFIG.home_type;
			if (iNDOOR_CONFIG != null && hostInDoorTemplate != null)
			{
				if (priceCompCanUpdate_Label != null)
				{
					priceCompCanUpdate_Label.text = finalPrice.ToString();
				}
				if (priceOriCanUpdate_Label != null)
				{
					priceOriCanUpdate_Label.text = iNDOOR_CONFIG.price.ToString();
				}
			}
			break;
		}
		}
	}

	private void RefreshTextrue()
	{
		if (indoorTids != null && selected_hometype_index >= 0 && selected_hometype_index <= indoorTids.Length && texturePath_Str != null && selected_hometype_index < texturePath_Str.Length)
		{
			UEGlobal.GetUIAsset(texturePath_Str[selected_hometype_index], HouseTextureLoaded);
		}
	}

	private void HouseTextureLoaded(string str, object obj)
	{
		if (obj != null && houseType_Texture != null)
		{
			houseType_Texture.mainTexture = obj as Texture;
			houseType_Texture.SetDimensions(texturewidth, textureHigh);
			houseType_Texture.SetDirty();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (houseType_Texture != null)
		{
			houseType_Texture.mainTexture = null;
		}
		if (texturePath_Str != null)
		{
			for (int i = 0; i < texturePath_Str.Length; i++)
			{
				UEUITools.ReleaseAsset(texturePath_Str[i], HouseTextureLoaded);
			}
		}
	}

	private void OnPreTypeBtnClick()
	{
		if (indoorTids == null || indoorTids.Length <= 1)
		{
			if (preType_Btn != null)
			{
				preType_Btn.gameObject.SetActive(false);
			}
			if (nextType_Btn != null)
			{
				nextType_Btn.gameObject.SetActive(false);
			}
			return;
		}
		if (selected_hometype_index == indoorTids.Length - 1 && nextType_Btn != null)
		{
			nextType_Btn.gameObject.SetActive(true);
		}
		if (selected_hometype_index == 1 && preType_Btn != null)
		{
			preType_Btn.gameObject.SetActive(false);
		}
		if (selected_hometype_index != 0)
		{
			selected_hometype_index--;
			if (homeType_TabView != null)
			{
				homeType_TabView.SelectCell(selected_hometype_index);
			}
		}
	}

	private void OnNextTypeBtnClick()
	{
		if (indoorTids == null || indoorTids.Length <= 1)
		{
			if (preType_Btn != null)
			{
				preType_Btn.gameObject.SetActive(false);
			}
			if (nextType_Btn != null)
			{
				nextType_Btn.gameObject.SetActive(false);
			}
			return;
		}
		if (selected_hometype_index == indoorTids.Length - 2 && nextType_Btn != null)
		{
			nextType_Btn.gameObject.SetActive(false);
		}
		if (selected_hometype_index == 0 && preType_Btn != null)
		{
			preType_Btn.gameObject.SetActive(true);
		}
		if (selected_hometype_index != indoorTids.Length - 1)
		{
			selected_hometype_index++;
			if (homeType_TabView != null)
			{
				homeType_TabView.SelectCell(selected_hometype_index);
			}
		}
	}

	private void RefreshTypeBtn()
	{
		if (preType_Btn == null || nextType_Btn == null || indoorTids == null)
		{
			return;
		}
		if (indoorTids == null || indoorTids.Length <= 1)
		{
			preType_Btn.gameObject.SetActive(false);
			nextType_Btn.gameObject.SetActive(false);
			return;
		}
		if (selected_hometype_index == indoorTids.Length - 1)
		{
			nextType_Btn.gameObject.SetActive(false);
		}
		else
		{
			nextType_Btn.gameObject.SetActive(true);
		}
		if (selected_hometype_index == 0)
		{
			preType_Btn.gameObject.SetActive(false);
		}
		else
		{
			preType_Btn.gameObject.SetActive(true);
		}
		ReFresh();
	}

	private void OnSelectPageCallback(DlgGridCell cell, int index)
	{
		if (indoorTids != null && !(cell == null) && (index >= 0 || index <= indoorTids.Length))
		{
			selected_hometype_index = index;
			RefreshTypeBtn();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (fresh_counter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (fresh_counter.IncCounter((uint)cnt))
			{
				UpdateHomeCashInfo();
				fresh_counter.Reset();
			}
		}
		if (refreshCounter != null)
		{
			int cnt2 = (int)(Time.deltaTime * 1000f);
			if (refreshCounter.IncCounter((uint)cnt2))
			{
				AskRreshAllHouseInfo();
				refreshCounter.Reset();
				refreshCounter.pause = true;
			}
		}
	}

	private void UpdateHomeCashInfo()
	{
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		if (homeCash_Label != null)
		{
			homeCash_Label.text = itemNum.ToString();
		}
	}

	private void OnHomeCashButtionClick()
	{
		UEGlobal.GetLinkOperateMan().LinkOperate(UELinkOperateMan.LinkID.HomeWelfare);
	}

	private void OnBuyBtnClick()
	{
		if (buyState == HouseBuyState.CanBuy && indoorTids != null)
		{
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
			if (itemNum < finalPrice)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_PRICE_LOWWERLIMIT2"), string.Empty, UEHomeLandMan.GoToHomeCashWelfarePage);
			}
			else
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("HOME_BUY_SURE"), finalPrice, indoorTypeName), string.Empty, BuySureCallBack);
			}
		}
	}

	private void OnUpdateBtnClick()
	{
		if (buyState != HouseBuyState.CanUpdate || indoorTids == null)
		{
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			UELogMan.LogError("Cannot find UEhomelandman");
			return;
		}
		if (homelandMan.IsInHomeInstance() && homelandMan.CurrentHouseOwnerId == UEGlobal.GetHostPlayerID())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANNOTUPDATE"));
			return;
		}
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		if (itemNum < finalPrice)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_PRICE_LOWWERLIMIT2"), string.Empty, UEHomeLandMan.GoToHomeCashWelfarePage);
		}
		else
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("HOME_UPDATE_SURE"), finalPrice, indoorTypeName), string.Empty, UpdateSureCallBack);
		}
	}

	private void OnHelpBtnClickCallBack()
	{
		UIManager.Instance.OpenDialog<DlgHomeAuctionFilterBuyhelp>();
	}

	private void BuySureCallBack(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.HomeNormalHouseBuy(55, targetType);
		}
	}

	private void UpdateSureCallBack(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.HomeIndoorUpdate(targetType);
		}
	}
}
