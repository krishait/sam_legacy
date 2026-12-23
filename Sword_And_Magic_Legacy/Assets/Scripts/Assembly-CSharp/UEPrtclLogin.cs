using GNET;
using GNET.Common;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEPrtclLogin
{
	private static int On_Protocol_Challenge(Protocol protocol)
	{
		UELogMan.LogMsg("NET - protocol challenge");
		UESession session = UEGlobal.GetSession();
		UEGame game = UEGlobal.GetGame();
		if (game == null || session == null)
		{
			UELogin.Get().EndLoginWait();
			return 1;
		}
		UELogMan.LogMsg("NET - protocol challenge,game.OnlineType =" + game.OnlineType);
		if (game.OnlineType != UEGame.ONLINE_TYPE.NORMAL_LOCAL)
		{
			session.DoOvertimeCheck(false, 0, 0u);
			session.NetManager.SetInKeyExchange();
			UEC2SDlv.Key_Establish();
		}
		else
		{
			if (!UEGlobal.IsUseChannelSDK() && (string.IsNullOrEmpty(session.AccountName) || string.IsNullOrEmpty(session.Password)))
			{
				session.Close();
				UELogin.Get().EndLoginWait();
				return 0;
			}
			session.DoOvertimeCheck(false, 0, 0u);
			Challenge challenge = (Challenge)protocol;
			game.SetServerTime(challenge.server_time, challenge.timezone_bias, -1, -1, -1);
			if (!Platform.IgnoreVersionCheck && (long)UEGame.gameVersion < (long)challenge.version)
			{
				string error = string.Format("CodeVersionError: client-{0}, server-:{1}", UEGame.gameVersion, challenge.version);
				UELogMan.LogError(error);
				session.Close();
				UELogin.Get().EndLoginWait();
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("CLIENT_VERSION_OLD"), string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object param1, object param2, object param3) =>
				{
					if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
					{
						UEMainFrame.Get().LogoutGame(UEMainFrame.LOGOUT_TYPE.BACKLOGIN);
					}
				}, null, null, null, false, true);
				return 0;
			}
			DataMan dataMan = UEGlobal.GetDataMan();
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (dataMan != null && taskMan != null)
			{
				string msg = string.Format("ServerVersion: data_struct-{0}, data_data-{1}, task_struct-{2}, task_data-{3} ", challenge.data_struct_version, challenge.data_data_version, challenge.task_struct_version, challenge.task_data_version);
				UELogMan.LogMsg(msg);
				msg = string.Format("LocalVersion: data_struct-{0}, data_data-{1}, task_struct-{2}, task_data-{3} ", dataMan.version, dataMan.dataVersion, taskMan.version, taskMan.dataVersion);
				UELogMan.LogMsg(msg);
			}
			UEFunctionSwtich.Get().FuncMask = (ulong)challenge.func_mask;
			if (UEGlobal.GetConfig() != null)
			{
				bool default3DTouch = UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_3DTOUCH);
				UEGlobal.GetConfig().Load3Dtouch(default3DTouch);
			}
			if (UEGlobal.IsUseChannelSDK())
			{
				CommonResponse commonResponse = new CommonResponse();
				int result = 0;
				if (!int.TryParse(SDKMan.GetInstance().GetChannelID(), out result))
				{
					UELogMan.LogError("sdk channelId error , id = " + SDKMan.GetInstance().GetChannelID());
				}
				commonResponse.channel_id = result;
				commonResponse.uid = new Octets(SDKMan.GetInstance().uid);
				commonResponse.token = new Octets(SDKMan.GetInstance().token);
				commonResponse.device = new Octets(UEPlatformUtil.Get().GetDeviceName());
				commonResponse.os_info = new Octets(UEPlatformUtil.Get().GetOS());
				commonResponse.mac = new Octets(UEPlatformUtil.Get().GetMac());
				commonResponse.device_token = new Octets(SDKMan.GetInstance().GetLoginDeviceToken());
				commonResponse.provider_type = new Octets(SDKMan.GetInstance().GetLineProviderType());
				commonResponse.provider_key = new Octets(SDKMan.GetInstance().GetLineProviderKey());
				commonResponse.app_id = new Octets(UEDistrictConf.GetLoginApplicationID());
				commonResponse.time_stamp = new Octets(SDKMan.GetInstance().TimeStamp);
				UELogMan.LogMsg("send login message: " + commonResponse.device_token);
				session.SendNetData(commonResponse);
			}
			else
			{
				Response res = new Response();
				session.NetManager.SetupResponse(ref res, new Octets(session.AccountName), new Octets(session.Password), challenge.nonce);
				res.mac = new Octets("DEVICE IDENTIFY");
				session.SendNetData(res);
			}
		}
		return 0;
	}

	private static int On_Protocol_KeyExchange(Protocol protocol)
	{
		UELogMan.LogMsg("NET - protocol keyexchange");
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			UELogin.Get().EndLoginWait();
			return 1;
		}
		KeyExchange kexg = (KeyExchange)protocol;
		session.NetManager.SetupKeyExchange(ref kexg, ref UELogin.Get().osKey, ref UELogin.Get().isKey);
		session.SendNetData(kexg);
		return 0;
	}

	private static int On_Protocol_OnlineAnnounce(Protocol protocol)
	{
		UELogMan.LogMsg("NET - protocol online announce");
		SDKMan.GetInstance().DataBreakPoint("Game_Game_Login_Success", null);
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			UELogin.Get().EndLoginWait();
			return 1;
		}
		OnlineAnnounce onlineAnnounce = (OnlineAnnounce)protocol;
		session.AccountID = onlineAnnounce.accountid.ToString();
		session.NetManager.idZone = onlineAnnounce.cluster_id;
		session.NetManager.ChangeState(session.NetManager.session, StateDef.State_SelectRoleClient);
		UEGame game = UEGlobal.GetGame();
		UEMainFrame uEMainFrame = UEMainFrame.Get();
		if (game != null && uEMainFrame != null && uEMainFrame.ClientState == UEMainFrame.CLIENT_STATE.RECONNECT && game.OnlineType != UEGame.ONLINE_TYPE.NORMAL_LOCAL)
		{
			session.NetManager.SetOutKeyExchange();
			UEC2SDlv.SelectRole(game.reconnectInfo.roleId, 0, game.reconnectInfo.flag);
		}
		else
		{
			RoleList roleList = new RoleList();
			roleList.accountid = onlineAnnounce.accountid;
			roleList.uclient_sid = 0u;
			roleList.handle = -1;
			session.SendNetData(roleList);
		}
		return 0;
	}

	private static int On_Protocol_RoleList_Re(Protocol protocol)
	{
		UELogMan.LogMsg("NET - protocol rolelist_re");
		UEGame game = UEGlobal.GetGame();
		UEGameRun gameRun = UEGlobal.GetGameRun();
		UESession session = UEGlobal.GetSession();
		UELogin uELogin = UELogin.Get();
		if (game == null || gameRun == null || session == null || uELogin == null)
		{
			UELogin.Get().EndLoginWait();
			return 1;
		}
		RoleList_Re roleList_Re = (RoleList_Re)protocol;
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan != null)
		{
			serverListMan.IsReturnServer = roleList_Re.is_returncs == 1;
			serverListMan.Createrolebegin = roleList_Re.createrolebegin;
			serverListMan.Createroleend = roleList_Re.createroleend;
		}
		string text = roleList_Re.accountid.ToString();
		if (UEGlobal.GetServerListMan().ChangeLine)
		{
			NET_ERROR result = (NET_ERROR)roleList_Re.result;
			if (result != NET_ERROR.ERR_SUCCESS)
			{
				UEGlobal.NotifyNetError(result, true);
				return 0;
			}
			if (roleList_Re.roleinfo.id == UEGlobal.GetServerListMan().ChangeCharID)
			{
				gameRun.SelRoleInfo = roleList_Re.roleinfo;
			}
			if (roleList_Re.handle != -1)
			{
				RoleList roleList = new RoleList();
				roleList.accountid = new Octets(session.AccountID);
				roleList.uclient_sid = 0u;
				roleList.handle = roleList_Re.handle;
				session.SendNetData(roleList);
			}
			else
			{
				int changeLineID = UEGlobal.GetServerListMan().ChangeLineID;
				UEGlobal.GetServerListMan().CurLineID = changeLineID;
				PlayerPrefs.SetString("selectedRoleId", UEGlobal.GetServerListMan().ChangeCharID.ToString());
				UEC2SDlv.SelectRole(UEGlobal.GetServerListMan().ChangeCharID, changeLineID, 0);
			}
		}
		else
		{
			NET_ERROR result2 = (NET_ERROR)roleList_Re.result;
			if (result2 != NET_ERROR.ERR_SUCCESS)
			{
				UEGlobal.NotifyNetError(result2, true);
				return 0;
			}
			SDKMan.GetInstance().LineSequentialEvent("GAME_LOGIN_E", "INFLOW_SEQUENTIAL");
			if (roleList_Re.handle != -1)
			{
				if (roleList_Re.handle == 0)
				{
					uELogin.ClearRoleInfo();
					UELocalNotify.Get().ClearRoleTimeInfo();
				}
				uELogin.AddRole(roleList_Re.roleinfo, true);
				RoleList roleList2 = new RoleList();
				roleList2.accountid = new Octets(session.AccountID);
				roleList2.uclient_sid = 0u;
				roleList2.handle = roleList_Re.handle;
				session.SendNetData(roleList2);
				if (roleList_Re.roleinfo.rename_time > 0)
				{
					UELocalNotify.Get().AddRoleCreateTimeInfo(roleList_Re.roleinfo.id, roleList_Re.roleinfo.name.getString("UNICODE"), roleList_Re.roleinfo.create_time);
				}
			}
			else
			{
				UEMainFrame uEMainFrame = UEMainFrame.Get();
				UELogin.Get().EndLoginWait();
				if (game != null && uEMainFrame != null && uEMainFrame.ClientState == UEMainFrame.CLIENT_STATE.RECONNECT)
				{
					if (game.OnlineType == UEGame.ONLINE_TYPE.NORMAL_LOCAL)
					{
						UEC2SDlv.SelectRole(game.reconnectInfo.roleId, 0, game.reconnectInfo.flag);
					}
				}
				else if (uELogin.GetRoleInfos() == null || uELogin.GetRoleInfos().Count == 0)
				{
					uELogin.SetLoginState(4);
				}
				else
				{
					uELogin.SetLoginState(5);
				}
			}
		}
		return 0;
	}

	private static int On_Protocol_EnterReturnServerRe(Protocol protocol)
	{
		EnterReturnServer_Re enterReturnServer_Re = (EnterReturnServer_Re)protocol;
		if (enterReturnServer_Re != null)
		{
			string text = null;
			bool flag = false;
			bool flag2 = false;
			if (enterReturnServer_Re.singularity > 0)
			{
				flag = true;
			}
			if (enterReturnServer_Re.rolelevel > 0)
			{
				flag2 = true;
			}
			string text2 = null;
			if (flag)
			{
				text2 = UETimeUtil.MakeTime(enterReturnServer_Re.singularity).ToString("yyyy/MM/dd");
			}
			if (flag || flag2)
			{
				if (flag && flag2)
				{
					text = string.Format(UEGlobal.GetString("ENTER_RETURNSERVER_ERR"), enterReturnServer_Re.rolelevel, text2);
				}
				else if (flag)
				{
					text = string.Format(UEGlobal.GetString("ENTER_RETURNSERVER_ERR_ONLYTIME"), text2);
				}
				else if (flag2)
				{
					text = string.Format(UEGlobal.GetString("ENTER_RETURNSERVER_ERR_ONLYLEVEL"), enterReturnServer_Re.rolelevel);
				}
				string tittle = UEGlobal.GetString("ENTER_RETURNSERVER_CREATE");
				UELogin.Get().EndLoginWait();
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, text, tittle, (DlgMsgBox.MB_BUTTON whickBtn, object param1, object param2, object param3) =>
				{
					if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
					{
						UEMainFrame.Get().LogoutGame(UEMainFrame.LOGOUT_TYPE.BACKLOGIN);
					}
				}, null, null, null, false, true);
			}
		}
		return 0;
	}

	private static int On_Protocol_SelectRole_Re(Protocol protocol)
	{
		UEGame game = UEGlobal.GetGame();
		UEGameRun gameRun = UEGlobal.GetGameRun();
		UESession session = UEGlobal.GetSession();
		if (game == null || gameRun == null || session == null)
		{
			return 1;
		}
		SelectRole_Re selectRole_Re = (SelectRole_Re)protocol;
		UELogMan.LogMsg("NET - protocol selectrole_re,selrole_re.erro=" + (NET_ERROR)selectRole_Re.result);
		NET_ERROR result = (NET_ERROR)selectRole_Re.result;
		switch (result)
		{
		default:
		{
			UESession session2 = UEGlobal.GetSession();
			if (session2 != null)
			{
				session2.Close();
			}
			UEGlobal.NotifyNetError(result, true);
			return 0;
		}
		case NET_ERROR.ERR_ROLE_FORBID:
		{
			UEGlobal.NotifyNetError(result);
			DlgSelectRole dialog = UEGlobal.GetUIMan().GetDialog<DlgSelectRole>();
			if (dialog != null && dialog._enterGame != null)
			{
				dialog._enterGame.Show();
			}
			return 0;
		}
		case NET_ERROR.ERR_SUCCESS:
		{
			UEGlobal.GetServerListMan().CurLineID = selectRole_Re.line_id;
			UEServerMan serverListMan = UEGlobal.GetServerListMan();
			if (serverListMan != null)
			{
				SDKMan.GetInstance().ReportServerID(serverListMan.SelectInfo.ServerClusterId, gameRun.SelRoleInfo.id, gameRun.SelRoleInfo.name.getString("UNICODE"));
			}
			UELogMan.LogWarning("Start game 1");
			YunvaMan._instance.CPLogin(session.CharacterID.ToString());
			Vector3 initpos = new Vector3(selectRole_Re.x, selectRole_Re.y, selectRole_Re.z);
			UEMainFrame.Get().StartGame(selectRole_Re.world_tid, initpos);
			return 0;
		}
		}
	}

	private static int On_Protocol_CreateRole_Re(Protocol protocol)
	{
		UELogMan.LogMsg("NET - protocol createrole_re");
		UEGameRun gameRun = UEGlobal.GetGameRun();
		UESession session = UEGlobal.GetSession();
		UELogin uELogin = UELogin.Get();
		if (gameRun == null || session == null || uELogin == null)
		{
			return 1;
		}
		CreateRole_Re createRole_Re = (CreateRole_Re)protocol;
		NET_ERROR result = (NET_ERROR)createRole_Re.result;
		if (result != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(result, true);
			UELogMan.LogError("On_Protocol_CreateRole_Re, Failed to crate role! " + createRole_Re.result);
			return 0;
		}
		if (createRole_Re.roleinfo != null)
		{
			uELogin.AddRole(createRole_Re.roleinfo, false);
			gameRun.SelRoleInfo = createRole_Re.roleinfo;
			PlayerPrefs.SetString("selectedRoleId", gameRun.SelRoleInfo.id.ToString());
			UEC2SDlv.SelectRole(gameRun.SelRoleInfo.id, 0, 0);
			if (UEDistrictConf.IsRussiaSelectRole())
			{
				SDKMan.GetInstance().SelectRoleAnalyticsTask();
			}
			if (UEGlobal.IsUseChannelSDK())
			{
				SDKMan.GetInstance().LoginRoleInfo(RoleInfoSendType.CREATE_NEW_ROLE, gameRun.SelRoleInfo.id, UEDataUtil.UnmarshalString(gameRun.SelRoleInfo.name), gameRun.SelRoleInfo.level, gameRun.SelRoleInfo.league_id, string.Empty, string.Empty);
				UEGrowthyMan.SendUserCharInfo(GROWTHY_USERCHAR_STAT.OWN);
			}
		}
		return 0;
	}

	private static int On_Protocol_DeleteRole_Re(Protocol protocol)
	{
		UELogMan.LogMsg("NET - On_Protocol_DeleteRole_Re");
		UESession session = UEGlobal.GetSession();
		DeleteRole_Re deleteRole_Re = (DeleteRole_Re)protocol;
		NET_ERROR result = (NET_ERROR)deleteRole_Re.result;
		if (result != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(result, true);
			UELogMan.LogError("On_Protocol_CreateRole_Re, Failed to delete role!");
			return 0;
		}
		UELogin uELogin = UELogin.Get();
		uELogin.DeleteRole(deleteRole_Re.roleid, deleteRole_Re.delete_time);
		if (uELogin.GetRoleInfos() == null || uELogin.GetRoleInfos().Count == 0)
		{
			uELogin.SetLoginState(4);
		}
		else
		{
			uELogin.SetLoginState(5);
		}
		UEGrowthyMan.SendUserCharInfo(GROWTHY_USERCHAR_STAT.DELETE);
		return 0;
	}

	private static int On_Protocol_UndoDeleteRole_Re(Protocol protocol)
	{
		UESession session = UEGlobal.GetSession();
		UndoDeleteRole_Re undoDeleteRole_Re = (UndoDeleteRole_Re)protocol;
		NET_ERROR result = (NET_ERROR)undoDeleteRole_Re.result;
		if (result != NET_ERROR.ERR_SUCCESS)
		{
			UEGlobal.NotifyNetError(result, true);
			UELogMan.LogError("On_Protocol_UndoDeleteRole_Re failed!");
			return 0;
		}
		UELogin uELogin = UELogin.Get();
		uELogin.UndoDeleteRole(undoDeleteRole_Re.roleid);
		if (uELogin.GetRoleInfos() == null || uELogin.GetRoleInfos().Count == 0)
		{
			uELogin.SetLoginState(4);
		}
		else
		{
			uELogin.SetLoginState(5);
		}
		return 0;
	}

	private static int On_Protocol_LineList(Protocol protocol)
	{
		UELogMan.LogMsg("On_Protocol_LineList");
		LineList lineList = (LineList)protocol;
		UELogin.Get().SetOriginalLinesInfo(lineList);
		DlgMap dialog = UEGlobal.GetUIMan().GetDialog<DlgMap>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshLine(lineList.linelist);
		}
		LineList_Re protocol2 = new LineList_Re();
		UESession session = UEGlobal.GetSession();
		if (session != null)
		{
			session.SendNetData(protocol2);
		}
		return 0;
	}

	private static int On_Protocol_QueueInfo(Protocol protocol)
	{
		UELogMan.LogMsg("On_Protocol_QueueInfo");
		QueueInfo queueInfo = (QueueInfo)protocol;
		UELogin.Get().SetLoginQueueInfo(queueInfo.vip_queue != 0, queueInfo.index);
		return 0;
	}

	public static void RegisterPrtclLogin(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(1, new HandlerStub(On_Protocol_Challenge, 1));
			handler.RegisterHandler(3, new HandlerStub(On_Protocol_KeyExchange, 1));
			handler.RegisterHandler(4, new HandlerStub(On_Protocol_OnlineAnnounce, 1));
			handler.RegisterHandler(7, new HandlerStub(On_Protocol_RoleList_Re, 3));
			handler.RegisterHandler(3052, new HandlerStub(On_Protocol_EnterReturnServerRe, 1));
			handler.RegisterHandler(9, new HandlerStub(On_Protocol_SelectRole_Re, 1));
			handler.RegisterHandler(26, new HandlerStub(On_Protocol_CreateRole_Re, 1));
			handler.RegisterHandler(28, new HandlerStub(On_Protocol_DeleteRole_Re, 1));
			handler.RegisterHandler(12, new HandlerStub(On_Protocol_LineList, 3));
			handler.RegisterHandler(30, new HandlerStub(On_Protocol_UndoDeleteRole_Re, 1));
			handler.RegisterHandler(2002, new HandlerStub(On_Protocol_QueueInfo, 3));
		}
	}
}
