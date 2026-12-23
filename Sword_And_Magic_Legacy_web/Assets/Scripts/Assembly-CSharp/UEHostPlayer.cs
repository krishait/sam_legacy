using System.Collections.Generic;

using GNET;

using GNET.Rpcdata;

using GNETSKILL;

using UEEngine;

using UEObjectDef;

using UEPlayerDef;

using UnityEngine;



public class UEHostPlayer : UEPlayer

{

	public class UEMoveInfo

	{

		public MOVE_MODE MoveMode;



		public bool PosLock;



		public float VertSpeed;



		public Vector2 JoystickDir;



		public bool TrigJump;



		public int JumpCnt;

	}



	public enum REASON

	{

		NONE = 0,

		HOST_IN_SANCTUARY = 1,

		ELSE_IN_SANCTUARY = 2,

		HOST_LOW_LEVEL = 3,

		ELSE_LOW_LEVEL = 4,

		ELSE_TEAM_MATE = 5,

		NOT_ENEMY_CAMP = 6,

		PK_LEVEL_WHITE = 7,

		PK_LEVEL_INVADER = 8,

		PK_LEVEL_RED = 9,

		CHAOSMAZE_PVE_LAYER = 10

	}



	public enum CANDO_WORK

	{

		MOVETO = 0,

		CASTSKILL = 1,

		USEITEM = 2,

		AUTOMOVE = 3,

		MOUNT = 4,

		GATHER = 5,

		HUG = 6,

		DUEL = 7

	}



	protected bool mAllDataReady;



	protected List<long> mLstTabSelTarget;



	private bool IsTransporting;



	private UEService mNpcService;



	private long mUCSelTargetID;



	private bool mIsShowNavMark;



	private Vector3 mPosNavMark;



	private CHARACTER_CLASS_CONFIG mCharacterClassConf;



	private UEEffect mMeetWallEffect;



	private bool isPlayedEnterWorldEffect;



	private UISprite mRobotSp;



	protected bool mPrepareFighting;



	private UECounter mCntGatherHint;



	private uint mCurGatherHint;



	private UECounter mCntTeamDungeonNotify;



	private NET_ERROR mCurNotifyError;



	private sbyte mPkMask;



	public int skillToCast;



	private bool isHostInputing;



	public long invisibleTargetRecord;



	private UECounter invisibleTargetRecordCnt;



	private long latestAttacker;



	private UECounter latestAttackerCnt;



	public int last_return_time;



	public bool is_return_role;



	private List<UEElsePlayer> leagueWarPlayers = new List<UEElsePlayer>();



	private List<UEElsePlayer> otherPlayers = new List<UEElsePlayer>();



	public UEMoveInfo MoveInfo { get; set; }



	public UEHostMove MoveCtrl { get; set; }



	public UEHostFSM FSM { get; set; }



	public UEHostDef.HostProp ExtProp { get; set; }



	public UEHostDef.HostBaseProp HostBaseProp { get; set; }



	public UEHostDef.SpecialBaseProp[] SpecialBaseProps { get; set; }



	public UEHostSkillHandler skillHandeler { get; set; }



	public uint EnemyCampMask { get; set; }



	public HostMoveCD MoveCD { get; set; }



	public UEHostQTEMan QTEMan { get; private set; }



	public UEHostNoticeArrowMan noticeArrowMan { get; private set; }



	public int PathMoveSampleIndex { get; set; }



	public bool InQTEState { get; set; }



	public UECounter transportingCnt { get; private set; }



	public long BreakBossID { get; set; }



	public long IdKiller { get; set; }



	public int Fatigue { get; set; }



	public int FatigueClearTimes { get; set; }



	public UECounter FatigueCnt { get; private set; }



	public int Revive_Times { get; set; }



	public int Revive_Delay { get; set; }



	public bool AutoMountTraceTask { get; set; }



	public bool PrepareFighting { get; set; }



	public UECounter CntPrepareFighting { get; set; }



	public int MaxActiveEffectLvl { get; protected set; }



	public int MaxEffectLvl { get; protected set; }



	public int PlayerLevelBeginDungeon { get; set; }



	public float ServerExpRatio { get; set; }



	public int ServerStage { get; set; }



	public long StoreExp { get; set; }



	public bool mFirstInited { get; private set; }



	public UETargetArrow mTargetArrow { get; private set; }



	public UETargetSelectEffect mTargetSelectEffect { get; private set; }



	public GameObject mNavMark { get; private set; }



	public UECampBattleMan.CAMP_ENUM CampFaction { get; set; }



	public UEHostPlayer(UEPlayerMan manager)

		: base(manager)

	{

		mNpcService = new UEService();

		MoveInfo = new UEMoveInfo();

		MoveCtrl = new UEHostMove(this);

		FSM = new UEHostFSM(this);

		ExtProp = new UEHostDef.HostProp();

		skillHandeler = new UEHostSkillHandler(this);

		base.ClassID = OBJECT_CLASS.OCID_HOSTPLAYER;

		MoveCD = new HostMoveCD();

		mTargetArrow = null;

		mTargetSelectEffect = null;

		mNavMark = null;

		mIsShowNavMark = false;

		InQTEState = false;

		QTEMan = new UEHostQTEMan();

		mLstTabSelTarget = new List<long>();

		noticeArrowMan = new UEHostNoticeArrowMan();

		base.DistToHost = 0f;

		base.DistToHostH = 0f;

		isPlayedEnterWorldEffect = false;

		Revive_Times = -1;

		Revive_Delay = -1;

		IsTransporting = false;

		transportingCnt = new UECounter();

		transportingCnt.period = 5000u;

		transportingCnt.Reset();

		FatigueCnt = new UECounter();

		FatigueCnt.period = 5000u;

		FatigueCnt.Reset();

		ResetSanctuary();

		mFirstInited = false;

		CntPrepareFighting = new UECounter();

		CntPrepareFighting.period = 10000u;

		CntPrepareFighting.Reset();

		CntPrepareFighting.pause = true;

		base.CntOutOfFighting.period = 1000u;

		base.CntOutOfFighting.Reset();

		base.CntOutOfFighting.pause = true;

		mCntGatherHint = new UECounter();

		mCntGatherHint.period = 10000u;

		mCntGatherHint.Reset();

		mCntTeamDungeonNotify = new UECounter();

		mCntTeamDungeonNotify.period = 10000u;

		mCntTeamDungeonNotify.Reset();

		invisibleTargetRecordCnt = new UECounter();

		invisibleTargetRecordCnt.period = 5000u;

		invisibleTargetRecordCnt.Reset();

		latestAttackerCnt = new UECounter();

		latestAttackerCnt.period = 5000u;

		latestAttackerCnt.Reset();

	}



	public bool Init(UEGSS2CSelfInfo info)

	{

		base.CID = info.cid;

		base.Level = info.level;

		base.PKLevel = info.pkLevel;

		base.Profession = info.prof;

		base.Branch = info.branch;

		base.Flowers = info.flowers;

		base.HelpSacrificeTime = info.help_sacrifice_time;

		base.States = info.infoState.state;

		base.TouchRadius = 0.3f;

		ExtProp.exp = info.exp;

		base.SpouseId = info.spouseId;

		base.MarriageState = (MARRIAGE_STATE)info.marry_status;

		ServerExpRatio = info.exp_enhance_ratio;

		ServerStage = info.server_state;

		base.MilitaryTitleBigLevel = info.title_big_level;

		base.MilitaryTitleSmallLevel = info.title_small_level;

		if (!mFirstInited && !InitFirst(info))

		{

			UELogMan.LogError("host init first error!");

			return false;

		}

		if (!InitReset(info))

		{

			return false;

		}

		UEFightPowerMan fightPowerMan = UEGlobal.GetFightPowerMan();

		if (fightPowerMan != null)

		{

			fightPowerMan.SetCoolDownFightPower();

		}

		return true;

	}



	private bool InitFirst(UEGSS2CSelfInfo info)

	{

		SetNewSkin(info.skinId);

		UEShortcutMan.Get().Init();

		mCharacterClassConf = UEDataUtil.GetCharacterClassConfig(base.Profession);

		if (mCharacterClassConf == null)

		{

			return false;

		}

		QTEMan.Init(mCharacterClassConf);

		if (!LoadResources())

		{

			return false;

		}

		if (mMeetWallEffect == null)

		{

			mMeetWallEffect = new UEEffect();

			mMeetWallEffect.PathName = "Effect&Program&Prefabs&PengQiang";

			mMeetWallEffect.LoadType = UEENTITY_LOAD_TYPE.NO_WAITING;

			mMeetWallEffect.Visible = false;

			mMeetWallEffect.Load();

		}

		UEC2SDlv.QueryNewNotify();

		UEC2SDlv.GetMailAndFriendData();

		UEC2SDlv.LoadGameConfig();

		UEC2SDlv.GetBlackList();

		UEC2SDlv.GetEnemyInfo(base.CID);

		UEC2SDlv.GetChargeAwardInfo();

		UEC2SDlv.GetAllMapOwnerLeagueID();

		UEChatMan.RequestRankFlowerTopData();

		UEC2SDlv.GetLeagueActivity(UELeagueActivityMan.LeagueActivityType.Boss);

		if (UEGlobal.GetMailMan() != null && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())

		{

			UEGlobal.GetMailMan().RequestMailList();

		}

		UEC2SDlv.GetLeagueActivityConfig(1u);

		UEC2SDlv.GetLeagueActivityConfig(2u);

		UEC2SCmd.GetSacrificeData();

		UEC2SCmd.GetLeagueSkillItemInfo();

		UEC2SDlv.GetRoleBindInfo(base.CID);

		if (!UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())

		{

			UEC2SDlv.QueryRedPacketBriefInfo(base.CID, 32);

		}

		mFirstInited = true;

		DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();

		if (dialog != null && dialog.IsShow())

		{

			dialog.DelayClose(1f);

		}

		return true;

	}



	private bool InitReset(UEGSS2CSelfInfo info)

	{

		if (!mAllDataReady)

		{

			UEC2SCmd.CmdGetAllData(true, true, true);

		}

		if (UEGlobal.GetTeamMan() != null)

		{

			base.Team = UEGlobal.GetTeamMan().GetTeamByPlayId(base.CID);

		}

		UpdateHeadTeamFlag();

		base.CampMask = info.faction;

		base.BattleCamp = UENetDef.BATTLE_CAMP.NONE;

		if (DoHaveState(1024uL))

		{

			base.BattleCamp = UENetDef.BATTLE_CAMP.INVADER;

		}

		else if (DoHaveState(2048uL))

		{

			base.BattleCamp = UENetDef.BATTLE_CAMP.DEFENDER;

		}

		Vector3 pos = info.pos;

		pos.y += base.PlayerAABB.Extents.y + MoveCD.StepHeight * 2f;

		Vector3 hitpos = pos;

		Vector3 normal = Vector3.up;

		if (UECollision.VertAABBTrace(pos, base.PlayerAABB.Extents, ref hitpos, ref normal))

		{

			pos.y = hitpos.y - base.PlayerAABB.Extents.y;

			ResetGroundNormal(normal);

		}

		else

		{

			ResetGroundNormal(Vector3.up);

		}

		Vector3 dir = UEMathUtil.DecompressDirH(info.dir);

		SetPos(pos);

		SetDir(dir);

		MoveCtrl.OnHostTransport(info.pos, dir);

		MoveCD.Center = base.PlayerAABB.Center;

		MoveCD.Extents = base.PlayerAABB.Extents;

		MoveCD.ClipVel = Vector3.zero;

		MoveCD.ActualVel = Vector3.zero;

		MoveCD.ResetCDInfo();

		MoveCD.Speed = 0f;

		MoveCD.TimeSec = 0.2f;

		UECollision.HostGroundMove(MoveCD);

		if (IsDead())

		{

			FSM.GetEventParam().corpse = true;

			FSM.ChangeCurState(STATE_ID.STATE_DEAD, EVENT_ID.EVENT_DEAD);

			UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

			if (curImageEffect != null)

			{

				curImageEffect.SetDeadEffect(true, 0f);

			}

		}

		else if (FSM.curState == null)

		{

			FSM.ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);

		}

		else

		{

			UEHostStateStand curStateAs_Stand = FSM.GetCurStateAs_Stand();

			if (curStateAs_Stand != null)

			{

				PlayStandAction();

			}

		}

		UEGlobal.GetGameRun().PostMessage(302, 0, 1);

		DlgElementPowerShow dialog = UEGlobal.GetUIMan().GetDialog<DlgElementPowerShow>();

		if (dialog != null)

		{

			dialog.InitResData(base.Profession, base.Branch);

		}

		noticeArrowMan.Init(this);

		InQTEState = false;

		if (DoHaveState(2uL))

		{

			ChangeShape(info.infoState.idChanged);

		}

		else

		{

			ChangeShape(0u);

		}

		if (DoHaveState(274877906944uL))

		{

			SetServant(info.infoState.servantId);

		}

		else

		{

			SetServant(0u);

		}

		if (DoHaveState(16384uL))

		{

			SetFollowing(info.infoState.followingId);

		}

		else

		{

			SetFollowing(0u);

		}

		if (DoHaveState(8192uL))

		{

		}

		if (DoHaveState(16777216uL))

		{

			SetWing((uint)info.infoState.wingId, base.ChangedShapeConf);

		}

		else

		{

			SetWing(0u, base.ChangedShapeConf);

		}

		if (DoHaveState(32uL))

		{

			base.HorcruxId = info.infoState.horcruxId;

		}

		base.LeagueCaste = (LEAGUE_CASTES)info.infoState.caste;

		if (info.infoState.idLeague != 0 && UEGlobal.GetHostUser() != null)

		{

			UELeague league = UEGlobal.GetHostUser().LeagueMan.GetLeague(info.infoState.idLeague);

			if (league != null)

			{

				SetLeague(league);

				if (UEGlobal.GetLeagueMan() != null)

				{

					UEGlobal.GetLeagueMan().RequestHostPlayerLeague();

				}

			}

		}

		else

		{

			SetLeague(null);

		}

