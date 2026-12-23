using System.Collections.Generic;
using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class UELogin
{
	public class LoginState
	{
		public const int NONE = 0;

		public const int NOTICE = 1;

		public const int SELSERVER = 2;

		public const int LOGIN = 3;

		public const int CREATE = 4;

		public const int SELECT = 5;
	}

	public class RoleStatus
	{
		public const int DEFAULT = 1;

		public const int DELETING = 2;

		public const int DELETED = 4;

		public const int BACKED = 8;

		public const int NEWRETURN = 16;

		public const int FROZEN = 32;

		public static bool IsStatusNormal(int status)
		{
			return (status & 1) != 0 || (status & 0x10) != 0;
		}

		public static bool IsStatusDeleting(int status)
		{
			return (status & 2) != 0;
		}
	}

	private long mSelectedRoleID;

	private static UELogin mInstance;

	private List<NetRoleInfo> mSelectRoleInfos = new List<NetRoleInfo>();

	private UEDemoPlayer[] mArraySelectDemos = new UEDemoPlayer[3];

	private UEDemoPlayer[,] mArrayCreateDemos = new UEDemoPlayer[7, 2];

	private float mPlayerYaw;

	private int mCurSelIndex = -1;

	private int mCurPageIndex = -1;

	private UELoginRoleConf mLoginConf;

	// Models flying above the login scene (LoginRoleConf.xml <SkyActor>), created on the first login state.
	private List<LoginSkyActor> mSkyActors = new List<LoginSkyActor>();

	private bool mSkyActorsCreated;

	public Octets osKey = new Octets();

	public Octets isKey = new Octets();

	private GameObject ManObj { get; set; }

	public int CurState { get; private set; }

	public UELoginRoleConf LoginConf
	{
		get
		{
			return mLoginConf;
		}
	}

	public UENoticeMan NoticeMan { get; private set; }

	public UEServerMan ServerListMan { get; private set; }

	public UELoginNoticeMan LoginNoticeMan { get; private set; }

	private UELogin()
	{
		string s = PlayerPrefs.GetString("selectedRoleId", "-1");
		long.TryParse(s, out mSelectedRoleID);
		ServerListMan = new UEServerMan();
		NoticeMan = new UENoticeMan();
		LoginNoticeMan = new UELoginNoticeMan();
	}

	public static UELogin Get()
	{
		if (mInstance == null)
		{
			mInstance = new UELogin();
		}
		return mInstance;
	}

	public void SetOriginalLinesInfo(LineList lineList)
	{
	}

	public void ShowCreateDemoPlayer(int prof, int gender)
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				bool visible = prof == i && gender == j;
				UEDemoPlayer uEDemoPlayer = mArrayCreateDemos[i, j];
				if (uEDemoPlayer != null)
				{
					uEDemoPlayer.Visible = visible;
				}
			}
		}
	}

	public void ShowSelectDemoPlayers(bool show)
	{
		for (int i = 0; i < mArraySelectDemos.Length; i++)
		{
			UEDemoPlayer uEDemoPlayer = mArraySelectDemos[i];
			if (uEDemoPlayer != null)
			{
				uEDemoPlayer.Visible = show;
			}
		}
	}

	private UEDemoPlayer GetRoleCreatePlayer(int prof, int gender)
	{
		if (mArrayCreateDemos[prof, gender] != null)
		{
			return mArrayCreateDemos[prof, gender];
		}
		if (mLoginConf == null)
		{
			return null;
		}
		UELoginRoleConf.CreateRoleInfo createRoleInfo = mLoginConf.GetCreateRoleInfo(prof, gender);
		if (createRoleInfo != null)
		{
			DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
			demoPlayerInfo.profession = createRoleInfo.prof;
			demoPlayerInfo.gender = createRoleInfo.gender;
			demoPlayerInfo.skinId = createRoleInfo.skin;
			demoPlayerInfo.weaponId = createRoleInfo.weapon;
			demoPlayerInfo.createrole = true;
			UEDemoPlayer uEDemoPlayer = new UEDemoPlayer(null);
			uEDemoPlayer.Init(demoPlayerInfo);
			uEDemoPlayer.SetPos(createRoleInfo.pos);
			uEDemoPlayer.SetDir(createRoleInfo.dir);
			SetChild(uEDemoPlayer);
			mArrayCreateDemos[prof, gender] = uEDemoPlayer;
			return mArrayCreateDemos[prof, gender];
		}
		return null;
	}

	// Camera for the notice / server list states: same view as the role select (the scene default may be under the map).
	private void FixLoginCamera(UELoginCamCtrl camCtrl)
	{
		if (camCtrl != null && mLoginConf != null && mLoginConf.GetSelectRoleInfo() != null)
		{
			camCtrl.FixPosDir(mLoginConf.GetSelectRoleInfo().camPos, mLoginConf.GetSelectRoleInfo().camDir);
		}
	}

	private void CreateSkyActors()
	{
		if (mSkyActorsCreated || mLoginConf == null)
		{
			return;
		}
		mSkyActorsCreated = true;
		List<UELoginRoleConf.SkyActorInfo> infos = mLoginConf.GetSkyActors();
		for (int i = 0; i < infos.Count; i++)
		{
			LoginSkyActor actor = LoginSkyActor.Create(infos[i]);
			if (actor != null)
			{
				mSkyActors.Add(actor);
			}
		}
	}

	private void ReleaseSkyActors()
	{
		for (int i = 0; i < mSkyActors.Count; i++)
		{
			mSkyActors[i].Release();
		}
		mSkyActors.Clear();
		mSkyActorsCreated = false;
	}

	public int SetLoginState(int state)
	{
		CurState = state;
		CreateSkyActors();
		UECamCtrlMan camCtrlMan = UEGlobal.GetCamCtrlMan();
		UELoginCamCtrl uELoginCamCtrl = ((camCtrlMan == null) ? null : camCtrlMan.GetCurCtrlAsLogin());
		switch (state)
		{
		case 1:
			UELogMan.LogMsg("Enter Login NOTICE State!");
			FixLoginCamera(uELoginCamCtrl);
			UEGlobal.GetUIMan().ChangeStage(UIStage.UIStageType.Login);
			LoginNoticeMan.StartLoadLoginNotice();
			NoticeMan.StartLoadNotice();
			break;
		case 2:
			UELogMan.LogMsg("Enter Login SELSERVER State!");
			FixLoginCamera(uELoginCamCtrl);
			UEGlobal.GetUIMan().ChangeStage(UIStage.UIStageType.Login);
			UEGlobal.GetUIMan().CloseDialog<DlgNotice>();
			ServerListMan.StartLoadServerList();
			break;
		case 3:
		{
			UELogMan.LogMsg("Enter Login LOGIN State!");
			UEGlobal.GetUIMan().ChangeStage(UIStage.UIStageType.Login);
			UEGlobal.GetUIMan().CloseDialog<DlgSelectRole>();
			UEGlobal.GetUIMan().CloseDialog<DlgCreateRole>();
			DlgLogin dlgLogin = UEGlobal.GetUIMan().OpenDialog<DlgLogin>();
			if (null != dlgLogin)
			{
				dlgLogin.EnableLoginOp(true);
			}
			for (int j = 0; j < mArraySelectDemos.Length; j++)
			{
				if (mArraySelectDemos[j] != null)
				{
					mArraySelectDemos[j].Release();
					mArraySelectDemos[j] = null;
				}
			}
			if (uELoginCamCtrl != null && mLoginConf.GetSelectRoleInfo() != null)
			{
				uELoginCamCtrl.FixPosDir(mLoginConf.GetSelectRoleInfo().camPos, mLoginConf.GetSelectRoleInfo().camDir);
			}
			for (int k = 0; k < mArraySelectDemos.Length; k++)
			{
				if (mArraySelectDemos[k] != null)
				{
					mArraySelectDemos[k].Visible = false;
				}
			}
			break;
		}
		case 5:
		{
			DlgLogin.OnLoginSucceeded();
			UEGlobal.GetUIMan().ChangeStage(UIStage.UIStageType.Login);
			UEGlobal.GetUIMan().CloseDialog<DlgLogin>();
			UEGlobal.GetUIMan().CloseDialog<DlgCreateRole>();
			ShowCreateDemoPlayer(-1, -1);
			DlgSelectRole dlgSelectRole = UEGlobal.GetUIMan().OpenDialog<DlgSelectRole>();
			if (dlgSelectRole != null)
			{
				dlgSelectRole.SelectRole(mSelectedRoleID);
			}
			if (uELoginCamCtrl != null && mLoginConf.GetSelectRoleInfo() != null)
			{
				uELoginCamCtrl.FixPosDir(mLoginConf.GetSelectRoleInfo().camPos, mLoginConf.GetSelectRoleInfo().camDir);
			}
			break;
		}
		case 4:
		{
			DlgLogin.OnLoginSucceeded();
			UEGlobal.GetUIMan().ChangeStage(UIStage.UIStageType.Login);
			UEGlobal.GetUIMan().CloseDialog<DlgLogin>();
			UEGlobal.GetUIMan().CloseDialog<DlgSelectRole>();
			UEGlobal.GetUIMan().OpenDialog<DlgCreateRole>();
			for (int i = 0; i < mArraySelectDemos.Length; i++)
			{
				if (mArraySelectDemos[i] != null)
				{
					mArraySelectDemos[i].Visible = false;
				}
			}
			ShowSelectDemoPlayers(false);
			WatchCreateDemo(1, 0);
			break;
		}
		}
		return 0;
	}

	public void WatchCreateDemo(int prof, int gender)
	{
		UELoginCamCtrl uELoginCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsLogin());
		UELoginRoleConf.CreateRoleInfo createRoleInfo = mLoginConf.GetCreateRoleInfo(prof, gender);
		if (uELoginCamCtrl != null && createRoleInfo != null)
		{
			UELoginCamCtrl.WatchParam watchParam = new UELoginCamCtrl.WatchParam();
			watchParam.CamPos = createRoleInfo.camPos;
			watchParam.CamDir = createRoleInfo.camDir;
			watchParam.CamAnim = new UECamAnimPlay();
			watchParam.CamAnim.AnimPathName = createRoleInfo.camAnimPath;
			watchParam.CamAnim.RelativeObject = GetRoleCreatePlayer(prof, gender);
			uELoginCamCtrl.StartWatch(watchParam);
			ShowCreateDemoPlayer(prof, gender);
		}
	}

	public void StartLoginWait()
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			DlgWaitingForLogin dlgWaitingForLogin = uIMan.OpenDialog<DlgWaitingForLogin>();
			if (dlgWaitingForLogin != null)
			{
				dlgWaitingForLogin.SetWaitState(DlgWaitingForLogin.WAIT_STATE.LOGIN_WAIT);
				dlgWaitingForLogin.SetVIPWait(false);
				dlgWaitingForLogin.ChangeDepth(UIDepthType.Top9);
				dlgWaitingForLogin.SetReconnect(false);
			}
			DlgLogin dialog = uIMan.GetDialog<DlgLogin>();
			if (dialog != null)
			{
				dialog.EnableLoginOp(false);
			}
		}
	}

	public void EndLoginWait()
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			DlgWaitingForLogin dialog = uIMan.GetDialog<DlgWaitingForLogin>();
			if (!(dialog == null) && dialog.IsShow())
			{
				dialog.SetWaitState(DlgWaitingForLogin.WAIT_STATE.LOGIN_WAIT);
				dialog.Close();
			}
		}
	}

	public void StartReconnect()
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			DlgFailedToLogin dlgFailedToLogin = UEGlobal.GetUIMan().OpenDialog<DlgFailedToLogin>();
			if (dlgFailedToLogin != null)
			{
				dlgFailedToLogin.SetWaitState(DlgFailedToLogin.RECONNET_STATE.RECONNETING);
				dlgFailedToLogin.Reconnect();
			}
		}
	}

	public void SetLoginQueueInfo(bool vip, int position)
	{
		UESession session = UEGlobal.GetSession();
		if (session == null || session.NetManager == null || session.NetManager.linkState == GLinkClient.LinkState.CLOSED)
		{
			return;
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan == null)
		{
			return;
		}
		DlgWaitingForLogin dlgWaitingForLogin = uIMan.GetDialog<DlgWaitingForLogin>();
		if (dlgWaitingForLogin == null)
		{
			dlgWaitingForLogin = uIMan.OpenDialog<DlgWaitingForLogin>();
		}
		if (dlgWaitingForLogin != null)
		{
			if (!dlgWaitingForLogin.IsShow())
			{
				dlgWaitingForLogin.Show();
			}
			if (dlgWaitingForLogin.GetWaitState() != DlgWaitingForLogin.WAIT_STATE.QUEUE)
			{
				dlgWaitingForLogin.Reset(vip, position);
				dlgWaitingForLogin.SetWaitState(DlgWaitingForLogin.WAIT_STATE.QUEUE);
				dlgWaitingForLogin.SetCurPosition(position);
			}
			else
			{
				dlgWaitingForLogin.SetCurPosition(position);
			}
		}
	}

	public void OnEndLoginState()
	{
		ReleaseSkyActors();
		NoticeMan.Release();
		LoginNoticeMan.Release();
		ServerListMan.Release();
		for (int i = 0; i < mArraySelectDemos.Length; i++)
		{
			if (mArraySelectDemos[i] != null)
			{
				mArraySelectDemos[i].Release();
				mArraySelectDemos[i] = null;
			}
		}
		for (int j = 0; j < 7; j++)
		{
			for (int k = 0; k < 2; k++)
			{
				if (mArrayCreateDemos[j, k] != null)
				{
					mArrayCreateDemos[j, k].Release();
					mArrayCreateDemos[j, k] = null;
				}
			}
		}
		UEMonoTools.DestroyAllChildren(ManObj, true);
	}

	public void AddRole(NetRoleInfo roleinfo, bool rolelist)
	{
		if (roleinfo == null)
		{
			return;
		}
		NetRoleInfo netRoleInfo = null;
		for (int i = 0; i < mSelectRoleInfos.Count; i++)
		{
			if (roleinfo.id == mSelectRoleInfos[i].id)
			{
				netRoleInfo = mSelectRoleInfos[i];
				break;
			}
		}
		if (netRoleInfo == null)
		{
			mSelectRoleInfos.Add(roleinfo);
			if (!rolelist && RoleStatus.IsStatusNormal(roleinfo.status))
			{
				mSelectedRoleID = roleinfo.id;
			}
		}
	}

	public void Init()
	{
		if (mLoginConf == null)
		{
			mLoginConf = UEXmlConfigMan.GetInstance().GetConfig<UELoginRoleConf>(UEXmlConfigMan.ConfigType.LoginRole);
		}
	}

	public void Tick(uint deltime)
	{
		if (CurState == 2 || CurState == 3)
		{
			ServerListMan.Tick();
		}
		for (int s = 0; s < mSkyActors.Count; s++)
		{
			mSkyActors[s].Tick(deltime * 0.001f);
		}
		for (int i = 0; i < mArraySelectDemos.Length; i++)
		{
			UEDemoPlayer uEDemoPlayer = mArraySelectDemos[i];
			if (uEDemoPlayer != null)
			{
				uEDemoPlayer.Tick(deltime);
			}
		}
		for (int j = 0; j < 7; j++)
		{
			for (int k = 0; k < 2; k++)
			{
				UEDemoPlayer uEDemoPlayer2 = mArrayCreateDemos[j, k];
				if (uEDemoPlayer2 != null)
				{
					uEDemoPlayer2.Tick(deltime);
				}
			}
		}
	}

	public void ClearRoleInfo()
	{
		mSelectRoleInfos.Clear();
	}

	public void UndoDeleteRole(long roleid)
	{
		int num = -1;
		for (int i = 0; i < mSelectRoleInfos.Count; i++)
		{
			if (roleid == mSelectRoleInfos[i].id)
			{
				num = i;
				break;
			}
		}
		if (num >= 0 && num < mSelectRoleInfos.Count)
		{
			if (mSelectRoleInfos[num] != null)
			{
				mSelectRoleInfos[num].status = 1;
			}
			mSelectedRoleID = roleid;
		}
	}

	public void DeleteRole(long roleid, int deleteTime)
	{
		int num = -1;
		for (int i = 0; i < mSelectRoleInfos.Count; i++)
		{
			if (roleid == mSelectRoleInfos[i].id)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			if (mSelectRoleInfos[num] != null)
			{
				mSelectRoleInfos[num].status = 2;
				mSelectRoleInfos[num].delete_time = deleteTime;
			}
			if (mSelectedRoleID == roleid)
			{
				mSelectedRoleID = GetValideRole();
			}
		}
	}

	public NetRoleInfo GetRoleInfo(long roleid)
	{
		for (int i = 0; i < mSelectRoleInfos.Count; i++)
		{
			if (roleid == mSelectRoleInfos[i].id)
			{
				return mSelectRoleInfos[i];
			}
		}
		return null;
	}

	public List<NetRoleInfo> GetRoleInfos()
	{
		return mSelectRoleInfos;
	}

	public long GetValideRole()
	{
		for (int i = 0; i < mSelectRoleInfos.Count; i++)
		{
			if (mSelectRoleInfos[i] != null && RoleStatus.IsStatusNormal(mSelectRoleInfos[i].status))
			{
				return mSelectRoleInfos[i].id;
			}
		}
		return -1L;
	}

	public void OnSelectDemoPlayer(int idx, DemoPlayerInfo info)
	{
		if (idx < 0 || mLoginConf == null || mLoginConf.GetSelectRoleInfo() == null)
		{
			return;
		}
		ShowSelectDemoPlayers(false);
		int num = idx % mArraySelectDemos.Length;
		int num2 = idx / mArraySelectDemos.Length;
		if (num2 != mCurPageIndex)
		{
			for (int i = 0; i < mArraySelectDemos.Length; i++)
			{
				if (mArraySelectDemos[i] != null)
				{
					mArraySelectDemos[i].Release();
					mArraySelectDemos[i] = null;
				}
			}
			mCurPageIndex = num2;
		}
		UEDemoPlayer uEDemoPlayer = null;
		if (mArraySelectDemos[num] == null)
		{
			uEDemoPlayer = new UEDemoPlayer(null);
			uEDemoPlayer.Init(info);
			uEDemoPlayer.SetPos(mLoginConf.GetSelectRoleInfo().pos);
			SetChild(uEDemoPlayer);
			mArraySelectDemos[num] = uEDemoPlayer;
		}
		else
		{
			uEDemoPlayer = mArraySelectDemos[num];
		}
		if (uEDemoPlayer != null)
		{
			mSelectedRoleID = ((info == null) ? 0 : info.pid);
			mCurSelIndex = num;
			uEDemoPlayer.Visible = true;
			mPlayerYaw = Quaternion.LookRotation(mLoginConf.GetSelectRoleInfo().dir).eulerAngles.y;
		}
		SetSelPlayerDir();
	}

	public bool ProcessMessage(UEMsg msg)
	{
		int id = msg.id;
		if (id == 300)
		{
			OnMsgRotate(msg);
		}
		return true;
	}

	private void OnMsgRotate(UEMsg msg)
	{
		float num = msg.param1;
		mPlayerYaw -= num * 0.4f / UEMainFrame.Get().ScreenScale;
		while (mPlayerYaw < 0f)
		{
			mPlayerYaw += 360f;
		}
		while (mPlayerYaw > 360f)
		{
			mPlayerYaw -= 360f;
		}
		SetSelPlayerDir();
	}

	private void SetSelPlayerDir()
	{
		if (mCurSelIndex >= 0 && mCurSelIndex < mArraySelectDemos.Length)
		{
			UEDemoPlayer uEDemoPlayer = mArraySelectDemos[mCurSelIndex];
			if (uEDemoPlayer != null)
			{
				Quaternion quaternion = Quaternion.Euler(new Vector3(0f, mPlayerYaw, 0f));
				uEDemoPlayer.SetDir(quaternion * Vector3.forward);
			}
		}
	}

	private void SetChild(UEDemoPlayer demoPlayer)
	{
		if (ManObj == null)
		{
			ManObj = UEMonoTools.NewGameObject("LoginDemoPlayers");
			Object.DontDestroyOnLoad(ManObj);
		}
		if (demoPlayer != null && ManObj != null)
		{
			demoPlayer.SetParent(ManObj.transform);
		}
	}
}
