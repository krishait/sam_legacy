using System;
using System.Collections.Generic;
using GNET.Common;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UEConfig
{
	public enum TargetSelectStrategy
	{
		NORMAL = 0,
		NEAREST = 1,
		COUNTER_ATTACK = 2
	}

	public struct SystemSetting
	{
		public bool MusicOpen;

		public float MusicVolume;

		public bool SoundOpen;

		public float SoundVolume;

		public int GeneralLevel;

		public bool FastMode;

		public bool Set3DTouch;

		public TargetSelectStrategy targetStrategy;

		public int EffectLevel;

		public int ShadowLevel;

		public int PlayerMaxShowNum;

		public int NPCMaxShowNum;

		public float MonsterViewRadius;

		public float SevNPCViewRadius;

		public float MatterViewRadius;

		public float GrassViewRadius;

		public float NameShowRadius;

		public int NpcNameMaxNum;

		public int[] ChatMsgMaxNums;

		public bool IsLoadUITexture;

		public bool[] IsLoadUIModels;

		public bool IsCacheDemoPlayer;

		public bool[] IsLoadEffects;

		public bool IsMusicOn;

		public bool IsSoundOn;

		public float HomeLandObjViewRadius;
	}

	public enum UIModelID
	{
		MISC_NORMAL_DIALOG = 0,
		MISC_FULL_SCREEN = 1,
		PLAYER_SWITCH_PROF = 2,
		PLAYER_HELP_HINT = 3,
		PLAYER_OBSERVE = 4,
		PLAYER_SKILL_PREVIEW = 5,
		PLAYER_SKILL_DEMO = 6,
		NPC_SKILL_TARGET = 7,
		PLAYER_EQUIP_DEMO = 8,
		PLAYER_SKIN = 9,
		NPC_SERVANT_INFO = 10,
		NPC_SERVANT_SHAPE = 11,
		NPC_SERVANT_LOTTERY = 12,
		WEPON_FLASH = 13,
		MOUNT = 14,
		WING = 15,
		EQUIPADVANCE = 16,
		COUNT = 17
	}

	public enum ScreenShotType
	{
		SST_FULL = 0,
		SST_MAINCAMERA = 1,
		SST_WATERMARK = 2,
		SST_SHARE = 3
	}

	public enum CameraCtrlTypeForFight
	{
		None = 0,
		ShowInScreen = 1,
		Lock = 2
	}

	public enum DlgSelectIndexEnum
	{
		CURINDEX_DLGTASKMAIN = 0,
		CURINDEX_DLGDUNGEON = 1,
		CURINDEX_DLGADVENTUREMAIN = 2,
		CURINDEX_DLGADVENTURELEVEL = 3,
		CURINDEX_DLGINVENTORY = 4,
		COUNT = 5
	}

	public class PushInfo
	{
		public int id;

		public int time;
	}

	public class PopUpPushData
	{
		public int listNum;

		public List<PushInfo> LoginDatas = new List<PushInfo>();

		public void UnMarshal(OctetsStreamLE os)
		{
			listNum = os.unmarshal_int();
			LoginDatas.Clear();
			for (int i = 0; i < listNum; i++)
			{
				PushInfo pushInfo = new PushInfo();
				pushInfo.id = os.unmarshal_int();
				pushInfo.time = os.unmarshal_int();
				LoginDatas.Add(pushInfo);
			}
		}

		public OctetsStreamLE Marshal(OctetsStreamLE os)
		{
			os.marshal(LoginDatas.Count);
			for (int i = 0; i < LoginDatas.Count; i++)
			{
				os.marshal(LoginDatas[i].id);
				os.marshal(LoginDatas[i].time);
			}
			return os;
		}

		public void ClearOutTime()
		{
			if (UEGlobal.GetGame() == null)
			{
				return;
			}
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			List<PushInfo> list = new List<PushInfo>();
			for (int i = 0; i < LoginDatas.Count; i++)
			{
				if (UETimeUtil.InSameDay(servGMTTime, LoginDatas[i].time, true))
				{
					list.Add(LoginDatas[i]);
				}
			}
			LoginDatas = list;
			listNum = LoginDatas.Count;
		}
	}

	public struct GameSetting
	{
		public sbyte PVPMask;

		public bool isGameCam2DMode;

		public uint traceTask;

		public uint traceBranchTask;

		public bool autoReborn;

		public bool autoFatigueClear;

		public bool autoMatchOk;

		public bool useAOESkill;

		public bool useBreakSkill;

		public bool useDefenseSkill;

		public bool useBurstSkill;

		public bool teamInvited;

		public bool autoPlayTeamVoice;

		public bool friendInvited;

		public bool modifyCamWhenCastSkill;

		public bool joyStickFollow;

		public bool autoPlayLeagueVoice;

		public bool autoPlayWorldVoice;

		public bool isReceivePush;

		public bool KakaoRewardFinished;

		public bool autoAgreeLeaderInvite;

		public bool useServantSkill;

		public bool autoQuickGotoWithItem;

		public bool hasClickOpenServerBtn;

		public bool isPopWelfarePackage;

		public int lastSetPopWelfarePackageTime;

		public bool CanShowPageNotice;

		public int LastShowPageNoticeTime;

		public bool modifyJoystickCam;

		public bool modify2dViewCam;

		public CameraCtrlTypeForFight FightCamType;

		public int LastSendProfileTime;
	}

	public struct DebugSetting
	{
		public float hostSpeed;

		public bool showStatistic;

		public bool showBound;

		public bool showID;

		public bool showPos;

		public bool showState;

		public bool showCollide;

		public bool showLocalChat;

		public bool showHP;

		public bool changeText;

		public bool showClientInfo;
	}

	public const int GAME_CONFIG_VERSION = 18;

	public const float SCREEN_WIDTH_STANDARD = 1024f;

	public const float SCREEN_HEIGHT_STANDARD = 768f;

	public const float MAX_FALL_SPEED = 20f;

	public const float INVALID_POS_Y = 99999f;

	public const float MAX_DISTERR_THRESH = 0.1f;

	public const float BACK_TOWN_PROGRESS_SEC = 5f;

	public const float TAB_SELECT_DIST = 50f;

	public const float NPC_INTERACT_DIST = 5f;

	public const float NPC_UNMARK_ENEMY_DIST = 20f;

	public const float NPC_MOVE_DRAG_DIST = 15f;

	public const float NPC_MAX_VIS_RADIUS = 500f;

	public const float PLAYER_TOUCH_RADIUS = 0.3f;

	public const float SHOW_SHADOW_RADIUS = 20f;

	public const float CAM_HIDE_HOST_DIST = 1f;

	public const float CAM_HIDE_HOST_PITCH = -60f;

	public const float MATTER_MAX_VIS_RADIUS = 500f;

	public const float MAX_SHOW_NAME_DIS = 50f;

	public const uint NPC_DISSOVE_CNT = 2000u;

	public const uint NPC_FADE_IN_OUT_CNT = 2000u;

	public const uint PLAYER_FADE_IN_OUT_CNT = 2000u;

	public const uint HOST_PREPARE_FIGHTING_CNT = 10000u;

	public const uint HOST_OUTOFFIGHTING_CNT = 1000u;

	public const uint PLAYER_OUTOFFIGHTING_CNT = 7000u;

	public const uint PLAYER_RAGEUPDATE_CNT = 100u;

	public const uint PlAYER_MOUNT_FADE_IN_OUT_CNT = 1000u;

	public const uint GATHER_HINT_CNT = 10000u;

	public const uint TEAM_DUNGEON_NOTIFY_CNT = 10000u;

	public const uint BUTTONA_LONGPRESS_GAP = 355u;

	public const uint SKILLBUTTONS_AVOIDE_REPEATCLICK = 350u;

	public const int SKILLRUNES_COUNT = 19;

	public const uint HIDE_COUNTER_PERIOD = 8000u;

	public const uint PATE_TEXT_COUNTER_PERIOD = 2000u;

	public const int PLAYER_PK_LEVEL_REQ = 30;

	public const int PLAYER_HUG_MAX_DIST = 5;

	public const int PLAYER_HUG_MIN_LEVEL = 28;

	public const int PLAYER_MOUNT_MULTI_MIN_LEVEL = 28;

	public const int PLAYER_MOUNT_MULTI_MAX_DIST = 8;

	public const int PACK_INIT_NUM = 48;

	public const int NAME_HIDE_DIST_BOSS = 50;

	public const int NAME_HIDE_DIST_NPC = 12;

	public const int LOW_COLOR_LEVEL = 20;

	public const int LOGIN_INSTANCE_ID = 0;

	public const int CAPITAL_CITY_ID = 4;

	public static readonly Vector3 LOGIN_INIT_POS = new Vector3(0f, 3f, 0f);

	public const string EASY_TOUCH_RES = "EasyTouchRes&EasyTouch";

	public const string TARGET_MARK = "Effect&Program&Prefabs&ZhiXiangBiao";

	public const string TARGET_MARK_EFFECT = "Effect&Program&Prefabs&ZhiXiangBiao_enter";

	public const string ERROR_MODEL_PATH = "Model&Error&Error.mod";

	public const string SUBOBJ_MODEL_PATH = "Model&NPC&monster&TouMingGuai&ZiWuTi.mod";

	public const string QTE_CLICK_EFFECT = "Effect&UI&Prefabs&UI_ZS_QTE_AnNiu";

	public const string QTE_INIT_EFFECT = "Effect&UI&Prefabs&UI_DianJin_Lan_XunHuan";

	public const string LEVEL_UP_EFFECT = "Effect&CommonEffect&BUFF&Prefabs&PLAY_ShengJi";

	public const string MEET_WALL_EFFECT = "Effect&Program&Prefabs&PengQiang";

	public const string PLAYER_IN_WORLD_EFFECT = "Effect&Program&Prefabs&CHUANSONG00&CHUANSONG_DaoDa01";

	public const string PLAYER_OUT_WORLD_EFFECT = "Effect&Program&Prefabs&CHUANSONG00&CHUANSONG_LiKai00";

	public const string NAV_MARK = "";

	public const string SKILL_PREVIEW_TARGET = "Model&NPC&monster&XunLianJiaRen&XunLianJiaRen.mod";

	public const string REVIVE_EFFECT = "Effect&Program&Prefabs&CHUANSONG00&CHUANSONG_LiKai00";

	public const string MUSIC_OPEN_KEY = "SysSetMusicOpen";

	public const string MUSIC_VOLUME_KEY = "SysSetMusicVolume";

	public const string SOUND_OPEN_KEY = "SysSetSoundOpen";

	public const string SOUND_VOLUME_KEY = "SysSetSoundVolume";

	public const string GENERAL_SETTING_KEY = "SysSetGeneralLevel";

	public const string FAST_MODE_KEY = "SysSetFastMode";

	public const string TOUCH_3D_OPEN = "SysSet3Dtouch";

	public const string TARGET_SELECT_STRATEGY = "TargetSelectStrategy";

	public const string HOST_PLAYER_ID_KEY = "HostPlayerID";

	public const string TASK_DATA = "Data";

	public const string ShaderForShadowReceiverMesh = "UE/Shadow_Receiver";

	public const string weaponTexRoot = "Texture&TexForWeapon&";

	public const string weaponEffectRoot = "Effect&weapon_shengji&Prefabs&";

	public const string weaponShader = "UE/Weapon/Weapon";

	public const string weaponShaderCullOff = "UE/Weapon/Weapon_cull_off";

	public const int MOUNT_STAGE_MAX = 20;

	public const int MOUNT_STAR_MAX = 10;

	public const float MOUNT_AUTO_RIDE = 2f;

	public const string NPC_HEAD_TASK_ICON = "head3d_taskmonster_ico";

	public const string HOST_ROBOT_ICON = "map_autofight_ico";

	public const string DUNGEON_SPRITE_ROOT = "Interface&Atlas&Textures&Source_Dungeon&";

	public const int MAX_USERNAME_LENGTH = 24;

	private bool mIsDefaultState = true;

	public SystemSetting SysSet;

	public GameSetting GameSet;

	public DebugSetting DebugSet;

	public PopUpPushData PushData;

	public List<int> DlgSelectIndexValue = new List<int>();

	private UECounter mCntSaveConf;

	public bool IsDefaultState
	{
		get
		{
			return mIsDefaultState;
		}
		private set
		{
		}
	}

	public UEConfig()
	{
		mCntSaveConf = new UECounter();
		mCntSaveConf.period = 180000u;
		mCntSaveConf.Reset();
	}

	private void DefaultGeneralSetting(ref SystemSetting ss)
	{
		ss.GeneralLevel = 0;
		ss.PlayerMaxShowNum = 5;
		ss.NPCMaxShowNum = 10;
		ss.EffectLevel = 0;
		ss.GrassViewRadius = 15f;
		ss.MonsterViewRadius = 15f;
		ss.SevNPCViewRadius = 15f;
		ss.MatterViewRadius = 15f;
		ss.ShadowLevel = 0;
		ss.HomeLandObjViewRadius = 15f;
	}

	private void TestGeneralSetting(ref SystemSetting ss)
	{
		ss.GeneralLevel = 2;
		ss.PlayerMaxShowNum = 50;
		ss.NPCMaxShowNum = 50;
		ss.EffectLevel = 1;
		ss.GrassViewRadius = 50f;
		ss.MonsterViewRadius = 50f;
		ss.SevNPCViewRadius = 50f;
		ss.MatterViewRadius = 50f;
		ss.ShadowLevel = 2;
		ss.HomeLandObjViewRadius = 50f;
	}

	public void ApplySystemSetting(bool save = true)
	{
		SetGeneralSettingLvl(SysSet.GeneralLevel);
		ApplyMusicSoundSetting();
		if (save)
		{
			SaveSystemSetting();
		}
	}

	public void ApplyMusicSoundSetting()
	{
		if (UEEngineRoot.SoundMan != null)
		{
			UEEngineRoot.SoundMan.SetMusicVolume((!SysSet.MusicOpen) ? 0f : SysSet.MusicVolume);
			UEEngineRoot.SoundMan.SetSoundVolume((!SysSet.SoundOpen) ? 0f : SysSet.SoundVolume);
		}
	}

	public bool Init()
	{
		DefaultGameSetting(ref GameSet);
		PushData = new PopUpPushData();
		DefaultDebugSetting(ref DebugSet);
		LoadSystemSetting();
		LoadDlgIndexSetting();
		ApplySystemSetting(false);
		SamClientSettings.ApplyFps();
		return true;
	}

	public void SetGeneralSettingLvl(int lvl)
	{
		if (lvl < 0)
		{
			TestGeneralSetting(ref SysSet);
			return;
		}
		UESystemSettingConfig config = UEXmlConfigMan.GetInstance().GetConfig<UESystemSettingConfig>(UEXmlConfigMan.ConfigType.SystemSetting);
		if (config == null)
		{
			DefaultGeneralSetting(ref SysSet);
			return;
		}
		int num = 3;
		DetailSetting detailSetting = config.GetDetailSetting((!SysSet.FastMode) ? lvl : num);
		if (detailSetting == null)
		{
			DefaultGeneralSetting(ref SysSet);
			return;
		}
		SysSet.GeneralLevel = lvl;
		SysSet.EffectLevel = detailSetting.EffectLevel;
		SysSet.ShadowLevel = detailSetting.ShadowLevel;
		SysSet.PlayerMaxShowNum = detailSetting.PlayerMaxShowNum;
		SysSet.NPCMaxShowNum = detailSetting.NPCMaxShowNum;
		SysSet.MatterViewRadius = detailSetting.MatterViewRadius;
		SysSet.GrassViewRadius = detailSetting.GrassViewRadius;
		SysSet.NameShowRadius = detailSetting.NameShowRadius;
		SysSet.NpcNameMaxNum = detailSetting.NpcNameMaxNum;
		SysSet.ChatMsgMaxNums = detailSetting.ChatMsgMaxNums;
		SysSet.IsLoadUITexture = detailSetting.IsLoadUITexture;
		SysSet.IsCacheDemoPlayer = detailSetting.IsCacheDemoPlayer;
		SysSet.IsLoadUIModels = detailSetting.IsLoadUIModels;
		SysSet.IsLoadEffects = detailSetting.IsLoadEffects;
		SysSet.IsMusicOn = detailSetting.IsMusicOn;
		SysSet.IsSoundOn = detailSetting.IsSoundOn;
		SysSet.HomeLandObjViewRadius = detailSetting.HomeLandObjViewRadius;
		OnGeneralSettingLvlSet();
		if (!GameSet.isGameCam2DMode && lvl == 0)
		{
			Set2DCamera(true);
		}
	}

	private void OnGeneralSettingLvlSet()
	{
		if (!SysSet.IsCacheDemoPlayer && UEGlobal.GetDemoPlayerMan() != null)
		{
			UEGlobal.GetDemoPlayerMan().Release();
		}
		UEEngineRoot.Root.CleaningUpMemory(true);
	}

	public void ApplyLevelSoundSetting()
	{
		if (!SysSet.IsSoundOn || !SysSet.IsMusicOn)
		{
			if (!SysSet.IsSoundOn)
			{
				UEGlobal.GetConfig().SysSet.SoundOpen = false;
			}
			if (!SysSet.IsMusicOn)
			{
				UEGlobal.GetConfig().SysSet.MusicOpen = false;
			}
			ApplyMusicSoundSetting();
			SaveSystemSetting();
			DlgGameSetting dialog = UEGlobal.GetUIMan().GetDialog<DlgGameSetting>();
			if (dialog != null)
			{
				dialog.UpdateSoundSetting();
			}
		}
	}

	public void Tick(uint deltime)
	{
		SamClientSettings.EnforceFps();
		if (UEGlobal.IsSessionGameState() && !mIsDefaultState)
		{
			mCntSaveConf.IncCounter(deltime);
			SaveGameConfigs();
		}
	}

	public void DefaultGameSetting(ref GameSetting gs)
	{
		gs.PVPMask = UENetDef.PVP_ATTACK_MODEL.PVPMODEL_JUSTICE;
		gs.isGameCam2DMode = false;
		gs.traceTask = 0u;
		gs.traceBranchTask = 0u;
		gs.autoReborn = true;
		gs.autoFatigueClear = false;
		gs.autoMatchOk = true;
		gs.useAOESkill = true;
		gs.useBreakSkill = true;
		gs.useDefenseSkill = true;
		gs.useBurstSkill = true;
		gs.teamInvited = false;
		gs.autoPlayTeamVoice = true;
		gs.friendInvited = false;
		gs.modifyCamWhenCastSkill = true;
		gs.joyStickFollow = true;
		gs.autoPlayLeagueVoice = true;
		gs.autoPlayWorldVoice = false;
		gs.isReceivePush = true;
		gs.KakaoRewardFinished = false;
		gs.autoAgreeLeaderInvite = true;
		gs.useServantSkill = true;
		gs.autoQuickGotoWithItem = true;
		gs.hasClickOpenServerBtn = false;
		gs.isPopWelfarePackage = true;
		gs.lastSetPopWelfarePackageTime = 0;
		gs.CanShowPageNotice = true;
		gs.LastShowPageNoticeTime = 0;
		gs.modifyJoystickCam = true;
		gs.modify2dViewCam = true;
		gs.FightCamType = CameraCtrlTypeForFight.ShowInScreen;
		gs.LastSendProfileTime = 0;
		mIsDefaultState = true;
	}

	public void DefaultDebugSetting(ref DebugSetting ds)
	{
		ds.hostSpeed = 0f;
	}

	public void DefaultGameConfigs()
	{
		if (mCntSaveConf != null)
		{
			mCntSaveConf.Reset();
		}
		UEWorldEvent.EventRecord.ResetWorldOnceEventRecords();
		if (UEGlobal.GetHelpMan() != null)
		{
			UEGlobal.GetHelpMan().ResetData();
		}
		DefaultGameSetting(ref GameSet);
		PushData = new PopUpPushData();
	}

	public OctetsStreamLE MarshalGameConfig()
	{
		OctetsStreamLE octetsStreamLE = new OctetsStreamLE();
		octetsStreamLE.marshal(18);
		octetsStreamLE = UEWorldEvent.EventRecord.Marshal(octetsStreamLE);
		if (UEGlobal.GetHelpMan() != null)
		{
			octetsStreamLE = UEGlobal.GetHelpMan().Marshal(octetsStreamLE);
		}
		MarshalGameSetting(octetsStreamLE);
		if (PushData != null)
		{
			PushData.Marshal(octetsStreamLE);
		}
		return octetsStreamLE;
	}

	public void UnMarshalGameConfig(OctetsStreamLE os)
	{
		if (os != null)
		{
			int num = os.unmarshal_int();
			UEWorldEvent.EventRecord.UnMarshal(os, num);
			if (UEGlobal.GetHelpMan() != null)
			{
				UEGlobal.GetHelpMan().UnMarshal(os, num);
			}
			UnMarshalGameSetting(os, num);
			if (PushData != null && num >= 18)
			{
				PushData.UnMarshal(os);
			}
			mIsDefaultState = false;
		}
	}

	public void SaveGameConfigs(bool force = false)
	{
		if ((!force && !mCntSaveConf.IsFull()) || !UEGlobal.IsSessionGameState() || mIsDefaultState)
		{
			return;
		}
		UESession session = UEGlobal.GetSession();
		if (session != null && session.Connected)
		{
			OctetsStreamLE octetsStreamLE = MarshalGameConfig();
			if (octetsStreamLE != null)
			{
				UEC2SDlv.SetGameConfig(octetsStreamLE);
			}
			mCntSaveConf.Reset();
		}
	}

	public OctetsStreamLE MarshalGameSetting(OctetsStreamLE os)
	{
		os.marshal(GameSet.PVPMask);
		os.marshal(GameSet.traceTask);
		os.marshal(GameSet.isGameCam2DMode);
		os.marshal(GameSet.traceBranchTask);
		os.marshal(GameSet.autoReborn);
		os.marshal(GameSet.useAOESkill);
		os.marshal(GameSet.useBreakSkill);
		os.marshal(GameSet.useDefenseSkill);
		os.marshal(GameSet.useBurstSkill);
		os.marshal(GameSet.teamInvited);
		os.marshal(GameSet.autoPlayTeamVoice);
		os.marshal(GameSet.friendInvited);
		os.marshal(GameSet.modifyCamWhenCastSkill);
		os.marshal(GameSet.joyStickFollow);
		os.marshal(GameSet.autoPlayLeagueVoice);
		os.marshal(GameSet.autoPlayWorldVoice);
		os.marshal(GameSet.autoFatigueClear);
		os.marshal(GameSet.isReceivePush);
		os.marshal(GameSet.autoMatchOk);
		os.marshal(GameSet.KakaoRewardFinished);
		os.marshal(GameSet.autoAgreeLeaderInvite);
		os.marshal(GameSet.useServantSkill);
		os.marshal(GameSet.autoQuickGotoWithItem);
		os.marshal(GameSet.hasClickOpenServerBtn);
		os.marshal(GameSet.isPopWelfarePackage);
		os.marshal(GameSet.lastSetPopWelfarePackageTime);
		os.marshal(GameSet.CanShowPageNotice);
		os.marshal(GameSet.LastShowPageNoticeTime);
		os.marshal(GameSet.modifyJoystickCam);
		os.marshal(GameSet.modify2dViewCam);
		os.marshal((int)GameSet.FightCamType);
		os.marshal(GameSet.LastSendProfileTime);
		return os;
	}

	public bool UnMarshalGameSetting(OctetsStreamLE os, int confver)
	{
		if (confver < 2)
		{
			return false;
		}
		GameSet.PVPMask = os.unmarshal_sbyte();
		if (confver < 3)
		{
			return false;
		}
		GameSet.traceTask = os.unmarshal_uint();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			hostTaskMan.SetTraceBountyTask(GameSet.traceTask);
		}
		if (confver < 4)
		{
			return false;
		}
		GameSet.isGameCam2DMode = os.unmarshal_boolean();
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetGameCamCtrl());
		if (uEGameCamCtrl != null)
		{
			uEGameCamCtrl.Set2DMode(GameSet.isGameCam2DMode);
		}
		if (confver < 5)
		{
			return false;
		}
		GameSet.traceBranchTask = os.unmarshal_uint();
		if (hostTaskMan != null)
		{
			hostTaskMan.SetTraceBranchTask(GameSet.traceBranchTask);
		}
		if (confver < 6)
		{
			return false;
		}
		GameSet.autoReborn = os.unmarshal_boolean();
		GameSet.useAOESkill = os.unmarshal_boolean();
		GameSet.useBreakSkill = os.unmarshal_boolean();
		GameSet.useDefenseSkill = os.unmarshal_boolean();
		GameSet.useBurstSkill = os.unmarshal_boolean();
		GameSet.teamInvited = os.unmarshal_boolean();
		GameSet.autoPlayTeamVoice = os.unmarshal_boolean();
		GameSet.friendInvited = os.unmarshal_boolean();
		if (confver < 7)
		{
			return false;
		}
		GameSet.modifyCamWhenCastSkill = os.unmarshal_boolean();
		GameSet.joyStickFollow = os.unmarshal_boolean();
		DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
		if (dialog != null)
		{
			dialog.SetDynamicJoystic(GameSet.joyStickFollow);
		}
		GameSet.autoPlayLeagueVoice = os.unmarshal_boolean();
		GameSet.autoPlayWorldVoice = os.unmarshal_boolean();
		if (confver < 8)
		{
			return false;
		}
		GameSet.autoFatigueClear = os.unmarshal_boolean();
		if (confver < 9)
		{
			ApplyPushSetting(false);
			return false;
		}
		GameSet.isReceivePush = os.unmarshal_boolean();
		ApplyPushSetting(GameSet.isReceivePush);
		if (confver < 10)
		{
			return false;
		}
		GameSet.autoMatchOk = os.unmarshal_boolean();
		if (confver < 11)
		{
			return false;
		}
		GameSet.KakaoRewardFinished = os.unmarshal_boolean();
		if (confver < 12)
		{
			return false;
		}
		GameSet.autoAgreeLeaderInvite = os.unmarshal_boolean();
		GameSet.useServantSkill = os.unmarshal_boolean();
		GameSet.autoQuickGotoWithItem = os.unmarshal_boolean();
		if (confver < 13)
		{
			return false;
		}
		GameSet.hasClickOpenServerBtn = os.unmarshal_boolean();
		if (confver < 14)
		{
			return false;
		}
		GameSet.isPopWelfarePackage = os.unmarshal_boolean();
		GameSet.lastSetPopWelfarePackageTime = os.unmarshal_int();
		if (confver < 15)
		{
			return false;
		}
		GameSet.CanShowPageNotice = os.unmarshal_boolean();
		GameSet.LastShowPageNoticeTime = os.unmarshal_int();
		if (confver < 16)
		{
			return false;
		}
		GameSet.modifyJoystickCam = os.unmarshal_boolean();
		GameSet.modify2dViewCam = os.unmarshal_boolean();
		GameSet.FightCamType = (CameraCtrlTypeForFight)os.unmarshal_int();
		if (confver < 17)
		{
			return false;
		}
		GameSet.LastSendProfileTime = os.unmarshal_int();
		if (confver < 18)
		{
			return false;
		}
		return true;
	}

	public void ApplyPushSetting(bool doReceivePush)
	{
		if (UEDistrictConf.IsEnableLocalNotify() && UEGlobal.IsUseChannelSDK())
		{
			UEPlatformUtil.Get().StopOrResumeJPush(!doReceivePush);
		}
	}

	public void SaveSystemSetting()
	{
		try
		{
			PlayerPrefs.SetString("SysSetMusicOpen", SysSet.MusicOpen.ToString());
			PlayerPrefs.SetString("SysSetMusicVolume", SysSet.MusicVolume.ToString(System.Globalization.CultureInfo.InvariantCulture));
			PlayerPrefs.SetString("SysSetSoundOpen", SysSet.SoundOpen.ToString());
			PlayerPrefs.SetString("SysSetSoundVolume", SysSet.SoundVolume.ToString(System.Globalization.CultureInfo.InvariantCulture));
			PlayerPrefs.SetString("SysSetGeneralLevel", SysSet.GeneralLevel.ToString());
			PlayerPrefs.SetString("SysSetFastMode", SysSet.FastMode.ToString());
			PlayerPrefs.SetString("SysSet3Dtouch", SysSet.Set3DTouch.ToString());
			PlayerPrefs.SetInt("TargetSelectStrategy", (int)SysSet.targetStrategy);
			PlayerPrefs.Save();
			UELogMan.LogMsg(string.Format("[UEConfig] Saved settings: GeneralLevel={0}, MusicOpen={1}, MusicVol={2}, SoundOpen={3}, SoundVol={4}", SysSet.GeneralLevel, SysSet.MusicOpen, SysSet.MusicVolume, SysSet.SoundOpen, SysSet.SoundVolume));
		}
		catch (Exception ex)
		{
			UELogMan.LogError("[UEConfig] SaveSystemSetting error: " + ex.Message);
		}
	}

	public void LoadSystemSetting()
	{
		try
		{
			string value = PlayerPrefs.GetString("SysSetMusicOpen", true.ToString());
			bool.TryParse(value, out SysSet.MusicOpen);
			value = PlayerPrefs.GetString("SysSetMusicVolume", "0.7");
			if (!float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out SysSet.MusicVolume))
			{
				SysSet.MusicVolume = 0.7f;
			}
			value = PlayerPrefs.GetString("SysSetSoundOpen", true.ToString());
			bool.TryParse(value, out SysSet.SoundOpen);
			value = PlayerPrefs.GetString("SysSetSoundVolume", "0.7");
			if (!float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out SysSet.SoundVolume))
			{
				SysSet.SoundVolume = 0.7f;
			}
			value = PlayerPrefs.GetString("SysSetGeneralLevel", "2");
			if (!int.TryParse(value, out SysSet.GeneralLevel))
			{
				SysSet.GeneralLevel = 2;
			}
			SetGeneralSettingLvl(SysSet.GeneralLevel);
			value = PlayerPrefs.GetString("SysSetFastMode", false.ToString());
			bool.TryParse(value, out SysSet.FastMode);
			value = PlayerPrefs.GetString("SysSet3Dtouch", false.ToString());
			bool.TryParse(value, out SysSet.Set3DTouch);
			SysSet.targetStrategy = (TargetSelectStrategy)PlayerPrefs.GetInt("TargetSelectStrategy", 0);
			UELogMan.LogMsg(string.Format("[UEConfig] Loaded settings: GeneralLevel={0}, MusicOpen={1}, MusicVol={2}, SoundOpen={3}, SoundVol={4}, FastMode={5}", SysSet.GeneralLevel, SysSet.MusicOpen, SysSet.MusicVolume, SysSet.SoundOpen, SysSet.SoundVolume, SysSet.FastMode));
		}
		catch (Exception ex)
		{
			UELogMan.LogError("[UEConfig] LoadSystemSetting error: " + ex.Message);
		}
	}

	public void SaveDlgIndexSetting(DlgSelectIndexEnum dlgEnum, int selectIndex)
	{
		string text = UEGlobal.GetHostPlayerID().ToString();
		string value = PlayerPrefs.GetString("HostPlayerID", string.Empty);
		if (!string.IsNullOrEmpty(text) && !text.Equals(value))
		{
			DlgSelectIndexValue.Clear();
			PlayerPrefs.SetString("HostPlayerID", text);
			string empty = string.Empty;
			int num = 5;
			int num2 = (int)dlgEnum;
			for (int i = 0; i < num; i++)
			{
				DlgSelectIndexEnum dlgSelectIndexEnum = (DlgSelectIndexEnum)i;
				empty = dlgSelectIndexEnum.ToString();
				if (i == num2)
				{
					PlayerPrefs.SetInt(empty, selectIndex);
					DlgSelectIndexValue.Add(selectIndex);
				}
				else
				{
					PlayerPrefs.SetInt(empty, 0);
					DlgSelectIndexValue.Add(0);
				}
			}
			PlayerPrefs.Save();
			return;
		}
		int num3 = (int)dlgEnum;
		string key = dlgEnum.ToString();
		if (num3 < DlgSelectIndexValue.Count)
		{
			for (int j = DlgSelectIndexValue.Count; j <= num3; j++)
			{
				DlgSelectIndexValue.Add(0);
			}
		}
		if (num3 < DlgSelectIndexValue.Count && DlgSelectIndexValue[num3] != selectIndex)
		{
			DlgSelectIndexValue[num3] = selectIndex;
			PlayerPrefs.SetInt(key, selectIndex);
			PlayerPrefs.Save();
		}
	}

	public int GetDlgIndexSetting(DlgSelectIndexEnum dlgEnum)
	{
		string text = UEGlobal.GetHostPlayerID().ToString();
		string value = PlayerPrefs.GetString("HostPlayerID", string.Empty);
		if (!string.IsNullOrEmpty(text) && text.Equals(value))
		{
			if (dlgEnum >= DlgSelectIndexEnum.CURINDEX_DLGTASKMAIN && (int)dlgEnum < DlgSelectIndexValue.Count)
			{
				return DlgSelectIndexValue[(int)dlgEnum];
			}
			return 0;
		}
		return 0;
	}

	public void LoadDlgIndexSetting()
	{
		DlgSelectIndexValue.Clear();
		int num = 5;
		for (int i = 0; i < num; i++)
		{
			DlgSelectIndexEnum dlgSelectIndexEnum = (DlgSelectIndexEnum)i;
			string key = dlgSelectIndexEnum.ToString();
			DlgSelectIndexValue.Add(PlayerPrefs.GetInt(key, 0));
		}
	}

	public void Load3Dtouch(bool default3DTouch)
	{
		string value = PlayerPrefs.GetString("SysSet3Dtouch", default3DTouch.ToString());
		SysSet.Set3DTouch = bool.Parse(value);
	}

	public void Set2DCamera(bool is2dcam)
	{
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetGameCamCtrl());
		if (uEGameCamCtrl == null)
		{
			return;
		}
		bool isGameCam2DMode = GameSet.isGameCam2DMode;
		uEGameCamCtrl.Set2DMode(is2dcam);
		if (GameSet.isGameCam2DMode != isGameCam2DMode)
		{
			DlgPushSetting dlgPushSetting = ((UEGlobal.GetUIMan() == null) ? null : UEGlobal.GetUIMan().GetDialog<DlgPushSetting>());
			if (dlgPushSetting != null && dlgPushSetting.IsShow())
			{
				dlgPushSetting.TweenOn3DViewChange(GameSet.isGameCam2DMode);
			}
		}
	}

	public void SetDefaultState(bool isDefault)
	{
		mIsDefaultState = isDefault;
	}

	public void ApplyPreviewPushInfo(int id)
	{
		bool flag = true;
		for (int i = 0; i < PushData.LoginDatas.Count; i++)
		{
			if (PushData.LoginDatas[i].id == id)
			{
				PushData.LoginDatas[i].time = UEGlobal.GetGame().GetServGMTTime();
				flag = false;
				break;
			}
		}
		if (flag)
		{
			PushInfo pushInfo = new PushInfo();
			pushInfo.id = id;
			pushInfo.time = UEGlobal.GetGame().GetServGMTTime();
			PushData.LoginDatas.Add(pushInfo);
		}
	}
}
