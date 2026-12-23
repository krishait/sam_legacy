using System.Collections;
using System.Collections.Generic;
using System.Threading;
using GNET;
using GNET.Common;
using GNET.IO;
using UEEngine;

public class UESession
{
	public class OvertimeCheck
	{
		public const int OT_CHALLENGE = 0;

		public const int OT_ENTERGAME = 1;

		public int idCheck;

		public bool check;

		public uint totalCnt;

		public uint curCnt;
	}

	private class ProtocolData
	{
		public Protocol protocal { get; set; }

		public uint receiveTime { get; set; }
	}

	private const uint MAX_RECONNECT_TIME = 5u;

	private const uint MAX_PROCL_DELAY_CNT = 30000u;

	private object mQueueLocker = new object();

	private Queue mQueNewProtocol = new Queue();

	private Queue mQueDelayProtocol = new Queue();

	private ProtocolHandler mPrtclHander = new ProtocolHandler();

	private Dictionary<int, Protocol> mDictRPC = new Dictionary<int, Protocol>();

	private int mCurRPC;

	private OvertimeCheck mOvertimeCheck = new OvertimeCheck();

	private bool mExitConnect;

	private UECounter mCntReconnectWait;

	protected const int GET_PBI_SECONDS_INTERVAL = 10;

	protected Dictionary<long, bool> mPlayerBriefInfosDic = new Dictionary<long, bool>();

	protected Dictionary<long, int> mPlayerBriefInfoLastGetTimeDic = new Dictionary<long, int>();

	public GLinkClient NetManager { get; set; }

	public bool Connected { get; set; }

	public bool Broken { get; set; }

	public string AccountName { get; set; }

	public string Password { get; set; }

	public string AccountID { get; set; }

	public long CharacterID { get; set; }

	public UEServerInfo curSever { get; private set; }

	public uint ReconnectTimes { get; set; }

	public UESession()
	{
		NetManager = GLinkClient.GetInstance();
		NetManager.idZone = 0;
		NetManager.Attach(NetworkCallback);
		curSever = null;
		ReconnectTimes = 0u;
	}

	public bool Open()
	{
		UELogMan.LogMsg("Session Open!");
		if (NetManager.linkState == GLinkClient.LinkState.CLOSED)
		{
			return Connect();
		}
		return false;
	}

	public bool Close()
	{
		NetManager.Disconnect();
		PollIO.CloseIO();
		Broken = false;
		Connected = false;
		DoOvertimeCheck(false, 0, 0u);
		CleanUnHandledProtocols();
		return true;
	}

	public int NetworkCallback(Session Session, int evt)
	{
		switch (evt)
		{
		case 1:
			Connected = true;
			Broken = false;
			break;
		case 2:
			UELogMan.LogMsg("NetworkCallback ---- GNetDef.EVENT_DELSESSION:");
			Broken = true;
			Connected = false;
			mExitConnect = true;
			CleanUnHandledProtocols();
			break;
		}
		return 0;
	}

	private void ConnectThreadRun()
	{
		UESession uESession = null;
		UEGame uEGame = ((!object.ReferenceEquals(UEMainFrame.Get(), null)) ? UEMainFrame.Get().Game : null);
		if (uEGame != null)
		{
			uESession = uEGame.GameSession;
			if (uEGame.OnlineType == UEGame.ONLINE_TYPE.NORMAL_LOCAL)
			{
				UEServerMan serverListMan = UEGlobal.GetServerListMan();
				if (serverListMan != null)
				{
					curSever = serverListMan.GetSelectServer();
				}
			}
			else
			{
				curSever = uEGame.reconnectInfo.changeServerInfo;
			}
			if (uESession == null)
			{
				UELogMan.LogError("ConnectThreadReturn: session is null");
				return;
			}
			if (curSever == null)
			{
				UELogMan.LogError("ConnectThreadReturn: curserver is null");
				return;
			}
			mExitConnect = false;
			if (!uESession.NetManager.Connect(curSever.ServerAddress, curSever.RadomPort()))
			{
				UELogMan.LogError("ConnectThreadReturn: addr " + curSever.ServerAddress + ":" + curSever.RadomPort());
				uESession.NetManager.linkState = GLinkClient.LinkState.CLOSED;
			}
			else
			{
#if !UNITY_WEBGL || UNITY_EDITOR
				while (!Connected && !mExitConnect)
				{
					Thread.Sleep(100);
				}
#endif
			}
		}
		else
		{
			UELogMan.LogError("ConnectThreadReturn: game is null");
		}
	}

