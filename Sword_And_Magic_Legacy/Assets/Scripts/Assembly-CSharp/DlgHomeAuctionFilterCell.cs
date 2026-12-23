using UnityEngine;

public class DlgHomeAuctionFilterCell : DlgFoldingScrollCell
{
	public DlgButton position_Btn;

	public DlgButton navToHouse_Btn;

	public UISprite home_icon;

	public UILabel homeName_Label;

	public DlgButton bid_button;

	public UILabel bid_label;

	public GameObject bidder;

	public UILabel bidderName_Label;

	public GameObject forInBidding;

	public UILabel curPrice_Label;

	public UILabel leftTime_Label;

	public GameObject forSoldOut;

	public UILabel bidderName_Label2;

	public GameObject forInShow;

	public UILabel basePrice_Label;

	public DlgCheckBox isVilla_CheckBox;

	public DlgCheckBox ishome_active_CheckBox;

	public DlgCheckBox isnear_tp_CheckBox;

	public DlgCheckBox issea_view_CheckBox;

	public UILabel indoor_area_Label;

	public UILabel yard_area_Lable;

	private UEGSS2CHomeGetAllHouseInfoRe.House_Info cell_info;

	private HOME_CONFIG config;

	private int LastMinute = -1;

	private int LastHour = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (navToHouse_Btn != null)
		{
			navToHouse_Btn.SetOnClickCallback(OnNavToHomeBtnClick);
		}
		if (position_Btn != null)
		{
			position_Btn.SetOnClickCallback(OnPostionBtnClick);
		}
		if (bid_button != null)
		{
			bid_button.SetOnClickCallback(OnBidClick);
		}
		LastMinute = -1;
		LastHour = -1;
	}

	public void ReFreshPage()
	{
		if (cell_info == null)
		{
			return;
		}
		DATA_TYPE dt;
		config = UEGlobal.GetDataMan().GetData((uint)cell_info.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (config != null)
		{
			if (homeName_Label != null)
			{
				homeName_Label.text = UEGlobal.GetDataMan().GetTextByID((uint)config.house_id_name);
			}
			if (home_icon != null)
			{
				UEUITools.SetSpriteName(home_icon, UIUtility.GetIconName((uint)config.house_id_icon));
			}
		}
		SetBidderAndPrice((UEHouseState)cell_info.house_state);
	}

	public void SetCellInfo(UEGSS2CHomeGetAllHouseInfoRe.House_Info info)
	{
		cell_info = info;
		if (cell_info == null)
		{
			return;
		}
		DATA_TYPE dt;
		config = UEGlobal.GetDataMan().GetData((uint)cell_info.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (config != null)
		{
			if (homeName_Label != null)
			{
				homeName_Label.text = UEGlobal.GetDataMan().GetTextByID((uint)config.house_id_name);
			}
			if (home_icon != null)
			{
				UEUITools.SetSpriteName(home_icon, UIUtility.GetIconName((uint)config.house_id_icon));
			}
		}
		SetBidderAndPrice((UEHouseState)cell_info.house_state);
	}

	public UEGSS2CHomeGetAllHouseInfoRe.House_Info GetCellHouseInfo()
	{
		return cell_info;
	}

	public void SetHomeProperty()
	{
		FilterCellInit();
		if (cell_info == null || config == null)
		{
			return;
		}
		if (isVilla_CheckBox != null)
		{
			if (config.villa > 0)
			{
				isVilla_CheckBox.SetChecked(true);
			}
			else
			{
				isVilla_CheckBox.SetChecked(false);
			}
		}
		if (ishome_active_CheckBox != null)
		{
			if (config.home_active > 0)
			{
				ishome_active_CheckBox.SetChecked(true);
			}
			else
			{
				ishome_active_CheckBox.SetChecked(false);
			}
		}
		if (yard_area_Lable != null)
		{
			yard_area_Lable.text = UEGlobal.GetDataMan().GetTextByID((uint)config.yard_area);
		}
		if (isnear_tp_CheckBox != null)
		{
			if (config.near_tp > 0)
			{
				isnear_tp_CheckBox.SetChecked(true);
			}
			else
			{
				isnear_tp_CheckBox.SetChecked(false);
			}
		}
		if (issea_view_CheckBox != null)
		{
			if (config.sea_view > 0)
			{
				issea_view_CheckBox.SetChecked(true);
			}
			else
			{
				issea_view_CheckBox.SetChecked(false);
			}
		}
	}

	private void FilterCellInit()
	{
		if (isVilla_CheckBox != null)
		{
			isVilla_CheckBox.isClickSetCheck = false;
			isVilla_CheckBox.SetChecked(false);
		}
		if (ishome_active_CheckBox != null)
		{
			ishome_active_CheckBox.isClickSetCheck = false;
			ishome_active_CheckBox.SetChecked(false);
		}
		if (isnear_tp_CheckBox != null)
		{
			isnear_tp_CheckBox.isClickSetCheck = false;
			isnear_tp_CheckBox.SetChecked(false);
		}
		if (issea_view_CheckBox != null)
		{
			issea_view_CheckBox.isClickSetCheck = false;
			issea_view_CheckBox.SetChecked(false);
		}
	}

	private void SetBidderAndPrice(UEHouseState state)
	{
		switch (state)
		{
		case UEHouseState.AUCTION:
			if (forSoldOut != null)
			{
				forSoldOut.SetActive(false);
			}
			if (forInBidding != null)
			{
				forInBidding.SetActive(true);
			}
			if (forInShow != null)
			{
				forInShow.SetActive(false);
			}
			if (cell_info != null)
			{
				if (bidder != null)
				{
					bidder.SetActive(true);
				}
				if (bidderName_Label != null)
				{
					bidderName_Label.text = cell_info.owner_name;
				}
				if (curPrice_Label != null)
				{
					curPrice_Label.text = cell_info.price.ToString();
				}
			}
			if (bid_button != null)
			{
				bid_button.gameObject.SetActive(true);
			}
			if (bid_label != null)
			{
				if (cell_info.role_id == UEGlobal.GetHostPlayerID())
				{
					bid_label.text = UEGlobal.GetString("HOME_BID_CANCEL");
				}
				else
				{
					bid_label.text = UEGlobal.GetString("HOME_BID");
				}
			}
			break;
		case UEHouseState.NO_ONE_AUCTION:
			if (forSoldOut != null)
			{
				forSoldOut.SetActive(false);
			}
			if (forInBidding != null)
			{
				forInBidding.SetActive(false);
			}
			if (forInShow != null)
			{
				forInShow.SetActive(true);
			}
			if (config != null && basePrice_Label != null)
			{
				basePrice_Label.text = config.auction_base_price.ToString();
			}
			if (bidder != null)
			{
				bidder.SetActive(true);
			}
			if (bidderName_Label != null)
			{
				bidderName_Label.text = UEGlobal.GetString("HOME_NO_OWER");
			}
			if (bid_button != null)
			{
				bid_button.gameObject.SetActive(true);
			}
			if (bid_label != null)
			{
				bid_label.text = UEGlobal.GetString("HOME_BID");
			}
			break;
		default:
			if (forSoldOut != null)
			{
				forSoldOut.SetActive(true);
			}
			if (forInBidding != null)
			{
				forInBidding.SetActive(false);
			}
			if (forInShow != null)
			{
				forInShow.SetActive(false);
			}
			if (bidder != null)
			{
				bidder.SetActive(false);
			}
			if (bid_button != null)
			{
				bid_button.gameObject.SetActive(false);
			}
			if (bidderName_Label2 != null)
			{
				bidderName_Label2.text = cell_info.owner_name;
			}
			break;
		}
	}

	private void OnBidClick()
	{
		if (cell_info == null)
		{
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null || cell_info == null)
		{
			return;
		}
		DATA_TYPE dt;
		HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)cell_info.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (hOME_CONFIG == null)
		{
			return;
		}
		if (!homelandMan.IsHostHaveHome())
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("HOME_GoTO_INDOORAUCTION"), string.Empty, GoToInDoorAuctionConfirm);
		}
		else if (hOME_CONFIG != null && UEGlobal.GetHostPlayerLevel() < hOME_CONFIG.auction_level_limit)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_LANDMARK_LEVEL_LOW"), hOME_CONFIG.auction_level_limit));
		}
		else if (cell_info.house_state == 0)
		{
			if (homelandMan.CanHostBidHouse(cell_info.house_type))
			{
				UEC2SCmd.GetHouseInfo(cell_info.world_id, cell_info.house_id);
				if (homelandMan != null)
				{
					homelandMan.SetOnBidHouseInfo(cell_info.world_id, cell_info.tid, cell_info.house_id);
				}
			}
		}
		else if (cell_info.house_state == 1)
		{
			if (cell_info.role_id == UEGlobal.GetHostPlayerID())
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("HOME_BID_CANCEL_ASK"), UEGlobal.GetString("HOME_BID_CANCEL2"), CancelConfirm);
			}
			else if (homelandMan.CanHostBidHouse(cell_info.house_type))
			{
				UEC2SCmd.GetHouseInfo(cell_info.world_id, cell_info.house_id);
				if (homelandMan != null)
				{
					homelandMan.SetOnBidHouseInfo(cell_info.world_id, cell_info.tid, cell_info.house_id);
				}
			}
		}
		else if (cell_info.house_state == 3)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CLOSE"));
		}
	}

	private void CancelConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.HomeCancelBid(cell_info.world_id, cell_info.house_id);
			UEC2SCmd.GetHouseInfo(cell_info.world_id, cell_info.house_id);
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null)
			{
				homelandMan.ClearOnBidHouseInfo();
			}
		}
	}

	private void GoToInDoorAuctionConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		int num = 100;
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			int[] homeLandInstanceIds = UEGlobal.GetClientSpecialConf().homeLandInstanceIds;
			if (homeLandInstanceIds != null && homeLandInstanceIds.Length >= 1)
			{
				UEInstance insanceConf = UEGlobal.GetInsanceConf();
				if (insanceConf != null)
				{
					InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(homeLandInstanceIds[0]);
					if (instanceInfo != null)
					{
						num = instanceInfo.needLv;
					}
				}
			}
		}
		if (UEGlobal.GetHostPlayerLevel() < num)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_ACTION_LEVEL_LIMIT"), num));
		}
		else
		{
			UIManager.Instance.OpenDialog<DlgHomeAuctionFilterBuy>();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UpdateTime();
	}

	private void UpdateTime()
	{
		if (cell_info == null || cell_info.house_state != 1)
		{
			return;
		}
		int num = cell_info.auction_over_time - UEGlobal.GetGame().GetCurServStampTime();
		if (num > 0)
		{
			int num2 = num / 3600;
			int num3 = (num - num2 * 3600) / 60;
			if (num2 == LastHour && num3 == LastMinute)
			{
				return;
			}
			LastHour = num2;
			LastMinute = num3;
			if (!(leftTime_Label != null))
			{
				return;
			}
			if (num2 > 0)
			{
				string text = ((num2 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_HOUR1"), num2) : string.Format(UEGlobal.GetString("HOME_LEFT_HOUR2"), num2));
				leftTime_Label.text = UEGlobal.GetString("HOME_LEFTTIME") + text;
			}
			else
			{
				if (num2 != 0)
				{
					return;
				}
				if (num3 > 0)
				{
					if (num3 >= 10)
					{
						leftTime_Label.text = UEGlobal.GetString("HOME_LEFTTIME") + string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE2"), num3);
					}
					else
					{
						leftTime_Label.text = UEGlobal.GetString("HOME_LEFTTIME") + string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE1"), num3);
					}
				}
				else
				{
					leftTime_Label.text = UEGlobal.GetString("HOME_LEFTTIME") + string.Format(UEGlobal.GetString("HOME_LESS_MINUTE"));
				}
			}
		}
		else if (leftTime_Label != null)
		{
			leftTime_Label.text = UEGlobal.GetString("HOME_LEFTTIME") + string.Format(UEGlobal.GetString("HOME_LESS_MINUTE"));
		}
	}

	private void OnPostionBtnClick()
	{
		DlgMapHomePosition dlgMapHomePosition = UIManager.Instance.OpenDialog<DlgMapHomePosition>();
		if (dlgMapHomePosition != null && cell_info != null)
		{
			dlgMapHomePosition.InitInfo(cell_info.world_id, cell_info.tid);
		}
	}

	private void OnNavToHomeBtnClick()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			if (homelandMan.IsInHomeInstance())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANNOT_NAV_INDOOR"));
			}
			else if (cell_info != null)
			{
				homelandMan.NavToHome((uint)cell_info.tid, cell_info.world_id);
				DlgPanel.CloseAll();
			}
		}
	}
}
