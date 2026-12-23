using System.Collections.Generic;
using GNET;
using UEEngine;
using UnityEngine;

public class UEHomeLandMan
{
	public class Furniture_Info
	{
		public int index;

		public int dir;

		public int cellX;

		public int cellZ;

		public int statu;

		public int tid;

		public int previewId;

		public bool isRefined;

		public REFINE_ADDON_CONFIG refineConfig;

		public short addOnTid;

		public float ratio;

		public void SetDataFromCmd(UEGSS2CSyncFurnitureInfo.Furniture_Info_GS gsInfo)
		{
			if (gsInfo != null)
			{
				index = gsInfo.index;
				dir = gsInfo.dir;
				cellX = gsInfo.cellX;
				cellZ = gsInfo.cellZ;
				statu = gsInfo.statu;
				tid = gsInfo.tid;
				UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo furniture_Info_GS_AddPreViewInfo = gsInfo as UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo;
				if (furniture_Info_GS_AddPreViewInfo != null)
				{
					previewId = furniture_Info_GS_AddPreViewInfo.previewId;
				}
			}
		}
	}

	public class HostHouseInfo
	{
		public int world_id;

		public int house_id;

		public int tid;

		public int house_state;

		public int time;

		public float livability;

		public int maintainstate;

		public int house_tid;

		public bool ishavemaid;

		public bool is_have_gift;

		public int comfortLevel;
	}

	private HostHouseInfo hostHouseInfo = new HostHouseInfo();

	private HostHouseInfo onBid_houseinfo = new HostHouseInfo();

	public const float BidCoef = 1.1f;

	public long homeCash;

	public uint CurrentLandMarkTid;

	public uint CurrentHouseTid;

	public long CurrentHouseOwnerId;

	public int CurrentHouseOwnerGender;

	public string CurrentHouseOwnerName;

	private List<FurnitureInitInfo> normalAddLst = new List<FurnitureInitInfo>();

	private List<FurnitureInitInfo> raiseTypeLst = new List<FurnitureInitInfo>();

	public List<Furniture_Info> Furnitures = new List<Furniture_Info>();

	public List<UEGSS2CSyncHouseInfo.house_info> houseInfoList = new List<UEGSS2CSyncHouseInfo.house_info>();

	public UEHomeInstanceConf homeInstanceInfo;

	private UECounter mCount = new UECounter();

	private bool isMaidInit;

	private bool isFurnitureAllInit;

	private bool beginWelcom;

	private UECounter mWelcomDelayCount = new UECounter();

	private bool closeLoading;

	private List<UEGSS2CHomeInteractionRe> OnInitInteractionList = new List<UEGSS2CHomeInteractionRe>();

	private List<int> openHomeWorldIds = new List<int>();

	public bool Init()
	{
		mCount.period = 500u;
		mCount.Reset();
		mWelcomDelayCount.period = 1000u;
		mWelcomDelayCount.Reset();
		ClearOnBidHouseInfo();
		if (hostHouseInfo == null)
		{
			hostHouseInfo = new HostHouseInfo();
			hostHouseInfo.house_state = -1;
		}
		if (onBid_houseinfo == null)
		{
			onBid_houseinfo = new HostHouseInfo();
			onBid_houseinfo.house_state = -1;
		}
		if (UEXmlConfigMan.GetInstance() != null)
		{
			homeInstanceInfo = UEXmlConfigMan.GetInstance().GetConfig<UEHomeInstanceConf>(UEXmlConfigMan.ConfigType.HomeInstanceConf);
			return true;
		}
		return false;
	}

