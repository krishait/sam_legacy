using System.Collections.Generic;
using System.Text;
using UEEngine;
using UENPCDef;
using UEPlayerDef;
using UnityEngine;

public class UENPC : UEObject
{
	public enum NPC_EQUIP
	{
		LEFTWEAPON = 0,
		RIGHTWEAPON = 1,
		WING = 2,
		NUM = 3
	}

	public enum DISAPPEAR_TYPE
	{
		NORMAL = 0,
		DISSORVE = 1,
		FADEOUT = 2
	}

	private long mIDPlayer;

	private ObjectMoveCD mMoveCD;

	private UECounter mCntDisappear;

	private DISAPPEAR_TYPE mDisappearType;

	private uint mCntTrigDissolve;

	private uint mCntTrigFadeOut;

	private bool mIsBreak;

	private UECounter mCntFadeIn;

	protected Transform _modelTransform;

	protected List<BuffInfo> mBuffInfo;

	protected UECounter mCntBossBreak;

	protected float mStrongFactor;

	protected float mStartStrongFactor;

	protected float mEndStrongFactor;

	protected UECounter mCntStrongFactor;

	protected bool mChangingStrongFactor;

	protected UISprite mQuestSprite;

	protected UECounter checkCnt;

	protected bool mLaterLoadSkin;

	public UENPCMan NPCMan { get; private set; }

	public UENPCFSM FSM { get; private set; }

	public long NID { get; set; }

	public uint TID { get; set; }

	public uint SourceTID { get; set; }

	public int MapIndex { get; set; }

	public bool KnockBack { get; set; }

	public int Level { get; set; }

	public int CurHP { get; set; }

	public int CurMP { get; set; }

	public int MaxHP { get; set; }

	public int MaxMP { get; set; }

	public int CurBP { get; set; }

	public int MaxBP { get; set; }

	public ulong States { get; set; }

	public bool Aggreessive { get; set; }

	public long AttackTargetID { get; set; }

	public long CurSkillTargetID { get; set; }

	public MONSTER_CONFIG MonDataConf { get; set; }

	public bool VisualBan { get; set; }

	public bool Combatted { get; set; }

	public string Name { get; set; }

	public string NamePrefix { get; set; }

	public string NamePostfix { get; set; }

	public uint CampMask { get; set; }

	public bool Fighting { get; set; }

	public bool ResReady { get; protected set; }

	public UEActorEntity NPCEntity { get; set; }

	public UEActorEntity ChangedEntity { get; set; }

	public List<byte> BuffVisualStates { get; set; }

	public Dictionary<int, BuffVisualGFX> buffVisualDic { get; set; }

	public ushort MoveFlags { get; set; }

	public UEDemoPlayer demoPlayer { get; set; }

	public float playerScale { get; set; }

	public long MasterID { get; set; }

	public long TeamMasterID { get; set; }

	public long LeagueMasterID { get; set; }

	public uint SummonPackTID { get; set; }

	public bool SkipBornAct { get; set; }

	public UENPC(UENPCMan manager)
	{
		NPCMan = manager;
		mMoveCD = new ObjectMoveCD();
		FSM = new UENPCFSM(this);
		MapIndex = -1;
		mCntDisappear = new UECounter();
		mCntDisappear.period = 2000u;
		buffVisualDic = new Dictionary<int, BuffVisualGFX>();
		BuffVisualStates = new List<byte>();
		mBuffInfo = new List<BuffInfo>();
		mIsBreak = false;
		mCntBossBreak = new UECounter();
		mCntBossBreak.pause = true;
		base.DieInSight = false;
		VisualBan = true;
		mStrongFactor = 1f;
		mStartStrongFactor = 1f;
		mEndStrongFactor = 1f;
		mCntStrongFactor = new UECounter();
		mCntStrongFactor.period = 2000u;
		mCntStrongFactor.Reset();
		checkCnt = new UECounter();
		checkCnt.period = 500u;
		checkCnt.Reset();
		mCntFadeIn = new UECounter();
	}

	public bool DoHaveState(ulong objState)
	{
		return (States & objState) != 0;
	}

	public override bool IsDead()
	{
		return DoHaveState(1uL);
	}

	public bool IsMonster()
	{
		return base.ClassID == OBJECT_CLASS.OCID_MONSTERNPC;
	}

	public bool IsSevNPC()
	{
		return base.ClassID == OBJECT_CLASS.OCID_SERVNPC;
	}

	public bool IsPlayerShadow()
	{
		return MonDataConf != null && MonDataConf.is_player_shadow != 0;
	}

