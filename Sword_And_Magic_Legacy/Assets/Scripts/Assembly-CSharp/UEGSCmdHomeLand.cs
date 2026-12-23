using GNET;
using UnityEngine;

public class UEGSCmdHomeLand
{
	public static int On_GSCmd_HOUSE_INFOS(UEGSCmd gsCmd)
	{
		UEGSS2CSyncHouseInfo uEGSS2CSyncHouseInfo = gsCmd as UEGSS2CSyncHouseInfo;
		if (uEGSS2CSyncHouseInfo != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.houseInfoList.Clear();
				for (int i = 0; i < uEGSS2CSyncHouseInfo.infos.Length; i++)
				{
					homelandMan.houseInfoList.Add(uEGSS2CSyncHouseInfo.infos[i]);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_HOME_AUCTION_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHomeAcutionRe uEGSS2CHomeAcutionRe = gsCmd as UEGSS2CHomeAcutionRe;
		if (uEGSS2CHomeAcutionRe != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgHouseInfo(uEGSS2CHomeAcutionRe.info);
			}
		}
		if (uEGSS2CHomeAcutionRe != null && uEGSS2CHomeAcutionRe.info != null)
		{
			if (uEGSS2CHomeAcutionRe.retcode == 0)
			{
				DlgHomeAuctionFilter dialog = UIManager.Instance.GetDialog<DlgHomeAuctionFilter>();
				if (dialog != null)
				{
					dialog.UpdateHouseInfo(uEGSS2CHomeAcutionRe);
				}
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_BID_SUCCESS"));
				UEC2SCmd.GetHouseInfo(uEGSS2CHomeAcutionRe.world_id, uEGSS2CHomeAcutionRe.info.house_id);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetGSErrorMsg((GS_ERROR)uEGSS2CHomeAcutionRe.retcode));
				UEC2SCmd.GetHouseInfo(uEGSS2CHomeAcutionRe.world_id, uEGSS2CHomeAcutionRe.info.house_id);
			}
		}
		return 0;
	}

