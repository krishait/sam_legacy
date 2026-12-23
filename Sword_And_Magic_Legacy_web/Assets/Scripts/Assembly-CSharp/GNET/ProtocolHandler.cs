using System;
using System.Collections.Generic;
using GNET.Common;
using GNET.Common.Security;
using UEEngine;

namespace GNET
{
	public class ProtocolHandler
	{
		private static Octets identity_oct = new Octets("pyphehe");

		private static Octets passwd_oct = new Octets("pyp8412");

		private static long roleid = 0L;

		private static Octets m_nonce = new Octets();

		private readonly Dictionary<int, HandlerStub> mPrtclHandlerMap = new Dictionary<int, HandlerStub>();

		private UEGSCmdHandler mGSCmdHandler = new UEGSCmdHandler();

		private HandlerStub mPrtclHandlerStub;

		private static Octets GenerateKey(Octets password, Octets nonce, Octets key)
		{
			HMAC_MD5Hash hMAC_MD5Hash = new HMAC_MD5Hash();
			hMAC_MD5Hash.SetParameter(password);
			hMAC_MD5Hash.Update(nonce);
			return hMAC_MD5Hash.Final(key);
		}

		public void RegisterPrtHandler()
		{
			UEPrtclLogin.RegisterPrtclLogin(this);
			UEPrtclChat.RegisterPrtclChat(this);
			UEPrtclFriend.RegisterPrtclFriend(this);
			UEPrtclLeague.RegisterPrtclLeague(this);
			UEPrtclMail.RegisterPrtclMail(this);
			UEPrtclTeam.RegisterPrtclTeam(this);
			UEPrtclMisc.RegisterPrtclMisc(this);
			UEPrtclTeamPlatform.RegisterPrtclPlatform(this);
			UEPrtclAuction.RegisterPrtclPlatform(this);
			UEPrtclLeagueActivity.RegisterLeagueActivity(this);
			UEPrtclMarry.RegisterPrtclMarry(this);
			UEPrtclCampBattle.RegisterPrtclMarry(this);
			UEPrtclHomeLand.RegisterPrtclHomeLand(this);
			UEPrtclRedPacket.RegisterPrtclRedPacket(this);
			UEPrtclWelfare.RegisterPrtclWelfare(this);
		}

		public void RegisterHandler(int idPrtcl, HandlerStub handler)
		{
			HandlerStub handler2 = null;
			GetHandler(idPrtcl, out handler2);
			if (handler2 == null)
			{
				mPrtclHandlerMap.Add(idPrtcl, handler);
			}
		}

		public void GetHandler(int id, out HandlerStub handler)
		{
			handler = null;
			mPrtclHandlerMap.TryGetValue(id, out handler);
		}

		private int On_Protocol_GameDataSend(Protocol protocol)
		{
			LineData lineData = protocol as LineData;
			ushort num = 0;
			try
			{
				if (lineData.command_data.size() <= 0)
				{
					UELogMan.LogError("Fatal Error ! gameData.command_data.size() <= 0 , gameData.getProtocolType() == " + lineData.getProtocolType());
					return 1;
				}
				lineData.command_data.position(0);
				num = lineData.command_data.unmarshal_ushort();
				UEGameRun gameRun = UEGlobal.GetGameRun();
				if (UEMainFrame.Get().ClientState != UEMainFrame.CLIENT_STATE.GAMEGAME)
				{
					UELogMan.LogError("GS cmd(" + num + ") appears in wrong logic state!");
					return 1;
				}
				UEGSCmd uEGSCmd = UEGSCmd.CreateS2CCmd(num);
				if (uEGSCmd == null)
				{
					if (num < 1000)
					{
						UELogMan.LogWarning("GS cmd(" + num + ") is not found!");
					}
					return 1;
				}
				lineData.command_data.position(0);
				uEGSCmd.UnMarshal(lineData.command_data);
				return mGSCmdHandler.ProcessCmd(uEGSCmd);
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.ToString() + "\nGS cmd(" + num + ") process exception!");
			}
			return 1;
		}

		public int Process(Protocol protocol)
		{
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun == null)
			{
				return 1;
			}
			int protocolType = protocol.getProtocolType();
			if (protocolType == 100)
			{
				return On_Protocol_GameDataSend(protocol);
			}
			mPrtclHandlerStub = null;
			GetHandler(protocolType, out mPrtclHandlerStub);
			if (mPrtclHandlerStub == null || mPrtclHandlerStub.Handler == null)
			{
				return 1;
			}
			if ((UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMELOGIN && (mPrtclHandlerStub.LogicState & 1) == 0) || (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.RECONNECT && (mPrtclHandlerStub.LogicState & 1) == 0) || (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMEGAME && (mPrtclHandlerStub.LogicState & 2) == 0))
			{
				return 1;
			}
			try
			{
				return mPrtclHandlerStub.Handler(protocol);
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.ToString() + "\n Protocol (" + protocol.type + ") process exception!");
			}
			return 1;
		}
	}
}