	private void ConnectThreadRunLS()
	{
		UEGame uEGame = ((!object.ReferenceEquals(UEMainFrame.Get(), null)) ? UEMainFrame.Get().Game : null);
		if (uEGame != null)
		{
			if (uEGame.OnlineType == UEGame.ONLINE_TYPE.NORMAL_LOCAL)
			{
				UEServerMan serverListMan = UEGlobal.GetServerListMan();
				if (serverListMan != null)
				{
					curSever = serverListMan.GetSelectServer();
				}
			}
			else
			{
				curSever = uEGame.reconnectInfo.changeServerInfo;
			}
			if (curSever == null)
			{
				UELogMan.LogError("ConnectThreadReturn: curserver is null");
				return;
			}
			mExitConnect = false;
			if (!NetManager.Connect(curSever.ServerAddress, curSever.RadomPort()))
			{
				UELogMan.LogError("ConnectThreadReturn: addr " + curSever.ServerAddress + ":" + curSever.RadomPort());
				NetManager.linkState = GLinkClient.LinkState.CLOSED;
			}
#if !UNITY_WEBGL || UNITY_EDITOR
			else
			{
				while (!Connected && !mExitConnect)
				{
					Thread.Sleep(100);
				}
			}
#endif
		}
		else
		{
			UELogMan.LogError("ConnectThreadReturn: game is null");
		}
	}

	private bool Connect()
	{
		ProtocolList.RegisterProtocols();
		mPrtclHander.RegisterPrtHandler();
		uint cnt;
		uint total;
		if (!GetOvertimeCnt(out cnt, out total))
		{
			DoOvertimeCheck(true, 0, 20000u);
		}
		if (NetManager != null)
		{
			NetManager.ChangeState(NetManager.session, StateDef.State_LoginClient);
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		ConnectThreadRun();
#else
		Thread thread = new Thread(ConnectThreadRun);
		thread.Start();
#endif
		return true;
	}

	public void ProcessProtocols()
	{
		if (NetManager.linkState == GLinkClient.LinkState.CLOSED)
		{
			CleanUnHandledProtocols();
			return;
		}
		if (mQueDelayProtocol.Count > 0)
		{
			int count = mQueDelayProtocol.Count;
			for (int i = 0; i < count; i++)
			{
				ProtocolData protocolData = mQueDelayProtocol.Dequeue() as ProtocolData;
				if (mPrtclHander.Process(protocolData.protocal) == 2)
				{
					mQueDelayProtocol.Enqueue(protocolData);
				}
			}
		}
		lock (mQueueLocker)
		{
			while (mQueNewProtocol.Count > 0)
			{
				ProtocolData protocolData2 = mQueNewProtocol.Dequeue() as ProtocolData;
				int num = mPrtclHander.Process(protocolData2.protocal);
				if (num == 2)
				{
					mQueDelayProtocol.Enqueue(protocolData2);
				}
			}
		}
		TickRequestPlayerBriefInfo();
	}

	private void CleanUnHandledProtocols()
	{
		if (mQueDelayProtocol.Count > 0)
		{
			mQueDelayProtocol.Clear();
		}
		lock (mQueueLocker)
		{
			if (mQueNewProtocol.Count > 0)
			{
				mQueNewProtocol.Clear();
			}
		}
	}

	public void RequestPlayerBriefInfo(long id)
	{
		if (id != 0 && !mPlayerBriefInfoLastGetTimeDic.ContainsKey(id) && !mPlayerBriefInfosDic.ContainsKey(id))
		{
			mPlayerBriefInfosDic.Add(id, true);
		}
	}

	private void TickRequestPlayerBriefInfo()
	{
		int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
		if (UEGlobal.GetGame() != null && mPlayerBriefInfoLastGetTimeDic.Count > 0)
		{
			List<long> list = new List<long>();
			Dictionary<long, int>.Enumerator enumerator = mPlayerBriefInfoLastGetTimeDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int num = enumerator.Current.Value - servGMTTime;
				if (num > 10 || num < 0)
				{
					list.Add(enumerator.Current.Key);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				mPlayerBriefInfoLastGetTimeDic.Remove(list[i]);
			}
		}
		if (mPlayerBriefInfosDic.Count <= 0)
		{
			return;
		}
		LongVector longVector = new LongVector();
		Dictionary<long, bool>.Enumerator enumerator2 = mPlayerBriefInfosDic.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			long key = enumerator2.Current.Key;
			if (UEGlobal.GetPlayerInfoCache() != null && UEGlobal.GetPlayerInfoCache().GetPlayerInfo(key) == null)
			{
				longVector.Add(key);
				mPlayerBriefInfoLastGetTimeDic.Add(key, servGMTTime);
			}
		}
		if (longVector.Count > 0)
		{
			UEC2SDlv.GetPlayerBriefInfo(longVector);
		}
		mPlayerBriefInfosDic.Clear();
	}