	public virtual bool Init(InfoNPC info)
	{
		NID = info.nid;
		TID = info.tid;
		SourceTID = info.sourceTid;
		States = info.state;
		SetServerPos(info.pos);
		mIDPlayer = info.portrait_roleId;
		Aggreessive = info.isAggressive;
		mStrongFactor = info.strong_factor;
		SetDestStrongFactor(mStrongFactor, 0u);
		Fighting = info.incombat > 0;
		CampMask = info.faction;
		MasterID = info.idSummonedMaster;
		TeamMasterID = info.idSummonedTeam;
		LeagueMasterID = info.idSummonedLeague;
		SummonPackTID = info.tidSummonPack;
		Name = info.name;
		if (Name == null || Name.Length <= 0)
		{
			Name = "Unknown";
		}
		base.UseGroundNormal = false;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			base.DistToHost = UEMathUtil.Magnitude(GetServerPos() - hostPlayer.GetPos());
			base.DistToHostH = UEMathUtil.MagnitudeH(GetServerPos() - hostPlayer.GetPos());
		}
		FSM = new UENPCFSM(this);
		if (IsDead())
		{
			base.DieInSight = false;
			FSM.ChangeCurState(STATE_ID.STATE_DEAD, EVENT_ID.EVENT_DEAD);
		}
		else if ((info.state & 0x8000000000L) == 0)
		{
			FSM.Param.Stand.revive = false;
			FSM.OnEvent(EVENT_ID.EVENT_STAND);
		}
		SetPos(info.pos);
		SetDir(UEMathUtil.DecompressDirH(info.dir));
		CalculateDist();
		return true;
	}

	public void LoadNPCModel(string name, LOADPRIORITY priority = LOADPRIORITY.HIGH, bool withskin = false)
	{
		if (IsPlayerShadow() && mIDPlayer > 0)
		{
			QueryPlayerShadowInfo();
			return;
		}
		if (NPCEntity == null)
		{
			NPCEntity = UEEngineRoot.Scene.AddActor(name);
		}
		NPCEntity.Priority = priority;
		NPCEntity.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
		NPCEntity.OnLoadResource = OnNPCModelLoaded;
		base.LoadTime = Time.realtimeSinceStartup;
		if (!withskin)
		{
			NPCEntity.AddModelSkipFlag(UEMODEL_TYPE.SKIN);
			NPCEntity.AddModelSkipFlag(UEMODEL_TYPE.ATTACH);
			mLaterLoadSkin = true;
		}
		if (IsMonsterNPC())
		{
			if (IsBoss())
			{
				NPCEntity.EntityType = 4;
			}
			else
			{
				NPCEntity.EntityType = 5;
			}
		}
		else
		{
			NPCEntity.EntityType = 3;
		}
		NPCEntity.HasShadow = true;
		NPCEntity.UpdateHeadName = true;
		NPCEntity.Visible = false;
		NPCEntity.Load();
	}

	protected void OnDemoplayerModelLoaded(UEEntityMessageParam param)
	{
		if (demoPlayer == null || demoPlayer.PlayerEntity == null || param.LoadType != UEMODEL_TYPE.ENTITY)
		{
			return;
		}
		ResReady = param.IsAllLoaded;
		UEPerformance.GetInstance().AddLoadNpcTime(Name, Time.realtimeSinceStartup - base.LoadTime);
		if (MonDataConf != null)
		{
			if (!base.InfoChange && (!base.BornInSight || MonDataConf.fade_in_out != 0))
			{
				demoPlayer.PlayerEntity.Fade(2000u);
			}
			else
			{
				demoPlayer.PlayerEntity.Visible = true;
			}
		}
		FSM.OnModelLoaded();
		Transform modelTransform = demoPlayer.PlayerEntity.GetModelTransform("NAME");
		if (MonDataConf != null && MonDataConf.show_head_info == 1)
		{
			CreateTextMan(modelTransform);
		}
		if (IsMonster())
		{
			base.ObjTransform.gameObject.name = new StringBuilder("MONSTER_DEMO_" + Name + "_" + TID + "_" + NID).ToString();
		}
		else if (IsSevNPC())
		{
			base.ObjTransform.gameObject.name = "SEVNPC_" + Name + "_" + TID + "_" + NID;
		}
		if (DoHaveState(8uL))
		{
			SetSneak(true, 0u);
		}
		RefreshBuffVisual();
	}

	protected void OnNPCModelLoaded(UEEntityMessageParam param)
	{
		SetResReadyFlag(param.LoadType);
		if (NPCEntity == null || !IsResReady(UEMODEL_TYPE.ENTITY))
		{
			return;
		}
		if (NPCEntity.HasDefaultSkinInModel())
		{
			ResReady = IsResReady(UEMODEL_TYPE.SKIN);
		}
		else
		{
			ResReady = true;
		}
		NPCEntity.Parent = base.ObjTransform;
		UEPerformance.GetInstance().AddLoadNpcTime(Name, Time.realtimeSinceStartup - base.LoadTime);
		if (param.LoadType == UEMODEL_TYPE.ENTITY)
		{
			if (mStrongFactor > 0f)
			{
				NPCEntity.Scale = mStrongFactor * NPCEntity.Scale.x * Vector3.one;
			}
			if (MonDataConf != null)
			{
				if (MonDataConf != null && MonDataConf.is_transparent)
				{
					NPCEntity.SetLoadSkinAction(TransparentAlpha);
				}
				if (MonDataConf.fade_in_empty_time != 0)
				{
					NPCEntity.TransparentOneMinusAlpha(true, false, 0f);
					NPCEntity.Visible = false;
					mCntFadeIn.period = MonDataConf.fade_in_empty_time;
					mCntFadeIn.Reset();
					mCntFadeIn.IncCounter(1u);
				}
				else
				{
					DoFadeIn();
				}
			}
			Transform modelTransform = NPCEntity.GetModelTransform("NAME");
			CreateTextMan(modelTransform);
			if (IsMonster())
			{
				base.ObjTransform.gameObject.name = new StringBuilder("MONSTER_" + Name + "_" + TID + "_" + NID).ToString();
			}
			else if (IsSevNPC())
			{
				base.ObjTransform.gameObject.name = "SEVNPC_" + Name + "_" + TID + "_" + NID;
			}
			if (DoHaveState(8uL))
			{
				SetSneak(true, 0u);
			}
		}
		if (MonDataConf != null && ResReady && !IsServerNPC())
		{
			if (MonDataConf.rank == MONSTER_CONFIG.MonsterRank.SILVER)
			{
				NPCEntity.MonsterRankChange(true);
			}
			else if (MonDataConf.rank == MONSTER_CONFIG.MonsterRank.GOLD)
			{
				NPCEntity.MonsterRankChange(false);
			}
		}
		RefreshBuffVisual();
		UpdateShowEntity();
		if (ResReady)
		{
			FSM.OnModelLoaded();
		}
		else if (base.BornInSight && IsResReady(UEMODEL_TYPE.ENTITY) && !base.Visible)
		{
			SkipBornAct = true;
		}
	}

	private void RefreshBuffVisual()
	{
		if (BuffVisualStates.Count > 0)
		{
			List<byte> newBuffVisualStates = new List<byte>(BuffVisualStates);
			SetNewBuffVisualStates(new List<byte>());
			SetNewBuffVisualStates(newBuffVisualStates);
		}
	}

	protected void OnChangedModelLoaded(UEEntityMessageParam param)
	{
	}

	public override void Release()
	{
		if (UEEngineRoot.Scene != null)
		{
			UEEngineRoot.Scene.DelEntity(NPCEntity);
			UEEngineRoot.Scene.DelEntity(ChangedEntity);
			NPCEntity = null;
			ChangedEntity = null;
		}
		ReleasePlayerShadowModel();
		base.Release();
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		CalculateDist();
		if (mLaterLoadSkin && NPCEntity != null && IsResReady(UEMODEL_TYPE.ENTITY) && (base.Visible || !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_SIMPLIFY_SKEME_1)))
		{
			NPCEntity.SetDefaultSkin();
			NPCEntity.SetDefaultAttacher();
			mLaterLoadSkin = false;
		}
		UpdateStrongFactor(deltime);
		FSM.Tick(deltime);
		if (mCntFadeIn.counter != 0 && mCntFadeIn.IncCounter(deltime))
		{
			DoFadeIn();
			mCntFadeIn.counter = 0u;
		}
		if (mCntDisappear.counter != 0)
		{
			mCntDisappear.IncCounter(deltime);
			if (mDisappearType == DISAPPEAR_TYPE.DISSORVE)
			{
				if (mCntDisappear.counter >= mCntTrigDissolve)
				{
					mDisappearType = DISAPPEAR_TYPE.NORMAL;
					UEActorEntity activeEntity = GetActiveEntity();
					if (activeEntity != null)
					{
						activeEntity.Dissolve(DissolveType.Diffuse, Color.red, 2000u);
					}
				}
			}
			else if (mDisappearType == DISAPPEAR_TYPE.FADEOUT && mCntDisappear.counter >= mCntTrigFadeOut)
			{
				mDisappearType = DISAPPEAR_TYPE.NORMAL;
				UEActorEntity activeEntity2 = GetActiveEntity();
				if (activeEntity2 != null)
				{
					uint fadetime = 2000u;
					if (MonDataConf != null)
					{
						fadetime = MonDataConf.fade_out_time;
					}
					activeEntity2.Fade(fadetime, false, false, true, MonDataConf.transparent_alpha);
				}
			}
		}
		TickBuff(deltime);
		if (!mCntBossBreak.pause)
		{
			mCntBossBreak.DecCounter(deltime);
		}
		if (IsPlayerShadow() && mIDPlayer > 0 && demoPlayer != null)
		{
			demoPlayer.Tick(deltime);
		}
	}

	protected override void UpdateShowEntity()
	{
		base.UpdateShowEntity();
		bool flag = true;
		if (ChangedEntity != null)
		{
			ChangedEntity.Visible = base.Visible;
			flag = false;
		}
		flag = flag && base.Visible;
		if (NPCEntity != null)
		{
			NPCEntity.Visible = flag;
		}
	}

	public void Killed(long idKiller, bool bDelay, bool bKnockBack)
	{
		KnockBack = bKnockBack;
		States |= 1uL;
		base.DieInSight = true;
		if (UEGlobal.GetHostPlayer().GetSelTarget() == NID)
		{
			UEGlobal.GetHostPlayer().UNSelectTarget();
		}
		if (!bDelay)
		{
			Disappear(DISAPPEAR_TYPE.DISSORVE);
		}
		if (FSM != null)
		{
			FSM.OnEvent(EVENT_ID.EVENT_DEAD);
		}
		CurHP = 0;
		base.UseGroundNormal = true;
		ClearBuffEffect();
	}

	public bool ShouldDisappear()
	{
		return mCntDisappear.IsFull();
	}

	public void Disappear(DISAPPEAR_TYPE distype)
	{
		mCntDisappear.Reset();
		mCntDisappear.period = 0u;
		if (MonDataConf != null)
		{
			mCntDisappear.period += MonDataConf.disappear_time;
		}
		mDisappearType = distype;
		if (mDisappearType == DISAPPEAR_TYPE.DISSORVE)
		{
			mCntTrigDissolve = mCntDisappear.period;
			mCntDisappear.period += 2000u;
		}
		else if (mDisappearType == DISAPPEAR_TYPE.FADEOUT)
		{
			mCntTrigFadeOut = mCntDisappear.period;
			uint num = 2000u;
			if (MonDataConf != null)
			{
				num = MonDataConf.fade_out_time;
			}
			mCntDisappear.period += num;
		}
		mCntDisappear.IncCounter(1u);
	}

	public UEGSS2CNPCInfo0 GenNPCInfo0()
	{
		UEGSS2CNPCInfo0 uEGSS2CNPCInfo = (UEGSS2CNPCInfo0)UEGSCmd.CreateS2CCmd(28);
		uEGSS2CNPCInfo.hp = CurHP;
		uEGSS2CNPCInfo.maxHp = MaxHP;
		uEGSS2CNPCInfo.mp = CurMP;
		uEGSS2CNPCInfo.maxMp = MaxMP;
		uEGSS2CNPCInfo.target = GetSelTarget();
		return uEGSS2CNPCInfo;
	}

	public void SetNPCInfo0(UEGSS2CNPCInfo0 info0)
	{
		if (info0 != null)
		{
			CurHP = info0.hp;
			MaxHP = info0.maxHp;
			CurMP = info0.mp;
			MaxMP = info0.maxMp;
			CurBP = info0.bp;
			MaxBP = info0.maxBp;
			SetSelTarget(info0.target);
		}
	}

	public Vector3 MoveStep(Vector3 dir, float speed, float time, bool tracegnd = true)
	{
		Vector3 vector = dir;
		if (speed < 0f)
		{
			vector = -dir;
			speed = 0f - speed;
		}
		mMoveCD.Pos = GetPos();
		mMoveCD.Dir = dir;
		mMoveCD.Velocity = speed;
		mMoveCD.TimeSec = time;
		mMoveCD.TraceGnd = tracegnd;
		UECollision.ObjectGroundMove(mMoveCD);
		Vector3 pos = mMoveCD.Pos;
		base.GroundNormal = mMoveCD.Normal;
		return pos;
	}

	public int On_GSCmd_OBJECT_MOVE(UEGSS2CObjectMove cmd)
	{
		if (!IsPlayerShadow())
		{
			LockFaceTo(0L, 0u);
		}
		if (cmd == null)
		{
			return 0;
		}
		Vector3 serverDir = UEMathUtil.DecompressDir(cmd.face_dir);
		SetServerPos(cmd.pos);
		SetServerDir(serverDir);
		MoveFlags = cmd.flags;
		FSM.Param.ServMove.DestPos = cmd.pos;
		FSM.Param.ServMove.DestDir = UEMathUtil.DecompressDirH(cmd.face_dir);
		FSM.Param.ServMove.TimeCnt = cmd.use_time;
		FSM.Param.ServMove.MoveSpeed = UEMathUtil.Fix8ToFloat(cmd.speed);
		FSM.OnEvent(EVENT_ID.EVENT_MOVE);
		return 0;
	}

	public override bool RayTrace(UERayTrace traceInfo)
	{
		bool result = false;
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity == null || activeEntity.ResStatus != ResStatus.OK)
		{
			return false;
		}
		float hitDist = 0f;
		if (activeEntity.IntersectRay(traceInfo, out hitDist) && hitDist < traceInfo.traceRt.hitDist)
		{
			traceInfo.traceRt.objectID = NID;
			traceInfo.traceRt.hitEntity = 4u;
			traceInfo.traceRt.hitDist = hitDist;
			result = true;
		}
		return result;
	}

	public override bool IsInViewFrustum()
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity == null)
		{
			return false;
		}
		UECamera uECamera = UEEngineRoot.UECamera;
		if (uECamera == null)
		{
			return false;
		}
		return uECamera.IsAABBVisible(activeEntity.GetAABBInWorld());
	}

	public void OnCmdSkillMoveNotify(UEGSS2CSkillMoveNotify cmd)
	{
		SetServerPos(cmd.pos);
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
		FSM.skillVisual.PlayMoveParam(moveParam);
	}

	public void PlayAction(NPC_ACTION act, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		if (ChangedEntity != null && ChangedEntity.IsLoaded())
		{
			string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(act);
			if (!string.IsNullOrEmpty(nPCActionName))
			{
				if (!restart && ChangedEntity.IsActionPlaying(nPCActionName))
				{
					ChangedEntity.ResetActionAnimSpeed(nPCActionName, speedratio);
					return;
				}
				UEActionParam param = new UEActionParam(nPCActionName);
				param.playTime = 0;
				param.restart = restart;
				param.clipTime = clipsec;
				param.playSpeed = speedratio;
				UEObjectUtil.EntityPlayQueueAction(ChangedEntity, param, queue);
			}
			return;
		}
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity == null || !activeEntity.IsLoaded())
		{
			return;
		}
		string text = null;
		if (IsPlayerShadow())
		{
			PLAYER_ACTION nPCToPlayerAction = UEGlobal.GetActionNames().GetNPCToPlayerAction(act);
			text = UEGlobal.GetActionNames().GetPlayerNormalActName(nPCToPlayerAction);
		}
		else
		{
			text = UEGlobal.GetActionNames().GetNPCActionName(act);
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (!restart && activeEntity.IsActionPlaying(text))
			{
				activeEntity.ResetActionAnimSpeed(text, speedratio);
				return;
			}
			UEActionParam param2 = new UEActionParam(text);
			param2.playTime = 0;
			param2.restart = restart;
			param2.clipTime = clipsec;
			param2.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(activeEntity, param2, queue);
		}
	}

	public override void PlaySkillAction(string actname, bool restart = false, int time = 0, SkillATTParam att = null)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			UEActionParam param = new UEActionParam(actname);
			param.playTime = time;
			param.restart = restart;
			param.targetentityid = ((att == null) ? 0 : att.GetTargetID());
			param.targetPos = ((att == null) ? Vector3.zero : att.targetPos);
			param.shakecamera = true;
			param.effectlv = GetEffectLvl();
			param.showeffect = CanShowSkillEffect();
			param.hidehiteffect = !CanShowHitEffect();
			activeEntity.PlayAction(param);
		}
	}

	private EffectLV GetEffectLvl()
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return EffectLV.LESS;
		}
		if (IsBoss() || IsPlayerShadow())
		{
			switch (config.SysSet.GeneralLevel)
			{
			case 0:
				return EffectLV.LESS;
			case 1:
			case 2:
				return EffectLV.NORMAL;
			default:
				return EffectLV.LESS;
			}
		}
		return EffectLV.LESS;
	}

	private bool CanShowHitEffect()
	{
		if (!base.Visible)
		{
			return false;
		}
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return false;
		}
		if (config.SysSet.FastMode)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayerID() != GetSelTarget() && config.SysSet.GeneralLevel < 2)
		{
			return false;
		}
		return true;
	}

	private bool CanShowSkillEffect()
	{
		if (!base.Visible)
		{
			return false;
		}
		if (!IsPlayerShadow())
		{
			return (!UEGlobal.IsLowLevelDevice() || IsBoss()) ? true : false;
		}
		return true;
	}

	public override void StopLayerAction(UEACTIONLAYER layer)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.StopChannelAction(layer);
		}
	}

	public override void StopAllLayerAction()
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.StopAllChannelAction();
		}
	}

	public override void StopActionExceptDeath()
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.StopChannelExceptDeath();
		}
	}

	public void StopActionByName(string actName)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.StopActionByName(actName);
		}
	}

	public void OnCmd_ObjectBeAttacked(UEGSS2CObjBeAttacked cmd)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.ShakeEntity();
		}
		CurHP -= cmd.damage;
		if (CurHP < 0)
		{
			CurHP = 0;
		}
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (UENetDef.IsSubObjID(cmd.attacker))
		{
			UESubObj subObj = UEGlobal.GetSubObj(cmd.attacker);
			if (subObj != null && subObj.ObjInfo.ownerID == hostPlayerID)
			{
				UEObjectUtil.ShowDamageInfo(cmd.attacker, NID, cmd.damage, cmd.flags);
				if (UEGlobal.GetHostInteratorMan() != null)
				{
					UEGlobal.GetHostInteratorMan().AddInterator(NID, INTERACT_TYPE.HOST_ATTACK);
				}
			}
		}
		else if (UENetDef.IsNPCID(cmd.attacker))
		{
			UENPC nPC = UEGlobal.GetNPC(cmd.attacker);
			if (nPC != null && nPC.MasterID == hostPlayerID)
			{
				UEObjectUtil.ShowDamageInfo(cmd.attacker, NID, cmd.damage, cmd.flags);
			}
		}
		else if (hostPlayerID == cmd.attacker)
		{
			UEObjectUtil.ShowDamageInfo(cmd.attacker, NID, cmd.damage, cmd.flags);
			if (UEGlobal.GetHostInteratorMan() != null)
			{
				UEGlobal.GetHostInteratorMan().AddInterator(NID, INTERACT_TYPE.HOST_ATTACK);
			}
		}
		UESkill uESkill = UESkill.CreateSkill(cmd.skill);
		if (uESkill != null)
		{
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
				UENPC nPC2 = UEGlobal.GetNPC(cmd.attacker);
				if (nPC2 != null)
				{
					nPC2.PlayAtt(uESkill.GetVictimActName(), activeEntity);
				}
			}
			else if (UENetDef.IsSubObjID(cmd.attacker))
			{
				UESubObj subObj2 = UEGlobal.GetSubObj(cmd.attacker);
				if (subObj2 != null)
				{
					subObj2.PlayAtt(uESkill.GetVictimActName(), activeEntity);
				}
			}
		}
		if (cmd.attacker == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.InQTEState)
			{
				hostPlayer.QTEMan.ShowSkillDamageInQTE(cmd.skill, cmd.damage);
			}
		}
	}

	public void OnCmd_ObjectPerformSkill(UEGSS2CObjPerformSkill cmd)
	{
		if (cmd == null || IsDead())
		{
			return;
		}
		SetSelTarget(cmd.target);
		UESkill uESkill = UESkill.CreateSkill(cmd.skill);
		if (uESkill == null)
		{
			return;
		}
		SkillExpTypes.SKILL_PROCESS processByIndex = uESkill.GetProcessByIndex(cmd.stage);
		if (processByIndex == null)
		{
			return;
		}
		uESkill.SetParam(cmd.actParam);
		uESkill.SetCurrProcessIndex(cmd.stage);
		Vector3 pvCastPos = UEGlobal.INVALID_POS;
		if (cmd.has_performpos != 0)
		{
			pvCastPos = cmd.perform_pos;
		}
		Vector3 pvMovePos = UEGlobal.INVALID_POS;
		if (cmd.self_pos_change != 0)
		{
			pvMovePos = cmd.self_pos;
		}
		if (UEGlobal.GetHostPlayer().GetSelTarget() == NID && HeadDlgMan != null)
		{
			SkillExpTypes.SKILL_ESSENCE essence = uESkill.GetEssence();
			DlgTarget curTargetUI = UEGlobal.GetCurTargetUI();
			if (uESkill.GetEssence().time_display_type == 1 && cmd.stage == 0)
			{
				UEHeadDlgSkill uEHeadDlgSkill = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Skill) as UEHeadDlgSkill;
				uEHeadDlgSkill.Init(true, (float)essence.pray_time / 1000f, 0f);
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Skill, true);
				if (curTargetUI != null && curTargetUI.IsShow())
				{
					curTargetUI.ShowSkillProgress(true, (float)essence.pray_time / 1000f, 0f, UEGlobal.GetDataMan().GetSkillTextByID(essence.display_name));
				}
			}
			else if (uESkill.GetEssence().time_display_type == 2 && cmd.stage == 0)
			{
				UEHeadDlgSkill uEHeadDlgSkill = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Skill) as UEHeadDlgSkill;
				uEHeadDlgSkill.Init(false, (float)essence.pray_time / 1000f, 0f);
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Skill, true);
				if (curTargetUI != null && curTargetUI.IsShow())
				{
					curTargetUI.ShowSkillProgress(false, (float)essence.pray_time / 1000f, 0f, UEGlobal.GetDataMan().GetSkillTextByID(essence.display_name));
				}
			}
		}
		PERFORM_PARAM pERFORM_PARAM = new PERFORM_PARAM();
		pERFORM_PARAM.skill = uESkill;
		pERFORM_PARAM.iSklLvl = cmd.level;
		pERFORM_PARAM.nPerform = cmd.stage;
		pERFORM_PARAM.nPerfCycleCount = cmd.cycle_count;
		pERFORM_PARAM.iPerfTime = cmd.perform_time;
		pERFORM_PARAM.wChargeTime = cmd.charge_time;
		pERFORM_PARAM.wChargeMax = cmd.charge_time_max;
		pERFORM_PARAM.target = cmd.target;
		DoPerformStateTrans(pERFORM_PARAM, pERFORM_PARAM.target, pvCastPos, pvMovePos);
	}

	private bool DoPerformStateTrans(PERFORM_PARAM param, long idTarget, Vector3 pvCastPos, Vector3 pvMovePos)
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
			PlaySkillAction(param.skill.GetActName(), true, param.skill.GetActTime(), att);
		}
		else
		{
			EventParamPerform perform = FSM.Param.Perform;
			perform.SetParam(idTarget, pvCastPos, param.iSklLvl, param.nPerform, param.iPerfTime, param.wChargeTime, param.wChargeMax, param.nPerfCycleCount, pvMovePos, param.skill);
			if (perform == null)
			{
				return false;
			}
			SetDestPos(GetServerPos());
			FSM.skillVisual.ShowSkillVisual(perform);
			FSM.OnEvent(EVENT_ID.EVENT_PERFORM);
		}
		return true;
	}

	public void OnCmd_InterruptSkill(UEGSS2CInterruptSkill cmd)
	{
		FSM.OnEvent(EVENT_ID.EVENT_INTERRUPT_SKILL);
		if (UEGlobal.GetHostPlayer().GetSelTarget() == NID && HeadDlgMan != null)
		{
			UEHeadDlgSkill uEHeadDlgSkill = HeadDlgMan.TryGet3DTextInstance(UEHeadDlgMan.HeadDlgType.Skill) as UEHeadDlgSkill;
			if (uEHeadDlgSkill != null)
			{
				uEHeadDlgSkill.Interrput();
			}
			DlgTarget curTargetUI = UEGlobal.GetCurTargetUI();
			if (curTargetUI != null)
			{
				curTargetUI.InterruptSkill();
			}
		}
	}

	public void SetNewBuffVisualStates(List<byte> newState)
	{
		if (newState == null)
		{
			return;
		}
		if (ResReady)
		{
			for (int i = 0; i < newState.Count; i++)
			{
				if (!BuffVisualStates.Contains(newState[i]))
				{
					UEBuffVisual buffVisualById = UEBuffVisualConfig.GetBuffVisualById(newState[i]);
					if (buffVisualById != null)
					{
						HandleBuffVisualChange(buffVisualById, true);
					}
				}
			}
			for (int j = 0; j < BuffVisualStates.Count; j++)
			{
				if (!newState.Contains(BuffVisualStates[j]))
				{
					UEBuffVisual buffVisualById2 = UEBuffVisualConfig.GetBuffVisualById(BuffVisualStates[j]);
					if (buffVisualById2 != null)
					{
						HandleBuffVisualChange(buffVisualById2, false);
					}
				}
			}
			UEObjectUtil.SetMatEffect(newState, this);
		}
		BuffVisualStates = newState;
	}

	private void HandleBuffVisualChange(UEBuffVisual buffVisual, bool isAdd)
	{
		if (buffVisual == null)
		{
			return;
		}
		if (isAdd)
		{
			UEActorEntity activeEntity = GetActiveEntity();
			if (activeEntity == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(buffVisual.effectName))
			{
				EffectParam effectParam = new EffectParam();
				effectParam.Name = buffVisual.effectName;
				effectParam.BindPoint = buffVisual.bindPoint;
				effectParam.FollowBindPoint = buffVisual.isFollow;
				long gfxID = UEGlobal.AddEntityEffect(activeEntity, effectParam);
				BuffVisualGFX value = null;
				if (buffVisualDic.TryGetValue(buffVisual.id, out value))
				{
					if (value.entity != null)
					{
						value.entity.RemoveEffect(value.gfxID);
					}
					if (!string.IsNullOrEmpty(buffVisual.actName) && value.entity != null)
					{
						value.entity.StopActionByName(buffVisual.actName);
					}
					buffVisualDic.Remove(buffVisual.id);
				}
				BuffVisualGFX buffVisualGFX = new BuffVisualGFX();
				buffVisualGFX.entity = activeEntity;
				buffVisualGFX.gfxID = gfxID;
				buffVisualDic.Add(buffVisual.id, buffVisualGFX);
			}
			if (!string.IsNullOrEmpty(buffVisual.actName))
			{
				PlaySkillAction(buffVisual.actName, true, buffVisual.actDuration);
				if (!buffVisualDic.ContainsKey(buffVisual.id))
				{
					BuffVisualGFX buffVisualGFX2 = new BuffVisualGFX();
					buffVisualGFX2.entity = activeEntity;
					buffVisualGFX2.gfxID = 0L;
					buffVisualDic.Add(buffVisual.id, buffVisualGFX2);
				}
			}
			if (buffVisual.setScale != 1f)
			{
				SetDestObjScale(buffVisual.setScale, 500u);
			}
			return;
		}
		BuffVisualGFX value2 = null;
		if (buffVisualDic.TryGetValue(buffVisual.id, out value2))
		{
			if (value2.entity != null)
			{
				value2.entity.RemoveEffect(value2.gfxID);
			}
			if (!string.IsNullOrEmpty(buffVisual.actName) && value2.entity != null)
			{
				value2.entity.StopActionByName(buffVisual.actName);
			}
			buffVisualDic.Remove(buffVisual.id);
		}
		if (buffVisual.setScale != 1f)
		{
			SetDestObjScale(1f, 500u);
		}
	}

	public override void OnSelected()
	{
		if (!(HeadDlgMan == null) && IsMonster())
		{
			UEHeadDlgHp uEHeadDlgHp = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Hp) as UEHeadDlgHp;
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Hp, true);
			uEHeadDlgHp.SetSelect(true);
		}
	}

	public override void OnUnSelected()
	{
		if (!(HeadDlgMan == null) && IsMonster())
		{
			UEHeadDlgHp uEHeadDlgHp = HeadDlgMan.TryGet3DTextInstance(UEHeadDlgMan.HeadDlgType.Hp) as UEHeadDlgHp;
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Hp, false);
			if (uEHeadDlgHp != null)
			{
				uEHeadDlgHp.SetSelect(false);
			}
		}
	}

	public void Damaged(long idFrom, int nDamage, UENetDef.GP_DAMAGE_FLAG flags)
	{
		UEBubbleDecalList.BUBBLE_TYPE bUBBLE_TYPE = UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN;
		if (flags == UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_SKILL_DAMAGE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_CRIT) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_CRITICAL_STRIKE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_MISS) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_HITMISSED;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_IMMUNE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_IMMUNE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_INVINCIBLE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_INVINCIBLE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_PIERCE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_PIERCE;
		}
		AddBubbleText(bUBBLE_TYPE, nDamage.ToString(), idFrom);
	}

	public void AddBubbleText(UEBubbleDecalList.BUBBLE_TYPE bubbleType, string content, long idFrom = -1L, int debuff = -1)
	{
		Vector3 pos = GetPos();
		UEActorEntity activeEntity = GetActiveEntity();
		if (idFrom < 0)
		{
			if (activeEntity != null)
			{
				Transform modelTransform = activeEntity.GetModelTransform("NAME");
				if (modelTransform != null)
				{
					pos = modelTransform.position;
				}
			}
		}
		else
		{
			UEObject obj = UEGlobal.GetObj(idFrom);
			if (obj != null)
			{
				Transform transform = ((activeEntity == null) ? null : activeEntity.GetNearestBJHangPoint(obj.GetPos()));
				pos = ((!(transform != null)) ? GetPos() : transform.position);
			}
		}
		UEBubbleDecalList.BubbleArg bubbleArg = new UEBubbleDecalList.BubbleArg();
		bubbleArg._type = bubbleType;
		bubbleArg._content = content;
		bubbleArg._col = Color.white;
		bubbleArg._pos = pos;
		bubbleArg._scale = 0.5f;
		bubbleArg._idFrom = idFrom;
		bubbleArg.debuff = debuff;
		UEBubbleDecalMan.GetInstance().ShowBubbleDecal(bubbleArg);
	}

	public override bool CanSelect()
	{
		if (MonDataConf == null)
		{
			return false;
		}
		return MonDataConf.can_selected != 0 && !DoHaveState(2251799813685248uL) && !DoHaveState(17179869184uL);
	}

	public bool CanBeAttacked()
	{
		return MonDataConf != null && MonDataConf.can_be_attack != 0 && !DoHaveState(2251799813685248uL);
	}

	public virtual bool CanSelectByTab()
	{
		if (!CanSelect())
		{
			return false;
		}
		if (IsHide())
		{
			return false;
		}
		if (!VisualBan)
		{
			return false;
		}
		return true;
	}

	public override bool IsDying()
	{
		return DoHaveState(4294967296uL);
	}

	public override UEActorEntity GetActiveEntity(bool noride = false)
	{
		if (IsPlayerShadow() && mIDPlayer > 0)
		{
			if (demoPlayer != null)
			{
				return demoPlayer.PlayerEntity;
			}
			return null;
		}
		return NPCEntity;
	}

	public void OnNPCInfoChange(NPCInfoChange2 info)
	{
		NID = info.nid;
		States = info.state;
		bool fighting = Fighting;
		Fighting = info.incombat != 0;
		if (!Fighting)
		{
			SetSelTarget(0L);
		}
		if (fighting != Fighting)
		{
			if (Fighting)
			{
				PlayAction(NPC_ACTION.ACT_BEGIN_FIGHT);
			}
			UENPCStateStand curStateAs_Stand = FSM.GetCurStateAs_Stand();
			if (curStateAs_Stand != null)
			{
				curStateAs_Stand.OnFighingStateChanged();
			}
		}
		if (mIDPlayer != info.portrait_roleId)
		{
			mIDPlayer = info.portrait_roleId;
			QueryPlayerShadowInfo();
		}
	}

	public int PlayAtt(string attPath, UEEntity target)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity == null || target == null || string.IsNullOrEmpty(attPath))
		{
			return -1;
		}
		UEActionParam param = new UEActionParam(attPath);
		param.playTime = 0;
		param.restart = true;
		param.targetentityid = target.ID;
		param.shakecamera = false;
		param.effectlv = GetEffectLvl();
		param.showeffect = CanShowSkillEffect();
		param.hidehiteffect = !CanShowHitEffect();
		return activeEntity.PlayAttackActionByName(param);
	}

	public bool IsBoss()
	{
		return MonDataConf.boss_type != 0;
	}

	private void TickBuff(uint deltime)
	{
		for (int i = 0; i < mBuffInfo.Count; i++)
		{
			BuffInfo buffInfo = mBuffInfo[i];
			if (buffInfo.buffCounter != null && !buffInfo.buffCounter.pause)
			{
				buffInfo.buffCounter.DecCounter(deltime);
			}
		}
	}

	public void ClearBuffEffect()
	{
		SetNewBuffVisualStates(new List<byte>());
		for (int i = 0; i < mBuffInfo.Count; i++)
		{
			BuffInfo buffInfo = mBuffInfo[i];
			UEEngineRoot.UEAttackActionMan.RemoveAttackAction(buffInfo.playedAttID);
		}
		mBuffInfo.Clear();
	}

	public void SetBuff(UEGSS2CObjectBuffNotify cmd)
	{
		bool flag = false;
		List<BuffInfo> list = new List<BuffInfo>();
		UEActorEntity activeEntity = GetActiveEntity();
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
				buffInfo.buffCounter = new UECounter();
				buffInfo.buffCounter.period = (uint)(buffInfo.persistTime * 1000);
				buffInfo.buffCounter.Reset(true);
				buffInfo.buffCounter.pause = false;
			}
			flag = false;
			bool isNew = true;
			for (int j = 0; j < mBuffInfo.Count; j++)
			{
				if (mBuffInfo[j].id == buff_T.buff)
				{
					isNew = false;
				}
				if (mBuffInfo[j].id == buff_T.buff && mBuffInfo[j].endTime == buff_T.buffEndTime)
				{
					flag = true;
					break;
				}
			}
			buffInfo.IsNew = isNew;
			SkillExpTypes.SKILL_BUFF buffById = UEBuff.GetBuffById(buffInfo.id);
			if (buffById != null)
			{
				buffInfo.icon_id = buffById.icon;
				buffInfo.BuffType = (BuffInfo.BUFF_TYPE)buffById.debuff;
				buffInfo.Desc = UEBuff.GetBuffDesById(buffInfo.id);
				if (!flag)
				{
					string attName = buffById.GetAttName();
					if (!string.IsNullOrEmpty(attName))
					{
						if (UENetDef.IsPlayerID(buff_T.sender))
						{
							UEPlayer player = UEGlobal.GetPlayerMan().GetPlayer(buff_T.sender);
							if (player != null)
							{
								buffInfo.playedAttID = player.PlayAtt(attName, activeEntity);
							}
						}
						else if (UENetDef.IsNPCID(buff_T.sender))
						{
							UENPC nPC = UEGlobal.GetNPC(buff_T.sender);
							if (nPC != null)
							{
								buffInfo.playedAttID = nPC.PlayAtt(attName, activeEntity);
							}
						}
					}
				}
			}
			list.Add(buffInfo);
		}
		for (int k = 0; k < mBuffInfo.Count; k++)
		{
			BuffInfo buffInfo2 = mBuffInfo[k];
			bool flag2 = true;
			for (int l = 0; l < list.Count; l++)
			{
				if (buffInfo2.id == list[l].id && buffInfo2.endTime == list[l].endTime)
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				UEEngineRoot.UEAttackActionMan.RemoveAttackAction(buffInfo2.playedAttID);
			}
		}
		DlgElsePlayerBuff dialog = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();
		if (dialog != null && UEGlobal.GetHostPlayer().GetSelTarget() == NID)
		{
			dialog.SetBuffInfo(list);
		}
		mBuffInfo = list;
	}

	public void OnBuffTakeEffect(ushort buffId)
	{
		string buffTakeEffectDesById = UEBuff.GetBuffTakeEffectDesById(buffId);
		SkillExpTypes.SKILL_BUFF buffById = UEBuff.GetBuffById(buffId);
		if (!string.IsNullOrEmpty(buffTakeEffectDesById) && buffById != null)
		{
			AddBubbleText(UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_BUFF, buffTakeEffectDesById, -1L, buffById.debuff);
		}
	}

	public void OnFightBubbleNotify(UENetDef.GP_DAMAGE_FLAG flags)
	{
		UEBubbleDecalList.BUBBLE_TYPE bUBBLE_TYPE = UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN;
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_IMMUNE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_IMMUNE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_INVINCIBLE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_INVINCIBLE;
			UEActorEntity activeEntity = GetActiveEntity();
			if (activeEntity != null)
			{
				activeEntity.Invincible();
			}
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_MISS) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_HITMISSED;
		}
		AddBubbleText(bUBBLE_TYPE, string.Empty, -1L);
	}

	public void SetBossBreak(UEGSS2CBossBreakNotify cmd)
	{
		mIsBreak = cmd.isEnter;
		CurBP = cmd.bp;
		if (mIsBreak)
		{
			mCntBossBreak.period = (uint)(cmd.dur_sec * 1000);
			mCntBossBreak.pause = false;
		}
		else
		{
			mCntBossBreak.pause = true;
		}
	}

	public override void GetHDirToSelTarget(ref Vector3 dir)
	{
		UEObject uEObject = UEGlobal.GetObject(GetSelTarget());
		if (uEObject != null)
		{
			Vector3 vector = uEObject.GetPos() - GetPos();
			vector.y = 0f;
			dir = vector;
		}
	}

	protected override void OnObjScaleChanged()
	{
		base.OnObjScaleChanged();
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.Scale = GetObjScale() * mStrongFactor * Vector3.one;
		}
	}

	public string GetShowName()
	{
		string result = Name;
		if (SummonPackTID != 0)
		{
			DATA_TYPE dt;
			SUMMON_MONSTER_NPC_PACK_CONFIG sUMMON_MONSTER_NPC_PACK_CONFIG = UEGlobal.GetDataMan().GetData(SummonPackTID, ID_SPACE.ID_SPACE_CONFIG, out dt) as SUMMON_MONSTER_NPC_PACK_CONFIG;
			if (sUMMON_MONSTER_NPC_PACK_CONFIG != null && sUMMON_MONSTER_NPC_PACK_CONFIG.is_show_master_name != 0)
			{
				if (MasterID > 0)
				{
					result = ((TeamMasterID <= 0) ? string.Format(UEGlobal.GetString("WHOS_WHOM"), UEGlobal.GetPlayerName(MasterID, false), Name) : string.Format(UEGlobal.GetString("WHOS_TEAMS_WHOM"), UEGlobal.GetPlayerName(MasterID, false), Name));
				}
				if (LeagueMasterID > 0 && UEGlobal.GetLeagueMan() != null)
				{
					result = string.Format(UEGlobal.GetString("WHOS_LEAGUE_WHOM"), UEGlobal.GetLeagueMan().GetLeagueName(LeagueMasterID), Name);
				}
			}
		}
		return result;
	}

	protected override void TickPateText()
	{
		base.TickPateText();
		if (!(HeadDlgMan != null))
		{
			return;
		}
		HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Postfix, NamePostfix);
		HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Name, GetShowName());
		HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Name, !string.IsNullOrEmpty(Name));
		HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Prefix, NamePrefix);
		HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Prefix, !string.IsNullOrEmpty(NamePrefix));
		if (UEGlobal.GetConfig().DebugSet.showID)
		{
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.ID, "ID:" + NID + ", tid:" + TID);
		}
		if (UEGlobal.GetConfig().DebugSet.showState)
		{
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.State, FSM.curState.idState.ToString());
		}
		if (checkCnt == null || !checkCnt.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			return;
		}
		checkCnt.Reset();
		if (!IsMonster() || MonDataConf == null)
		{
			return;
		}
		bool flag = false;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			flag = hostTaskMan.IsTaskMonster(MonDataConf.id);
		}
		if (flag)
		{
			if (mQuestSprite == null)
			{
				mQuestSprite = AddHeadSP("head3d_taskmonster_ico");
			}
		}
		else if (mQuestSprite != null)
		{
			DeleteHeadSp(mQuestSprite);
			mQuestSprite = null;
		}
	}

	protected override void UpdatePateName()
	{
		base.UpdatePateName();
		if (HeadDlgMan != null && HeadDlgMan.gameObject.activeInHierarchy)
		{
			HeadDlgMan.SetColor(UEHeadDlgMan.HeadDlgType.Name, GetNameColor());
		}
	}

	public void SetDestStrongFactor(float factor, uint timecnt)
	{
		if (timecnt == 0)
		{
			if (mStrongFactor != factor)
			{
				mStrongFactor = factor;
				OnObjScaleChanged();
			}
			mChangingStrongFactor = false;
		}
		else
		{
			mStartStrongFactor = mStrongFactor;
			mEndStrongFactor = factor;
			mCntStrongFactor.period = timecnt;
			mCntStrongFactor.Reset();
			mChangingStrongFactor = true;
		}
	}

	protected void UpdateStrongFactor(uint deltime)
	{
		if (mChangingStrongFactor)
		{
			mCntStrongFactor.IncCounter(deltime);
			if (!mCntStrongFactor.IsFull())
			{
				float num = (float)mCntStrongFactor.counter / (float)mCntStrongFactor.period;
				mStrongFactor = mStartStrongFactor + (mEndStrongFactor - mStartStrongFactor) * num;
			}
			else
			{
				mStrongFactor = mEndStrongFactor;
				mChangingStrongFactor = false;
			}
			OnObjScaleChanged();
		}
	}

	public void PlayStandAction(bool playBornAct = false)
	{
		bool queue = false;
		if (playBornAct)
		{
			SkillATTParam att = new SkillATTParam(GetActiveEntity(), GetPos());
			PlaySkillAction(UEGlobal.GetActionNames().GetNPCActionName(NPC_ACTION.ACT_BORN), false, 0, att);
			queue = true;
		}
		NPC_ACTION act = (Fighting ? NPC_ACTION.ACT_FIGHT_STAND : NPC_ACTION.ACT_STAND);
		PlayAction(act, queue);
	}

	public void PlayMoveAction(Vector3 movedir, float playspd)
	{
		NPC_ACTION act = NPC_ACTION.ACT_RUN;
		if (Fighting)
		{
			if (base.LockingFace)
			{
				float num = Vector3.Angle(GetDir(), movedir);
				act = ((num < 30f) ? NPC_ACTION.ACT_FIGHT_RUN_F : ((num > 150f) ? NPC_ACTION.ACT_FIGHT_RUN_B : ((!(Vector3.Dot(GetRight(), movedir) > 0f)) ? NPC_ACTION.ACT_FIGHT_RUN_L : NPC_ACTION.ACT_FIGHT_RUN_R)));
			}
			else
			{
				act = NPC_ACTION.ACT_FIGHT_RUN_F;
			}
		}
		PlayAction(act, false, false, 0f, playspd);
	}

	public override void SetGrayEffect(bool flag)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.ChangeToGray(flag);
		}
	}

	public void OnGSCmdStopSkill(UEGSS2CStopSkill cmd)
	{
		FSM.skillVisual.StopSkill(true);
		if (UEGlobal.GetHostPlayer().GetSelTarget() == NID && HeadDlgMan != null)
		{
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Skill, false);
			DlgTarget curTargetUI = UEGlobal.GetCurTargetUI();
			if (curTargetUI != null)
			{
				curTargetUI.HideSkillProgress();
			}
		}
	}

	public bool IsTaskNpc()
	{
		return mQuestSprite != null;
	}

	public void PlaySpinningAct()
	{
		if (IsPlayerShadow())
		{
			return;
		}
		SpinningDir spinningDir = SpinningDir.SPINNING_LEFT;
		float angleDiff = 0f;
		if (IsSpinning(ref spinningDir, ref angleDiff) && FSM.GetCurStateAs_Move() == null)
		{
			if (angleDiff >= 10f)
			{
				NPC_ACTION act = ((spinningDir != SpinningDir.SPINNING_LEFT) ? NPC_ACTION.ACT_SPINNING_RIGHT : NPC_ACTION.ACT_SPINNING_LEFT);
				PlayAction(act, false, false, 0f, Mathf.Max(1f, angleDiff / 90f));
			}
		}
		else
		{
			StopActionByName(UEGlobal.GetActionNames().GetNPCActionName(NPC_ACTION.ACT_SPINNING_LEFT));
			StopActionByName(UEGlobal.GetActionNames().GetNPCActionName(NPC_ACTION.ACT_SPINNING_RIGHT));
		}
	}

	public List<BuffInfo> GetBuffListCopy()
	{
		List<BuffInfo> list = new List<BuffInfo>();
		if (mBuffInfo != null)
		{
			for (int i = 0; i < mBuffInfo.Count; i++)
			{
				BuffInfo buffInfo = new BuffInfo();
				buffInfo.CopyBuffInfo(mBuffInfo[i]);
				list.Add(buffInfo);
			}
		}
		return list;
	}

	public void SetBuffInfo(List<BuffInfo> newBuffInfo)
	{
		if (newBuffInfo != null)
		{
			mBuffInfo = newBuffInfo;
		}
	}

	public int GetHpBarNum()
	{
		if (MonDataConf != null)
		{
			return (int)MonDataConf.show_extra_hp_bar;
		}
		return 0;
	}

	private void QueryPlayerShadowInfo()
	{
		if (IsPlayerShadow() && mIDPlayer > 0)
		{
			UEC2SCmd.CmdQueryPortraitInfo(NID);
		}
		else
		{
			ReleasePlayerShadowModel();
		}
	}

	private void ReleasePlayerShadowModel()
	{
		if (demoPlayer != null)
		{
			demoPlayer.Release();
			demoPlayer = null;
		}
	}

	public void SetPlayerShadowInfo(UEGSS2CPlayerPortraitInfo cmd)
	{
		if (IsPlayerShadow())
		{
			ReleasePlayerShadowModel();
			base.LoadTime = Time.realtimeSinceStartup;
			demoPlayer = new UEDemoPlayer(null);
			demoPlayer.ObjTransform.parent = base.ObjTransform;
			demoPlayer.ObjTransform.name = "DemoPlayer";
			demoPlayer.ObjTransform.localPosition = Vector3.zero;
			demoPlayer.ObjTransform.localScale = Vector3.one;
			demoPlayer.ObjTransform.localRotation = Quaternion.identity;
			DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
			demoPlayerInfo.profession = cmd.prof;
			demoPlayerInfo.gender = cmd.gender;
			demoPlayerInfo.skinId = cmd.skin_id;
			demoPlayerInfo.weaponId = ((cmd.weapon_tid >= 0) ? ((uint)cmd.weapon_tid) : 0u);
			demoPlayerInfo.loadedCallBack = OnDemoplayerModelLoaded;
			playerScale = cmd.scale;
			demoPlayer.Init(demoPlayerInfo);
		}
	}

	public override bool IsHide()
	{
		return base.IsHide();
	}

	public bool IsDiappearing()
	{
		return mCntDisappear.counter != 0;
	}

	protected override void OnHideCounterFull()
	{
		base.OnHideCounterFull();
		if (NPCEntity != null && ResReady && UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_SIMPLIFY_SKEME_2) && NPCEntity.HasDefaultSkinInModel())
		{
			NPCEntity.RemoveDefaultSkin();
			NPCEntity.RemoveDefaultAttacher();
			RemoveResReadyFlag(UEMODEL_TYPE.SKIN);
			ResReady = false;
			mLaterLoadSkin = true;
		}
	}

	public bool ShowDetailTarget()
	{
		if (MonDataConf != null)
		{
			return MonDataConf.show_detail_target == 1;
		}
		return true;
	}

	private void TransparentAlpha()
	{
		if (MonDataConf != null && MonDataConf.is_transparent)
		{
			NPCEntity.TransparentAlpha(true, false, MonDataConf.transparent_alpha);
		}
	}

	private void DoFadeIn()
	{
		NPCEntity.TransparentOneMinusAlpha(false);
		if (MonDataConf != null && !base.InfoChange && (!base.BornInSight || MonDataConf.fade_in_out != 0))
		{
			uint fade_in_time = MonDataConf.fade_in_time;
			NPCEntity.Fade(fade_in_time, true, false, true, MonDataConf.transparent_alpha);
		}
		else
		{
			NPCEntity.Visible = true;
		}
	}
}