		return true;

	}



	public void ShowRevive()

	{

		if ((UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3) || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.PVP || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BLOODARENA || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.TOWER || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.APOCALYPSE_MAZE || !IsDead())

		{

			return;

		}

		string empty = string.Empty;

		empty = ((UEGlobal.GetNPCMan().GetNPC(IdKiller) == null) ? UEGlobal.GetPlayerName(IdKiller, true) : UEGlobal.GetNPCMan().GetNPC(IdKiller).Name);

		DlgRevive dialog = UEGlobal.GetUIMan().GetDialog<DlgRevive>();

		if (dialog == null)

		{

			dialog = UEGlobal.GetUIMan().OpenDialog<DlgRevive>();

			if (dialog != null)

			{

				dialog.SetName(empty);

				if (Revive_Times >= 0 && Revive_Delay >= 0)

				{

					dialog.SetTimes(Revive_Times, Revive_Delay);

				}

			}

		}

		else if (!dialog.IsShow())

		{

			dialog.Show();

			dialog.SetName(empty);

			if (Revive_Times >= 0 && Revive_Delay >= 0)

			{

				dialog.SetTimes(Revive_Times, Revive_Delay);

			}

		}

	}



	public override void Release()

	{

		if (UEEngineRoot.Scene != null && mMeetWallEffect != null)

		{

			mMeetWallEffect.Destroy();

			mMeetWallEffect = null;

		}

		if (mTargetArrow != null)

		{

			UEMonoTools.Destroy(mTargetArrow.gameObject);

		}

		if (mTargetSelectEffect != null)

		{

			UEMonoTools.Destroy(mTargetSelectEffect.gameObject);

		}

		if (UEEngineRoot.ResMgr != null)

		{

			UEEngineRoot.ResMgr.ReleaseAssetCallback("Effect&Program&Prefabs&ZhiXiangBiao", OnTargetArrowLoaded);

			UEEngineRoot.ResMgr.ReleaseAssetCallback("Effect&Program&Prefabs&ZhiXiangBiao_enter", OnTargetSelectEffectLoaded);

			UEEngineRoot.ResMgr.ReleaseAsset("Effect&Program&Prefabs&ZhiXiangBiao");

		}

		if (noticeArrowMan != null)

		{

			noticeArrowMan.Release();

		}

		UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

		if (curImageEffect != null)

		{

			curImageEffect.ResetAllEffect();

		}

		base.Release();

	}



	public void OnAllDataReady()

	{

		mAllDataReady = true;

		if (UEGlobal.GetChatMan() != null)

		{

			UEGlobal.GetChatMan().BeginChatCD(true);

		}

		UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();

		if (skillRuneMan != null && skillRuneMan.UnlockSkills())

		{

			UEGlobal.GetHelpHintMan().CanGuideSkill = false;

		}

	}



	private bool LoadResources()

	{

		NetRoleInfo selRoleInfo = UEGlobal.GetGameRun().SelRoleInfo;

		base.Gender = selRoleInfo.gender;

		base.RenameTime = selRoleInfo.rename_time;

		if (base.RenameTime == 0)

		{

			base.Name = string.Empty;

		}

		else

		{

			base.Name = selRoleInfo.name.getString("UNICODE");

		}

		if (!LoadPlayerModel())

		{

			return false;

		}

		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();

		if (dialog != null)

		{

			dialog.OnShow();

		}

		return true;

	}



	protected override void OnPlayerModelLoaded(UEEntityMessageParam param)

	{

		base.OnPlayerModelLoaded(param);

		if (param.LoadType == UEMODEL_TYPE.ENTITY && base.PlayerEntity != null && !(base.PlayerEntity.GameObject == null))

		{

			UEPreCacheMan.PreLoadHostPlayerEffect();

			UEEngineRoot.ResMgr.GetAsset("Effect&Program&Prefabs&ZhiXiangBiao", OnTargetArrowLoaded);

			UEEngineRoot.ResMgr.GetAsset("Effect&Program&Prefabs&ZhiXiangBiao_enter", OnTargetSelectEffectLoaded);

			DlgHintCover.ResLoading();

			QTEMan.InitQTEEffectRes();

			UELogMan.LogMsg("On Host Player Model Loaded!");

			UpdateEquipSkins(base.ServerEffectLvl);

			FSM.OnModelLoaded();

			base.ObjTransform.gameObject.name = "HostPlayer_" + base.CID + "_" + base.Name;

			if (!isPlayedEnterWorldEffect)

			{

				PlayEnterWorldEffect();

			}

		}

	}



	protected override void OnMountModelLoaded(UEEntityMessageParam param)

	{

		base.OnMountModelLoaded(param);

		AutoMountTraceTask = false;

	}



	public void SetUCSelTarget(long id)

	{

		mUCSelTargetID = id;

	}



	public long GetUCSelTarget()

	{

		return mUCSelTargetID;

	}



	public bool IsIdle()

	{

		return DoHaveState(2147483648uL);

	}



	public bool IsSilent()

	{

		return DoHaveState(536870912uL);

	}



	public bool IsRoot()

	{

		return DoHaveState(268435456uL);

	}



	public bool IsMeleeDisabled()

	{

		return DoHaveState(1073741824uL);

	}



	protected override void SetCampMask(uint mask)

	{

		mCampMask = mask;

		EnemyCampMask = 0u;

		ENEMY_FACTION_CONFIG enemyFactionConfig = UEDataUtil.GetEnemyFactionConfig();

		if (enemyFactionConfig == null)

		{

			return;

		}

		for (int i = 0; i < 32; i++)

		{

			if ((base.CampMask & (uint)(1 << i)) != 0)

			{

				EnemyCampMask |= enemyFactionConfig.enemy_factions[i];

			}

		}

	}



	public override void SetSelTarget(long id)

	{

		UEObject uEObject = UEGlobal.GetObject(GetSelTarget());

		if (uEObject != null)

		{

			uEObject.OnUnSelected();

		}

		base.SetSelTarget(0L);

		SetUCSelTarget(0L);

		base.SetSelTarget(id);

		uEObject = UEGlobal.GetObject(id);

		if (uEObject == null)

		{

			return;

		}

		if (UENetDef.IsNPCID(id))

		{

			if (uEObject.IsDead())

			{

				UNSelectTarget();

				return;

			}

			UENPC nPC = UEGlobal.GetNPC(id);

			if (nPC != null && nPC.IsMonster() && nPC.IsBoss())

			{

				UEGameCamCtrl curCtrlAsGame = UEGlobal.GetGameRun().CamCtrlMan.GetCurCtrlAsGame();

				if (curCtrlAsGame != null)

				{

					curCtrlAsGame.AutoSetGameCamForFight();

				}

			}

		}

		uEObject.OnSelected();

		SetTargetBuffShow(true);

	}



	protected void SetTargetBuffShow(bool show)

	{

		DlgElsePlayerBuff dialog = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();

		if (dialog != null)

		{

			if (show)

			{

				dialog.SetBuffInfo(null);

			}

			else

			{

				dialog.SetBuffInfo(null);

			}

		}

	}



	public override void Tick(uint deltime)

	{

		if (!IsResReady(UEMODEL_TYPE.ENTITY))

		{

			return;

		}

		if (MoveCtrl != null)

		{

			MoveCtrl.Tick(deltime);

		}

		CheckSelectedTarget();

		if (FSM != null)

		{

			FSM.Tick(deltime);

		}

		if (mNpcService != null)

		{

			mNpcService.Tick(deltime);

		}

		CheckCureFriendPlayer();

		UpdateCureCounter(deltime);

		CheckGatherMine(deltime);

		UpdateTargetArrow(GetSelTarget());

		UEShortcutMan.Get().Tick();

		base.Tick(deltime);

		if (mMeetWallEffect != null && mMeetWallEffect.IsLoaded())

		{

			mMeetWallEffect.Update();

		}

		UpdateHostFighting(deltime);

		if (MoveInfo != null)

		{

			if (isHostInputing)

			{

				UERobot robot = UEGlobal.GetRobot();

				if (robot != null && robot.IsRunning())

				{

					robot.ResetCnt();

				}

				if (MoveInfo.JoystickDir == Vector2.zero)

				{

					if (robot != null && robot.IsRunning())

					{

						robot.SetRun(true);

					}

					isHostInputing = false;

				}

			}

			MoveInfo.JoystickDir = Vector2.zero;

			MoveInfo.VertSpeed = 0f;

			MoveInfo.TrigJump = false;

		}

		if (QTEMan != null)

		{

			QTEMan.Tick(deltime);

		}

		if (noticeArrowMan != null)

		{

			noticeArrowMan.Tick();

		}

		if (IsDying())

		{

			UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

			if (curImageEffect != null)

			{

				curImageEffect.SetBadHurt(true);

			}

		}

		else

		{

			UEImageEffect curImageEffect2 = UEGlobal.GetCurImageEffect();

			if (curImageEffect2 != null)

			{

				curImageEffect2.SetBadHurt(false);

			}

		}

		UpdateNavMark();

		UpdateHostHideByCam();

		if (IsTransporting && transportingCnt != null && transportingCnt.IncCounter(deltime))

		{

			SetTransporting(false);

		}

		if (mCntGatherHint != null)

		{

			mCntGatherHint.IncCounter(deltime);

		}

		if (mCntTeamDungeonNotify != null)

		{

			mCntTeamDungeonNotify.IncCounter(deltime);

		}

		if (invisibleTargetRecord > 0 && invisibleTargetRecordCnt != null && invisibleTargetRecordCnt.IncCounter(deltime))

		{

			SetInvisibleTarget(0L);

		}

		if (invisibleTargetRecord > 0)

		{

			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(invisibleTargetRecord);

			if (elsePlayer != null)

			{

				UCSelectTarget(invisibleTargetRecord);

				SetInvisibleTarget(0L);

			}

		}

		if (latestAttackerCnt != null && latestAttacker > 0 && latestAttackerCnt.IncCounter(deltime))

		{

			SetLatestAttacker(0L);

		}

		if (base.DuelInfo.DuelState == DUEL_INFO.DUEL_STATE.STATE_PREPARE || base.DuelInfo.DuelState == DUEL_INFO.DUEL_STATE.STATE_IN_DUEL)

		{

			base.DuelInfo.DuelTimeCnt -= (int)UEGlobal.GetGame().RealTickTime;

			if (base.DuelInfo.DuelTimeCnt < 0)

			{

				base.DuelInfo.DuelTimeCnt = 0;

			}

		}

		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();

		if (dialog != null)

		{

			if (base.DuelInfo.DuelState == DUEL_INFO.DUEL_STATE.STATE_IN_DUEL)

			{

				dialog.SetDuelLeftSec((int)((float)base.DuelInfo.DuelTimeCnt * 0.001f));

			}

			else

			{

				dialog.SetDuelLeftSec(-1);

			}

		}

	}



	private void CheckSelectedTarget()

	{

		long selTarget = GetSelTarget();

		UEObject uEObject = UEGlobal.GetObject(selTarget);

		if (uEObject != null)

		{

			if (base.LockingFace)

			{

				UEGameCamCtrl curCtrlAsGame = UEGlobal.GetGameRun().CamCtrlMan.GetCurCtrlAsGame();

				if (curCtrlAsGame != null)

				{

					curCtrlAsGame.AutoSetGameCamForFight();

				}

			}

			if (!uEObject.IsInViewFrustum() && !Fighting && !UEGlobal.IsRobotRunning() && uEObject.IsNPC())

			{

				UENPC uENPC = uEObject as UENPC;

				if (uENPC != null && !uENPC.IsBoss() && uEObject.DistToHostH > UEUtility.GetProfUnSelectDist(base.Profession))

				{

					UNSelectTarget();

				}

			}

		}

		DlgTargetMain dialog = UEGlobal.GetUIMan().GetDialog<DlgTargetMain>();

		if ((bool)dialog)

		{

			dialog.TargetUpdate();

		}

	}



	public long GetTabSelNPC(float fMinDist, List<long> filterList)

	{

		UENPCMan nPCMan = UEGlobal.GetNPCMan();

		if (nPCMan == null)

		{

			return 0L;

		}

		List<UENPC>[] array = new List<UENPC>[4];

		for (int i = 0; i < array.Length; i++)

		{

			array[i] = new List<UENPC>();

		}

		Dictionary<long, UENPC> npcDict = nPCMan.GetNpcDict();

		if (npcDict == null)

		{

			return 0L;

		}

		List<long> list = new List<long>(npcDict.Keys);

		for (int j = 0; j < list.Count; j++)

		{

			UENPC uENPC = npcDict[list[j]];

			if (uENPC == null || filterList.Contains(uENPC.NID) || !IsNpcCanAutoSelect(uENPC, fMinDist) || uENPC.DistToHostH > 50f)

			{

				continue;

			}

			UERobot robot = UEGlobal.GetRobot();

			if (robot == null || !robot.IsRunning() || !robot.GetConfig().bFixFightPos || !(UEMathUtil.MagnitudeH(uENPC.GetServerPos() - robot.GetWorkPos()) > robot.GetCurFightRange()))

			{

				int npcSelPriority = GetNpcSelPriority(uENPC);

				if (npcSelPriority > -1)

				{

					array[npcSelPriority].Add(uENPC);

				}

			}

		}

		for (int k = 0; k < 4; k++)

		{

			if (array[k].Count == 0)

			{

				continue;

			}

			List<UENPC> list2 = new List<UENPC>();

			List<UENPC> list3 = new List<UENPC>();

			for (int l = 0; l < array[k].Count; l++)

			{

				UENPC uENPC2 = array[k][l];

				if (uENPC2 != null)

				{

					if (uENPC2.IsCanBeSeenByTheMainCam((float)Screen.width * 0.1f, (float)Screen.height * 0.1f))

					{

						list2.Add(uENPC2);

					}

					else

					{

						list3.Add(uENPC2);

					}

				}

			}

			if (list2.Count > 0)

			{

				BubbleSortByHostDist(ref list2);

				UENPC uENPC3 = FindOutFirstTaskNpc(list2);

				if (uENPC3 != null)

				{

					return uENPC3.NID;

				}

				return list2[0].NID;

			}

			if (list3.Count > 0 && UEGlobal.IsRobotRunning())

			{

				BubbleSortByHostDist(ref list3);

				UENPC uENPC4 = FindOutFirstTaskNpc(list3);

				if (uENPC4 != null)

				{

					return uENPC4.NID;

				}

				return list3[0].NID;

			}

		}

		return 0L;

	}



	public long GetTabSelPlayer(float fMinDist)

	{

		long result = 0L;

		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();

		if (playerMan == null)

		{

			return 0L;

		}

		Dictionary<long, UEElsePlayer> playerDict = playerMan.GetPlayerDict();

		if (playerDict == null)

		{

			return 0L;

		}

		List<long> list = new List<long>(playerDict.Keys);

		for (int i = 0; i < list.Count; i++)

		{

			UEElsePlayer uEElsePlayer = playerDict[list[i]];

			long cID = uEElsePlayer.CID;

			if (AttackableJudgeByID(cID) != TARGET_JUDGE.JUDGE_OK)

			{

				continue;

			}

			float distToHost = uEElsePlayer.DistToHost;

			if (!(distToHost > 50f) && uEElsePlayer.IsInViewFrustum())

			{

				int j;

				for (j = 0; j < mLstTabSelTarget.Count && cID != mLstTabSelTarget[j]; j++)

				{

				}

				if (j >= mLstTabSelTarget.Count && distToHost < fMinDist)

				{

					fMinDist = distToHost;

					result = cID;

				}

			}

		}

		return result;

	}



	public long GetTabSelLeagueWarPlayer(float fMinDist, bool checkLast = true)

	{

		long num = 0L;

		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();

		if (playerMan == null)

		{

			return 0L;

		}

		Dictionary<long, UEElsePlayer> playerDict = playerMan.GetPlayerDict();

		if (playerDict == null)

		{

			return 0L;

		}

		List<long> list = new List<long>(playerDict.Keys);

		leagueWarPlayers.Clear();

		otherPlayers.Clear();

		for (int i = 0; i < list.Count; i++)

		{

			UEElsePlayer uEElsePlayer = playerDict[list[i]];

			if (uEElsePlayer == null)

			{

				continue;

			}

			long cID = uEElsePlayer.CID;

			if (AttackableJudgeByID(cID) != TARGET_JUDGE.JUDGE_OK)

			{

				continue;

			}

			float distToHost = uEElsePlayer.DistToHost;

			if (distToHost > 50f || !uEElsePlayer.IsInViewFrustum())

			{

				continue;

			}

			if (checkLast)

			{

				int j;

				for (j = 0; j < mLstTabSelTarget.Count && cID != mLstTabSelTarget[j]; j++)

				{

				}

				if (j < mLstTabSelTarget.Count)

				{

					continue;

				}

			}

			if (uEElsePlayer.DoHaveState(1152921504606846976uL))

			{

				leagueWarPlayers.Add(uEElsePlayer);

			}

			else

			{

				otherPlayers.Add(uEElsePlayer);

			}

		}

		for (int k = 0; k < leagueWarPlayers.Count; k++)

		{

			UEElsePlayer uEElsePlayer2 = leagueWarPlayers[k];

			if (uEElsePlayer2 != null)

			{

				long cID2 = uEElsePlayer2.CID;

				float distToHost2 = uEElsePlayer2.DistToHost;

				if (distToHost2 < fMinDist)

				{

					fMinDist = distToHost2;

					num = cID2;

				}

			}

		}

		if (num > 0)

		{

			return num;

		}

		fMinDist = 999f;

		for (int l = 0; l < otherPlayers.Count; l++)

		{

			UEElsePlayer uEElsePlayer3 = otherPlayers[l];

			if (uEElsePlayer3 != null)

			{

				long cID3 = uEElsePlayer3.CID;

				float distToHost3 = uEElsePlayer3.DistToHost;

				if (distToHost3 < fMinDist)

				{

					fMinDist = distToHost3;

					num = cID3;

				}

			}

		}

		return num;

	}



	private static UENPC FindOutFirstTaskNpc(List<UENPC> npcList)

	{

		if (npcList == null)

		{

			return null;

		}

		for (int i = 0; i < npcList.Count; i++)

		{

			if (npcList[i].IsTaskNpc())

			{

				return npcList[i];

			}

		}

		return null;

	}



	private static void BubbleSortByHostDist(ref List<UENPC> list)

	{

		for (int i = 0; i < list.Count - 1; i++)

		{

			for (int j = 0; j < list.Count - 1 - i; j++)

			{

				if (list[j].DistToHostH > list[j + 1].DistToHostH)

				{

					UENPC value = list[j];

					list[j] = list[j + 1];

					list[j + 1] = value;

				}

			}

		}

	}



	private bool IsNpcCanAutoSelect(UENPC npc, float fMinDist)

	{

		if (npc.IsDead())

		{

			return false;

		}

		if (npc.IsHide())

		{

			return false;

		}

		if (!npc.CanSelectByTab())

		{

			return false;

		}

		if (!npc.CanSelect())

		{

			return false;

		}

		if (!npc.IsMonsterNPC())

		{

			return false;

		}

		if ((npc.CampMask & UEGlobal.GetHostPlayer().EnemyCampMask) == 0)

		{

			return false;

		}

		return npc.DistToHostH <= fMinDist;

	}



	private int GetNpcSelPriority(UENPC npc)

	{

		if (npc == null)

		{

			return -1;

		}

		bool flag = false;

		UEHostInteratorMan hostInteratorMan = UEGlobal.GetHostInteratorMan();

		if (hostInteratorMan != null)

		{

			UEHostInterator interator = hostInteratorMan.GetInterator(npc.NID);

			if (interator != null && (interator.InteractType == INTERACT_TYPE.ATTACK_HOST || interator.InteractType == INTERACT_TYPE.HOST_ATTACK))

			{

				flag = true;

			}

		}

		bool flag2 = UEGlobal.GetHostTaskMan() != null && UEGlobal.GetHostTaskMan().IsTaskMonster(npc.TID);

		bool flag3 = UEGlobal.GetHostPlayer().IsEnemyNPC(npc);

		if (flag && flag2)

		{

			return 0;

		}

		if (flag && UEGlobal.GetHostPlayer().Fighting)

		{

			return 1;

		}

		if (flag2)

		{

			return 2;

		}

		if (flag3)

		{

			return 3;

		}

		return -1;

	}



	public bool UCSelectTarget(long target, bool dirFocus = false)

	{

		if (target != 0 && GetSelTarget() != target && UEC2SCmd.CmdSelectTarget(target))

		{

			SetUCSelTarget(target);

			SetSelTarget(target);

			if (dirFocus)

			{

				UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetGameCamCtrl());

				if (uEGameCamCtrl != null)

				{

					uEGameCamCtrl.DirectLookAtTarget();

					UEGlobal.GetCamCtrlMan().Tick(0u);

				}

			}

			return true;

		}

		return false;

	}



	public void UNSelectTarget()

	{

		if (GetSelTarget() > 0)

		{

			SetUCSelTarget(0L);

			UEC2SCmd.CmdUnselect();

		}

		SetTargetBuffShow(false);

	}



	public bool ProcessMessage(UEMsg msg)

	{

		switch (msg.id)

		{

		case 200:

			OnMsgHstPushMove(msg);

			break;

		case 201:

			OnMsgHstJump(msg);

			break;

		case 209:

			OnMsgHstTap(msg);

			break;

		case 204:

			OnMsgHstAutoSelect(msg);

			break;

		case 210:

			OnMsgCastSkill(msg);

			break;

		}

		return true;

	}



	public float GetMoveSpeed()

	{

		if (UEGlobal.GetConfig().DebugSet.hostSpeed > 0f)

		{

			return UEGlobal.GetConfig().DebugSet.hostSpeed;

		}

		if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())

		{

			return 2.8f;

		}

		if (base.MountID != 0)

		{

			return ExtProp.mountSpeed;

		}

		return ExtProp.runSpeed;

	}



	private void OnMsgHstPushMove(UEMsg msg)

	{

		UEWorld curWorld = UEGlobal.GetCurWorld();

		if (curWorld != null && curWorld.WorldLoaded && IsResReady(UEMODEL_TYPE.ENTITY) && !InQTEState && !IsTransporting && (msg.param1 != 0 || msg.param2 != 0))

		{

			MoveInfo.JoystickDir.x = UEMathUtil.Fix16ToFloat(msg.param1);

			MoveInfo.JoystickDir.y = UEMathUtil.Fix16ToFloat(msg.param2);

			MoveInfo.JoystickDir.Normalize();

			isHostInputing = true;

		}

	}



	private void OnMsgHstJump(UEMsg msg)

	{

	}



	private void TestWallCollide()

	{

		Vector3 start = new Vector3(-17.13243f, 1.411f, 14.58844f);

		Vector3 delta = new Vector3(1.036834f, 0f, 1.083963f);

		Vector3 extents = new Vector3(0.2f, 0.9f, 0.2f);

		BrushTraceInfo brushTraceInfo = new BrushTraceInfo();

		brushTraceInfo.Init(start, delta, extents, 4u);

		if (!UECollision.AABBCollideWithBrush(brushTraceInfo))

		{

		}

	}



	private void TestStepMove()

	{

		MoveTraceInfo moveTraceInfo = new MoveTraceInfo();

		moveTraceInfo.Extent = new Vector3(0.2f, 0.9f, 0.2f);

		moveTraceInfo.Slope = 0.707f;

		moveTraceInfo.WishSpd = 5.5f;

		moveTraceInfo.Accel = 10f;

		moveTraceInfo.MaxFallSpd = -50f;

		moveTraceInfo.Gravity = 9.81f;

		moveTraceInfo.StepHeight = 0.5f;

		moveTraceInfo.Start = new Vector3(94.25852f, 0.901f, 84.14938f);

		moveTraceInfo.WishDir = new Vector3(-0.9705769f, 0f, 0.2407912f);

		moveTraceInfo.TimeSec = 0.071f;

		moveTraceInfo.Velocity = new Vector3(-5.338173f, 0f, 1.324352f);

		moveTraceInfo.TPNormal = new Vector3(0f, 1f, 0f);

		UECollision.FullGroundMove(moveTraceInfo);

		EnvTraceInfo envTraceInfo = new EnvTraceInfo();

		envTraceInfo.Start = moveTraceInfo.End;

		envTraceInfo.Delta = Vector3.up;

		envTraceInfo.Extent = moveTraceInfo.Extent;

		envTraceInfo.TerStart = envTraceInfo.Start;

		envTraceInfo.TerStart.y -= envTraceInfo.Extent.y;

		envTraceInfo.CheckFlag = 4u;

		UECollision.CollideWithEnv(envTraceInfo);

		if (envTraceInfo.StartSolid)

		{

			UELogMan.LogMsg("error occurs");

		}

	}



	private void TestCollide(EnvTraceInfo envtrc)

	{

		Vector3 start = envtrc.Start;

		if (UECollision.CollideWithEnv(envtrc))

		{

			start = envtrc.Start + envtrc.Delta * envtrc.Fraction;

			UELogMan.LogMsg("end:start solid: " + envtrc.StartSolid + " fraction: " + envtrc.Fraction.ToString("f6") + " start:x " + envtrc.Start.x.ToString("f6") + " y:" + envtrc.Start.y.ToString("f6") + " z:" + envtrc.Start.z.ToString("f6") + " delta:x " + envtrc.Delta.x.ToString("f6") + " y:" + envtrc.Delta.y.ToString("f6") + " z:" + envtrc.Delta.z.ToString("f6"));

		}

		envtrc.Start = start;

		bool flag = UECollision.CollideWithEnv(envtrc);

		if (envtrc.StartSolid)

		{

			UELogMan.LogMsg("error:start solid: " + envtrc.StartSolid + " fraction: " + envtrc.Fraction.ToString("f6") + " start:x " + envtrc.Start.x.ToString("f6") + " y:" + envtrc.Start.y.ToString("f6") + " z:" + envtrc.Start.z.ToString("f6") + " delta:x " + envtrc.Delta.x.ToString("f6") + " y:" + envtrc.Delta.y.ToString("f6") + " z:" + envtrc.Delta.z.ToString("f6"));

		}

	}



	private void OnMsgHstTap(UEMsg msg)

	{

		Vector2 vector = new Vector2(UEMathUtil.Fix16ToFloat(msg.param1), UEMathUtil.Fix16ToFloat(msg.param2));

		Ray ray = UEEngineRoot.UECamera.Camera.ScreenPointToRay(vector);

		UETraceRt traceRt;

		if (!UECollision.RayTrace(ray.origin, ray.direction, 2000f, out traceRt))

		{

			return;

		}

		if (traceRt.hitEntity == 1 || traceRt.hitEntity == 2)

		{

			if (UEGlobal.IsCamGame2DMode())

			{

				Vector3 hitPos = traceRt.hitPos;

				hitPos.y = UECollision.VertRayTraceEnvHeight(hitPos);

				SetNavMarkShow(true, hitPos);

				NavToPos(hitPos, -1, null, false, true, true);

			}

			return;

		}

		long num = 0L;

		long target = 0L;

		long objectID = traceRt.objectID;

		UEDungeon dungeon = UEGlobal.GetDungeon();

		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE && AttackableJudgeByID(objectID) != TARGET_JUDGE.JUDGE_OK)

		{

			return;

		}

		switch (traceRt.hitEntity)

		{

		case 4u:

		{

			UENPC nPC = UEGlobal.GetNPC(objectID);

			if (nPC == null || nPC.IsDead() || !nPC.CanSelect())

			{

				return;

			}

			if (GetSelTarget() == objectID)

			{

				num = objectID;

			}

			else

			{

				target = objectID;

			}

			break;

		}

		case 3u:

		{

			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(objectID);

			if (elsePlayer == null || elsePlayer.IsDead())

			{

				return;

			}

			if (GetSelTarget() == objectID)

			{

				num = objectID;

			}

			else

			{

				target = objectID;

			}

			break;

		}

		}

		UCSelectTarget(target);

	}



	private void OnMsgCastSkill(UEMsg msg)

	{

		int param = msg.param1;

		UEShortcutSet uEShortcutSet = null;

		uEShortcutSet = ((!IsUsingShapedSkill()) ? UEShortcutMan.Get().GetNormalSCSet() : UEShortcutMan.Get().GetChangedSCSet());

		if (uEShortcutSet != null)

		{

			UEShortcut shortcut = uEShortcutSet.GetShortcut(param);

			if (shortcut != null)

			{

				shortcut.Execute();

			}

		}

	}



	private void OnMsgHstAutoSelect(UEMsg msg)

	{

		float num = 10000f;

		long num2 = 0L;

		UEConfig config = UEGlobal.GetConfig();

		if (config == null)

		{

			return;

		}

		if (config.SysSet.targetStrategy == UEConfig.TargetSelectStrategy.COUNTER_ATTACK)

		{

			if (latestAttacker > 0)

			{

				if (GetSelTarget() != latestAttacker)

				{

					UCSelectTarget(latestAttacker);

					SetLatestAttacker(0L);

					return;

				}

				SetLatestAttacker(0L);

			}

		}

		else if (config.SysSet.targetStrategy == UEConfig.TargetSelectStrategy.NEAREST)

		{

			UEPlayerMan playerMan = UEGlobal.GetPlayerMan();

			if (playerMan != null)

			{

				Dictionary<long, UEElsePlayer> playerDict = playerMan.GetPlayerDict();

				if (playerDict != null)

				{

					List<long> list = new List<long>(playerDict.Keys);

					for (int i = 0; i < list.Count; i++)

					{

						UEElsePlayer uEElsePlayer = playerDict[list[i]];

						if (uEElsePlayer == null)

						{

							continue;

						}

						long cID = uEElsePlayer.CID;

						if (AttackableJudgeByID(cID) == TARGET_JUDGE.JUDGE_OK)

						{

							float distToHost = uEElsePlayer.DistToHost;

							if (!(distToHost > 50f) && uEElsePlayer.IsInViewFrustum() && distToHost < num)

							{

								num = distToHost;

								num2 = cID;

							}

						}

					}

				}

			}

			UENPCMan nPCMan = UEGlobal.GetNPCMan();

			if (nPCMan != null)

			{

				Dictionary<long, UENPC> npcDict = nPCMan.GetNpcDict();

				if (npcDict != null)

				{

					List<long> list2 = new List<long>(npcDict.Keys);

					for (int j = 0; j < list2.Count; j++)

					{

						UENPC uENPC = npcDict[list2[j]];

						if (uENPC == null)

						{

							continue;

						}

						long nID = uENPC.NID;

						if (IsNpcCanAutoSelect(uENPC, num) && AttackableJudgeByID(nID) == TARGET_JUDGE.JUDGE_OK)

						{

							float distToHost2 = uENPC.DistToHost;

							if (!(distToHost2 > 50f) && uENPC.IsInViewFrustum() && distToHost2 < num)

							{

								num = distToHost2;

								num2 = nID;

							}

						}

					}

				}

			}

			if (num2 > 0)

			{

				UCSelectTarget(num2);

			}

			return;

		}

		long num3 = GetSelTarget();

		if (num3 == base.CID)

		{

			num3 = 0L;

		}

		else if (!mLstTabSelTarget.Contains(num3))

		{

			mLstTabSelTarget.Add(num3);

		}

		TAB_SEL_TYPE tAB_SEL_TYPE = TAB_SEL_TYPE.TAB_SEL_PLAYER_FIRST;

		if (IsInLeagueWarState() && UEPlayerUtil.IsHostInLeagueWarRegion())

		{

			tAB_SEL_TYPE = TAB_SEL_TYPE.TAB_SEL_LEAGUE_WAR_PLAYER_ONLY;

		}

		if (num3 == 0)

		{

			mLstTabSelTarget.Clear();

		}

		else

		{

			for (int k = 0; k < mLstTabSelTarget.Count; k++)

			{

				float num4 = -1f;

				long num5 = mLstTabSelTarget[k];

				if (UENetDef.IsNPCID(num5))

				{

					if (tAB_SEL_TYPE != TAB_SEL_TYPE.TAB_SEL_PLAYER_ONLY)

					{

						UENPC nPC = UEGlobal.GetNPC(num5);

						if (nPC != null && !nPC.IsHide())

						{

							num4 = nPC.DistToHost;

						}

					}

				}

				else if (UENetDef.IsPlayerID(num5) && tAB_SEL_TYPE != TAB_SEL_TYPE.TAB_SEL_NPC_ONLY)

				{

					UEPlayer elsePlayer = UEGlobal.GetElsePlayer(num5);

					if (elsePlayer != null)

					{

						num4 = elsePlayer.DistToHost;

					}

				}

				if (num4 < 0f || num4 > 50f)

				{

					mLstTabSelTarget.RemoveAt(k);

					k--;

				}

			}

		}

		switch (tAB_SEL_TYPE)

		{

		case TAB_SEL_TYPE.TAB_SEL_NPC_FIRST:

			num2 = GetTabSelNPC(num, mLstTabSelTarget);

			if (num2 != 0)

			{

				num2 = GetTabSelPlayer(num);

			}

			break;

		case TAB_SEL_TYPE.TAB_SEL_PLAYER_FIRST:

			num2 = GetTabSelPlayer(num);

			if (num2 == 0)

			{

				num2 = GetTabSelNPC(num, mLstTabSelTarget);

			}

			break;

		case TAB_SEL_TYPE.TAB_SEL_NPC_ONLY:

			num2 = GetTabSelNPC(num, mLstTabSelTarget);

			break;

		case TAB_SEL_TYPE.TAB_SEL_PLAYER_ONLY:

			num2 = GetTabSelPlayer(num);

			break;

		case TAB_SEL_TYPE.TAB_SEL_LEAGUE_WAR_PLAYER_ONLY:

			num2 = GetTabSelLeagueWarPlayer(num);

			break;

		}

		int num6 = 4;

		if (num2 != 0)

		{

			if (mLstTabSelTarget.Count >= num6)

			{

				int l;

				for (l = 0; l < mLstTabSelTarget.Count - 1; l++)

				{

					mLstTabSelTarget[l] = mLstTabSelTarget[l + 1];

				}

				mLstTabSelTarget[l] = num2;

			}

			else

			{

				mLstTabSelTarget.Add(num2);

			}

		}

		else if (mLstTabSelTarget.Count > 0)

		{

			int num7 = -1;

			for (int m = 0; m < mLstTabSelTarget.Count; m++)

			{

				if (mLstTabSelTarget[m] == num3)

				{

					num7 = m;

					break;

				}

			}

			num7 = (num7 + 1) % mLstTabSelTarget.Count;

			num2 = mLstTabSelTarget[num7];

		}

		if (num2 == 0)

		{

			if (GetSelTarget() <= 0)

			{

				PlaySelectNoneAni();

			}

		}

		else

		{

			UCSelectTarget(num2);

		}

	}



	public override bool ShouldPlayFightingAction()

	{

		return Fighting || PrepareFighting;

	}



	public override bool IsMoving()

	{

		if (FSM != null && (FSM.GetCurStateAs_Move() != null || FSM.GetCurStateAs_PathMove() != null || FSM.SkillVisual.IsMoving()))

		{

			return true;

		}

		if (base.BindMode == BIND_MODE.BIND_HUGGED && base.PlayerMan != null)

		{

			UEElsePlayer elsePlayer = base.PlayerMan.GetElsePlayer(base.BindBuddyID);

			if (elsePlayer != null && elsePlayer.IsMoving())

			{

				return true;

			}

		}

		UEPlayer player = UEGlobal.GetPlayer(MultiMountLeader);

		if (player != null && !player.IsHostPlayer() && player.isRidingMultiMountWithOther())

		{

			return player.IsMoving();

		}

		return false;

	}



	public override Vector3 GetMoveDir()

	{

		if (!IsMoving())

		{

			return Vector3.zero;

		}

		UEHostStateMove uEHostStateMove = ((FSM == null) ? null : FSM.GetCurStateAs_Move());

		if (uEHostStateMove != null)

		{

			return FSM.PushInfo.PushDir;

		}

		UEHostStatePathMove uEHostStatePathMove = ((FSM == null) ? null : FSM.GetCurStateAs_PathMove());

		if (uEHostStatePathMove != null)

		{

			return uEHostStatePathMove.PushDir;

		}

		return Vector3.zero;

	}



	public void Killed(long idKiller, bool autoRevive = false)

	{

		base.States |= 1uL;

		IdKiller = idKiller;

		base.DieInSight = true;

		Vector3 pos = GetPos();

		pos.y += 0.1f;

		SetPos(pos);

		FSM.GetEventParam().corpse = false;

		FSM.OnEvent(EVENT_ID.EVENT_DEAD);

		base.UseGroundNormal = true;

		UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

		if (curImageEffect != null)

		{

			curImageEffect.SetDeadEffect(true);

		}

		UEC2SDlv.GetEnemyInfo(base.CID);

	}



	public void OnResetHostPosDir(Vector3 pos, Vector3 dir, bool lockpos = true)

	{

		UEHostStateMove curStateAs_Move = FSM.GetCurStateAs_Move();

		UEHostStateEnchant curStateAs_Enchant = FSM.GetCurStateAs_Enchant();

		if (curStateAs_Move != null && FSM.AutoMove.Moving)

		{

			curStateAs_Move.AfterTransmit(500);

		}

		else if (IsDead())

		{

			FSM.GetEventParam().corpse = true;

			FSM.OnEvent(EVENT_ID.EVENT_DEAD);

		}

		else if (curStateAs_Enchant == null && FSM.GetCurStateAs_PathMove() == null)

		{

			FSM.ResetState();

			FSM.OnPosReset(lockpos);

		}

		Vector3 center = pos;

		center.y += base.PlayerAABB.Extents.y + MoveCD.StepHeight * 2f;

		Vector3 hitpos = pos;

		Vector3 normal = Vector3.up;

		if (UECollision.VertAABBTrace(center, base.PlayerAABB.Extents, ref hitpos, ref normal) && normal.y >= 0.707f)

		{

			ResetGroundNormal(normal);

		}

		else

		{

			ResetGroundNormal(Vector3.up);

		}

		MoveCtrl.OnHostTransport(pos, dir);

		SetPos(pos);

		SetDir(dir);

	}



	public void OnMsgSetExtentProp(UEGSS2COwnExtProp cmd)

	{

		if (cmd != null)

		{

			base.MaxHP = cmd.maxHp;

			base.MaxMP = cmd.maxMp;

			ExtProp.maxXP = cmd.maxXp;

			ExtProp.hpGen = cmd.hpGen;

			ExtProp.mpGen = cmd.mpGen;

			ExtProp.xpGen = cmd.xpGen;

			ExtProp.propDmg = cmd.propDmg;

			ExtProp.propDef = cmd.propDef;

			ExtProp.luckHealRate = cmd.luckHealRate;

			ExtProp.master = cmd.master;

			ExtProp.resist = cmd.resist;

			ExtProp.runSpeed = cmd.runSpeed;

			ExtProp.mountSpeed = cmd.mountSpeed;

			ExtProp.flySpeed = cmd.flySpeed;

			ExtProp.attack = cmd.attack;

			ExtProp.armor = cmd.armor;

			ExtProp.dmgLow = cmd.dmgLow;

			ExtProp.dmgHigh = cmd.dmgHigh;

			ExtProp.def = cmd.def;

			ExtProp.specDamage = cmd.specDamage;

			ExtProp.specDefense = cmd.specDefense;

			ExtProp.dmgRatio = cmd.dmgRatio;

			ExtProp.critRate = cmd.critRate;

			ExtProp.critDmgRatio = cmd.critDmgRatio;

			ExtProp.impairCritRate = cmd.impairCritRate;

			ExtProp.impairCritDmgRatio = cmd.impairCritDmgRatio;

			ExtProp.luckDmgRate = cmd.luckDmgRate;

			ExtProp.directDmgRate = cmd.directDmgRate;

			ExtProp.expAddon = cmd.expAddon;

			ExtProp.healAddon = cmd.healAddon;

			ExtProp.rout = cmd.rout;

			ExtProp.block = cmd.block;

			ExtProp.impale = cmd.impale;

			ExtProp.fortitude = cmd.fortitude;

			ExtProp.strength = cmd.strength;

			ExtProp.agility = cmd.agility;

			ExtProp.intelligence = cmd.intelligence;

			ExtProp.belief = cmd.belief;

			ExtProp.constitution = cmd.constitution;

			ExtProp.attack_master = cmd.attack_master;

			ExtProp.attack_resist = cmd.attack_resist;

			ExtProp.IsInited = true;

		}

	}



	public void SetBaseProp(UEGSS2CSelfBaseProp cmd)

	{

		if (cmd != null)

		{

			HostBaseProp = cmd.host_prop;

			SpecialBaseProps = cmd.special_props;

		}

	}



	public SkillBuffRequire GetSkillBuffReqConfig(int idSkill)

	{

		return null;

	}



	public byte GetLockEnemyState()

	{

		return 1;

	}



	public TARGET_JUDGE BlessableJudgeByID(long idTarget)

	{

		return BlessableJudge(UEGlobal.GetObject(idTarget));

	}



	public TARGET_JUDGE BlessableJudge(UEObject obj)

	{

		if (obj == null)

		{

			return TARGET_JUDGE.JUDGE_INVALID;

		}

		if (obj.IsHostPlayer())

		{

			return IsDead() ? TARGET_JUDGE.JUDGE_NOTOK : TARGET_JUDGE.JUDGE_OK;

		}

		if (obj.IsNPC())

		{

			return TARGET_JUDGE.JUDGE_OK;

		}

		if (obj.IsElsePlayer())

		{

			return TARGET_JUDGE.JUDGE_OK;

		}

		return TARGET_JUDGE.JUDGE_OK;

	}



	public TARGET_JUDGE AttackableJudgeByID(long idTarget, SKILL_TYPE iSkillType = SKILL_TYPE.TYPE_COUNT, bool showHint = false)

	{

		return AttackableJudge(UEGlobal.GetObject(idTarget, 0u, true), iSkillType, showHint);

	}



	public TARGET_JUDGE AttackableJudge(UEObject obj, SKILL_TYPE type, bool showHint = false)

	{

		if (obj == null)

		{

			return TARGET_JUDGE.JUDGE_INVALID;

		}

		if (type == SKILL_TYPE.TYPE_BLESS)

		{

			return TARGET_JUDGE.JUDGE_NOTOK;

		}

		if (obj.IsPetNPC())

		{

		}

		if (obj == null)

		{

			return TARGET_JUDGE.JUDGE_INVALID;

		}

		if (obj.IsNPC())

		{

			return (!IsEnemyNPC(obj as UENPC)) ? TARGET_JUDGE.JUDGE_NOTOK : TARGET_JUDGE.JUDGE_OK;

		}

		if (obj.IsPlayer())

		{

			REASON reason;

			bool flag = IsEnemyElsePlayer(obj as UEElsePlayer, out reason);

			if (showHint)

			{

				switch (reason)

				{

				case REASON.HOST_IN_SANCTUARY:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_SELF_IN_SANCTUARY"));

					break;

				case REASON.ELSE_IN_SANCTUARY:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_ELSE_IN_SANCTUARY"));

					break;

				case REASON.HOST_LOW_LEVEL:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_HOST_LOW_LEVEL"));

					break;

				case REASON.ELSE_LOW_LEVEL:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_ELSE_LOW_LEVEL"));

					break;

				case REASON.ELSE_TEAM_MATE:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_ELSE_TEAM_MATE"));

					break;

				case REASON.NOT_ENEMY_CAMP:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_NOT_ENEMY_CAMP"));

					break;

				case REASON.PK_LEVEL_WHITE:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_PK_LEVEL_WHITE"));

					break;

				case REASON.CHAOSMAZE_PVE_LAYER:

					UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_CHAOSMAZE_PVE"));

					break;

				}

			}

			return (!flag) ? TARGET_JUDGE.JUDGE_NOTOK : TARGET_JUDGE.JUDGE_OK;

		}

		return TARGET_JUDGE.JUDGE_NOTOK;

	}



	public bool IsCastingSkill(uint skillId)

	{

		if (FSM.CurCastSkill == 0 || FSM.CurCastSkill != skillId)

		{

			return false;

		}

		return true;

	}



	public bool DoPerformStateTrans(PERFORM_PARAM param, long idTarget, Vector3 pvCastPos, Vector3 pvMovePos)

	{

		if (UESkill.IsInstant(param.skill.GetEssence()))

		{

			UEEntity entity = null;

			if (param.target > 0)

			{

				if (UENetDef.IsNPCID(param.target))

				{

					UENPC nPC = UEGlobal.GetNPC(param.target);

					if (nPC != null)

					{

						entity = nPC.GetActiveEntity();

					}

				}

				else if (UENetDef.IsPlayerID(param.target))

				{

					UEPlayer player = UEGlobal.GetPlayer(param.target);

					if (player != null)

					{

						entity = player.GetActiveEntity();

					}

				}

			}

			SkillATTParam att = new SkillATTParam(entity, pvCastPos);

			PlaySkillAction(param.skill.GetActName(param.nPerform), true, param.skill.GetActTime(), att);

			SkillATTParam att2 = new SkillATTParam(entity, pvCastPos);

			if (base.Servant != null)

			{

				base.Servant.PlaySkillAction(param.skill.GetServantActName(param.nPerform), true, param.skill.GetServantActTime(), att2);

			}

			SkillATTParam att3 = new SkillATTParam(entity, pvCastPos);

			if (base.Following != null)

			{

				base.Following.PlaySkillAction(param.skill.GetFollowingActName(param.nPerform), true, param.skill.GetFollowingActTime(), att3);

			}

		}

		else

		{

			EventParamPerform perform = FSM.Param.Perform;

			perform.SetParam(idTarget, pvCastPos, param.iSklLvl, param.nPerform, param.iPerfTime, param.wChargeTime, param.wChargeMax, param.nPerfCycleCount, pvMovePos, param.skill);

			if (perform == null)

			{

				return false;

			}

			FSM.SkillVisual.ShowSkillVisual(perform);

			FSM.OnEvent(EVENT_ID.EVENT_PERFORM);

		}

		return true;

	}



	public void OnCmd_ObjectBeAttacked(UEGSS2CObjBeAttacked cmd)

	{

		base.CurHP -= cmd.damage;

		if (base.CurHP < 0)

		{

			base.CurHP = 0;

		}

		UEObjectUtil.ShowDamageInfo(cmd.attacker, base.CID, cmd.damage, cmd.flags);

		if (skillHandeler != null)

		{

			skillHandeler.OnAttackDamage(cmd.attacker, cmd.victim, cmd.damage);

		}

		if (UEGlobal.GetHostInteratorMan() != null)

		{

			bool duel = base.DuelInfo.DuelState == DUEL_INFO.DUEL_STATE.STATE_IN_DUEL && base.DuelInfo.DuelTarget == cmd.attacker;

			UEGlobal.GetHostInteratorMan().AddInterator(cmd.attacker, INTERACT_TYPE.ATTACK_HOST, duel);

		}

		UESkill uESkill = UESkill.CreateSkill(cmd.skill);

		if (uESkill != null)

		{

			UEActorEntity activeEntity = GetActiveEntity();

			uESkill.SetParam(cmd.actAni);

			uESkill.SetCurrProcessIndex(cmd.attack_stage);

			if (UENetDef.IsPlayerID(cmd.attacker))

			{

				UEPlayer player = UEGlobal.GetPlayerMan().GetPlayer(cmd.attacker);

				if (player != null)

				{

					player.PlayAtt(uESkill.GetVictimActName(), activeEntity);

				}

			}

			else if (UENetDef.IsNPCID(cmd.attacker))

			{

				UENPC nPC = UEGlobal.GetNPC(cmd.attacker);

				if (nPC != null)

				{

					nPC.PlayAtt(uESkill.GetVictimActName(), activeEntity);

				}

			}

			else if (UENetDef.IsSubObjID(cmd.attacker))

			{

				UESubObj subObj = UEGlobal.GetSubObj(cmd.attacker);

				if (subObj != null)

				{

					subObj.PlayAtt(uESkill.GetVictimActName(), activeEntity);

				}

			}

		}

		if (UENetDef.IsSubObjID(cmd.attacker))

		{

			UESubObj subObj2 = UEGlobal.GetSubObj(cmd.attacker);

			if (subObj2 != null && subObj2.ObjInfo.ownerID > 0)

			{

				SetLatestAttacker(subObj2.ObjInfo.ownerID);

			}

		}

		else

		{

			SetLatestAttacker(cmd.attacker);

		}

	}



	public bool IsEnemyNPC(UENPC npc)

	{

		if (npc == null)

		{

			return false;

		}

		if (!npc.CanBeAttacked())

		{

			return false;

		}

		if ((EnemyCampMask & npc.CampMask) == 0)

		{

			return false;

		}

		return true;

	}



	public bool CanDo(CANDO_WORK work)

	{

		bool result = true;

		switch (work)

		{

		case CANDO_WORK.MOVETO:

			if (IsDead() || IsIdle() || IsRoot() || IsPathMoving() || base.BindMode == BIND_MODE.BIND_HUGGED || IsInParade() || isMultiMountTaker() || (base.furnitureInteract != null && base.furnitureInteract.isInFurnitureInteraction()))

			{

				result = false;

			}

			break;

		case CANDO_WORK.CASTSKILL:

			if (IsDead() || IsPathMoving() || base.BindMode == BIND_MODE.BIND_HUGGED || base.BindMode == BIND_MODE.BIND_HUG || base.MountID != 0 || IsInParade() || isRidingMultiMountWithOther() || (base.furnitureInteract != null && base.furnitureInteract.isInFurnitureInteraction()))

			{

				result = false;

			}

			break;

		case CANDO_WORK.AUTOMOVE:

			if (IsDead() || IsIdle() || IsRoot() || IsPathMoving() || base.BindMode == BIND_MODE.BIND_HUGGED || IsInParade() || isMultiMountTaker() || (base.furnitureInteract != null && base.furnitureInteract.isInFurnitureInteraction()))

			{

				result = false;

			}

			break;

		case CANDO_WORK.MOUNT:

			if (IsDead() || IsIdle() || IsRoot() || IsPathMoving() || base.BindMode == BIND_MODE.BIND_HUGGED || base.BindMode == BIND_MODE.BIND_HUG || Fighting || PrepareFighting || IsInParade() || (base.furnitureInteract != null && base.furnitureInteract.isInFurnitureInteraction()))

			{

				result = false;

			}

			break;

		case CANDO_WORK.GATHER:

			if (IsDead() || IsIdle() || IsRoot() || IsPathMoving() || base.BindMode == BIND_MODE.BIND_HUGGED || base.BindMode == BIND_MODE.BIND_HUG || IsInParade() || isRidingMultiMountWithOther() || (base.furnitureInteract != null && base.furnitureInteract.isInFurnitureInteraction()))

			{

				result = false;

			}

			break;

		case CANDO_WORK.HUG:

			if (IsDead() || IsIdle() || IsRoot() || IsPathMoving() || base.BindMode == BIND_MODE.BIND_HUGGED || base.BindMode == BIND_MODE.BIND_HUG || Fighting || PrepareFighting || base.MountID != 0 || IsInParade() || isRidingMultiMountWithOther() || (base.furnitureInteract != null && base.furnitureInteract.isInFurnitureInteraction()))

			{

				result = false;

			}

			break;

		case CANDO_WORK.DUEL:

			if (IsDead() || IsPathMoving() || base.BindMode == BIND_MODE.BIND_HUGGED || base.BindMode == BIND_MODE.BIND_HUG || IsInParade() || isRidingMultiMountWithOther() || (base.furnitureInteract != null && base.furnitureInteract.isInFurnitureInteraction()))

			{

				result = false;

			}

			break;

		}

		return result;

	}



	public bool IsInParade()

	{

		if (FSM != null && FSM.curState != null && FSM.curState.idState == STATE_ID.STATE_WEDDINGPARADE)

		{

			return true;

		}

		return false;

	}



	public MRC_TYPE CheckMountCondition()

	{

		if (!CanDo(CANDO_WORK.MOUNT))

		{

			return MRC_TYPE.MRC_INVALID_STATE;

		}

		if (Fighting)

		{

			return MRC_TYPE.MRC_COMBAT_DISABLED;

		}

		return MRC_TYPE.MRC_SUCCESS;

	}



	public void OnCmdSkillMoveNotify(UEGSS2CSkillMoveNotify cmd)

	{

		UESkillVisual.MoveParam moveParam = new UESkillVisual.MoveParam();

		moveParam.moveSrcType = UESkillVisual.MoveSourceType.CONTROLLED;

		if (cmd.type == 0)

		{

			moveParam.moveDir = UESkillVisual.MoveDir.backward;

		}

		else

		{

			moveParam.moveDir = UESkillVisual.MoveDir.forward;

		}

		if (cmd.height > 0f)

		{

			moveParam.moveType = UESkillVisual.MoveType.JUMP;

		}

		else

		{

			moveParam.moveType = UESkillVisual.MoveType.LINEAR;

		}

		moveParam.moveCnt.period = (uint)cmd.duration;

		float num = (float)(uint)cmd.duration * 0.001f;

		moveParam.downTime = Mathf.Max(0f, (float)(uint)cmd.duration * 0.001f - 0.2f);

		moveParam.fromPos = GetPos();

		moveParam.toPos = cmd.pos;

		moveParam.lastRealPos = moveParam.fromPos;

		moveParam.moveDirH = moveParam.toPos - moveParam.fromPos;

		moveParam.moveDirH.y = 0f;

		moveParam.speedH = moveParam.moveDirH.magnitude / num;

		moveParam.moveDirH.Normalize();

		if (moveParam.moveType == UESkillVisual.MoveType.JUMP)

		{

			moveParam.upTime = moveParam.downTime * 0.4f;

			float num2 = moveParam.downTime * 0.4f;

			moveParam.maxHeight = cmd.height;

			moveParam.gravityUp = moveParam.maxHeight * 2f / (moveParam.upTime * moveParam.upTime);

			moveParam.speedVStart = moveParam.gravityUp * moveParam.upTime;

			moveParam.gravityDown = moveParam.maxHeight * 2f / (num2 * num2);

			moveParam.floatTime = moveParam.downTime - num2;

		}

		FSM.SkillVisual.PlayMoveParam(moveParam);

	}



	public void Revive(UEGSS2CPlayerRevive cmd)

	{

		SetPos(cmd.pos);

		UEHostState uEHostState = FSM.curState as UEHostState;

		base.UseGroundNormal = false;

		if (!IsDead())

		{

			return;

		}

		base.States &= 18446744073709551614uL;

		base.DieInSight = false;

		if (uEHostState != null && uEHostState.idState == STATE_ID.STATE_DEAD)

		{

			FSM.ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);

			UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

			if (curImageEffect != null)

			{

				curImageEffect.SetDeadEffect(false);

			}

		}

	}



	public void OnGSCmdStopSkill(UEGSS2CStopSkill cmd)

	{

		UEShortcutMan.Get().SetShortcutTime(cmd.idSkill, false);

		UEHostStateEnchant curStateAs_Enchant = FSM.GetCurStateAs_Enchant();

		if (curStateAs_Enchant != null)

		{

			uint num = 3000u;

			long selTarget = GetSelTarget();

			if (UENetDef.IsNPCID(selTarget))

			{

				UENPC nPC = UEGlobal.GetNPC(selTarget);

				if (nPC != null && nPC.IsBoss())

				{

					num *= 2;

				}

			}

			LockFaceTo(selTarget, num);

		}

		FSM.CurCastSkill = 0u;

		FSM.OnEvent(EVENT_ID.EVENT_INTERRUPT_SKILL);

		if (QTEMan.lastSendQTESkillId == cmd.idSkill && InQTEState)

		{

			QTEMan.ShowQTE();

		}

		DlgSkillSequence dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillSequence>();

		if (dialog != null && dialog.IsShow())

		{

			dialog.StopSkill(cmd.idSkill);

		}

		UEProgressMan progerssMan = UEGlobal.GetProgerssMan();

		if (progerssMan != null)

		{

			progerssMan.Hide(UEProgressMan.DlgProgressType.Skill);

		}

	}



	public void Get3DDirToTarget(ref Vector3 dir)

	{

		UEObject uEObject = UEGlobal.GetObject(GetSelTarget());

		if (uEObject != null)

		{

			dir = uEObject.GetPos() - GetPos();

		}

	}



	private void CheckCureFriendPlayer()

	{

		if (base.CureParam.isBeingCured || base.CureParam.isCuringOther)

		{

			return;

		}

		UEPlayerMan playerMan = UEGlobal.GetPlayerMan();

		if (playerMan != null)

		{

			UEElsePlayer canCureFriendPlayer = playerMan.GetCanCureFriendPlayer();

			if (canCureFriendPlayer != null)

			{

				UEC2SCmd.CmdCureFriendPlayer(canCureFriendPlayer.CID);

			}

		}

	}



	private void HintGatherCheckRet(uint checkret)

	{

		if (mCntGatherHint.IsFull() || checkret != mCurGatherHint)

		{

			string text = null;

			switch (checkret)

			{

			case 32u:

				text = UEGlobal.GetString("GATHER_CHECK_TEAM");

				break;

			case 64u:

				text = UEGlobal.GetString("GATHER_CHECK_TEAM_LEADER");

				break;

			case 256u:

				text = UEGlobal.GetString("GATHER_CHECK_HOME_GIFT_HOSTPLAYER");

				break;

			}

			if (!string.IsNullOrEmpty(text))

			{

				UEGlobal.ShowNotify(text);

				mCurGatherHint = checkret;

				mCntGatherHint.Reset();

			}

		}

	}



	private void CheckGatherMine(uint deltime)

	{

		if (base.GatherParam.isGathering)

		{

			UEMatterMine uEMatterMine = UEGlobal.GetMatter(base.GatherParam.midGathering) as UEMatterMine;

			if (uEMatterMine == null || uEMatterMine.DistToHost > uEMatterMine.MineConf.stop_gather_dist)

			{

				base.GatherParam.Reset();

			}

		}

		else if (base.GatherParam.midToGather > 0)

		{

			UEMatterMine uEMatterMine2 = ((UEGlobal.GetMatterMan() == null) ? null : UEGlobal.GetMatterMan().FindNearestGatherableMine(false, 4294967199u));

			if (uEMatterMine2 == null)

			{

				base.GatherParam.Reset();

				base.GatherParam.midToGather = 0L;

				return;

			}

			if (uEMatterMine2.GatherCheck(false, 32u) != 0)

			{

				base.GatherParam.Reset();

				base.GatherParam.midToGather = 0L;

				HintGatherCheckRet(32u);

				return;

			}

			if (uEMatterMine2.GatherCheck(false, 64u) != 0)

			{

				base.GatherParam.Reset();

				base.GatherParam.midToGather = 0L;

				HintGatherCheckRet(64u);

				return;

			}

			if (uEMatterMine2.GatherCheck(false, 256u) != 0)

			{

				base.GatherParam.Reset();

				base.GatherParam.midToGather = 0L;

				HintGatherCheckRet(256u);

				return;

			}

			if (uEMatterMine2.MID != base.GatherParam.midToGather)

			{

				base.GatherParam.Reset();

				base.GatherParam.midToGather = 0L;

				return;

			}

			base.GatherParam.cntStart.IncCounter(deltime);

			if (base.GatherParam.cntStart.IsFull())

			{

				UEC2SCmd.CmdGatherMatter(uEMatterMine2.MID, uEMatterMine2.MineConf.taskID, uEMatterMine2.MineConf.taskID2);

				base.GatherParam.Reset();

			}

		}

		else

		{

			if (!CanDo(CANDO_WORK.GATHER))

			{

				return;

			}

			UEMatterMine uEMatterMine3 = ((UEGlobal.GetMatterMan() == null) ? null : UEGlobal.GetMatterMan().FindNearestGatherableMine(false, 4294966943u));

			if (uEMatterMine3 != null)

			{

				if (uEMatterMine3.GatherCheck(false, 32u) != 0)

				{

					base.GatherParam.Reset();

					base.GatherParam.midToGather = 0L;

					HintGatherCheckRet(32u);

				}

				else if (uEMatterMine3.GatherCheck(false, 64u) != 0)

				{

					base.GatherParam.Reset();

					base.GatherParam.midToGather = 0L;

					HintGatherCheckRet(64u);

				}

				else if (uEMatterMine3.GatherCheck(false, 256u) != 0)

				{

					base.GatherParam.Reset();

					base.GatherParam.midToGather = 0L;

					HintGatherCheckRet(256u);

				}

				else

				{

					base.GatherParam.midToGather = uEMatterMine3.MID;

				}

			}

		}

	}



	public override void SetBeingCured(long idDoctor, uint time)

	{

		base.SetBeingCured(idDoctor, time);

		base.CureParam.cureCnt = new UECounter();

		base.CureParam.cureCnt.period = time;

	}



	public override void SetCuringDying(long idDying, uint time)

	{

		base.SetCuringDying(idDying, time);

		base.CureParam.cureCnt = new UECounter();

		base.CureParam.cureCnt.period = time;

	}



	private void OnTargetArrowLoaded(string name, object arrow)

	{

		if (arrow != null)

		{

			// The callback can fire more than once (repeated host model load); without this the old
			// DontDestroyOnLoad instance is orphaned and a second ring shows on the target.
			if (mTargetArrow != null)
			{
				Debug.LogWarning("[TargetMark] ZhiXiangBiao loaded again, destroying previous instance\n" + System.Environment.StackTrace);
				UEMonoTools.Destroy(mTargetArrow.gameObject);
				mTargetArrow = null;
			}

			GameObject gameObject = UEMonoTools.Instantiate(arrow as Object) as GameObject;

			mTargetArrow = gameObject.AddComponent<UETargetArrow>();

			Object.DontDestroyOnLoad(gameObject);

		}

	}



	private void OnTargetSelectEffectLoaded(string name, object effect)

	{

		if (effect != null)

		{

			if (mTargetSelectEffect != null)
			{
				UEMonoTools.Destroy(mTargetSelectEffect.gameObject);
				mTargetSelectEffect = null;
			}

			GameObject gameObject = UEMonoTools.Instantiate(effect as Object) as GameObject;

			mTargetSelectEffect = gameObject.AddComponent<UETargetSelectEffect>();

			Object.DontDestroyOnLoad(gameObject);

		}

	}



	private void OnNavMarkLoaded(string name, object navMark)

	{

		if (navMark != null)

		{

			mNavMark = UEMonoTools.Instantiate(navMark as Object) as GameObject;

			Object.DontDestroyOnLoad(mNavMark);

			mNavMark.SetActive(mIsShowNavMark);

			mNavMark.transform.position = mPosNavMark;

		}

	}



	private void UpdateTargetArrow(long targetId)
	{
		if (!(mTargetArrow != null))
		{
			return;
		}

		UEObject uEObject = UEGlobal.GetObject(targetId);
		if (targetId <= 0 || uEObject == null)
		{
			if (mTargetArrow.GetCurTargetID() != 0)
			{
				mTargetArrow.PlayExit();
				mTargetArrow.SetCurTargetID(0L);
			}
			if (mTargetArrow.gameObject.activeSelf)
			{
				mTargetArrow.gameObject.SetActive(false);
			}
			if (mTargetSelectEffect != null && mTargetSelectEffect.gameObject.activeSelf)
			{
				mTargetSelectEffect.gameObject.SetActive(false);
			}
			return;
		}

		if (!mTargetArrow.gameObject.activeSelf)
		{
			mTargetArrow.gameObject.SetActive(true);
		}

		UEActorEntity activeEntity = uEObject.GetActiveEntity();
		if (activeEntity != null)
		{
			Transform modelTransform = activeEntity.GetModelTransform("HH_shenti");
			if (modelTransform == null)
			{
				modelTransform = activeEntity.GetModelTransform("HH_tou");
			}
			if (modelTransform == null)
			{
				modelTransform = activeEntity.GetModelTransform("Bip001");
			}
			Vector3 pos;
			if (modelTransform != null)
			{
				pos = modelTransform.position;
			}
			else
			{
				Transform nameTrans = activeEntity.GetModelTransform("NAME");
				if (nameTrans != null)
				{
					pos = nameTrans.position - new Vector3(0f, 0.6f, 0f);
				}
				else
				{
					pos = uEObject.GetPos() + new Vector3(0f, 0.8f, 0f);
				}
			}
			mTargetArrow.transform.position = pos;
			if (mTargetSelectEffect != null)
			{
				mTargetSelectEffect.transform.position = pos;
			}
			if (mTargetSelectEffect != null && !mTargetSelectEffect.IsPlayingEnter())
			{
				mTargetSelectEffect.gameObject.SetActive(false);
			}
		}

		if (targetId != mTargetArrow.GetCurTargetID())
		{
			mTargetArrow.PlayEnter();
			if (mTargetSelectEffect != null)
			{
				mTargetSelectEffect.gameObject.SetActive(true);
				mTargetSelectEffect.PlayEnter();
			}
			mTargetArrow.SetCurTargetID(targetId);
		}
		else if (FSM.SkillVisual.IsCurSkillValid())
		{
			mTargetArrow.SetHostAttackingFlag(true);
		}
		else
		{
			mTargetArrow.SetHostAttackingFlag(false);
		}
	}



	public bool IsEnemyElsePlayer(UEElsePlayer elseplayer, out REASON reason)

	{

		reason = REASON.NONE;

		if (elseplayer == null)

		{

			return false;

		}

		long cID = elseplayer.CID;

		if (base.DuelInfo.DuelState == DUEL_INFO.DUEL_STATE.STATE_IN_DUEL && base.DuelInfo.DuelTarget == cID)

		{

			return true;

		}

		if (base.InSanctuary)

		{

			reason = REASON.HOST_IN_SANCTUARY;

			return false;

		}

		if (elseplayer.InSanctuary)

		{

			reason = REASON.ELSE_IN_SANCTUARY;

			return false;

		}

		UEDungeon dungeon = UEGlobal.GetDungeon();

		if (dungeon != null)

		{

			if (dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3 || dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)

			{

				if ((EnemyCampMask & elseplayer.CampMask) != 0)

				{

					return true;

				}

				reason = REASON.NOT_ENEMY_CAMP;

				return false;

			}

			if (dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR)

			{

				return true;

			}

			if (dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM)

			{

				return true;

			}

		}

		if (IsInLeagueWarState() && elseplayer.IsInLeagueWarState())

		{

			if (GetLeagueID() > 0 && elseplayer.GetLeagueID() > 0 && GetLeagueID() == elseplayer.GetLeagueID())

			{

				reason = REASON.NOT_ENEMY_CAMP;

				return false;

			}

			return true;

		}

		if (UEPlayerUtil.IsHostInChaosMazePvPMap())

		{

			return true;

		}

		if (UEPlayerUtil.IsHostInChaosMazePvEMap())

		{

			reason = REASON.CHAOSMAZE_PVE_LAYER;

			return false;

		}

		sbyte curPKMask = GetCurPKMask();

		if ((curPKMask & UENetDef.PVP_MASK.PVPMASK_TEAM) == 0 && base.Team != null && base.Team.IsContainMember(elseplayer.CID))

		{

			reason = REASON.ELSE_TEAM_MATE;

			return false;

		}

		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();

		if (campBattleMan != null && campBattleMan.IsInCampBattleMap())

		{

			UECampBattleMan.CAMP_ENUM hostPlayerCamp = UECampBattleMan.GetHostPlayerCamp();

			UECampBattleMan.CAMP_ENUM elsePlayerCamp = UECampBattleMan.GetElsePlayerCamp(elseplayer);

			if (hostPlayerCamp != elsePlayerCamp)

			{

				return true;

			}

			return false;

		}

		if (base.Level < 30)

		{

			reason = REASON.HOST_LOW_LEVEL;

			return false;

		}

		if (elseplayer.Level < 30)

		{

			reason = REASON.ELSE_LOW_LEVEL;

			return false;

		}

		if (GetLeagueID() > 0 && elseplayer.GetLeagueID() > 0 && GetLeagueID() == elseplayer.GetLeagueID())

		{

			reason = REASON.NOT_ENEMY_CAMP;

			return false;

		}

		if (base.InFreePVP)

		{

			return true;

		}

		if ((curPKMask & UENetDef.PVP_MASK.PVPMASK_WHITE) == 0 && elseplayer.PKLevel == 0 && !elseplayer.isInvader())

		{

			reason = REASON.PK_LEVEL_WHITE;

			return false;

		}

		if (elseplayer.isInvader() && (curPKMask & UENetDef.PVP_MASK.PVPMASK_RED) == 0)

		{

			reason = REASON.PK_LEVEL_INVADER;

			return false;

		}

		if ((curPKMask & UENetDef.PVP_MASK.PVPMASK_RED) == 0 && elseplayer.PKLevel > 0)

		{

			reason = REASON.PK_LEVEL_RED;

			return false;

		}

		return true;

	}



	public sbyte GetCurPKMask()

	{

		return mPkMask;

	}



	public void SetPkMask(sbyte mask)

	{

		mPkMask = mask;

	}



	public uint GetWeaponID(bool includeChanged = false)

	{

		uint result = Equips[0];

		if (includeChanged && base.ChangedShapeConf != null && base.ChangedShapeConf.transform_type == 0 && base.ChangedShapeConf.weapon_id != 0)

		{

			result = base.ChangedShapeConf.weapon_id;

		}

		return result;

	}



	public UEIvtrEquip.EQUIP_STATE CanUseEquipment(UEIvtrEquip item)

	{

		if (item == null)

		{

			return UEIvtrEquip.EQUIP_STATE.ERROR;

		}

		if (item == null)

		{

			return UEIvtrEquip.EQUIP_STATE.ERROR;

		}

		if (!item.CanEquippedToProf(base.Profession))

		{

			return UEIvtrEquip.EQUIP_STATE.PROF;

		}

		if (!item.CanEquippedToGender(base.Gender))

		{

			return UEIvtrEquip.EQUIP_STATE.GENDER;

		}

		if (base.Level < item.GetLevelRequirement())

		{

			return UEIvtrEquip.EQUIP_STATE.LEV;

		}

		UEIvtrEquip destEquip = UIUtility.GetDestEquip(item);

		if (destEquip != null)

		{

			if (destEquip.GetNowGemNum() > item.GetSlotNum())

			{

				return UEIvtrEquip.EQUIP_STATE.LESS_GEM_SLOT;

			}

			if (destEquip.GetInlaySoulStar() > item.SoulStarLimit)

			{

				return UEIvtrEquip.EQUIP_STATE.LESS_SOUL_STAR;

			}

		}

		return UEIvtrEquip.EQUIP_STATE.OK;

	}



	public void UpdateEquipSkins(int effectLvl)

	{

		SetServerEffectLv(effectLvl);

		UEInventory hostEquipment = UEGlobal.GetHostEquipment();

		if (hostEquipment == null)

		{

			return;

		}

		uint num = mNewEquipMask;

		mNewEquipMask = 0u;

		for (int i = 0; i < 10; i++)

		{

			mNewEquips[i] = 0u;

			UEIvtrItem item = hostEquipment.GetItem(i);

			mNewEquips[i] = ((item != null) ? item.Tid : 0u);

			if (Equips[i] != mNewEquips[i])

			{

				mNewEquipMask |= (uint)(1 << i);

			}

		}

		mNewEquipMask |= num;

		UELogMan.LogMsg(string.Format("UpdateEquipSkins mask {0}", mNewEquipMask));

	}



	public void OnPlayerChangeLine_Re()

	{

	}



	protected BuffInfo GetBuff(ushort buffid, int endtime)

	{

		for (int i = 0; i < mLstBuffInfo.Count; i++)

		{

			if (mLstBuffInfo[i].id == buffid && mLstBuffInfo[i].endTime == endtime)

			{

				return mLstBuffInfo[i];

			}

		}

		return null;

	}



	protected BuffInfo GetSpecialBuff()

	{

		BuffInfo buffInfo = null;

		for (int i = 0; i < mLstBuffInfo.Count; i++)

		{

			if (mLstBuffInfo[i].BuffType == BuffInfo.BUFF_TYPE.CONTROL)

			{

				if (buffInfo == null)

				{

					buffInfo = mLstBuffInfo[i];

				}

				else if (buffInfo.priority < mLstBuffInfo[i].priority)

				{

					buffInfo = mLstBuffInfo[i];

				}

				else if (buffInfo.priority == mLstBuffInfo[i].priority && buffInfo.persistTime < mLstBuffInfo[i].persistTime)

				{

					buffInfo = mLstBuffInfo[i];

				}

			}

		}

		return buffInfo;

	}



	public void SetBuff(UEGSS2CObjectBuffNotify cmd)

	{

		bool flag = false;

		List<BuffInfo> list = new List<BuffInfo>();

		bool flag2 = false;

		bool flag3 = false;

		for (int i = 0; i < cmd.count; i++)

		{

			UEGSS2CObjectBuffNotify.Buff_T buff_T = cmd.buffList[i];

			BuffInfo buffInfo = new BuffInfo();

			buffInfo.id = buff_T.buff;

			buffInfo.level = buff_T.level;

			buffInfo.endTime = buff_T.buffEndTime;

			buffInfo.persistTime = buff_T.persistTime;

			buffInfo.sender = buff_T.sender;

			if (buffInfo.endTime > 0)

			{

				BuffInfo buff = GetBuff(buff_T.buff, buff_T.buffEndTime);

				if (buff != null)

				{

					buffInfo.buffCounter = buff.buffCounter;

				}

				else

				{

					buffInfo.buffCounter = new UECounter();

					buffInfo.buffCounter.period = (uint)(buffInfo.persistTime * 1000);

					buffInfo.buffCounter.Reset(true);

					buffInfo.buffCounter.pause = false;

				}

			}

			flag = false;

			bool isNew = true;

			for (int j = 0; j < mLstBuffInfo.Count; j++)

			{

				if (mLstBuffInfo[j].id == buff_T.buff)

				{

					isNew = false;

				}

				if (mLstBuffInfo[j].id == buff_T.buff && mLstBuffInfo[j].endTime == buff_T.buffEndTime)

				{

					flag = true;

					break;

				}

			}

			buffInfo.IsNew = isNew;

			UEBuffLevelShowConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UEBuffLevelShowConfig>(UEXmlConfigMan.ConfigType.BuffLevelShow);

			SkillExpTypes.SKILL_BUFF buffById = UEBuff.GetBuffById(buffInfo.id);

			if (!flag)

			{

				if (buffById != null)

				{

					buffInfo.icon_id = buffById.icon;

					buffInfo.BuffType = (BuffInfo.BUFF_TYPE)buffById.debuff;

					buffInfo.Desc = UEBuff.GetBuffDesById(buffInfo.id);

					string attName = buffById.GetAttName();

					if (!string.IsNullOrEmpty(attName))

					{

						if (UENetDef.IsPlayerID(buff_T.sender))

						{

							UEPlayer player = UEGlobal.GetPlayerMan().GetPlayer(buff_T.sender);

							if (player != null)

							{

								buffInfo.playedAttID = player.PlayAtt(attName, GetActiveEntity());

							}

						}

						else if (UENetDef.IsNPCID(buff_T.sender))

						{

							UENPC nPC = UEGlobal.GetNPC(buff_T.sender);

							if (nPC != null)

							{

								buffInfo.playedAttID = nPC.PlayAtt(attName, GetActiveEntity());

							}

						}

					}

				}

			}

			else if (buffById != null)

			{

				buffInfo.icon_id = buffById.icon;

				buffInfo.BuffType = (BuffInfo.BUFF_TYPE)buffById.debuff;

				buffInfo.Desc = UEBuff.GetBuffDesById(buffInfo.id);

			}

			UEHostUser hostUser = UEGlobal.GetHostUser();

			hostUser.HelpHintMan.OnHelpEvent(8, buffInfo.id, buffInfo.level);

			list.Add(buffInfo);

			if (flag3)

			{

				continue;

			}

			BuffLevelShowInfo buffBtnShowInfo = config.GetBuffBtnShowInfo(buffInfo.id);

			if (buffBtnShowInfo != null)

			{

				DlgElementPowerShow dialog = UEGlobal.GetUIMan().GetDialog<DlgElementPowerShow>();

				if (dialog != null)

				{

					dialog.UpdateBtnEffectShow(true);

				}

				flag3 = true;

			}

		}

		DlgLeagueSkill dialog2 = UEGlobal.GetUIMan().GetDialog<DlgLeagueSkill>();

		if (dialog2 != null && dialog2.IsShow())

		{

			dialog2.UpdateShow(true);

		}

		if (!flag2)

		{

			DlgElementPowerShow dialog3 = UEGlobal.GetUIMan().GetDialog<DlgElementPowerShow>();

			if (dialog3 != null)

			{

				dialog3.UpdateShowData(0);

			}

		}

		if (!flag3)

		{

			DlgElementPowerShow dialog4 = UEGlobal.GetUIMan().GetDialog<DlgElementPowerShow>();

			if (dialog4 != null)

			{

				dialog4.UpdateBtnEffectShow(false);

			}

		}

		for (int k = 0; k < mLstBuffInfo.Count; k++)

		{

			BuffInfo buffInfo2 = mLstBuffInfo[k];

			bool flag4 = true;

			for (int l = 0; l < list.Count; l++)

			{

				if (buffInfo2.id == list[l].id && buffInfo2.endTime == list[l].endTime)

				{

					flag4 = false;

					break;

				}

			}

			if (flag4)

			{

				UEEngineRoot.UEAttackActionMan.RemoveAttackAction(buffInfo2.playedAttID);

			}

		}

		mLstBuffInfo = list;

		UpdateShowControlBuff(mLstBuffInfo);

		DlgHostPlayerBuff dialog5 = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();

		if (dialog5 != null)

		{

			dialog5.RefreshBuffUI();

		}

	}



	public void OnCmdQteNotify(UEGSS2CPlayerQTENotify cmd)

	{

		if (!cmd.isEnter && !InQTEState)

		{

			return;

		}

		InQTEState = cmd.isEnter;

		BreakBossID = cmd.boss_id;

		if (InQTEState)

		{

			UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

			if (curImageEffect != null)

			{

				curImageEffect.SetQTEEffect(true);

			}

			if (skillHandeler != null && mCharacterClassConf != null)

			{

				skillHandeler.CastSkill(mCharacterClassConf.qte_enter_skill_id, true, 0, true);

			}

			if (QTEMan != null)

			{

				QTEMan.CreateUI();

				QTEMan.lastSendQTESkillId = mCharacterClassConf.qte_enter_skill_id;

			}

		}

		else

		{

			QTEMan.QuitQTE();

		}

	}



	public void DoRealQuitQTE()

	{

		UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

		if (curImageEffect != null)

		{

			curImageEffect.SetQTEEffect(false);

		}

		QTEMan.Close();

	}



	protected override Color GetBubbleTextColor(UEBubbleDecalList.BUBBLE_TYPE type)

	{

		if (type == UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_GAIN_MONEY)

		{

			return new Color32(byte.MaxValue, 195, 0, byte.MaxValue);

		}

		if ((type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_BLOCK) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN)

		{

			return Color.yellow;

		}

		return new Color32(237, 34, 34, byte.MaxValue);

	}



	public bool NavToPos(Vector3 destPos, int destInstanceID = -1, UEHostInstr instr = null, bool checkInInstance = false, bool showNotify = true, bool isClickMap = false)

	{

		if (checkInInstance)

		{

			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();

			if (homelandMan != null && homelandMan.IsInHomeInstance())

			{

				if (showNotify)

				{

					UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_CLICK_COORD_NOT_ALLOWED_IN_HOMELAND"));

				}

				return false;

			}

			if (UEPlayerUtil.IsHostInInstance())

			{

				if (showNotify)

				{

					UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_CLICK_COORD_NOT_ALLOWED_IN_INSTANCE"));

				}

				return false;

			}

		}

		if (base.PlayerMan == null)

		{

			return false;

		}

		if (isMultiMountTaker())

		{

			return false;

		}

		int instanceID = base.PlayerMan.masterWorld.InstanceID;

		if (destInstanceID < 0)

		{

			destInstanceID = instanceID;

		}

		if (instanceID != destInstanceID && UEPlayerUtil.IsHostInChaosMazeMap())

		{

			if (showNotify)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_NAV_FORBID"));

			}

			return false;

		}

		if (instanceID != destInstanceID && UEPlayerUtil.IsChaosMazeMapId(destInstanceID) && !UEPlayerUtil.IsChaosMazeMapId(instanceID))

		{

			if (showNotify)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("GENERLA_NAV_FORBID_TARGET"));

			}

			return false;

		}

		if (UEGlobal.GetAutoMoveAgent() != null && UEGlobal.GetAutoMoveAgent().FindPathToPos(instanceID, UEGlobal.GetHostPlayer().GetPos(), destInstanceID, destPos, showNotify))

		{

			if (instr == null)

			{

				instr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_UNKNOWN);

			}

			instr.targetPos = destPos;

			instr.destInstanceID = destInstanceID;

			instr.isClickMap = isClickMap;

			FSM.AfterMoveInstr = instr;

			UEGlobal.GetHostPlayer().FSM.OnEvent(EVENT_ID.EVENT_HP_AUTOMOVE);

			return true;

		}

		return false;

	}



	protected override void TickPateText()

	{

		base.TickPateText();

		if (HeadDlgMan != null && UEGlobal.GetConfig().DebugSet.showState)

		{

			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.State, FSM.curState.idState.ToString());

		}

		UERobot robot = UEGlobal.GetRobot();

		if (robot != null && robot.IsRunning())

		{

			if (mRobotSp == null)

			{

				mRobotSp = AddHeadSP("map_autofight_ico", false);

			}

		}

		else if (mRobotSp != null)

		{

			DeleteHeadSp(mRobotSp);

			mRobotSp = null;

		}

	}



	public override Color32 GetNameColor()

	{

		UEDungeon dungeon = UEGlobal.GetDungeon();

		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3)

		{

			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();

			if (hostPlayer != null)

			{

				return UEUtility.GetObjectNameColor(5);

			}

		}

		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)

		{

			if ((base.CampMask & 0x20) != 0)

			{

				return UEUtility.GetObjectNameColor(11);

			}

			if ((base.CampMask & 0x10) != 1)

			{

				return UEUtility.GetObjectNameColor(12);

			}

		}

		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR)

		{

			return UEUtility.GetObjectNameColor(11);

		}

		if ((base.States & 0x800000) != 0)

		{

			return UEUtility.GetObjectNameColor(11);

		}

		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();

		if (campBattleMan != null && campBattleMan.IsInCampBattleMap())

		{

			return UECampBattleMan.GetCampColor(UECampBattleMan.GetHostPlayerCamp());

		}

		if (base.PKLevel > 0)

		{

			return UEUtility.GetObjectNameColor(8);

		}

		if (isInvader())

		{

			return UEUtility.GetObjectNameColor(10);

		}

		return UEUtility.GetObjectNameColor(5);

	}



	protected override void UpdatePateName()

	{

		base.UpdatePateName();

		if (HeadDlgMan != null && HeadDlgMan.gameObject.activeInHierarchy)

		{

			HeadDlgMan.SetColor(UEHeadDlgMan.HeadDlgType.Name, GetNameColor());

		}

	}



	public bool StartPathMove(uint tid, int idx)

	{

		PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(tid);

		if (pathMoveConfig == null || idx < 0 || idx >= 5)

		{

			return false;

		}

		LeavePrepareFighting();

		FSM.GetEventParam().Pathmove.tidConf = tid;

		FSM.GetEventParam().Pathmove.idxChk = idx;

		FSM.OnEvent(EVENT_ID.EVENT_PATHMOVE);

		PathMoveSampleIndex = 0;

		return true;

	}



	public bool BindBezier(uint tid, int idx)

	{

		UEWorld curWorld = UEGlobal.GetCurWorld();

		if (curWorld == null)

		{

			return false;

		}

		PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(tid);

		if (pathMoveConfig == null || idx < 0 || idx >= 5 || pathMoveConfig.check_points[idx].mapid != curWorld.InstanceID)

		{

			return false;

		}

		UEScnDataBezier uEScnDataBezier = curWorld.GetScnData(ScnDataType.SDT_BEZIER, pathMoveConfig.check_points[idx].path_id) as UEScnDataBezier;

		if (uEScnDataBezier == null || !uEScnDataBezier.PathMoveCurve)

		{

			return false;

		}

		if (!base.PathMoveWalker.BindBezier(uEScnDataBezier))

		{

			return false;

		}

		SetPathMove(tid, idx);

		return true;

	}



	public void CorrectPathMove(uint tid, int idx, int time)

	{

		if (!BindBezier(tid, idx))

		{

			return;

		}

		PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(tid);

		if (pathMoveConfig == null || idx < 0 || idx >= 5)

		{

			return;

		}

		UEWorld curWorld = UEGlobal.GetCurWorld();

		UEScnDataBezier uEScnDataBezier = ((curWorld == null) ? null : (curWorld.GetScnData(ScnDataType.SDT_BEZIER, pathMoveConfig.check_points[idx].path_id) as UEScnDataBezier));

		if (uEScnDataBezier == null)

		{

			return;

		}

		PathMoveSampleIndex = 0;

		base.PathMoveWalker.StartWalk(false, true);

		if (base.PathMoveWalker.TotalTime < time)

		{

			time = base.PathMoveWalker.TotalTime - 1;

		}

		base.PathMoveWalker.Tick((uint)time);

		for (int i = 0; i < uEScnDataBezier.LstPathMoveSamples.Count; i++)

		{

			float time2 = uEScnDataBezier.LstPathMoveSamples[i].Time;

			float num = 0.001f * (float)base.PathMoveWalker.TimeCnt;

			if (num <= time2 + 1E-05f)

			{

				PathMoveSampleIndex = i;

				break;

			}

		}

	}



	public void CheckPathMove(uint deltime, bool end)

	{

		PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(base.PathMoveTID);

		if (pathMoveConfig == null)

		{

			return;

		}

		UEWorld curWorld = UEGlobal.GetCurWorld();

		UEScnDataBezier uEScnDataBezier = ((curWorld == null) ? null : (curWorld.GetScnData(ScnDataType.SDT_BEZIER, pathMoveConfig.check_points[base.PathMoveIndex].path_id) as UEScnDataBezier));

		if (uEScnDataBezier == null)

		{

			return;

		}

		if (end)

		{

			if (PathMoveSampleIndex == uEScnDataBezier.LstPathMoveSamples.Count - 1)

			{

				UEC2SCmd.CmdPathMoveCheckPoint(PathMoveSampleIndex);

				PathMoveSampleIndex = 0;

				return;

			}

			for (int i = PathMoveSampleIndex; i < uEScnDataBezier.LstPathMoveSamples.Count; i++)

			{

				UEC2SCmd.CmdPathMoveCheckPoint(i);

			}

			PathMoveSampleIndex = 0;

		}

		else if (PathMoveSampleIndex >= 0 && PathMoveSampleIndex < uEScnDataBezier.LstPathMoveSamples.Count)

		{

			float time = uEScnDataBezier.LstPathMoveSamples[PathMoveSampleIndex].Time;

			float num = 0.001f * (float)base.PathMoveWalker.TimeCnt;

			if (num > time && PathMoveSampleIndex <= uEScnDataBezier.LstPathMoveSamples.Count - 1)

			{

				PathMoveSampleIndex++;

				UEC2SCmd.CmdPathMoveCheckPoint(PathMoveSampleIndex - 1);

			}

		}

	}



	public void SimpleRelive()

	{

		DlgMsgBox.DelegateMsgBox msgBoxCallBack = (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>

		{

			if (whichBtn == DlgMsgBox.MB_BUTTON.OK)

			{

				UEC2SCmd.UEGSC2SRessurect(1);

			}

		};

		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("RELIVE_CONTENT"), UEGlobal.GetString("RELIVE"), msgBoxCallBack);

	}



	public override void ChangeShape(uint tid)

	{

		base.ChangeShape(tid);

		if (base.ChangedShapeConf == null)

		{

			UEShortcutSet changedSCSet = UEShortcutMan.Get().GetChangedSCSet();

			if (changedSCSet != null)

			{

				changedSCSet.RemoveAllShortcuts();

			}

		}

		else

		{

			if (base.ChangedShapeConf.is_replace_shortcut_bar == 0)

			{

				return;

			}

			UESkillShortcutConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UESkillShortcutConfig>(UEXmlConfigMan.ConfigType.SkillShortcut);

			if (config == null)

			{

				return;

			}

			SkillShortcutSet shortcutsetByID = config.GetShortcutsetByID((int)base.ChangedShapeConf.addon_skill_macro);

			if (shortcutsetByID != null)

			{

				for (int i = 0; i < 6; i++)

				{

					UEShortcutMan.Get().CreateChangedSkillShortcut(i, shortcutsetByID);

				}

			}

		}

	}



	public void EnterPrepareFighting()

	{

		if (!PrepareFighting)

		{

			PrepareFighting = true;

			base.CntOutOfFighting.pause = true;

			CntPrepareFighting.pause = false;

			FSM.OnFighingStateChanged();

			if (!UEPlayerUtil.IsHostInInstance() && UEGlobal.GetGame().MusicMan != null)

			{

				UEGlobal.GetGame().MusicMan.PlayMusic(MUSIC_DEF.FIGHTING);

			}

		}

	}



	public void LeavePrepareFighting()

	{

		if (UEGlobal.GetHelpMan() == null || UEGlobal.GetHelpMan().GetCurHelpInfo() == null || UEGlobal.GetHelpMan() == null || !UEGlobal.GetHelpMan().GetCurHelpInfo().SkillUnFold)

		{

			PrepareFighting = false;

			CntPrepareFighting.pause = true;

			CntPrepareFighting.Reset();

			base.CntOutOfFighting.pause = true;

			base.CntOutOfFighting.Reset();

			FSM.OnFighingStateChanged();

			if (!UEPlayerUtil.IsHostInInstance() && UEGlobal.GetGame().MusicMan != null)

			{

				UEGlobal.GetGame().MusicMan.StopMusic(MUSIC_DEF.FIGHTING);

			}

		}

	}



	private void UpdateHostFighting(uint deltime)

	{

		if ((CntPrepareFighting.IncCounter(deltime) || base.CntOutOfFighting.IncCounter(deltime)) && !Fighting && PrepareFighting)

		{

			LeavePrepareFighting();

		}

		if (Fighting)

		{

			EnterPrepareFighting();

		}

	}



	public void PlayMeetWallEffect(bool play, Vector3 pos, Vector3 normal)

	{

		if (mMeetWallEffect == null || !mMeetWallEffect.IsLoaded())

		{

			return;

		}

		if (!play && mMeetWallEffect.Visible)

		{

			mMeetWallEffect.Visible = false;

			mMeetWallEffect.Position = Vector3.zero;

			mMeetWallEffect.Rotation = Quaternion.identity;

		}

		else if (play)

		{

			if (!mMeetWallEffect.Visible)

			{

				mMeetWallEffect.Visible = true;

			}

			mMeetWallEffect.Position = pos;

			mMeetWallEffect.Rotation = Quaternion.LookRotation(normal);

		}

	}



	public void OnJumpToInst(bool instchanged)

	{

		if (InQTEState)

		{

			DoRealQuitQTE();

			InQTEState = false;

		}

		if (!instchanged)

		{

			return;

		}

		if (PrepareFighting && !Fighting)

		{

			DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();

			if (dialog != null && dialog.IsShow())

			{

				LeavePrepareFighting();

			}

		}

		SetTransporting(false);

		base.Visible = false;

		if (base.BindMode != BIND_MODE.BIND_NONE)

		{

			BindBuddy(0L);

		}

		if (isRidingMultiMountWithOther())

		{

			MountPet(0u);

			MountPetForTaker(false);

		}

		if (base.furnitureInteract.isInFurnitureInteraction())

		{

			EndFurnitureInteraction();

		}

		UNSelectTarget();

		if (noticeArrowMan != null)

		{

			noticeArrowMan.Release();

		}

		FSM.SkillVisual.StopSkill(true);

		FSM.SkillVisual.StopSkillMove();

		if (FSM.GetCurStateAs_Enchant() != null)

		{

			FSM.CurCastSkill = 0u;

			FSM.OnEvent(EVENT_ID.EVENT_INTERRUPT_SKILL);

		}

		UEGlobal.GetGameRun().PostMessage(302, 0, 1);

		isPlayedEnterWorldEffect = false;

	}



	public void OnEnterWorld()

	{

		if (UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.PVP)

		{

			UEGlobal.GetUIMan().OpenDialog<DlgArenaStart>();

		}

		base.DuelInfo.Reset();

		bool flag = false;

		UEDungeon dungeon = UEGlobal.GetDungeon();

		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3 && UEGlobal.GetGame() != null && UEGlobal.GetGame().PlayerOnlineType == UEGame.ONLINE_TYPE.CS_TO_CENTRALCS)

		{

			flag = true;

		}

		if (flag)

		{

			UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Start>();

		}

		else

		{

			UEGlobal.GetUIMan().CloseDialog<DlgArena3V3Start>();

		}

		UEGlobal.GetGame().PlayerOnlineType = UEGame.ONLINE_TYPE.NORMAL_LOCAL;

		UEDungeon dungeon2 = UEGlobal.GetDungeon();

		if (dungeon2 != null)

		{

			dungeon2.OnEnterWorld();

		}

		UEImageEffect curImageEffect = UEGlobal.GetCurImageEffect();

		if (curImageEffect != null && IsDead())

		{

			curImageEffect.SetDeadEffect(true, 0f);

		}

		if (!isPlayedEnterWorldEffect)

		{

			PlayEnterWorldEffect();

		}

	}



	private void PlayEnterWorldEffect()

	{

		UEActorEntity activeEntity = GetActiveEntity();

		if (activeEntity != null && activeEntity.IsLoaded())

		{

			EffectParam effectParam = new EffectParam();

			effectParam.Name = "Effect&Program&Prefabs&CHUANSONG00&CHUANSONG_DaoDa01";

			effectParam.BindPoint = "default";

			effectParam.FollowBindPoint = true;

			effectParam.CanRelease = true;

			UEGlobal.AddEntityEffect(activeEntity, effectParam);

			activeEntity.Fade(2000u);

			UpdateShowEntity();

			isPlayedEnterWorldEffect = true;

		}

	}



	public void PlaySelectNoneAni()

	{

		if (!(mTargetArrow != null))

		{

			return;

		}

		UEActorEntity activeEntity = GetActiveEntity();

		if (activeEntity != null)

		{

			Transform modelTransform = activeEntity.GetModelTransform("HH_shenti");

			UECamera camera = UEGlobal.GetCamera();

			if (modelTransform != null && camera != null && camera.CameraMain != null)

			{

				mTargetArrow.transform.position = modelTransform.position + camera.CameraMain.transform.up * 1.5f;

			}

		}

		mTargetArrow.PlaySelectNone();

	}



	public bool IsAutoMoving()

	{

		if (FSM == null)

		{

			return false;

		}

		if (FSM.GetCurStateAs_Move() != null && FSM.AutoMove != null && FSM.AutoMove.Moving)

		{

			return true;

		}

		return false;

	}



	public bool IsAutoTracing()

	{

		if (FSM == null)

		{

			return false;

		}

		if (FSM.GetCurStateAs_Move() != null && FSM.TraceMove.Tracing)

		{

			return true;

		}

		return false;

	}



	public bool IsTracingMine()

	{

		if (FSM == null)

		{

			return false;

		}

		if (FSM.GetCurStateAs_Move() != null && FSM.TraceMove.Tracing && FSM.AfterMoveInstr.instrType == UEHostInstr.INSTR_TYPE.INSTR_MINE)

		{

			return true;

		}

		return false;

	}



	public bool IsUsingShapedSkill()

	{

		if (base.ChangedShapeConf != null && base.ChangedShapeConf.is_replace_shortcut_bar != 0)

		{

			return true;

		}

		return false;

	}



	public byte GetCurEmotionSet()

	{

		return 0;

	}



	public void SetNavMarkShow(bool isTrue, Vector3 pos)

	{

		mIsShowNavMark = isTrue;

		mPosNavMark = pos;

		if (mNavMark != null)

		{

			mNavMark.SetActive(mIsShowNavMark);

			mNavMark.transform.position = mPosNavMark;

		}

	}



	private void UpdateNavMark()

	{

		if (!mIsShowNavMark)

		{

			return;

		}

		bool flag = false;

		if (IsAutoMoving())

		{

			if (FSM != null && FSM.AfterMoveInstr != null && FSM.AfterMoveInstr.instrType != UEHostInstr.INSTR_TYPE.INSTR_UNKNOWN)

			{

				flag = true;

			}

		}

		else

		{

			flag = true;

		}

		if (flag)

		{

			SetNavMarkShow(false, Vector3.zero);

		}

	}



	public override void StartHug(long hug, long hugged)

	{

		base.StartHug(hug, hugged);

		if (hug == base.CID)

		{

			if (FSM != null && FSM.GetCurStateAs_Stand() == null)

			{

				FSM.OnEvent(EVENT_ID.EVENT_STAND);

			}

		}

		else if (FSM != null)

		{

			FSM.OnEvent(EVENT_ID.EVENT_HUGGED);

		}

	}



	public override void StopHug()

	{

		base.StopHug();

		if (FSM != null)

		{

			FSM.OnEvent(EVENT_ID.EVENT_STAND);

		}

	}



	private void UpdateHostHideByCam()

	{

		bool flag = false;

		UEHomeCamCtrl uEHomeCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsHome());

		if (uEHomeCamCtrl != null)

		{

			flag = true;

			if (!flag != base.Visible)

			{

				base.Visible = !flag;

			}

			return;

		}

		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());

		if (uEGameCamCtrl != null)

		{

			flag = uEGameCamCtrl.CurOffset < 1f || uEGameCamCtrl.CurPitchDeg < -60f;

		}

		if (!flag != base.Visible)

		{

			base.Visible = !flag;

		}

	}



	public void ResetSanctuary()

	{

		base.InSanctuary = false;

	}



	public void SetTransporting(bool isTransporting)

	{

		transportingCnt.Reset();

		IsTransporting = isTransporting;

	}



	public bool CheckCanCastSkill(bool notify = true)

	{

		if (IsDead())

		{

			if (notify)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("ATTACK_ERR_YOU_DEAD"));

			}

			return false;

		}

		if (InQTEState)

		{

			return false;

		}

		if (base.PathMoveTID != 0)

		{

			return false;

		}

		return true;

	}



	public bool ChangeLine(int lineID, bool showNotify = true)

	{

		if (lineID <= 0)

		{

			return false;

		}

		if (Fighting)

		{

			if (showNotify)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("FIGHTING_NOT_CHANGE_LINE"));

			}

			return false;

		}

		if (FSM != null && FSM.curState != null && FSM.curState.idState == STATE_ID.STATE_WEDDINGPARADE)

		{

			if (showNotify)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_NOT_CHANGE_LINE"));

			}

			return false;

		}

		if (UEGlobal.GetServerListMan() != null && UEGlobal.GetServerListMan().CurLineID == lineID)

		{

			return true;

		}

		UEC2SDlv.ReLogin(base.CID, lineID);

		return true;

	}



	public void SetMaxEffectLv(int maxEffectLv)

	{

		MaxEffectLvl = maxEffectLv;

		if (IsHostPlayer() && MaxActiveEffectLvl < MaxEffectLvl && UEGlobal.GetQuickActionMan() != null)

		{

			UEGlobal.GetQuickActionMan().AddNewAction(UEQuickActionMan.ActionType.ACTIVE_FLASH, MaxEffectLvl);

		}

	}



	public void SetMaxActiveEffectLv(int maxActiveEffectLv)

	{

		MaxActiveEffectLvl = maxActiveEffectLv;

	}



	public void HandleTeamDungeonError(NET_ERROR error, long roleid, int param1, int param2)

	{

		if (!mCntTeamDungeonNotify.IsFull() && mCurNotifyError == error)

		{

			return;

		}

		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();

		if (hostPlayer == null)

		{

			return;

		}

		bool flag = true;

		string text = null;

		switch (error)

		{

		case NET_ERROR.ERR_INSTANCE_TEAM_ONLY:

		case NET_ERROR.ERR_INSTANCE_CREATE_FAILED:

		case NET_ERROR.ERR_INSTANCE_OPEN_BY_LEADER:

			UEGlobal.NotifyNetError(error);

			break;

		case NET_ERROR.ERR_INSTANCE_OPEN_PLAYER_LIMIT:

			if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() == hostPlayer.CID)

			{

				text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_NUMBER_LIMIT"), param1);

				UEGlobal.ShowNotify(text);

				UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			}

			break;

		case NET_ERROR.ERR_INSTANCE_OPEN_PLAYER_TOGETHER:

			UEGlobal.NotifyNetError(error);

			UEGlobal.AddChatMessage(UEGlobal.GetNetErrorMsg(error), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			break;

		case NET_ERROR.ERR_INSTANCE_OPEN_AROUND_PLAYER_LIMIT:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_NOT_AROUND"), UEGlobal.GetPlayerName(roleid, true));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid == hostPlayer.CID)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_SELF_NOT_AROUND"));

			}

			break;

		case NET_ERROR.ERR_INSTANCE_NO_ENOUGH_VITAL:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_VITAL_LOW"), UEGlobal.GetPlayerName(roleid, true));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid != hostPlayer.CID)

			{

				break;

			}

			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("DUNGEON_SELF_VITAL_LOW"), string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>

			{

				if (witchbth == DlgMsgBox.MB_BUTTON.OK)

				{

					UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();

				}

			});

			break;

		case NET_ERROR.ERR_INSTANCE_PERSON_LEVEL_LIMIT:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_LEVEL_LIMIT"), UEGlobal.GetPlayerName(roleid, true));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid == hostPlayer.CID)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_SELF_LEVEL_LIMIT"));

			}

			break;

		case NET_ERROR.ERR_INSTANCE_PERSON_ENTER_TIME_LIMIT_DAY:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_DAY_TIMES_LIMIT"), UEGlobal.GetPlayerName(roleid, true));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid == hostPlayer.CID)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_SELF_DAY_TIMES_LIMIT"));

			}

			break;

		case NET_ERROR.ERR_INSTANCE_PERSON_ENTER_TIME_LIMIT_WEEK:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_WEEK_TIMES_LIMIT"), UEGlobal.GetPlayerName(roleid, true));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid == hostPlayer.CID)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_SELF_WEEK_TIMES_LIMIT"));

			}

			break;

		case NET_ERROR.ERR_INSTANCE_PERSON_STATUS_LIMIT:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_STATUS"), UEGlobal.GetPlayerName(roleid, true));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid == hostPlayer.CID)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_SELF_STATUS"));

			}

			break;

		case NET_ERROR.ERR_INSTANCE_PRE_INST:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_PRE_INST_LIMIT"), UEGlobal.GetPlayerName(roleid, true));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid == hostPlayer.CID)

			{

				UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_SELF_PRE_INST_LIMIT"));

			}

			break;

		case NET_ERROR.ERR_INSTANCE_PERSON_ITEM_LIMIT:

			text = string.Format(UEGlobal.GetString("DUNGEON_MEMBER_ITEM_LACK"), UEGlobal.GetPlayerName(roleid, true), UEDataUtil.GetItemName((uint)param1));

			UEGlobal.AddChatMessage(text, UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);

			if (roleid == hostPlayer.CID)

			{

				text = string.Format(UEGlobal.GetString("DUNGEON_SELF_ITEM_LACK"), param2, UEDataUtil.GetItemName((uint)param1));

				UEGlobal.ShowNotify(text);

			}

			break;

		default:

			flag = false;

			break;

		}

		if (flag)

		{

			mCntTeamDungeonNotify.Reset();

			mCurNotifyError = error;

		}

	}



	public void SetInvisibleTarget(long cid)

	{

		invisibleTargetRecord = cid;

		invisibleTargetRecordCnt.Reset();

	}



	public void SetLatestAttacker(long cid)

	{

		latestAttacker = cid;

		latestAttackerCnt.Reset();

	}



	public bool IsInExpSpeedUp()

	{

		if (ServerStage == 0)

		{

			return false;

		}

		ServerProgressConfig serverProgressConfig = UEDataUtil.GetServerProgressConfig();

		if (serverProgressConfig == null)

		{

			return false;

		}

		if (ServerStage > 0 && ServerStage < serverProgressConfig.progress.Length && base.Level >= serverProgressConfig.progress[ServerStage].exp_bonus_level_min && base.Level <= serverProgressConfig.progress[ServerStage].exp_bonus_level_max)

		{

			return true;

		}

		return false;

	}



	protected override void OnPlayerLeagueCasteChanged()

	{

		base.OnPlayerLeagueCasteChanged();

		DlgLeagueSkill dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueSkill>();

		if (dialog != null)

		{

			dialog.UpdateShow(true);

		}

	}



	public void ResetPos()

	{

		if (base.PlayerAABB != null)

		{

			Vector3 pos = GetPos();

			pos.y++;

			Vector3 hitpos = pos;

			Vector3 normal = Vector3.up;

			if (UECollision.VertAABBTrace(pos, base.PlayerAABB.Extents, ref hitpos, ref normal))

			{

				pos.y = hitpos.y - base.PlayerAABB.Extents.y;

			}

			SetPos(pos);

		}

	}



	public void RecordPlayerLevel()

	{

		PlayerLevelBeginDungeon = base.Level;

	}

}