	public void LinkBroken(bool disconnect, string errTip = null)
	{
		UEMainFrame mf = UEMainFrame.Get();
		string stateName = (mf != null) ? mf.ClientState.ToString() : "null";
		UELogMan.LogError(string.Concat("LinkBroken disconnect:", disconnect, " state:", stateName, " reconnectTimes:", ReconnectTimes, " roleId:", (UEGlobal.GetGame() != null ? UEGlobal.GetGame().reconnectInfo.roleId : -1), " errTip:", errTip ?? string.Empty));
		Close();
		if (!disconnect)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("FAILED_TO_CONNECT"), string.Empty, null, null, null, null, false, true);
		}
		else if (CanDoReconnect())
		{
			if (ReconnectTimes < 5)
			{
				DoReconnect();
				return;
			}
			DlgFailedToLogin dlgFailedToLogin = UEGlobal.GetUIMan().OpenDialog<DlgFailedToLogin>();
			if (dlgFailedToLogin != null)
			{
				dlgFailedToLogin.SetWaitState(DlgFailedToLogin.RECONNET_STATE.RECONNET);
				dlgFailedToLogin.Reconnect();
				string errorReason = ((!string.IsNullOrEmpty(errTip)) ? errTip : UEGlobal.GetString("FAILED_TO_RECONNECT"));
				dlgFailedToLogin.SetErrorReason(errorReason);
			}
		}
		else
		{
			DlgFailedToLogin dlgFailedToLogin2 = UEGlobal.GetUIMan().OpenDialog<DlgFailedToLogin>();
			if (dlgFailedToLogin2 != null)
			{
				dlgFailedToLogin2.SetWaitState(DlgFailedToLogin.RECONNET_STATE.BACK_TO_LOGIN);
				dlgFailedToLogin2.Reconnect();
				string errorReason2 = ((!string.IsNullOrEmpty(errTip)) ? errTip : UEGlobal.GetString("LINK_BROKEN_NOTIFY"));
				dlgFailedToLogin2.SetErrorReason(errorReason2);
			}
		}
	}

	private bool CanDoReconnect()
	{
		if (UEMainFrame.Get() != null && !UEMainFrame.Get().AppPaused && UEGlobal.GetGame() != null && UEGlobal.GetGame().reconnectInfo.roleId > 0 && (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMEGAME || UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.RECONNECT))
		{
			if (UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.NEWBIE)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void DoBackToLogin()
	{
		ReconnectTimes = 0u;
		UEMainFrame.Get().LogoutGame(UEMainFrame.LOGOUT_TYPE.BACKLOGIN);
		UEGlobal.GetServerListMan().ResetChangeLineInfo();
	}

	public bool IsDisconnect()
	{
		return NetManager.linkState == GLinkClient.LinkState.CLOSED;
	}

	public void DoReconnect()
	{
		UEGame game = UEGlobal.GetGame();
		if (game != null)
		{
			game.OnlineType = UEGame.ONLINE_TYPE.NORMAL_LOCAL;
			game.reconnectInfo.flag = 0;
		}
		UELogMan.LogMsg(string.Concat("DoReconnect,set OnlineType=", UEGlobal.GetGame().OnlineType, " time=", UEGlobal.GetGame().GetServGMTTime()));
		UEMainFrame.Get().LogoutGame(UEMainFrame.LOGOUT_TYPE.RECONNECT);
		ReconnectTimes++;
		UELogin.Get().StartReconnect();
		UELogMan.LogMsg("Do Reconnect: " + ReconnectTimes);
	}

	public void DoReconnectWhenBackToGame()
	{
		if (Connected || NetManager.linkState != GLinkClient.LinkState.CLOSED)
		{
			UELogMan.LogMsg("DoReconnectWhenBackToGame--retrun: Connected: " + Connected + " linkState: " + NetManager.linkState);
			return;
		}
		ReconnectTimes = 0u;
		bool flag = CanDoReconnect();
		if (flag)
		{
			DoReconnect();
			UELogMan.LogMsg("DoReconnectWhenBackToGame--doreconnect: canreconnect: " + flag + " linkState: " + NetManager.linkState);
			return;
		}
		if (UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.GAMEGAME || UEMainFrame.Get().ClientState == UEMainFrame.CLIENT_STATE.RECONNECT)
		{
			DlgFailedToLogin dlgFailedToLogin = UEGlobal.GetUIMan().OpenDialog<DlgFailedToLogin>();
			if (dlgFailedToLogin != null)
			{
				dlgFailedToLogin.SetWaitState(DlgFailedToLogin.RECONNET_STATE.BACK_TO_LOGIN);
				dlgFailedToLogin.SetErrorReason(UEGlobal.GetString("LINK_BROKEN_NOTIFY"));
			}
			UELogMan.LogError("DoReconnectWhenBackToGame-popup: CannotDoReconnectBroken");
			return;
		}
		string text = string.Empty;
		if (UEGlobal.GetGame() != null)
		{
			text = UEGlobal.GetGame().reconnectInfo.roleId.ToString();
		}
		UELogMan.LogMsg(string.Concat("DoReconnectWhenBackToGame-notpopup: canreconnect: ", flag, " ClientState: ", UEMainFrame.Get().ClientState, " roleid: ", text));
	}

	public void DoOvertimeCheck(bool start, int idCheck, uint time)
	{
		if (start)
		{
			mOvertimeCheck.check = true;
			mOvertimeCheck.idCheck = idCheck;
			mOvertimeCheck.totalCnt = time;
			mOvertimeCheck.curCnt = 0u;
		}
		else
		{
			mOvertimeCheck.check = false;
		}
	}

	private void OnOvertimeHappen()
	{
		switch (mOvertimeCheck.idCheck)
		{
		case 0:
			mExitConnect = true;
			LinkBroken(true);
			break;
		case 1:
			LinkBroken(true);
			break;
		}
	}

	private bool GetOvertimeCnt(out uint cnt, out uint total)
	{
		cnt = 0u;
		total = 0u;
		if (mOvertimeCheck.check)
		{
			cnt = mOvertimeCheck.curCnt;
			total = mOvertimeCheck.totalCnt;
			return true;
		}
		return false;
	}

	public void Tick(uint reldeltime)
	{
		if (mOvertimeCheck.check)
		{
			mOvertimeCheck.curCnt += reldeltime;
			if (mOvertimeCheck.curCnt >= mOvertimeCheck.totalCnt)
			{
				mOvertimeCheck.check = false;
				OnOvertimeHappen();
				return;
			}
		}
		UEC2SCmd.GetCmdCache().Tick(reldeltime);
		if (Broken)
		{
			LinkBroken(true);
		}
	}

	public bool SendGameData(UEGSCmd gsCmd)
	{
		if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_GSCMD_NO_STATE_CHECK) && !IsSessionGameState())
		{
			return false;
		}
		LineData lineData = new LineData();
		lineData.command_data = gsCmd.Marshal();
		return SendNetData(lineData);
	}

	public bool SendNetData(Protocol protocol)
	{
		if (NetManager == null)
		{
			return false;
		}
		return NetManager.SendProtocol(protocol);
	}

	public void AddNewProtocol(Protocol protocol)
	{
		lock (mQueueLocker)
		{
			ProtocolData protocolData = new ProtocolData();
			protocolData.protocal = protocol;
			protocolData.receiveTime = 0u;
			mQueNewProtocol.Enqueue(protocolData);
		}
	}

	public void OnPrtcErrorInfo(Protocol protocol)
	{
		ErrorInfo errorInfo = (ErrorInfo)protocol;
		UELogMan.LogError(string.Concat("error code: ", (NET_ERROR)errorInfo.errcode, "(", errorInfo.errcode, ")"));
		UELogMan.LogError("error des: " + errorInfo.info.ToString());
		NET_ERROR errcode = (NET_ERROR)errorInfo.errcode;
		if (errcode == NET_ERROR.ERR_ACCOUNT_LOCKED || errcode == NET_ERROR.ERR_MULTI_LOGIN || errcode == NET_ERROR.ERR_NO_LINE_AVALIABLE)
		{
			string errTip = UEGlobal.GetNetErrorMsg((NET_ERROR)errorInfo.errcode) + UEGlobal.GetString("NEWLINE") + UEGlobal.GetString("CLICK_RECONNECT");
			LinkBroken(true, errTip);
			return;
		}
		Close();
		string errorReason = UEGlobal.GetNetErrorMsg((NET_ERROR)errorInfo.errcode) + UEGlobal.GetString("NEWLINE") + UEGlobal.GetString("CLICK_BACK_TO_LOGIN");
		DlgFailedToLogin dlgFailedToLogin = UEGlobal.GetUIMan().OpenDialog<DlgFailedToLogin>();
		if (dlgFailedToLogin != null)
		{
			dlgFailedToLogin.SetWaitState(DlgFailedToLogin.RECONNET_STATE.BACK_TO_LOGIN);
			dlgFailedToLogin.SetErrorReason(errorReason);
		}
	}

	public int AddRPC(Protocol rpcPrtcl)
	{
		if (rpcPrtcl == null)
		{
			return 0;
		}
		Dictionary<int, Protocol>.Enumerator enumerator = mDictRPC.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value == rpcPrtcl)
			{
				return enumerator.Current.Key;
			}
		}
		mCurRPC++;
		mDictRPC[mCurRPC] = rpcPrtcl;
		return mCurRPC;
	}

	public Protocol GetRPC(int hRPC)
	{
		Protocol value = null;
		mDictRPC.TryGetValue(hRPC, out value);
		return value;
	}

	public void DeleteRPC(int hRPC)
	{
		mDictRPC.Remove(hRPC);
	}

	public bool IsSessionGameState()
	{
		if (NetManager != null && NetManager.session != null)
		{
			return NetManager.session.GetCurState() == StateDef.State_DataExchgClient;
		}
		return false;
	}
}