	public static int On_GsCmd_Furniture_Upgrade_Re(UEGSCmd gsCmd)
	{
		UEGSS2CFurnitureUpgradeRe uEGSS2CFurnitureUpgradeRe = gsCmd as UEGSS2CFurnitureUpgradeRe;
		if (uEGSS2CFurnitureUpgradeRe != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgUpgradeFurniture(uEGSS2CFurnitureUpgradeRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_BUY_FURNITURE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CBuyFurnitureRe uEGSS2CBuyFurnitureRe = gsCmd as UEGSS2CBuyFurnitureRe;
		if (uEGSS2CBuyFurnitureRe != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgBuyFurniture(uEGSS2CBuyFurnitureRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_PUT_FURNITURE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CPutFurnitureRe uEGSS2CPutFurnitureRe = gsCmd as UEGSS2CPutFurnitureRe;
		if (uEGSS2CPutFurnitureRe != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgPutFurniture(uEGSS2CPutFurnitureRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_GET_MAID_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHomeGetMaidRe uEGSS2CHomeGetMaidRe = gsCmd as UEGSS2CHomeGetMaidRe;
		if (uEGSS2CHomeGetMaidRe != null)
		{
			UEHomeMaidMan homeMaidMan = UEGlobal.GetHomeMaidMan();
			if (homeMaidMan != null)
			{
				homeMaidMan.OnMsgHomeGetMaidRe(uEGSS2CHomeGetMaidRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_ACTIVE_MAID_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHomeActiveMaidRe uEGSS2CHomeActiveMaidRe = gsCmd as UEGSS2CHomeActiveMaidRe;
		if (uEGSS2CHomeActiveMaidRe != null)
		{
			UEHomeMaidMan homeMaidMan = UEGlobal.GetHomeMaidMan();
			if (homeMaidMan != null)
			{
				homeMaidMan.OnMsgHomeActiveMaidRe(uEGSS2CHomeActiveMaidRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_INTERACTION_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHomeInteractionRe uEGSS2CHomeInteractionRe = gsCmd as UEGSS2CHomeInteractionRe;
		if (uEGSS2CHomeInteractionRe != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgStarInteractionAction(uEGSS2CHomeInteractionRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_INTERACTION_END_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHomeInteractionEndRe uEGSS2CHomeInteractionEndRe = gsCmd as UEGSS2CHomeInteractionEndRe;
		if (uEGSS2CHomeInteractionEndRe != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgEndInteractionAction(uEGSS2CHomeInteractionEndRe);
			}
		}
		return 0;
	}

	public static int On_GSCmd_SYCN_FURNITURE_RE(UEGSCmd gsCmd)
	{
		UEGSS2CSyncFurnitureInfo uEGSS2CSyncFurnitureInfo = gsCmd as UEGSS2CSyncFurnitureInfo;
		if (uEGSS2CSyncFurnitureInfo != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgSyncFurnitureInfo(uEGSS2CSyncFurnitureInfo);
			}
		}
		return 0;
	}

	public static int On_GSCmd_Home_Get_House_Info_Re(UEGSCmd gscmd)
	{
		UEGSS2CHomeGetHouseInfoRE uEGSS2CHomeGetHouseInfoRE = gscmd as UEGSS2CHomeGetHouseInfoRE;
		if (uEGSS2CHomeGetHouseInfoRE == null)
		{
			return 0;
		}
		DlgHomeAuctionFilter dialog = UIManager.Instance.GetDialog<DlgHomeAuctionFilter>();
		if (dialog != null)
		{
			dialog.UpdateHouseInfo(uEGSS2CHomeGetHouseInfoRE);
		}
		DlgHomeNew dialog2 = UIManager.Instance.GetDialog<DlgHomeNew>();
		if (dialog2 != null)
		{
			dialog2.OnHouseInfoReceive(uEGSS2CHomeGetHouseInfoRE);
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && homelandMan.IsHostTryingToBiddingAnyHouse())
		{
			UEHomeLandMan.HostHouseInfo onBidHouseInfo = homelandMan.GetOnBidHouseInfo();
			if (onBidHouseInfo != null)
			{
				DATA_TYPE dt;
				HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)onBidHouseInfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
				if (hOME_CONFIG != null && onBidHouseInfo.world_id == uEGSS2CHomeGetHouseInfoRE.info.world_id && hOME_CONFIG.house_id == uEGSS2CHomeGetHouseInfoRE.info.house_id)
				{
					int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
					int num = itemNum;
					if (uEGSS2CHomeGetHouseInfoRE.info.house_state == 0)
					{
						if (num < hOME_CONFIG.auction_base_price)
						{
							UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_PRICE_LOWWERLIMIT2"), string.Empty, UEHomeLandMan.GoToHomeCashWelfarePage);
							return 0;
						}
						DlgHomeAuctionBuy dlgHomeAuctionBuy = UIManager.Instance.OpenDialog<DlgHomeAuctionBuy>();
						if (dlgHomeAuctionBuy != null)
						{
							dlgHomeAuctionBuy.SetInfo(hOME_CONFIG, uEGSS2CHomeGetHouseInfoRE.info.world_id);
							dlgHomeAuctionBuy.SetPrice(hOME_CONFIG.auction_base_price);
						}
					}
					else if (uEGSS2CHomeGetHouseInfoRE.info.house_state == 1)
					{
						if (num < uEGSS2CHomeGetHouseInfoRE.info.price)
						{
							UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_PRICE_LOWWERLIMIT2"), string.Empty, UEHomeLandMan.GoToHomeCashWelfarePage);
							return 0;
						}
						if (num >= uEGSS2CHomeGetHouseInfoRE.info.price && num < (int)Mathf.Round((float)uEGSS2CHomeGetHouseInfoRE.info.price * 1.1f))
						{
							UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_PRICE_LOWWERLIMIT3"), string.Empty, UEHomeLandMan.GoToHomeCashWelfarePage);
							return 0;
						}
						DlgHomeAuctionBuy dlgHomeAuctionBuy2 = UIManager.Instance.OpenDialog<DlgHomeAuctionBuy>();
						if (dlgHomeAuctionBuy2 != null)
						{
							dlgHomeAuctionBuy2.SetInfo(hOME_CONFIG, uEGSS2CHomeGetHouseInfoRE.info.world_id);
							dlgHomeAuctionBuy2.SetPrice((int)Mathf.Round((float)uEGSS2CHomeGetHouseInfoRE.info.price * 1.1f));
						}
					}
					else if (uEGSS2CHomeGetHouseInfoRE.info.house_state == 2)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("HOME_SOLD_OUT"));
					}
					else if (uEGSS2CHomeGetHouseInfoRE.info.house_state == 3)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CLOSE"));
					}
				}
			}
			homelandMan.ClearOnBidHouseInfo();
		}
		return 0;
	}

	public static int On_GsCmd_Get_All_House_Info_Re(UEGSCmd gscmd)
	{
		UEGSS2CHomeGetAllHouseInfoRe uEGSS2CHomeGetAllHouseInfoRe = gscmd as UEGSS2CHomeGetAllHouseInfoRe;
		if (uEGSS2CHomeGetAllHouseInfoRe != null)
		{
			DlgHomeAuctionFilter dialog = UIManager.Instance.GetDialog<DlgHomeAuctionFilter>();
			if (dialog != null)
			{
				dialog.SetHomeAllHouseData(uEGSS2CHomeGetAllHouseInfoRe);
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_Cancel_Bid_Re(UEGSCmd gscmd)
	{
		UEGSS2CHomeCancelBidRe uEGSS2CHomeCancelBidRe = gscmd as UEGSS2CHomeCancelBidRe;
		if (uEGSS2CHomeCancelBidRe != null)
		{
			if (uEGSS2CHomeCancelBidRe.result == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANCEL_SUCCESS"));
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANCEL_FAIL"));
			}
			UEC2SCmd.GetHouseInfo(uEGSS2CHomeCancelBidRe.world_id, uEGSS2CHomeCancelBidRe.house_id);
		}
		return 0;
	}

	public static int On_GSCmd_BEGIN_DECORATION_RE(UEGSCmd gsCmd)
	{
		UEGSS2CHomeBeginDecorationRe uEGSS2CHomeBeginDecorationRe = gsCmd as UEGSS2CHomeBeginDecorationRe;
		if (uEGSS2CHomeBeginDecorationRe != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.OnMsgBeginDecoratuin(uEGSS2CHomeBeginDecorationRe);
			}
		}
		return 0;
	}

	public static int On_GsCmd_Host_Home_Sync(UEGSCmd gsCmd)
	{
		UEGSS2CHostHomeInfoSync uEGSS2CHostHomeInfoSync = gsCmd as UEGSS2CHostHomeInfoSync;
		if (uEGSS2CHostHomeInfoSync != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.houseInfoList != null)
			{
				homelandMan.SyncHostHomeInfo(uEGSS2CHostHomeInfoSync);
			}
			DlgHomeInfo dialog = UIManager.Instance.GetDialog<DlgHomeInfo>();
			if (dialog != null)
			{
				dialog.UpdateHostHomeInfo();
			}
			DlgHomeAuctionFilterBuy dialog2 = UIManager.Instance.GetDialog<DlgHomeAuctionFilterBuy>();
			if (dialog2 != null)
			{
				dialog2.ReFresh();
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_Inventory_Query_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeInvertoryQueryRe uEGSS2CHomeInvertoryQueryRe = gsCmd as UEGSS2CHomeInvertoryQueryRe;
		if (uEGSS2CHomeInvertoryQueryRe != null)
		{
			DlgHomeAuctionFilterBuy dialog = UIManager.Instance.GetDialog<DlgHomeAuctionFilterBuy>();
			if (dialog != null)
			{
				dialog.SetHomeAllHouseData(uEGSS2CHomeInvertoryQueryRe);
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_Normal_House_Buy_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeNormalHouseBuyRe uEGSS2CHomeNormalHouseBuyRe = gsCmd as UEGSS2CHomeNormalHouseBuyRe;
		if (uEGSS2CHomeNormalHouseBuyRe != null)
		{
			if (uEGSS2CHomeNormalHouseBuyRe.result == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_BUY_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
				UEC2SCmd.HomeInventoryQuery();
				DlgHomeInfo dialog = UIManager.Instance.GetDialog<DlgHomeInfo>();
				if (dialog != null)
				{
					dialog.UpdateHostHomeInfo();
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_BUY_FAIL"));
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_Release_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeReleaseRe uEGSS2CHomeReleaseRe = gsCmd as UEGSS2CHomeReleaseRe;
		if (uEGSS2CHomeReleaseRe != null)
		{
			if (uEGSS2CHomeReleaseRe.releaseType == 0)
			{
				if (uEGSS2CHomeReleaseRe.result == 0)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANCEL_SUCCESS"));
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANCEL_FAIL"));
				}
			}
			else if (uEGSS2CHomeReleaseRe.releaseType == 1)
			{
				if (uEGSS2CHomeReleaseRe.result == 0)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_GIVEUP_CANCEL_SUCCESS"));
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_GIVEUP_CANCEL_FAIL"));
				}
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_MainTain_ChangeMoney_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeMainTainChangeMoneyRe uEGSS2CHomeMainTainChangeMoneyRe = gsCmd as UEGSS2CHomeMainTainChangeMoneyRe;
		if (uEGSS2CHomeMainTainChangeMoneyRe != null)
		{
			DlgHomeInfo dialog = UIManager.Instance.GetDialog<DlgHomeInfo>();
			if (dialog != null && uEGSS2CHomeMainTainChangeMoneyRe.result)
			{
				dialog.OnMainTainChangeMoneyRe(uEGSS2CHomeMainTainChangeMoneyRe);
			}
			else if (dialog != null && !uEGSS2CHomeMainTainChangeMoneyRe.result)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_MAINTAIN_SAVE_FAIL"));
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_Indoor_Update_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeIndoorUpdateRe uEGSS2CHomeIndoorUpdateRe = gsCmd as UEGSS2CHomeIndoorUpdateRe;
		if (uEGSS2CHomeIndoorUpdateRe != null)
		{
			if (uEGSS2CHomeIndoorUpdateRe.result == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_UPDATE_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_UPDATE_FAIl"));
			}
		}
		return 0;
	}

	public static int On_GsCmd_LandMark_Active_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeLandMarkActiveRe uEGSS2CHomeLandMarkActiveRe = gsCmd as UEGSS2CHomeLandMarkActiveRe;
		if (uEGSS2CHomeLandMarkActiveRe != null)
		{
			if (uEGSS2CHomeLandMarkActiveRe.result == 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_ACTIVE_SUCCESS"));
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_ACTIVE_FAIL"));
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_Vistor_Gather_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeVistorGatherResult uEGSS2CHomeVistorGatherResult = gsCmd as UEGSS2CHomeVistorGatherResult;
		if (uEGSS2CHomeVistorGatherResult != null)
		{
			DlgHomeBoardReward dlgHomeBoardReward = UEGlobal.GetUIMan().OpenDialog<DlgHomeBoardReward>();
			if (dlgHomeBoardReward != null)
			{
				dlgHomeBoardReward.Init(uEGSS2CHomeVistorGatherResult);
			}
		}
		return 0;
	}

	public static int On_GsCmd_Home_Owner_Obtain_Re(UEGSCmd gsCmd)
	{
		UEGSS2CHomeOwnerObtainResult uEGSS2CHomeOwnerObtainResult = gsCmd as UEGSS2CHomeOwnerObtainResult;
		if (uEGSS2CHomeOwnerObtainResult != null)
		{
		}
		return 0;
	}

	public static void RegistGSCmdHomeLand(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(291, On_GSCmd_HOUSE_INFOS);
			handler.RegisterCmdHandler(292, On_GSCmd_HOME_AUCTION_RE);
			handler.RegisterCmdHandler(297, On_GSCmd_BUY_FURNITURE_RE);
			handler.RegisterCmdHandler(298, On_GSCmd_PUT_FURNITURE_RE);
			handler.RegisterCmdHandler(299, On_GSCmd_SYCN_FURNITURE_RE);
			handler.RegisterCmdHandler(303, On_GSCmd_Home_Get_House_Info_Re);
			handler.RegisterCmdHandler(304, On_GsCmd_Get_All_House_Info_Re);
			handler.RegisterCmdHandler(305, On_GSCmd_BEGIN_DECORATION_RE);
			handler.RegisterCmdHandler(306, On_GsCmd_Home_Cancel_Bid_Re);
			handler.RegisterCmdHandler(307, On_GsCmd_Host_Home_Sync);
			handler.RegisterCmdHandler(309, On_GsCmd_Home_Normal_House_Buy_Re);
			handler.RegisterCmdHandler(308, On_GsCmd_Home_Inventory_Query_Re);
			handler.RegisterCmdHandler(310, On_GsCmd_Home_Release_Re);
			handler.RegisterCmdHandler(311, On_GSCmd_GET_MAID_RE);
			handler.RegisterCmdHandler(312, On_GSCmd_ACTIVE_MAID_RE);
			handler.RegisterCmdHandler(313, On_GSCmd_INTERACTION_RE);
			handler.RegisterCmdHandler(314, On_GsCmd_Home_MainTain_ChangeMoney_Re);
			handler.RegisterCmdHandler(315, On_GSCmd_INTERACTION_END_RE);
			handler.RegisterCmdHandler(321, On_GsCmd_Home_Indoor_Update_Re);
			handler.RegisterCmdHandler(322, On_GsCmd_LandMark_Active_Re);
			handler.RegisterCmdHandler(325, On_GsCmd_Home_Vistor_Gather_Re);
			handler.RegisterCmdHandler(326, On_GsCmd_Home_Owner_Obtain_Re);
			handler.RegisterCmdHandler(328, On_GsCmd_Furniture_Upgrade_Re);
		}
	}
}
