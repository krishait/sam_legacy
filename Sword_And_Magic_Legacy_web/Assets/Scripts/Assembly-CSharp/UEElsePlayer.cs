using System.Collections.Generic;
using GNET.Rpcdata;
using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEElsePlayer : UEPlayer
{
	public enum ELSEPLAYER_TEAMSTATE
	{
		INTEAM_STATE_NONE = 0,
		INTEAM_STATE_MEMBER = 1,
		INTEAM_STATE_LEADER = 2
	}

	public class ElseMoveInfo
	{
		public ushort MoveFlags;

		public Vector3 Center;

		public Vector3 Extents;

		public float GndHeight;

		public Vector3 GndNormal;

		public float Speed;

		public int UnderFoot;

		public int JumpCnt;
	}

	public UEElsePlayerFSM FSM;

	private ObjectMoveCD mMoveCD;

	protected bool mIsLoadingModel;

	protected bool mIsLoadingSkin;

	protected bool mIsLoadingWeapon;

	protected uint mNextPathMoveTID;

	protected int mNextPathMoveIdx;

	public int MapIndex { get; set; }

	public ELSEPLAYER_TEAMSTATE TeamState { get; set; }

	public bool BaseInfoReady { get; private set; }

	public bool EquipInfoReady { get; private set; }

	public ElseMoveInfo MoveInfo { get; set; }

	public bool PathMoveStartSeg { get; set; }

	public UEElsePlayer(UEPlayerMan manager)
		: base(manager)
	{
		MapIndex = -1;
		base.ClassID = OBJECT_CLASS.OCID_ELSEPLAYER;
		FSM = new UEElsePlayerFSM(this);
		MoveInfo = new ElseMoveInfo();
		MoveInfo.Extents = base.PlayerAABB.Extents;
		mMoveCD = new ObjectMoveCD();
	}

	public bool Init(InfoPlayer info, bool born, bool reInit)
	{
		base.BornInSight = born;
		base.CID = info.cid;
		base.Level = info.level;
		base.PKLevel = info.pkLevel;
		base.Profession = info.profession;
		base.Branch = info.branch;
		SetNewSkin(info.skinId);
		base.SpouseId = info.spouseId;
		base.MarriageState = (MARRIAGE_STATE)info.marry_status;
		base.MilitaryTitleBigLevel = info.title_big_level;
		base.MilitaryTitleSmallLevel = info.title_small_level;
		base.States = info.infoState.state;
		if (UEGlobal.GetTeamMan() != null)
		{
			base.Team = UEGlobal.GetTeamMan().GetTeamByPlayId(base.CID);
		}
		TeamState = ELSEPLAYER_TEAMSTATE.INTEAM_STATE_NONE;
		if ((info.infoState.state & 0x20000) != 0)
		{
			TeamState = ELSEPLAYER_TEAMSTATE.INTEAM_STATE_LEADER;
		}
		else if ((info.infoState.state & 0x10000) != 0)
		{
			TeamState = ELSEPLAYER_TEAMSTATE.INTEAM_STATE_MEMBER;
		}
		UpdateHeadTeamFlag();
		base.CureParam.isBeingCured = info.infoState.idDoctorPlayer > 0;
		if (base.CureParam.isBeingCured)
		{
			base.CureParam.idDoctorPlayer = info.infoState.idDoctorPlayer;
			UEPlayer player = UEGlobal.GetPlayer(base.CureParam.idDoctorPlayer);
			if (player != null)
			{
				player.SetCuringDying(base.CID);
			}
		}
		base.BattleCamp = UENetDef.BATTLE_CAMP.NONE;
		if (DoHaveState(1024uL))
		{
			base.BattleCamp = UENetDef.BATTLE_CAMP.INVADER;
		}
		else if (DoHaveState(2048uL))
		{
			base.BattleCamp = UENetDef.BATTLE_CAMP.DEFENDER;
		}
		if (DoHaveState(256uL))
		{
			base.DuelInfo.DuelState = DUEL_INFO.DUEL_STATE.STATE_IN_DUEL;
			base.DuelInfo.DuelTarget = info.infoState.idDuelTarget;
		}
		base.TouchRadius = 0.3f;
		Vector3 pos = info.pos;
		Vector3 vector = UEMathUtil.DecompressDirH(info.dir);
		SetServerPos(pos);
		SetServerDir(vector);
		SetPos(pos);
		SetDir(vector);
		if (DoHaveState(2uL))
		{
			ChangeShape(info.infoState.idChanged);
		}
		else
		{
			ChangeShape(0u);
		}
		if (DoHaveState(549755813888uL))
		{
			mNextPathMoveTID = info.infoState.tidPathMove;
			mNextPathMoveIdx = info.infoState.pathMoveSeg;
			PathMoveStartSeg = true;
		}
		else
		{
			SetPathMove(0u, -1);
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
		if (IsDead())
		{
			FSM.ChangeCurState(STATE_ID.STATE_DEAD, EVENT_ID.EVENT_DEAD);
		}
		else
		{
			FSM.ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
		}
		if (base.BornInSight && !reInit)
		{
			EffectParam effectParam = new EffectParam();
			effectParam.Name = "Effect&Program&Prefabs&CHUANSONG00&CHUANSONG_DaoDa01";
			effectParam.Position = pos;
			effectParam.CanRelease = true;
			UEGlobal.AddSceneEffect(effectParam);
		}
		if (DoHaveState(8192uL))
		{
			MountPet((uint)info.infoState.idRiding);
		}
		else
		{
			MountPet(0u);
		}
		if (DoHaveState(32768uL) && info.infoState.bindType == 4)
		{
			MultiMountLeader = info.infoState.idBuddy;
			MultiMountPos = info.infoState.buddyPos;
			if (info.infoState.idBuddy != base.CID)
			{
				MountPetForTaker(true, true);
			}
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
		if (info.infoState.idLeague != 0)
		{
			UELeague uELeague = ((UEGlobal.GetLeagueMan() == null) ? null : UEGlobal.GetLeagueMan().GetLeague(info.infoState.idLeague));
			if (uELeague != null)
			{
				SetLeague(uELeague);
				if (!uELeague.IsBriefReady())
				{
					uELeague.ReloadData();
				}
			}
		}
		else
		{
			SetLeague(null);
		}
		CalculateDist();
		return true;
	}

	public override bool IsMoving()
	{
		if (FSM != null && FSM.GetCurStateAs_Move() != null)
		{
			return true;
		}
		if (FSM.skillVisual != null && FSM.skillVisual.IsMoving())
		{
			return true;
		}
		UEPlayer player = UEGlobal.GetPlayer(MultiMountLeader);
		if (player != null && player != this && player.isRidingMultiMountWithOther())
		{
			return player.IsMoving();
		}
		return false;
	}

	public override Vector3 GetMoveDir()
	{
		UEElsePlayerStateMove uEElsePlayerStateMove = ((FSM == null) ? null : FSM.GetCurStateAs_Move());
		if (uEElsePlayerStateMove != null)
		{
			return uEElsePlayerStateMove.PushDir;
		}
		return Vector3.zero;
	}

	public bool ChangeEquipments(bool reset, int effectlvl, uint crc, uint maskadd, uint maskdel, uint[] data)
	{
		mEquipCRC = crc;
		if (reset)
		{
			mNewEquipMask = uint.MaxValue;
			EquipInfoReady = true;
			for (int i = 0; i < 10; i++)
			{
				Equips[i] = 0u;
				mNewEquips[i] = 0u;
			}
		}
		if (maskdel != 0)
		{
			for (int j = 0; j < 10; j++)
			{
				if ((maskdel & (uint)(1 << j)) != 0)
				{
					mNewEquips[j] = 0u;
					mNewEquipMask |= (uint)(1 << j);
				}
			}
		}
		if (maskadd != 0 && data != null && data.Length > 0)
		{
			int num = 0;
			for (int k = 0; k < 10; k++)
			{
				if ((maskadd & (uint)(1 << k)) != 0)
				{
					mNewEquips[k] = data[num++];
					mNewEquipMask |= (uint)(1 << k);
				}
			}
		}
		SetServerEffectLv(effectlvl);
		return true;
	}

	private void UpdateElseFighting(uint deltime)
	{
		if (base.CntOutOfFighting.IncCounter(deltime) && Fighting)
		{
			Debug.LogError("UpdateElseFighting Fighting = false");
			Fighting = false;
			base.CntOutOfFighting.Reset();
			base.CntOutOfFighting.pause = true;
			if (FSM != null)
			{
				FSM.OnFighingStateChanged();
			}
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		FSM.Tick(deltime);
		UpdateElseFighting(deltime);
		if (!mIsLoadingModel && BaseInfoReady)
		{
			LoadPlayerModel();
			mIsLoadingModel = true;
		}
		else if (IsResReady(UEMODEL_TYPE.ENTITY) && mNextPathMoveTID != 0 && mNextPathMoveIdx != -1)
		{
			SetPathMove(mNextPathMoveTID, mNextPathMoveIdx);
		}
	}

	public Vector3 MoveStep(Vector3 dir, float speed, float time)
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
		mMoveCD.TraceGnd = (((MoveInfo.MoveFlags & 0x80) <= 0) ? true : false);
		UECollision.ObjectGroundMove(mMoveCD);
		Vector3 pos = mMoveCD.Pos;
		base.GroundNormal = mMoveCD.Normal;
		return pos;
	}

	public int On_GSCmd_OBJECT_MOVE(UEGSS2CObjectMove cmd)
	{
		if (cmd == null)
		{
			return 0;
		}
		Vector3 serverDir = UEMathUtil.DecompressDir(cmd.face_dir);
		SetServerPos(cmd.pos);
		SetServerDir(serverDir);
		MoveInfo.MoveFlags = cmd.flags;
		FSM.Param.ServMove.DestPos = cmd.pos;
		FSM.Param.ServMove.DestDir = UEMathUtil.DecompressDirH(cmd.face_dir);
		FSM.Param.ServMove.TimeCnt = cmd.use_time;
		FSM.Param.ServMove.MoveSpeed = UEMathUtil.Fix8ToFloat(cmd.speed);
		FSM.OnEvent(EVENT_ID.EVENT_MOVE);
		return 0;
	}

	protected override void OnPlayerModelLoaded(UEEntityMessageParam param)
	{
		base.OnPlayerModelLoaded(param);
		if (param.LoadType == UEMODEL_TYPE.ENTITY && base.PlayerEntity != null && !(base.PlayerEntity.GameObject == null))
		{
			FSM.OnModelLoaded();
		}
	}

	public void OnCmd_ObjectPerformSkill(UEGSS2CObjPerformSkill cmd)
	{
		if (cmd == null || IsDead())
		{
			return;
		}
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
		if (UEGlobal.GetHostPlayer().GetSelTarget() == base.CID && HeadDlgMan != null)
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
			FSM.skillVisual.ShowSkillVisual(perform);
			FSM.OnEvent(EVENT_ID.EVENT_PERFORM);
		}
		return true;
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

	public void OnCmd_ObjectBeAttacked(UEGSS2CObjBeAttacked cmd)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null && base.BindMode != BIND_MODE.BIND_HUGGED && base.BindMode != BIND_MODE.BIND_HUGGED_DETEACH)
		{
			activeEntity.ShakeEntity();
		}
		base.CurHP -= cmd.damage;
		if (base.CurHP < 0)
		{
			base.CurHP = 0;
		}
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (UENetDef.IsSubObjID(cmd.attacker))
		{
			UESubObj subObj = UEGlobal.GetSubObj(cmd.attacker);
			if (subObj != null && subObj.ObjInfo.ownerID == hostPlayerID)
			{
				UEObjectUtil.ShowDamageInfo(cmd.attacker, base.CID, cmd.damage, cmd.flags);
			}
		}
		else if (UENetDef.IsNPCID(cmd.attacker))
		{
			UENPC nPC = UEGlobal.GetNPC(cmd.attacker);
			if (nPC != null && nPC.MasterID == hostPlayerID)
			{
				UEObjectUtil.ShowDamageInfo(cmd.attacker, base.CID, cmd.damage, cmd.flags);
			}
		}
		else if (hostPlayerID == cmd.attacker)
		{
			UEObjectUtil.ShowDamageInfo(cmd.attacker, base.CID, cmd.damage, cmd.flags);
		}
		UESkill uESkill = UESkill.CreateSkill(cmd.skill);
		if (uESkill == null)
		{
			return;
		}
		uESkill.SetParam(cmd.actAni);
		uESkill.SetCurrProcessIndex(cmd.attack_stage);
		if (UENetDef.IsPlayerID(cmd.attacker))
		{
			UEPlayer player = UEGlobal.GetPlayerMan().GetPlayer(cmd.attacker);
			if (player != null)
			{
				player.PlayAtt(uESkill.GetVictimActName(), activeEntity);
				if (player.IsHostPlayer() && UEGlobal.GetHostInteratorMan() != null)
				{
					UEHostPlayer uEHostPlayer = player as UEHostPlayer;
					bool duel = uEHostPlayer != null && uEHostPlayer.DuelInfo.DuelState == DUEL_INFO.DUEL_STATE.STATE_IN_DUEL && uEHostPlayer.DuelInfo.DuelTarget == base.CID;
					UEGlobal.GetHostInteratorMan().AddInterator(base.CID, INTERACT_TYPE.HOST_ATTACK, duel);
				}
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
		else
		{
			if (!UENetDef.IsSubObjID(cmd.attacker))
			{
				return;
			}
			UESubObj subObj2 = UEGlobal.GetSubObj(cmd.attacker);
			if (subObj2 != null)
			{
				subObj2.PlayAtt(uESkill.GetVictimActName(), activeEntity);
				if (subObj2.ObjInfo.ownerID == UEGlobal.GetHostPlayerID() && UEGlobal.GetHostInteratorMan() != null)
				{
					UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
					bool duel2 = hostPlayer != null && hostPlayer.DuelInfo.DuelState == DUEL_INFO.DUEL_STATE.STATE_IN_DUEL && hostPlayer.DuelInfo.DuelTarget == base.CID;
					UEGlobal.GetHostInteratorMan().AddInterator(base.CID, INTERACT_TYPE.HOST_ATTACK, duel2);
				}
			}
		}
	}

	protected override Color GetBubbleTextColor(UEBubbleDecalList.BUBBLE_TYPE type)
	{
		return Color.white;
	}

	public void Killed(long idKiller)
	{
		base.States |= 1uL;
		base.DieInSight = true;
		Vector3 pos = GetPos();
		pos.y += 0.1f;
		SetPos(pos);
		if (FSM != null)
		{
			FSM.OnEvent(EVENT_ID.EVENT_DEAD);
		}
		base.CurHP = 0;
		base.UseGroundNormal = true;
	}

	public void Revive(UEGSS2CPlayerRevive cmd)
	{
		SetPos(cmd.pos);
		SetServerPos(cmd.pos);
		UEElsePlayerState uEElsePlayerState = FSM.curState as UEElsePlayerState;
		base.UseGroundNormal = false;
		if (IsDead())
		{
			base.States &= 18446744073709551614uL;
			base.DieInSight = false;
			if (uEElsePlayerState != null && uEElsePlayerState.idState == STATE_ID.STATE_DEAD)
			{
				FSM.ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
			}
		}
	}

	public void OnCmd_InterruptSkill(UEGSS2CInterruptSkill cmd)
	{
		FSM.OnEvent(EVENT_ID.EVENT_INTERRUPT_SKILL);
		if (UEGlobal.GetHostPlayer().GetSelTarget() == base.CID && HeadDlgMan != null)
		{
			UEHeadDlgSkill uEHeadDlgSkill = HeadDlgMan.TryGet3DTextInstance(UEHeadDlgMan.HeadDlgType.Skill) as UEHeadDlgSkill;
			if (uEHeadDlgSkill != null)
			{
				uEHeadDlgSkill.Interrput();
			}
			DlgTarget curTargetUI = UEGlobal.GetCurTargetUI();
			if (curTargetUI != null)
			{
				curTargetUI.HideSkillProgress();
			}
		}
	}

	public override void OnSelected()
	{
		if (base.PlayerEntity != null)
		{
		}
		if (!(HeadDlgMan == null))
		{
			UEHeadDlgHp uEHeadDlgHp = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Hp) as UEHeadDlgHp;
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Hp, true);
			uEHeadDlgHp.SetSelect(true);
		}
	}

	public override void OnUnSelected()
	{
		if (base.PlayerEntity != null)
		{
		}
		if (!(HeadDlgMan == null))
		{
			UEHeadDlgHp uEHeadDlgHp = HeadDlgMan.TryGet3DTextInstance(UEHeadDlgMan.HeadDlgType.Hp) as UEHeadDlgHp;
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Hp, false);
			if (uEHeadDlgHp != null)
			{
				uEHeadDlgHp.SetSelect(false);
			}
		}
	}

	public override bool IsInViewFrustum()
	{
		if (base.PlayerEntity == null)
		{
			return false;
		}
		UECamera uECamera = UEEngineRoot.UECamera;
		if (uECamera == null)
		{
			return false;
		}
		return uECamera.IsAABBVisible(base.PlayerEntity.GetAABBInWorld());
	}

	public bool SetPlayerBaseInfo(ElsePlayerBaseInfo pInfo)
	{
		if (pInfo == null)
		{
			return false;
		}
		base.Name = pInfo.name.getString("UNICODE");
		base.Gender = pInfo.gender;
		base.RenameTime = pInfo.rename_time;
		BaseInfoReady = true;
		base.ObjTransform.gameObject.name = "ELSEPLAYER_" + base.Name + "_" + base.CID;
		if (UEGlobal.GetPlayerInfoCache() != null)
		{
			UEGlobal.GetPlayerInfoCache().CachePlayerName(base.CID, base.Name, true);
			UEGlobal.GetPlayerInfoCache().CachePlayerInfo(pInfo);
		}
		return true;
	}

	public void SetBuff(UEGSS2CObjectBuffNotify cmd)
	{
		bool flag = false;
		List<BuffInfo> list = new List<BuffInfo>();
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
			SkillExpTypes.SKILL_BUFF buffById = UEBuff.GetBuffById(buffInfo.id);
			if (buffById != null)
			{
				buffInfo.icon_id = buffById.icon;
				buffInfo.BuffType = (BuffInfo.BUFF_TYPE)buffById.debuff;
				buffInfo.Desc = UEBuff.GetBuffDesById(buffInfo.id);
			}
			if (!flag && buffById != null)
			{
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
			list.Add(buffInfo);
		}
		for (int k = 0; k < mLstBuffInfo.Count; k++)
		{
			BuffInfo buffInfo2 = mLstBuffInfo[k];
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
		if (dialog != null && UEGlobal.GetHostPlayer().GetSelTarget() == base.CID)
		{
			dialog.SetBuffInfo(list);
		}
		mLstBuffInfo = list;
		UpdateShowControlBuff(mLstBuffInfo);
	}

	protected override void TickPateText()
	{
		base.TickPateText();
		if (HeadDlgMan != null && UEGlobal.GetConfig().DebugSet.showState)
		{
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.State, FSM.curState.idState.ToString());
		}
	}

	public override Color32 GetNameColor()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return base.GetNameColor();
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3)
		{
			if (((hostPlayer.States & 0x400) ^ (base.States & 0x400)) != 0)
			{
				return UEUtility.GetObjectNameColor(8);
			}
			return UEUtility.GetObjectNameColor(6);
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
			return UEUtility.GetObjectNameColor(12);
		}
		if ((hostPlayer.States & 0x800000) != 0 && (base.States & 0x800000) != 0)
		{
			if (GetLeagueID() == hostPlayer.GetLeagueID())
			{
				return UEUtility.GetObjectNameColor(11);
			}
			if (DoHaveState(1152921504606846976uL))
			{
				return UEUtility.GetObjectNameColor(12);
			}
			return UEUtility.GetObjectNameColor(0);
		}
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
		{
			return UECampBattleMan.GetCampColor(UECampBattleMan.GetElsePlayerCamp(this));
		}
		if (base.PKLevel > 0)
		{
			return UEUtility.GetObjectNameColor(8);
		}
		if (isInvader())
		{
			return UEUtility.GetObjectNameColor(10);
		}
		return UEUtility.GetObjectNameColor(6);
	}

	protected override void UpdatePateName()
	{
		base.UpdatePateName();
		if (HeadDlgMan != null && HeadDlgMan.gameObject.activeInHierarchy)
		{
			HeadDlgMan.SetColor(UEHeadDlgMan.HeadDlgType.Name, GetNameColor());
		}
	}

	public override bool SetPathMove(uint tid, int idx)
	{
		if (!base.SetPathMove(tid, idx))
		{
			return false;
		}
		mNextPathMoveIdx = 0;
		mNextPathMoveIdx = -1;
		return true;
	}

	public void SetPathMoveNextSeg(uint tid, int idx)
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(tid);
		if (curWorld == null || pathMoveConfig == null || idx < 0 || idx >= 5)
		{
			OnEndPathMove();
			return;
		}
		UEScnDataBezier uEScnDataBezier = curWorld.GetScnData(ScnDataType.SDT_BEZIER, pathMoveConfig.check_points[idx].path_id) as UEScnDataBezier;
		if (uEScnDataBezier == null)
		{
			OnEndPathMove();
			return;
		}
		mNextPathMoveTID = tid;
		mNextPathMoveIdx = idx;
		PathMoveStartSeg = true;
		if (base.PlayerEntity != null && base.PlayerEntity.IsLoaded())
		{
			SetPathMove(mNextPathMoveTID, mNextPathMoveIdx);
		}
	}

	public override void OnEndPathMove()
	{
		base.OnEndPathMove();
		mNextPathMoveTID = 0u;
		mNextPathMoveIdx = -1;
	}

	public override void Release()
	{
		mTeamLeaderFlag = null;
		mTeamMemberFlag = null;
		base.Release();
	}

	public void PlayLeaveWorldEffect()
	{
		EffectParam effectParam = new EffectParam();
		effectParam.Name = "Effect&Program&Prefabs&CHUANSONG00&CHUANSONG_LiKai00";
		effectParam.Position = GetPos();
		effectParam.CanRelease = true;
		UEGlobal.AddSceneEffect(effectParam);
	}

	public void Destroy()
	{
		mTeamLeaderFlag = null;
		mTeamMemberFlag = null;
		base.Release();
	}

	public void OnGSCmdStopSkill(UEGSS2CStopSkill cmd)
	{
		FSM.skillVisual.StopSkill(true);
		if (UEGlobal.GetHostPlayer().GetSelTarget() == base.CID && HeadDlgMan != null)
		{
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Skill, false);
			DlgTarget curTargetUI = UEGlobal.GetCurTargetUI();
			if (curTargetUI != null)
			{
				curTargetUI.HideSkillProgress();
			}
		}
	}

	public override void ClearTeam()
	{
		base.ClearTeam();
		TeamState = ELSEPLAYER_TEAMSTATE.INTEAM_STATE_NONE;
	}

	protected override void OnHideCounterFull()
	{
		base.OnHideCounterFull();
		if (!UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_SIMPLIFY_SKEME_2) || base.PlayerEntity == null || !IsResReady(UEMODEL_TYPE.SKIN))
		{
			return;
		}
		if (base.WingEntity != null)
		{
			uint wingID = base.WingID;
			SetWing(0u, null);
			SetWing(wingID, base.ChangedShapeConf);
		}
		if (base.Servant != null)
		{
			uint shapeID = base.Servant.GetShapeID();
			SetServant(0u);
			SetServant(shapeID);
		}
		if (base.MountEntity != null)
		{
			uint mountID = base.MountID;
			MountPet(0u);
			MountPetForTaker(false);
			MountPet(mountID);
		}
		if (IsResReady(UEMODEL_TYPE.ATTACH))
		{
			AttachWeapon(0u);
			mNewEquipMask = uint.MaxValue;
			for (int i = 0; i < Equips.Length; i++)
			{
				mNewEquips[i] = Equips[i];
				Equips[i] = 0u;
			}
		}
		if (IsResReady(UEMODEL_TYPE.SKIN))
		{
			uint skinID = base.SkinID;
			base.SkinID = 0u;
			SetModelSkin(0u);
			SetNewSkin(skinID);
		}
	}
}