	public UEHomeInstanceConf.HouseInfo GetCurrentHouseXML()
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			INDOOR_CONFIG iNDOOR_CONFIG = dataMan.GetData(CurrentHouseTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
			if (iNDOOR_CONFIG != null)
			{
				return GetHouseXMLInfoByType(iNDOOR_CONFIG.home_type);
			}
		}
		return null;
	}

	private UEHomeInstanceConf.HouseInfo GetHouseXMLInfoByType(int type)
	{
		if (homeInstanceInfo != null)
		{
			for (int i = 0; i < homeInstanceInfo.houseInfo.Count; i++)
			{
				if (homeInstanceInfo.houseInfo[i].type == type)
				{
					return homeInstanceInfo.houseInfo[i];
				}
			}
		}
		return null;
	}

	public void GoInHouse(bool b, object obj)
	{
		if (b)
		{
			UEGSS2CSyncHouseInfo.house_info house_info = (UEGSS2CSyncHouseInfo.house_info)obj;
			if (house_info != null)
			{
				UEC2SCmd.EnterHome(house_info.owner_id);
			}
		}
	}

	public UEGSS2CSyncHouseInfo.house_info GetHouseInfo(int houseIndex)
	{
		for (int i = 0; i < houseInfoList.Count; i++)
		{
			if (houseInfoList[i].house_id == houseIndex)
			{
				return houseInfoList[i];
			}
		}
		return null;
	}

	public void NavToHome(uint HomeTid, int instanceId)
	{
		UEHomeLandObjMan homeLandObjMan = UEGlobal.GetHomeLandObjMan();
		if (homeLandObjMan != null)
		{
			Vector3 homeLandObjPos = homeLandObjMan.GetHomeLandObjPos(HomeTid, UEHomeLandObjType.Just_For_Pathfinding);
			UEGlobal.GetHostPlayer().NavToPos(homeLandObjPos, instanceId, null, true);
		}
	}

	public void OnMsgBeginDecoratuin(UEGSS2CHomeBeginDecorationRe cmd)
	{
		if (cmd.result == 0)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgHomeDecoration>();
			UEGlobal.GetUIMan().OpenDialog<DlgJoystick>();
			if (UEGlobal.GetCamCtrlMan() != null)
			{
				UEGlobal.GetCamCtrlMan().SetCurCamCtrl(UECameraCtrl.CTRL_TYPE.HOME, true);
				UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome().Init();
			}
			EasyTouch.SetCustomPickHandler(UEHomeCellMan.PickCurSelectedFurniture);
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.FSM != null)
			{
				hostPlayer.ShowHead(false);
				hostPlayer.FSM.StopAutoMove(true);
			}
		}
		else if (cmd.result == 1 && CurrentHouseOwnerId == UEGlobal.GetHostPlayerID())
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_DECORATION_KICK_OTHER"), string.Empty, CallbackKick);
		}
	}

	public void CallbackKick(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.HomeKickOut();
		}
	}

	public void OnMsgHouseInfo(UEGSS2CSyncHouseInfo.house_info houseInfo)
	{
		bool flag = false;
		for (int i = 0; i < houseInfoList.Count; i++)
		{
			if (houseInfoList[i].house_id == houseInfo.house_id)
			{
				flag = true;
				houseInfoList[i].owner_id = houseInfo.owner_id;
				houseInfoList[i].owner_name = houseInfo.owner_name;
				houseInfoList[i].statu = houseInfo.statu;
				houseInfoList[i].vip_level = houseInfo.vip_level;
			}
		}
		if (!flag)
		{
			houseInfoList.Add(houseInfo);
		}
	}

	public void SetLightShader()
	{
		if (UEGlobal.GetHomelandMan() == null || UEGlobal.GetHomelandMan().GetCurrentHouseXML() == null)
		{
			return;
		}
		Vector3 lightPosXYZ = UEGlobal.GetHomelandMan().GetCurrentHouseXML().LightPosXYZ;
		Vector4 value = new Vector4(lightPosXYZ.x, lightPosXYZ.y, lightPosXYZ.z, 1f);
		Shader.SetGlobalVector("_LightPostion0", value);
		lightPosXYZ = UEGlobal.GetHomelandMan().GetCurrentHouseXML().FirePlacePosXYZ;
		value = new Vector4(lightPosXYZ.x, lightPosXYZ.y, lightPosXYZ.z, 1f);
		Shader.SetGlobalVector("_LightPostion1", value);
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan != null && furnitureMan.masterWorld != null)
		{
			int instanceID = furnitureMan.masterWorld.InstanceID;
			InstanceInfo instanceInfo = UEGlobal.GetInstanceInfo(instanceID);
			if (instanceInfo != null && instanceInfo.shadowEnable)
			{
				lightPosXYZ = (new Quaternion
				{
					eulerAngles = new Vector3(instanceInfo.shadowRotationX, instanceInfo.shadowRotationY, 0f)
				} * Vector3.forward).normalized;
				Shader.SetGlobalVector("_DirLight", lightPosXYZ);
			}
		}
	}

	public void AddNewFurniture(UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo[] infos, bool isCurrentBuy)
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (furnitureMan == null || homeCellMan == null)
		{
			return;
		}
		List<FurnitureInitInfo> list = new List<FurnitureInitInfo>();
		foreach (UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo furniture_Info_GS_AddPreViewInfo in infos)
		{
			Furniture_Info furniture_Info = new Furniture_Info();
			furniture_Info.SetDataFromCmd(furniture_Info_GS_AddPreViewInfo);
			Furnitures.Add(furniture_Info);
			DataMan dataMan = UEGlobal.GetDataMan();
			if (dataMan == null)
			{
				continue;
			}
			DATA_TYPE dt;
			FURNITURE_CONFIG fURNITURE_CONFIG = dataMan.GetData((uint)furniture_Info_GS_AddPreViewInfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
			if (fURNITURE_CONFIG == null)
			{
				continue;
			}
			if (furniture_Info_GS_AddPreViewInfo.statu == 0)
			{
				if (isCurrentBuy)
				{
					if (fURNITURE_CONFIG.buy_type == 3)
					{
						UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_COMPOSE_OK_IN_WAREHOUSE"), fURNITURE_CONFIG.name), DlgTipMan.MessageType.SUCCES);
						DlgHomeShoppingCart dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeShoppingCart>();
						if (dialog != null)
						{
							dialog.PlayTweenByMid(furniture_Info_GS_AddPreViewInfo.previewId);
						}
					}
					else
					{
						UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_BUY_OK_IN_WAREHOUSE"), fURNITURE_CONFIG.name));
					}
				}
				furnitureMan.DeleteFurnitureByIndex(furniture_Info_GS_AddPreViewInfo.index);
				furnitureMan.DeleteFurnitureByIndex(furniture_Info_GS_AddPreViewInfo.previewId);
				continue;
			}
			FurnitureInitInfo furnitureInitInfo = new FurnitureInitInfo();
			furnitureInitInfo.dirType = furniture_Info_GS_AddPreViewInfo.dir;
			furnitureInitInfo.mid = furniture_Info_GS_AddPreViewInfo.index;
			furnitureInitInfo.cellX = furniture_Info_GS_AddPreViewInfo.cellX;
			furnitureInitInfo.cellZ = furniture_Info_GS_AddPreViewInfo.cellZ;
			furnitureInitInfo.tid = (uint)furniture_Info_GS_AddPreViewInfo.tid;
			furnitureInitInfo.isLoadingInit = !isCurrentBuy;
			if (isCurrentBuy)
			{
				if (fURNITURE_CONFIG.buy_type == 3)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_COMPOSE_SUCCESS"), DlgTipMan.MessageType.SUCCES);
					DlgHomeShoppingCart dialog2 = UEGlobal.GetUIMan().GetDialog<DlgHomeShoppingCart>();
					if (dialog2 != null)
					{
						dialog2.PlayTweenByMid(furniture_Info_GS_AddPreViewInfo.previewId);
					}
					else
					{
						DlgHomeDecoration dialog3 = UEGlobal.GetUIMan().GetDialog<DlgHomeDecoration>();
						if (dialog3 != null)
						{
							dialog3.PlayComposeAnim();
						}
					}
				}
				furnitureMan.DeleteFurnitureByIndex(furniture_Info_GS_AddPreViewInfo.previewId);
				if (fURNITURE_CONFIG.put_type == 1 || fURNITURE_CONFIG.put_type == 2)
				{
					list.Add(furnitureInitInfo);
					continue;
				}
				furnitureMan.AddBuyFurniture(furnitureInitInfo, true);
				homeCellMan.SelectFurnitureForUI(furniture_Info_GS_AddPreViewInfo.index);
			}
			else if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.SingleFixed)
			{
				furnitureMan.AddBuyFurniture(furnitureInitInfo, true);
			}
			else if (fURNITURE_CONFIG.put_type == 1 || fURNITURE_CONFIG.put_type == 2)
			{
				raiseTypeLst.Add(furnitureInitInfo);
			}
			else
			{
				normalAddLst.Add(furnitureInitInfo);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			furnitureMan.AddBuyFurniture(list[j], true);
			homeCellMan.SelectFurnitureForUI(list[j].mid);
		}
		for (int k = 0; k < normalAddLst.Count; k++)
		{
			furnitureMan.AddBuyFurniture(normalAddLst[k], true);
		}
		normalAddLst.Clear();
		for (int l = 0; l < raiseTypeLst.Count; l++)
		{
			furnitureMan.AddBuyFurniture(raiseTypeLst[l], true);
		}
		raiseTypeLst.Clear();
	}

	public void OnMsgSyncFurnitureInfo(UEGSS2CSyncFurnitureInfo cmd)
	{
		CurrentHouseOwnerId = cmd.owner_id;
		CurrentLandMarkTid = (uint)cmd.landmark_tid;
		CurrentHouseTid = (uint)cmd.home_tid;
		CurrentHouseOwnerGender = cmd.gender;
		CurrentHouseOwnerName = cmd.owner_name;
		Furnitures.Clear();
		if (UEGlobal.GetHomeCellMan() != null)
		{
			UEGlobal.GetHomeCellMan().InitHouseBaseCell();
		}
		SetLightShader();
		AddNewFurniture(cmd.infos, false);
		UEHomeMaidMan homeMaidMan = UEGlobal.GetHomeMaidMan();
		if (homeMaidMan != null)
		{
			homeMaidMan.unlockMaid.Clear();
			if (cmd.maids != null)
			{
				for (int i = 0; i < cmd.maid_size; i++)
				{
					if (cmd.maids[i] != null && cmd.maids[i].tid > 0)
					{
						homeMaidMan.AddMaid((uint)cmd.maids[i].tid);
					}
				}
			}
			if (cmd._active.tid > 0)
			{
				homeMaidMan.ActiveMaid(cmd._active.index, (uint)cmd._active.tid);
			}
		}
		UEHomeSuitMan homeSuitMan = UEGlobal.GetHomeSuitMan();
		if (homeSuitMan != null)
		{
			homeSuitMan.ResetSetSuitList();
			homeSuitMan.SetSuitListWithAllFurnitureInUse();
		}
	}

	public void OnMsgBuyFurniture(UEGSS2CBuyFurnitureRe cmd)
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan != null)
		{
			if (cmd.buyType == 1)
			{
				furnitureMan.DelayFurniturePutOut();
				AddNewFurniture(cmd.infos, true);
				furnitureMan.DelayFurniturePutIn();
				DlgHomeShoppingCart dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeShoppingCart>();
				if (dialog != null)
				{
					dialog.Refresh();
				}
			}
			else if (cmd.buyType == 0)
			{
				List<int> list = new List<int>();
				if (cmd.infos != null && cmd.infos.Length > 0)
				{
					UEHomeFurnitureNormal uEHomeFurnitureNormal = furnitureMan.GetFurnitureObj(cmd.infos[0].previewId) as UEHomeFurnitureNormal;
					if (uEHomeFurnitureNormal != null && uEHomeFurnitureNormal.FurnitureMask == 1 && uEHomeFurnitureNormal.allowRaise)
					{
						list = uEHomeFurnitureNormal.GetFurnitureInCell(CellSpecialFurnitureType.RAISE);
					}
					furnitureMan.DelayFurniturePutOutByList(list);
					AddNewFurniture(cmd.infos, true);
					furnitureMan.DelayFurniturePutInByList(list);
					for (int i = 0; i < list.Count; i++)
					{
						furnitureMan.RemoveInDelayDeleteList(list[i]);
					}
				}
			}
		}
		UEHomeSuitMan homeSuitMan = UEGlobal.GetHomeSuitMan();
		if (homeSuitMan != null)
		{
			homeSuitMan.SetSuitListWithAllFurnitureInUse();
		}
	}

	public void OnMsgUpgradeFurniture(UEGSS2CFurnitureUpgradeRe cmd)
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan != null)
		{
			if (furnitureMan.isSingleFixedFurniture((uint)cmd.info.tid))
			{
				UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo[] infos = new UEGSS2CSyncFurnitureInfo.Furniture_Info_GS_AddPreViewInfo[1] { cmd.info };
				AddNewFurniture(infos, true);
			}
			DeleteFurnitureData(cmd.deleteId);
			DlgHomeFurnitureStore dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeFurnitureStore>();
			if (dialog != null && dialog.typeView != null)
			{
				int curSelectlIndex = dialog.typeView.CurSelectlIndex;
				dialog.Init();
				dialog.typeView.SelectCell(curSelectlIndex);
			}
		}
		UEHomeSuitMan homeSuitMan = UEGlobal.GetHomeSuitMan();
		if (homeSuitMan != null)
		{
			homeSuitMan.SetSuitListWithAllFurnitureInUse();
		}
	}

	public void OnMsgPutFurniture(UEGSS2CPutFurnitureRe cmd)
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		for (int i = 0; i < cmd.infos.Length; i++)
		{
			UEGSS2CSyncFurnitureInfo.Furniture_Info_GS furniture_Info_GS = cmd.infos[i];
			if (homeCellMan == null || furnitureMan == null || furniture_Info_GS == null || furniture_Info_GS.tid < 0)
			{
				continue;
			}
			if (furniture_Info_GS.statu == 0)
			{
				if (!furnitureMan.isSingleFixedFurniture((uint)furniture_Info_GS.tid) && UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
				{
					furnitureMan.DeleteFurnitureByIndex(furniture_Info_GS.index);
					UEGlobal.GetHomeCellMan().ResetCurrentSelectFurnitureCellPos();
				}
			}
			else
			{
				FurnitureInitInfo furnitureInitInfo = new FurnitureInitInfo();
				furnitureInitInfo.dirType = furniture_Info_GS.dir;
				furnitureInitInfo.mid = furniture_Info_GS.index;
				furnitureInitInfo.cellX = furniture_Info_GS.cellX;
				furnitureInitInfo.cellZ = furniture_Info_GS.cellZ;
				furnitureInitInfo.tid = (uint)furniture_Info_GS.tid;
				if (furnitureMan.isSingleFixedFurniture(furnitureInitInfo.tid))
				{
					furnitureMan.AddBuyFurniture(furnitureInitInfo);
					homeCellMan.SelectFurnitureInDecorate(furnitureInitInfo.mid);
				}
				else
				{
					furnitureMan.SetFurniturePos(furnitureInitInfo);
				}
			}
			for (int j = 0; j < Furnitures.Count; j++)
			{
				if (Furnitures[j].index == furniture_Info_GS.index)
				{
					Furnitures[j].SetDataFromCmd(furniture_Info_GS);
				}
			}
		}
		UEHomeSuitMan homeSuitMan = UEGlobal.GetHomeSuitMan();
		if (homeSuitMan != null)
		{
			homeSuitMan.SetSuitListWithAllFurnitureInUse();
		}
	}

	public void PutFurnitureData(int Mid, bool putIn)
	{
		for (int i = 0; i < Furnitures.Count; i++)
		{
			if (Furnitures[i].index == Mid)
			{
				Furnitures[i].statu = (putIn ? 1 : 0);
			}
		}
	}

	public void DeleteFurnitureData(int Mid)
	{
		for (int i = 0; i < Furnitures.Count; i++)
		{
			if (Furnitures[i].index == Mid)
			{
				Furnitures.RemoveAt(i);
			}
		}
	}

	public void OnMsgStarInteractionAction(UEGSS2CHomeInteractionRe cmd)
	{
		bool flag = false;
		DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
		if (dialog != null && dialog.IsShow())
		{
			flag = true;
		}
		if (cmd.isEnter || flag)
		{
			cmd.isEnter = true;
			OnInitInteractionList.Add(cmd);
		}
		else
		{
			StarInteraction(cmd.furniture_index, cmd.interaction_index, cmd.roleId, cmd.isEnter);
		}
	}

	public void StarInteraction(int furnitureIndex, int interactIndex, long playerID, bool isEnter)
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan == null)
		{
			return;
		}
		UEHomeFurnitureObjBase furnitureObj = furnitureMan.GetFurnitureObj(furnitureIndex);
		if (furnitureObj == null || furnitureObj.InteractOperate == null)
		{
			return;
		}
		furnitureObj.InteractOperate.isEventActive = false;
		UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = furnitureObj.InteractOperate.GetFurnitureHang(interactIndex) as UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT;
		if (fURNITTURE_HANG_POINT_INTERACT != null)
		{
			fURNITTURE_HANG_POINT_INTERACT.isUsingPlayerId = playerID;
		}
		UEPlayer player = UEGlobal.GetPlayer(playerID);
		if (player == null || player.furnitureInteract == null)
		{
			return;
		}
		player.furnitureInteract.furnitureId = furnitureIndex;
		player.furnitureInteract.hangInteractId = interactIndex;
		if (player.IsHostPlayer())
		{
			UEHostPlayer uEHostPlayer = player as UEHostPlayer;
			if (uEHostPlayer != null && uEHostPlayer.FSM != null)
			{
				uEHostPlayer.FSM.OnEvent(EVENT_ID.EVENT_FURNITURE_INTERACTION);
				UEHostStateFunritureInteraction curStateAs_FunritureInteraction = uEHostPlayer.FSM.GetCurStateAs_FunritureInteraction();
				if (curStateAs_FunritureInteraction != null)
				{
					curStateAs_FunritureInteraction.RoteToInteract(furnitureObj, isEnter);
				}
			}
		}
		else
		{
			UEElsePlayer uEElsePlayer = player as UEElsePlayer;
			if (uEElsePlayer != null && uEElsePlayer.FSM != null)
			{
				uEElsePlayer.FSM.OnEvent(EVENT_ID.EVENT_FURNITURE_INTERACTION);
				UEElsePlayerStateFunritureInteraction curStateAs_FunritureInteraction2 = uEElsePlayer.FSM.GetCurStateAs_FunritureInteraction();
				if (curStateAs_FunritureInteraction2 != null)
				{
					curStateAs_FunritureInteraction2.RoteToInteract(furnitureObj, isEnter);
				}
			}
		}
		UEMaidObjMan maidObjMan = UEGlobal.GetMaidObjMan();
		if (maidObjMan == null)
		{
		}
	}

	public void OnMsgEndInteractionAction(UEGSS2CHomeInteractionEndRe cmd)
	{
		for (int i = 0; i < OnInitInteractionList.Count; i++)
		{
			UEGSS2CHomeInteractionRe uEGSS2CHomeInteractionRe = OnInitInteractionList[i];
			if (uEGSS2CHomeInteractionRe != null && uEGSS2CHomeInteractionRe.roleId == cmd.roleId && uEGSS2CHomeInteractionRe.furniture_index == cmd.furniture_index && uEGSS2CHomeInteractionRe.interaction_index == cmd.interaction_index)
			{
				OnInitInteractionList.RemoveAt(i);
			}
		}
		EndInteraction(cmd.roleId, cmd.furniture_index, cmd.interaction_index);
	}

	public void EndInteraction(long playerId, int furnitureId, int interactionId)
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEPlayer player = UEGlobal.GetPlayer(playerId);
		if (player == null || player.furnitureInteract == null)
		{
			return;
		}
		if (player.furnitureInteract.furnitureId != furnitureId || player.furnitureInteract.hangInteractId != interactionId)
		{
			UELogMan.LogError("player.furnitureInteract data is not same! server is:" + furnitureId + "_" + interactionId + "client is " + player.furnitureInteract.furnitureId + "_" + player.furnitureInteract.hangInteractId);
			player.furnitureInteract.furnitureId = furnitureId;
			player.furnitureInteract.hangInteractId = interactionId;
		}
		UEHostPlayer uEHostPlayer = player as UEHostPlayer;
		if (uEHostPlayer != null && uEHostPlayer != null && uEHostPlayer.FSM != null)
		{
			uEHostPlayer.FSM.OnEvent(EVENT_ID.EVENT_FURNITURE_INTERACTION);
			UEHostStateFunritureInteraction curStateAs_FunritureInteraction = uEHostPlayer.FSM.GetCurStateAs_FunritureInteraction();
			if (curStateAs_FunritureInteraction != null)
			{
				curStateAs_FunritureInteraction.state = UEHostStateFunritureInteraction.State.END;
			}
		}
		UEElsePlayer uEElsePlayer = player as UEElsePlayer;
		if (uEElsePlayer != null && uEElsePlayer != null && uEElsePlayer.FSM != null)
		{
			uEElsePlayer.FSM.OnEvent(EVENT_ID.EVENT_FURNITURE_INTERACTION);
			UEElsePlayerStateFunritureInteraction curStateAs_FunritureInteraction2 = uEElsePlayer.FSM.GetCurStateAs_FunritureInteraction();
			if (curStateAs_FunritureInteraction2 != null)
			{
				curStateAs_FunritureInteraction2.state = UEElsePlayerStateFunritureInteraction.State.END;
			}
		}
	}

	public bool isAnyOneCanCompose()
	{
		Dictionary<int, Dictionary<int, List<uint>>> shopList = GetShopList(false);
		Dictionary<int, Dictionary<int, List<uint>>>.Enumerator enumerator = shopList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value == null)
			{
				continue;
			}
			Dictionary<int, List<uint>> value = enumerator.Current.Value;
			Dictionary<int, List<uint>>.Enumerator enumerator2 = value.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				if (enumerator2.Current.Value == null)
				{
					continue;
				}
				List<uint> value2 = enumerator2.Current.Value;
				for (int i = 0; i < value2.Count; i++)
				{
					if (UEGlobal.GetHomeFunitureUpgradeMan() != null && !UEGlobal.GetHomeFunitureUpgradeMan().CanUpgradeBase(value2[i]) && isFurnitureCanCompose(value2[i]))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public Dictionary<int, Dictionary<int, List<uint>>> GetShopList(bool isOnlyOwn)
	{
		return GetShopListSelf(isOnlyOwn);
	}

	public Dictionary<int, Dictionary<int, List<uint>>> GetShopListSelf(bool isOnlyOwn)
	{
		Dictionary<int, Dictionary<int, List<uint>>> dictionary = new Dictionary<int, Dictionary<int, List<uint>>>();
		List<UIDataHomeFurniture> homeFurniture = GetHomeFurniture(isOnlyOwn);
		for (int i = 0; i < homeFurniture.Count; i++)
		{
			Dictionary<int, List<uint>> value;
			dictionary.TryGetValue(homeFurniture[i].SpecialType, out value);
			if (value != null)
			{
				List<uint> value2;
				value.TryGetValue(homeFurniture[i].DetailType, out value2);
				if (value2 != null)
				{
					if (CanAddInDataLst(isOnlyOwn, homeFurniture[i].DataID))
					{
						value2.Add(homeFurniture[i].DataID);
					}
					continue;
				}
				value2 = new List<uint>();
				if (CanAddInDataLst(isOnlyOwn, homeFurniture[i].DataID))
				{
					value2.Add(homeFurniture[i].DataID);
				}
				value.Add(homeFurniture[i].DetailType, value2);
			}
			else
			{
				List<uint> list = new List<uint>();
				if (CanAddInDataLst(isOnlyOwn, homeFurniture[i].DataID))
				{
					list.Add(homeFurniture[i].DataID);
				}
				value = new Dictionary<int, List<uint>>();
				value.Add(homeFurniture[i].DetailType, list);
				dictionary.Add(homeFurniture[i].SpecialType, value);
			}
		}
		return dictionary;
	}

	private bool CanAddInDataLst(bool isOnlyOwn, uint Fid)
	{
		bool flag = false;
		if (isOnlyOwn)
		{
			if (GetFurnitureNumByTid(Fid)[2] > 0)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private List<UIDataHomeFurniture> GetHomeFurniture(bool isOnlyOwn)
	{
		List<UIDataHomeFurniture> list = new List<UIDataHomeFurniture>();
		List<UIDataHomeFurniture> lstHomeFurniture = UIDataUtil.GetLstHomeFurniture();
		for (int i = 0; i < lstHomeFurniture.Count; i++)
		{
			bool flag = false;
			if (lstHomeFurniture[i].isDefault)
			{
				if (isCurrentHouseDefautId(lstHomeFurniture[i].DataID))
				{
					flag = true;
				}
			}
			else if (CanAddInList(lstHomeFurniture[i].DataID, isOnlyOwn))
			{
				flag = true;
			}
			if (flag)
			{
				list.Add(lstHomeFurniture[i]);
			}
		}
		return list;
	}

	private bool isCurrentHouseDefautId(uint tid)
	{
		List<uint> furnitureDefautIds = GetFurnitureDefautIds();
		for (int i = 0; i < furnitureDefautIds.Count; i++)
		{
			if (furnitureDefautIds[i] == tid)
			{
				return true;
			}
		}
		return false;
	}

	private List<uint> GetFurnitureDefautIds()
	{
		List<uint> list = new List<uint>();
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			INDOOR_CONFIG iNDOOR_CONFIG = dataMan.GetData(CurrentHouseTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
			if (iNDOOR_CONFIG != null)
			{
				list.Add((uint)iNDOOR_CONFIG.default_ceiling_tid);
				list.Add((uint)iNDOOR_CONFIG.default_door_tid);
				list.Add((uint)iNDOOR_CONFIG.default_fireplace_tid);
				list.Add((uint)iNDOOR_CONFIG.default_floot_tid);
				list.Add((uint)iNDOOR_CONFIG.default_light_tid);
				list.Add((uint)iNDOOR_CONFIG.default_wall_tid);
				list.Add((uint)iNDOOR_CONFIG.default_window_tid);
			}
		}
		return list;
	}

	private bool CanAddInList(uint Tid, bool isOnlyOwn)
	{
		DATA_TYPE dt;
		FURNITURE_CONFIG fURNITURE_CONFIG = UEGlobal.GetDataMan().GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (fURNITURE_CONFIG != null)
		{
			switch ((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type)
			{
			case UEHomeFurnitureType.NORMAL:
			case UEHomeFurnitureType.MURAL:
			case UEHomeFurnitureType.CARPET:
			case UEHomeFurnitureType.DROPLIGHT:
			case UEHomeFurnitureType.FIREPLACE:
				return true;
			case UEHomeFurnitureType.WALL:
			case UEHomeFurnitureType.CEILING:
			case UEHomeFurnitureType.FLOOR:
			case UEHomeFurnitureType.WINDOW:
			case UEHomeFurnitureType.DOOR:
				if (UEGlobal.GetHomeCellMan() != null && !UEGlobal.GetHomeCellMan().CanPutFurnitureInCurrentHouse(Tid))
				{
					if (isOnlyOwn)
					{
						UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
						if (homeFunitureUpgradeMan != null && homeFunitureUpgradeMan.CanUpgradeBase(Tid))
						{
							return true;
						}
						return false;
					}
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public int[] GetFurnitureNumByTid(uint Tid)
	{
		int[] array = new int[3];
		for (int i = 0; i < Furnitures.Count; i++)
		{
			if (Furnitures[i].tid == Tid)
			{
				array[0]++;
				if (Furnitures[i].statu == 1)
				{
					array[1]++;
				}
				else
				{
					array[2]++;
				}
			}
		}
		return array;
	}

	public int GetFirstUnusedFurniture(uint Tid)
	{
		for (int i = 0; i < Furnitures.Count; i++)
		{
			if (Furnitures[i].tid == Tid && Furnitures[i].statu == 0)
			{
				return Furnitures[i].index;
			}
		}
		return -1;
	}

	public List<int> GetInUseFurnitureMidsByTid(uint Tid)
	{
		List<int> list = new List<int>();
		if (Furnitures != null)
		{
			for (int i = 0; i < Furnitures.Count; i++)
			{
				if (Furnitures[i].tid == Tid && Furnitures[i].statu == 1)
				{
					list.Add(Furnitures[i].index);
				}
			}
		}
		return list;
	}

	public bool IsInHomeInstance()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			return IsHomeInstance(UEGlobal.GetCurWorld().InstanceID);
		}
		return false;
	}

	public bool IsHomeInstance(int instanceId)
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (UEGlobal.GetCurWorld() != null && clientSpecialConf != null && clientSpecialConf.houseInstanceIds != null)
		{
			for (int i = 0; i < clientSpecialConf.houseInstanceIds.Length; i++)
			{
				if (instanceId == clientSpecialConf.houseInstanceIds[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	public void GetFurnitureListCost(List<int> furnitureTids, out int OnlyHomeCoin, out int OnlyCash, out int HomeCoinFirst)
	{
		OnlyHomeCoin = 0;
		OnlyCash = 0;
		HomeCoinFirst = 0;
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureTids == null || furnitureMan == null)
		{
			return;
		}
		int OnlyHomeCoin2 = 0;
		int OnlyCash2 = 0;
		int HomeCoinFirst2 = 0;
		for (int i = 0; i < furnitureTids.Count; i++)
		{
			UEHomeFurnitureObjBase furnitureObj = furnitureMan.GetFurnitureObj(furnitureTids[i]);
			if (furnitureObj != null)
			{
				GetFurnitureCost(furnitureObj.TID, out OnlyHomeCoin2, out OnlyCash2, out HomeCoinFirst2);
				OnlyHomeCoin += OnlyHomeCoin2;
				OnlyCash += OnlyCash2;
				HomeCoinFirst += HomeCoinFirst2;
			}
		}
	}

	public void GetFurnitureCost(uint furnitureTid, out int OnlyHomeCoin, out int OnlyCash, out int HomeCoinFirst)
	{
		OnlyHomeCoin = 0;
		OnlyCash = 0;
		HomeCoinFirst = 0;
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		FURNITURE_CONFIG fURNITURE_CONFIG = dataMan.GetData(furnitureTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (fURNITURE_CONFIG != null)
		{
			if (fURNITURE_CONFIG.buy_type == 0)
			{
				OnlyHomeCoin = fURNITURE_CONFIG.price;
			}
			else if (fURNITURE_CONFIG.buy_type == 1)
			{
				OnlyCash = fURNITURE_CONFIG.price;
			}
			else if (fURNITURE_CONFIG.buy_type == 2)
			{
				HomeCoinFirst = fURNITURE_CONFIG.price;
			}
		}
	}

	public bool IsCoinEnough(int OnlyHomeCoin, int OnlyCash, int HomeCoinFirst, bool notify = false)
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (homeCellMan == null || furnitureMan == null || GetCurrentHouseXML() == null || hostTreasure == null)
		{
			return false;
		}
		int num = 0;
		if (UEGlobal.GetHostPackSet() != null)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		}
		long unbindcost = 0L;
		if (num >= OnlyHomeCoin + HomeCoinFirst)
		{
			return hostTreasure.CheckCash(OnlyCash, ref unbindcost, false, notify);
		}
		if (num >= OnlyHomeCoin)
		{
			return hostTreasure.CheckCash(OnlyCash + HomeCoinFirst - num, ref unbindcost, false, notify);
		}
		if (notify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_BUY_ERR_COIN"));
		}
		return false;
	}

	public bool isFurnitureLstCanbuy(List<int> furnitureTids, bool notify = false)
	{
		int OnlyHomeCoin = 0;
		int OnlyCash = 0;
		int HomeCoinFirst = 0;
		GetFurnitureListCost(furnitureTids, out OnlyHomeCoin, out OnlyCash, out HomeCoinFirst);
		return IsCoinEnough(OnlyHomeCoin, OnlyCash, HomeCoinFirst, notify);
	}

	public bool isFurnitureCanBuy(uint furnitureTid, bool notify = false)
	{
		int OnlyHomeCoin = 0;
		int OnlyCash = 0;
		int HomeCoinFirst = 0;
		GetFurnitureCost(furnitureTid, out OnlyHomeCoin, out OnlyCash, out HomeCoinFirst);
		return IsCoinEnough(OnlyHomeCoin, OnlyCash, HomeCoinFirst, notify);
	}

	public bool isFurnitureCanCompose(uint furnitureTid, bool notify = false)
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (homeCellMan == null || furnitureMan == null || GetCurrentHouseXML() == null || hostTreasure == null)
		{
			return false;
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			FURNITURE_CONFIG fURNITURE_CONFIG = dataMan.GetData(furnitureTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
			if (fURNITURE_CONFIG != null)
			{
				if ((GetCurrentHouseTypeMask() & fURNITURE_CONFIG.home_type) <= 0)
				{
					if (notify)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_COMPOSE_FORBID_HOUSE"));
					}
					return false;
				}
				if (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type) == FurnitureLogicType.SingleFixed && GetFurnitureNumByTid(furnitureTid)[0] > 0)
				{
					return false;
				}
				if (fURNITURE_CONFIG.buy_type == 3 && fURNITURE_CONFIG.mixture != null)
				{
					int num = 0;
					if (UEGlobal.GetHostPackSet() != null)
					{
						num = UEGlobal.GetHostPackSet().GetItemNum(2523u);
						if (num >= fURNITURE_CONFIG.mixture_price && GetHostHomeLivable() >= (float)fURNITURE_CONFIG.need_livable)
						{
							for (int i = 0; i < fURNITURE_CONFIG.mixture.Length; i++)
							{
								if (fURNITURE_CONFIG.mixture[i] <= 0)
								{
									continue;
								}
								int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)fURNITURE_CONFIG.mixture[i]);
								if (itemNum < fURNITURE_CONFIG.mixture_number[i])
								{
									if (notify)
									{
										UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_BUY_ERR_ITEM"));
									}
									return false;
								}
							}
							return true;
						}
					}
				}
			}
		}
		if (notify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_BUY_ERR_ITEM"));
		}
		return false;
	}

	public uint GetCurrentHouseTypeMask()
	{
		if (GetCurrentHouseXML() != null)
		{
			UEHouseType type = (UEHouseType)GetCurrentHouseXML().type;
			return GetHouseTypeMask(type);
		}
		return 0u;
	}

	public uint GetHouseTypeMask(UEHouseType mask)
	{
		switch (mask)
		{
		case UEHouseType.HOUSE_NORMAL_QUALITY:
			return 1u;
		case UEHouseType.HOUSE_MEDIUM_QUALITY:
			return 2u;
		case UEHouseType.HOUSE_HIGH_QUALITY:
			return 4u;
		case UEHouseType.HOUSE_VERY_HIGH_QUALITY:
			return 8u;
		default:
			return 0u;
		}
	}

	public void Tick(uint delTime)
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEMaidObjMan maidObjMan = UEGlobal.GetMaidObjMan();
		UEHomeMaidMan homeMaidMan = UEGlobal.GetHomeMaidMan();
		if (homeCellMan == null || furnitureMan == null || maidObjMan == null || homeMaidMan == null || UEGlobal.GetHostPlayer() == null || UEGlobal.GetHostPlayer().FSM == null)
		{
			return;
		}
		if (!IsInHomeInstance())
		{
			isFurnitureAllInit = false;
			isMaidInit = false;
			beginWelcom = false;
			closeLoading = false;
			normalAddLst.Clear();
			raiseTypeLst.Clear();
			Furnitures.Clear();
			if (homeMaidMan.unlockMaid != null)
			{
				homeMaidMan.unlockMaid.Clear();
			}
			if (homeCellMan.homeCellsZX != null)
			{
				homeCellMan.homeCellsZX.Clear();
			}
			mWelcomDelayCount.Reset();
			UEGlobal.GetUIMan().HideDialog<DlgHomeBoardPush>();
			return;
		}
		UEGlobal.GetUIMan().OpenDialog<DlgHomeBoardPush>();
		if (mCount != null && mCount.IncCounter(delTime))
		{
			bool flag = false;
			if (UEGlobal.GetHostPlayerID() == CurrentHouseOwnerId)
			{
				UEHostStateFunritureInteraction curStateAs_FunritureInteraction = UEGlobal.GetHostPlayer().FSM.GetCurStateAs_FunritureInteraction();
				if (curStateAs_FunritureInteraction == null)
				{
					flag = true;
				}
			}
			if (flag)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgHomeDecorationPush>();
			}
			else
			{
				UEGlobal.GetUIMan().CloseDialog<DlgHomeDecorationPush>();
			}
			if (!isFurnitureAllInit || !isMaidInit)
			{
				if (!isFurnitureAllInit && furnitureMan.IsAllFurnitureEntityInit())
				{
					isFurnitureAllInit = true;
					for (int i = 0; i < OnInitInteractionList.Count; i++)
					{
						if (OnInitInteractionList[i] != null)
						{
							StarInteraction(OnInitInteractionList[i].furniture_index, OnInitInteractionList[i].interaction_index, OnInitInteractionList[i].roleId, OnInitInteractionList[i].isEnter);
						}
					}
					OnInitInteractionList.Clear();
				}
				if (!isMaidInit && maidObjMan.IsAllMaidEntityInit())
				{
					isMaidInit = true;
				}
				if (isFurnitureAllInit && isMaidInit)
				{
					beginWelcom = true;
					closeLoading = true;
					UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
					if (hostPlayer != null)
					{
						hostPlayer.ResetPos();
					}
					UEGlobal.GetUIMan().CloseDialog<DlgLoading>();
				}
				if (!closeLoading)
				{
					DlgLoading dlgLoading = UEGlobal.GetUIMan().OpenDialog<DlgLoading>();
					if (dlgLoading != null && dlgLoading.IsShow())
					{
						dlgLoading.DelayClose(1f);
					}
				}
			}
			UEHomeFurnitureSingleFixed singleFixedFurnitureByType = furnitureMan.GetSingleFixedFurnitureByType(UEHomeFurnitureType.DROPLIGHT);
			if (singleFixedFurnitureByType != null)
			{
				bool visible = true;
				if (UEGlobal.GetCamCtrlMan() != null && UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome() != null)
				{
					visible = ((singleFixedFurnitureByType.MID == homeCellMan.CurrrentSelectForUI) ? true : false);
				}
				singleFixedFurnitureByType.Visible = visible;
			}
			mCount.Reset();
		}
		if (beginWelcom && mWelcomDelayCount != null && mWelcomDelayCount.IncCounter(delTime))
		{
			maidObjMan.AllMaidWelcom();
			beginWelcom = false;
			mWelcomDelayCount.Reset();
		}
	}

	public void SetOnBidHouseInfo(int worldid, int tid, int house_id)
	{
		if (onBid_houseinfo != null)
		{
			onBid_houseinfo.world_id = worldid;
			onBid_houseinfo.tid = tid;
			onBid_houseinfo.house_id = house_id;
			onBid_houseinfo.house_state = 1;
		}
	}

	public void ClearOnBidHouseInfo()
	{
		if (onBid_houseinfo != null)
		{
			onBid_houseinfo.tid = -1;
			onBid_houseinfo.world_id = -1;
			onBid_houseinfo.house_id = -100;
			onBid_houseinfo.house_state = -1;
		}
	}

	public HostHouseInfo GetOnBidHouseInfo()
	{
		return onBid_houseinfo;
	}

	public bool IsHostTryingToBiddingAnyHouse()
	{
		if (onBid_houseinfo != null && onBid_houseinfo.house_state == 1)
		{
			return true;
		}
		return false;
	}

	public void SyncHostHomeInfo(UEGSS2CHostHomeInfoSync cmd)
	{
		if (cmd != null && hostHouseInfo != null)
		{
			hostHouseInfo.house_id = cmd.house_id;
			hostHouseInfo.world_id = cmd.world_id;
			hostHouseInfo.tid = cmd.tid;
			hostHouseInfo.time = cmd.time;
			hostHouseInfo.house_state = cmd.state;
			hostHouseInfo.livability = cmd.livability;
			hostHouseInfo.maintainstate = cmd.maintainstate;
			hostHouseInfo.house_tid = cmd.house_tid;
			hostHouseInfo.ishavemaid = cmd.ishavemaid;
			hostHouseInfo.is_have_gift = cmd.is_have_gift;
			hostHouseInfo.comfortLevel = cmd.comfortLevel;
		}
	}

	public HostHouseInfo GetHostHomeInfo()
	{
		return hostHouseInfo;
	}

	public bool IsHostHaveGift()
	{
		if (hostHouseInfo == null)
		{
			return false;
		}
		if (hostHouseInfo.tid == 0)
		{
			return false;
		}
		return hostHouseInfo.is_have_gift;
	}

	public HOME_COMFORT_CONFIG.ComfortConfig GetComfortInfo()
	{
		if (hostHouseInfo == null)
		{
			return null;
		}
		if (hostHouseInfo.tid == 0)
		{
			return null;
		}
		HOME_COMFORT_CONFIG homeComfortConfig = UEDataUtil.GetHomeComfortConfig();
		if (homeComfortConfig == null)
		{
			return null;
		}
		if (hostHouseInfo.comfortLevel >= 0 && hostHouseInfo.comfortLevel < homeComfortConfig.mconfig.Length)
		{
			return homeComfortConfig.mconfig[hostHouseInfo.comfortLevel];
		}
		return null;
	}

	public bool IsHostHaveLandMark()
	{
		if (hostHouseInfo == null)
		{
			return false;
		}
		if (hostHouseInfo.tid == 0)
		{
			return false;
		}
		DATA_TYPE dt;
		HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)hostHouseInfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (hOME_CONFIG != null)
		{
			return true;
		}
		return false;
	}

	public int GetHostInDoorType()
	{
		if (hostHouseInfo == null)
		{
			return -100;
		}
		if (hostHouseInfo.house_tid == 0)
		{
			return -100;
		}
		DATA_TYPE dt;
		INDOOR_CONFIG iNDOOR_CONFIG = UEGlobal.GetDataMan().GetData((uint)hostHouseInfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
		if (iNDOOR_CONFIG != null)
		{
			return iNDOOR_CONFIG.home_type;
		}
		return -100;
	}

	public INDOOR_CONFIG GetHostInDoorTemplate()
	{
		if (hostHouseInfo == null)
		{
			return null;
		}
		if (hostHouseInfo.house_tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData((uint)hostHouseInfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
	}

	public HOME_CONFIG GetHostLandMarkTemplate()
	{
		if (hostHouseInfo == null)
		{
			return null;
		}
		if (hostHouseInfo.tid == 0)
		{
			return null;
		}
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData((uint)hostHouseInfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
	}

	public bool IsHostHaveHome()
	{
		if (hostHouseInfo == null)
		{
			return false;
		}
		if (hostHouseInfo.house_tid == 0)
		{
			return false;
		}
		DATA_TYPE dt;
		INDOOR_CONFIG iNDOOR_CONFIG = UEGlobal.GetDataMan().GetData((uint)hostHouseInfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
		if (iNDOOR_CONFIG != null)
		{
			return true;
		}
		return false;
	}

	public UEHostHomeState GetHostHomeState()
	{
		if (hostHouseInfo == null)
		{
			return UEHostHomeState.HOME_PLAYER_UNKNOW;
		}
		return (UEHostHomeState)hostHouseInfo.house_state;
	}

	public bool CanHostBidHouse(int landmarktype, bool isShowNotify = true)
	{
		if (hostHouseInfo == null)
		{
			return false;
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return false;
		}
		DATA_TYPE dt;
		INDOOR_CONFIG iNDOOR_CONFIG = dataMan.GetData((uint)hostHouseInfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
		HOME_CONFIG hOME_CONFIG = dataMan.GetData((uint)hostHouseInfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (hostHouseInfo.house_state == 1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_AUCTION_OVERLAY"));
			return false;
		}
		if (hostHouseInfo.maintainstate == 1)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_LANDMARK_FREEZE"));
			}
			return false;
		}
		if (hostHouseInfo.maintainstate == 2)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_LANDMARK_NOACTIVE"));
			}
			return false;
		}
		if (iNDOOR_CONFIG != null)
		{
			int landmark_mask = iNDOOR_CONFIG.landmark_mask;
			int num = 1 << landmarktype;
			if ((num & landmark_mask) != 0)
			{
				return true;
			}
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_LANDMARK_NOTSUPPORT"));
			}
			return false;
		}
		if (isShowNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_LANDMARK_NOHOME"));
		}
		return false;
	}

	public bool CanHostBidHouse(bool isShowNotify = true)
	{
		if (hostHouseInfo == null)
		{
			return false;
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return false;
		}
		DATA_TYPE dt;
		INDOOR_CONFIG iNDOOR_CONFIG = dataMan.GetData((uint)hostHouseInfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
		HOME_CONFIG hOME_CONFIG = dataMan.GetData((uint)hostHouseInfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (hostHouseInfo.maintainstate == 1)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_LANDMARK_FREEZE"));
			}
			return false;
		}
		if (iNDOOR_CONFIG != null)
		{
			return true;
		}
		if (isShowNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_LANDMARK_NOHOME"));
		}
		return false;
	}

	public void RefreshHomeOpenWorld(HomeOpenWorldListGet_Re cmd)
	{
		if (cmd != null && cmd.open_world_list != null)
		{
			openHomeWorldIds.Clear();
			for (int i = 0; i < cmd.open_world_list.Count; i++)
			{
				openHomeWorldIds.Add((int)cmd.open_world_list[i]);
			}
		}
	}

	public List<int> GetOpenHomeWorldList()
	{
		return openHomeWorldIds;
	}

	public bool IsCurrentInHomeMap()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			return IsInHomeMap(UEGlobal.GetCurWorld().InstanceID);
		}
		return false;
	}

	public bool IsInHomeMap(int instID)
	{
		List<int> list = new List<int>();
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null && clientSpecialConf.homeLandInstanceIds != null)
		{
			list.AddRange(clientSpecialConf.homeLandInstanceIds);
		}
		if (list.Contains(instID))
		{
			return true;
		}
		return false;
	}

	public int GetLivabilityLv(ref HOME_LIVABLE_LEVEL_CONFIG.livable_info livableInfo)
	{
		DATA_TYPE dt;
		HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)hostHouseInfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (hOME_CONFIG != null)
		{
			HOME_LIVABLE_LEVEL_CONFIG hOME_LIVABLE_LEVEL_CONFIG = UEGlobal.GetDataMan().GetData(hOME_CONFIG.livable_level_config, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_LIVABLE_LEVEL_CONFIG;
			if (hOME_LIVABLE_LEVEL_CONFIG != null && hOME_LIVABLE_LEVEL_CONFIG.need_charge != null && hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length > 0)
			{
				int num = -1;
				int num2 = -1;
				int num3 = 0;
				for (int i = 0; i < hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length; i++)
				{
					if (hostHouseInfo.livability < (float)hOME_LIVABLE_LEVEL_CONFIG.need_charge[i].livable_point)
					{
						num = i;
						if (i > 0)
						{
							num3 = i - 1;
						}
						livableInfo = hOME_LIVABLE_LEVEL_CONFIG.need_charge[num3];
						break;
					}
					if (hOME_LIVABLE_LEVEL_CONFIG.need_charge[i].livable_point > 0)
					{
						num2 = i;
					}
				}
				if (num == -1 && num2 != -1)
				{
					num = num2 + 1;
					livableInfo = hOME_LIVABLE_LEVEL_CONFIG.need_charge[num2];
				}
				return num;
			}
		}
		return -1;
	}

	public float GetHostHomeLivable()
	{
		if (GetHostHomeInfo() != null)
		{
			return GetHostHomeInfo().livability;
		}
		return 0f;
	}

	public static void GoToHomeCashWelfarePage(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(UELinkOperateMan.LinkID.HomeWelfare);
		}
	}

	public void SetHomeActionAnimation(bool preload)
	{
		UEDLCMan dLCMan = UEEngineRoot.ResMgr.DLCMan;
		if (dLCMan == null || dLCMan.Pretreatment == null)
		{
			return;
		}
		if (preload)
		{
			if (IsInHomeInstance())
			{
				dLCMan.Pretreatment.PreLoadJiaYuanAnim();
			}
		}
		else
		{
			dLCMan.Pretreatment.ReleaseJiaYuanAnim();
		}
	}

	public Dictionary<long, UEMatter> GetHomeGiftMatters()
	{
		Dictionary<long, UEMatter> dictionary = new Dictionary<long, UEMatter>();
		UEMatterMan matterMan = UEGlobal.GetMatterMan();
		if (matterMan != null)
		{
			Dictionary<long, UEMatter> matterDict = matterMan.GetMatterDict();
			if (matterDict != null)
			{
				Dictionary<long, UEMatter>.Enumerator enumerator = matterDict.GetEnumerator();
				while (enumerator.MoveNext())
				{
					UEMatter value = enumerator.Current.Value;
					if (value != null && value.IsMine())
					{
						UEMatterMine uEMatterMine = value as UEMatterMine;
						if (uEMatterMine != null && uEMatterMine.MineConf.home_type == 1)
						{
							dictionary.Add(uEMatterMine.MID, uEMatterMine);
						}
					}
				}
			}
		}
		return dictionary;
	}

	public void ResetAllHomeGiftHigh()
	{
		Dictionary<long, UEMatter> homeGiftMatters = GetHomeGiftMatters();
		if (homeGiftMatters == null)
		{
			return;
		}
		Dictionary<long, UEMatter>.Enumerator enumerator = homeGiftMatters.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEMatter value = enumerator.Current.Value;
			if (value != null && value.IsMine())
			{
				UEMatterMine uEMatterMine = value as UEMatterMine;
				if (uEMatterMine != null && uEMatterMine.MineConf.home_type == 1)
				{
					ResetHomeGiftHigh(uEMatterMine);
				}
			}
		}
	}

	public void ResetHomeGiftHigh(UEMatterMine mine)
	{
		if (mine != null && mine.MineConf != null && mine.MineConf.home_type == 1)
		{
			UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
			if (homeCellMan != null)
			{
				float homeGiftHighByPos = homeCellMan.GetHomeGiftHighByPos(mine.GetPos());
				Vector3 pos = new Vector3(mine.GetPos().x, homeGiftHighByPos, mine.GetPos().z);
				mine.SetPos(pos);
			}
		}
	}

	public HOME_VISIT_CONFIG.GiftBag.Gift[] GetHomeGiftBagByType(HOME_VISIT_CONFIG.GIFT_BAG_TYPE type, bool isHost)
	{
		HOME_VISIT_CONFIG homeVistConfig = UEDataUtil.GetHomeVistConfig();
		if (homeVistConfig != null)
		{
			switch (type)
			{
			case HOME_VISIT_CONFIG.GIFT_BAG_TYPE.High:
				if (isHost)
				{
					return homeVistConfig.high_giftbag.host_gifts;
				}
				return homeVistConfig.high_giftbag.guest_gifts;
			case HOME_VISIT_CONFIG.GIFT_BAG_TYPE.Middle:
				if (isHost)
				{
					return homeVistConfig.middle_giftbag.host_gifts;
				}
				return homeVistConfig.middle_giftbag.guest_gifts;
			case HOME_VISIT_CONFIG.GIFT_BAG_TYPE.Low:
				if (isHost)
				{
					return homeVistConfig.low_giftbag.host_gifts;
				}
				return homeVistConfig.low_giftbag.guest_gifts;
			}
		}
		return null;
	}

	public List<uint> GetHomeGiftBagItemByType(HOME_VISIT_CONFIG.GIFT_BAG_TYPE type, bool isHost)
	{
		List<uint> list = new List<uint>();
		HOME_VISIT_CONFIG.GiftBag.Gift[] homeGiftBagByType = GetHomeGiftBagByType(type, isHost);
		if (homeGiftBagByType != null)
		{
			for (int i = 0; i < homeGiftBagByType.Length; i++)
			{
				if (homeGiftBagByType[i] != null && homeGiftBagByType[i].tid != 0 && homeGiftBagByType[i].count != 0)
				{
					list.Add(homeGiftBagByType[i].tid);
				}
			}
		}
		return list;
	}
}
