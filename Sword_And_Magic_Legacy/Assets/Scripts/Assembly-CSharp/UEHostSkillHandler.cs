using System.Collections.Generic;
using GNETSKILL;
using UEEngine;
using UEObjectDef;
using UnityEngine;

public class UEHostSkillHandler
{
	protected UEHostPlayer hostPlayer;

	protected bool m_bInComboState;

	protected int m_iCurHitCount;

	protected int m_fTotalComboAtkDmg;

	private UEHostSkillHandler()
	{
	}

	public UEHostSkillHandler(UEHostPlayer hostPlayer)
	{
		this.hostPlayer = hostPlayer;
	}

	public void CastSkill(int idSkill, bool isIgnoreInnerCnt = false, int qteLevel = 0, bool showHint = false)
	{
		CHK_CAST_RET ret = DoCastSkill(idSkill, isIgnoreInnerCnt, qteLevel, showHint);
		if (showHint)
		{
			HintSkillCastRet(ret);
		}
	}

	private CHK_CAST_RET DoCastSkill(int idSkill, bool isIgnoreInnerCnt = false, int qteLevel = 0, bool showHint = false)
	{
		CHK_CAST_RET cHK_CAST_RET = CHK_CAST_RET.CHK_OK;
		if (!hostPlayer.CanDo(UEHostPlayer.CANDO_WORK.CASTSKILL) || UEGlobal.GetHostUser() == null)
		{
			return CHK_CAST_RET.CAST_NOTCAST_THISTIME;
		}
		UESkill uESkill = null;
		UEHostUserSkill userSkillMan = UEGlobal.GetHostUser().UserSkillMan;
		if (userSkillMan != null)
		{
			uESkill = userSkillMan.GetPositiveSkillByID(idSkill);
		}
		if (uESkill == null)
		{
			return CHK_CAST_RET.CHK_INVALID_SKILL;
		}
		long idTarget = 0L;
		Vector3 pos = UEGlobal.INVALID_POS;
		RefreshSkillTargetAndPos(uESkill, ref idTarget, ref pos, showHint);
		cHK_CAST_RET = CheckSkillCastCondition(uESkill, pos, idTarget, showHint);
		switch (cHK_CAST_RET)
		{
		case CHK_CAST_RET.CHK_OK:
			cHK_CAST_RET = InnerCastSkill(true, uESkill, idTarget, pos, isIgnoreInnerCnt, qteLevel);
			break;
		case CHK_CAST_RET.CHK_TARGET_TOOFAR:
			cHK_CAST_RET = ((!DoSkillTraceCast(uESkill, idTarget)) ? CHK_CAST_RET.CHK_FAILED : CHK_CAST_RET.CAST_TRACING);
			break;
		}
		return cHK_CAST_RET;
	}

	private void HintSkillCastRet(CHK_CAST_RET ret)
	{
		string text = string.Empty;
		switch (ret)
		{
		case CHK_CAST_RET.CHK_INVALID_SKILL:
			text = UEGlobal.GetString("CHK_CAST_RET_CHK_INVALID_SKILL");
			break;
		case CHK_CAST_RET.CAST_NOTCAST_THISTIME:
			text = UEGlobal.GetString("CHK_CAST_RET_CAST_NOTCAST_THISTIME");
			break;
		case CHK_CAST_RET.CHK_VEHICLE_LIMIT:
			text = UEGlobal.GetString("CHK_CAST_RET_CHK_VEHICLE_LIMIT");
			break;
		case CHK_CAST_RET.CHK_HOST_STUN:
			text = UEGlobal.GetString("CHK_CAST_RET_CHK_HOST_STUN");
			break;
		case CHK_CAST_RET.CHK_HOST_FIGHT:
			text = UEGlobal.GetString("CHK_CAST_RET_CHK_HOST_FIGHT");
			break;
		case CHK_CAST_RET.CHK_POS_INVALID:
			text = UEGlobal.GetString("CHK_CAST_RET_CHK_POS_INVALID");
			break;
		case CHK_CAST_RET.CHK_FAILED:
			text = UEGlobal.GetString("CHK_CAST_RET_CHK_FAILED");
			break;
		case CHK_CAST_RET.CHK_HOST_SILENT:
			text = UEGlobal.GetString("CHK_CAST_RET_CHK_HOST_SILENT");
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			UEGlobal.ShowNotify(text);
		}
	}

	private void RefreshSkillTargetAndPos(UESkill skill, ref long idTarget, ref Vector3 pos, bool showHint)
	{
		if (skill == null || skill.GetSelectType() == SKILL_SELECT_TYPE.SELECT_NONE)
		{
			return;
		}
		if (hostPlayer.InQTEState)
		{
			idTarget = hostPlayer.BreakBossID;
		}
		idTarget = hostPlayer.GetSelTarget();
		if (idTarget <= 0)
		{
			idTarget = hostPlayer.GetUCSelTarget();
		}
		if (skill.InDamageClass())
		{
			if (idTarget == 0 || hostPlayer.AttackableJudgeByID(idTarget, SKILL_TYPE.TYPE_COUNT, showHint) != TARGET_JUDGE.JUDGE_OK)
			{
				idTarget = AutoSelectTarget();
				if (idTarget != 0)
				{
					hostPlayer.UCSelectTarget(idTarget);
				}
			}
		}
		else if (skill.InBlessClass() && (idTarget == 0 || hostPlayer.BlessableJudgeByID(idTarget) != TARGET_JUDGE.JUDGE_OK))
		{
			idTarget = hostPlayer.CID;
		}
		pos = UEObjectUtil.GetObjPosAsSkillTarget(idTarget);
		if (skill.GetSelectType() == SKILL_SELECT_TYPE.SELECT_TARGET && skill.IsSkillHasMoveByType(SKILLMOVE_TYPE.MOVE_TO_TARGET_POS))
		{
			if (!(pos != UEGlobal.INVALID_POS))
			{
				return;
			}
			UEObject uEObject = UEGlobal.GetObject(idTarget);
			if (uEObject != null)
			{
				float offset = hostPlayer.TouchRadius + uEObject.TouchRadius;
				int num = CheckNearestPosHostCanReachTo(ref pos, offset);
				if (num != 1)
				{
					pos = UEGlobal.INVALID_POS;
					UELogMan.LogError("invalid pos skill cast fail, id = " + skill.GetSkillID());
				}
			}
		}
		else
		{
			if (skill.GetSelectType() != SKILL_SELECT_TYPE.SELECT_STICK || !skill.IsSkillHasMoveByType(SKILLMOVE_TYPE.MOVE_TO_JOYSTICK_DIR))
			{
				return;
			}
			pos = UEGlobal.INVALID_POS;
			for (int i = 0; i < skill.GetEssence().process_id.Length; i++)
			{
				SkillExpTypes.SKILL_PROCESS processByIndex = skill.GetProcessByIndex(i);
				if (processByIndex != null && processByIndex.move_type == 3)
				{
					Vector3 skillPushDir = GetSkillPushDir();
					skillPushDir.y = 0f;
					skillPushDir.Normalize();
					float num2 = (float)SkillExpressionMan.Instance.GetNumByID(processByIndex.exp_move_dis_max);
					pos = hostPlayer.GetPos() + skillPushDir * num2;
					CheckNearestPosHostCanReachTo(ref pos, hostPlayer.TouchRadius);
					break;
				}
			}
		}
	}

	private int CheckNearestPosHostCanReachTo(ref Vector3 targetPos, float offset)
	{
		Vector3 vector = targetPos - hostPlayer.GetPos();
		float num = UEMathUtil.MagnitudeH(vector);
		float num2 = num - offset;
		vector.y = 0f;
		vector.Normalize();
		if (num2 < 0f)
		{
			vector *= -1f;
			num2 *= -1f;
		}
		else if (num2 == 0f)
		{
			return 1;
		}
		float num3 = 0.8f;
		float num4 = 0f;
		Vector3 vector2 = hostPlayer.GetPos();
		bool flag = false;
		while (num4 + num3 < num2)
		{
			num4 += num3;
			Vector3 vector3 = vector * num3;
			Vector3 pos = vector2 + vector3;
			if (GetHostGroundHeight(ref pos))
			{
				if (!CheckTwoPosCanMove(vector2, pos))
				{
					flag = true;
					break;
				}
				vector2 = pos;
				continue;
			}
			flag = true;
			break;
		}
		if (flag)
		{
			targetPos = vector2;
			return 0;
		}
		if (num2 > num4)
		{
			Vector3 pos2 = vector2 + vector * (num2 - num4);
			if (GetHostGroundHeight(ref pos2))
			{
				if (!CheckTwoPosCanMove(vector2, pos2))
				{
					targetPos = vector2;
					return 0;
				}
				targetPos = pos2;
				return 1;
			}
			targetPos = vector2;
			return 0;
		}
		return -1;
	}

	private bool CheckTwoPosCanMove(Vector3 fromPos, Vector3 destPos)
	{
		float num = destPos.y - fromPos.y;
		if (num <= 0f)
		{
			num = 0f - num;
		}
		float num2 = Vector3.Distance(fromPos, destPos);
		return (num / num2 < 0.707f) ? true : false;
	}

	private bool GetHostGroundHeight(ref Vector3 pos)
	{
		Vector3 vector = pos;
		vector.y += hostPlayer.PlayerAABB.Extents.y + hostPlayer.MoveCD.StepHeight * 2f;
		pos = vector;
		Vector3 normal = UEGlobal.INVALID_POS;
		if (UECollision.VertAABBTrace(vector, hostPlayer.PlayerAABB.Extents, ref pos, ref normal) && normal.y >= 0.707f)
		{
			pos.y -= hostPlayer.PlayerAABB.Extents.y;
			return true;
		}
		return false;
	}

	private CHK_CAST_RET CheckSkillCastCondition(UESkill skill, Vector3 pos, long idTarget, bool showHint)
	{
		if (skill == null || skill.GetEssence() == null || UEGlobal.GetHostUser() == null)
		{
			return CHK_CAST_RET.CHK_INVALID_SKILL;
		}
		int skillID = skill.GetSkillID();
		UEHostUserSkill userSkillMan = UEGlobal.GetHostUser().UserSkillMan;
		if (hostPlayer.IsDead())
		{
			return CHK_CAST_RET.CHK_HOST_DEAD;
		}
		if (hostPlayer.FSM != null && hostPlayer.FSM.GetCurStateAs_PathMove() != null)
		{
			return CHK_CAST_RET.CHK_VEHICLE_LIMIT;
		}
		if (hostPlayer.IsSilent() && !skill.CanCastInSilence())
		{
			return CHK_CAST_RET.CHK_HOST_SILENT;
		}
		if (hostPlayer.IsIdle() && !skill.CanCastInStun())
		{
			return CHK_CAST_RET.CHK_HOST_STUN;
		}
		if (hostPlayer.Fighting && !skill.CanCastInFight())
		{
			return CHK_CAST_RET.CHK_HOST_FIGHT;
		}
		if (!skill.ReadyToCast())
		{
			return CHK_CAST_RET.CHK_SKILL_COOLING;
		}
		float castMPReq = skill.GetCastMPReq();
		if (castMPReq > 0f && (float)hostPlayer.CurMP < castMPReq)
		{
			return CHK_CAST_RET.CHK_NOTENOUGH_MP;
		}
		if (skill.GetSelectType() != SKILL_SELECT_TYPE.SELECT_NONE && skill.GetSelectType() != SKILL_SELECT_TYPE.SELECT_STICK)
		{
			CHK_CAST_RET cHK_CAST_RET = ValidSkillTarget(skill, idTarget, showHint);
			if (cHK_CAST_RET != CHK_CAST_RET.CHK_OK)
			{
				if (cHK_CAST_RET != CHK_CAST_RET.CHK_TARGET_TOOFAR && hostPlayer.GetSelTarget() <= 0)
				{
					hostPlayer.PlaySelectNoneAni();
				}
				return cHK_CAST_RET;
			}
		}
		if (skill.GetSelectType() != SKILL_SELECT_TYPE.SELECT_NONE && pos == UEGlobal.INVALID_POS)
		{
			return CHK_CAST_RET.CHK_POS_INVALID;
		}
		return CHK_CAST_RET.CHK_OK;
	}

	private CHK_CAST_RET ValidSkillTarget(UESkill skill, long idTarget, bool showHint)
	{
		if (skill == null)
		{
			return CHK_CAST_RET.CHK_INVALID_SKILL;
		}
		int skillID = skill.GetSkillID();
		long cID = hostPlayer.CID;
		UEObject uEObject = UEGlobal.GetObject(idTarget, 0u, true);
		if (skill.InBlessClass() && skill.IsSelectTargetSkill())
		{
			if (idTarget == cID || idTarget <= 0)
			{
				return CHK_CAST_RET.CHK_OK;
			}
			if (idTarget > 0 && uEObject != null && hostPlayer.AttackableJudge(uEObject, skill.GetSkillType(), showHint) != TARGET_JUDGE.JUDGE_NOTOK)
			{
				idTarget = cID;
				return CHK_CAST_RET.CHK_OK;
			}
		}
		bool flag = skill.IsSelectTargetSkill();
		bool flag2 = skill.IsSubObjCtrlSkill();
		bool flag3 = skill.IsSelfPetSkill();
		if (!skill.IsDirSkill())
		{
			if (!flag && !flag2 && !flag3)
			{
				return CHK_CAST_RET.CHK_FAILED;
			}
			if (uEObject == null)
			{
				return CHK_CAST_RET.CHK_INVALID_TARGET;
			}
			bool flag4 = false;
			bool flag5 = false;
			if (flag)
			{
				if (idTarget <= 0)
				{
					return CHK_CAST_RET.CHK_NEED_TARGET;
				}
			}
			else
			{
				if (flag2)
				{
					return CHK_CAST_RET.CHK_INVALID_SKILL;
				}
				if (flag3)
				{
					return CHK_CAST_RET.CHK_INVALID_SKILL;
				}
			}
			if (!flag4 && !flag5)
			{
				if (skill.InDamageClass())
				{
					if (skillID <= 0)
					{
						return CHK_CAST_RET.CHK_NEED_TARGET;
					}
					if (idTarget == cID)
					{
						return CHK_CAST_RET.CHK_INVALID_TARGET;
					}
					if (hostPlayer.AttackableJudgeByID(idTarget, skill.GetSkillType()) != TARGET_JUDGE.JUDGE_OK)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_TARGET"));
						return CHK_CAST_RET.CHK_INVALID_TARGET;
					}
				}
				else
				{
					if (!skill.InBlessClass())
					{
						return CHK_CAST_RET.CHK_INVALID_SKILL;
					}
					if (idTarget == cID)
					{
						return CHK_CAST_RET.CHK_OK;
					}
					if (idTarget <= 0)
					{
						return CHK_CAST_RET.CHK_NEED_TARGET;
					}
					if (hostPlayer.BlessableJudgeByID(idTarget) != TARGET_JUDGE.JUDGE_OK)
					{
						return CHK_CAST_RET.CHK_INVALID_TARGET;
					}
				}
			}
			if (uEObject == null)
			{
				return CHK_CAST_RET.CHK_INVALID_TARGET;
			}
			UENPC uENPC = uEObject as UENPC;
			UEPlayer uEPlayer = uEObject as UEPlayer;
			if (!CanSkillTouchTarget(skill, uEObject))
			{
				return CHK_CAST_RET.CHK_TARGET_TOOFAR;
			}
		}
		return CHK_CAST_RET.CHK_OK;
	}

	public bool CanSkillTouchTarget(UESkill skill, UEObject targetObj, bool traceTouch = false)
	{
		if (hostPlayer == null || skill == null || targetObj == null)
		{
			return false;
		}
		float num = ((!traceTouch) ? skill.GetCastMaxDist() : skill.GetCastTraceDist());
		return targetObj.DistToHost <= hostPlayer.TouchRadius + num + targetObj.TouchRadius;
	}

	private CHK_CAST_RET InnerCastSkill(bool bFromUser, UESkill skill, long idCastTarget, Vector3 pos, bool isIgnoreInnerCnt, int qteLevel)
	{
		if (skill == null)
		{
			return CHK_CAST_RET.CHK_INVALID_SKILL;
		}
		int skillID = skill.GetSkillID();
		int num = UEC2SCmd.CmdCaskSkill(bFromUser, skillID, idCastTarget, pos, GetSkillPushDir(), isIgnoreInnerCnt, qteLevel);
		if (num != 1)
		{
			return (num != 2) ? CHK_CAST_RET.CHK_FAILED : CHK_CAST_RET.CAST_CACHECMD_COOLING;
		}
		if (hostPlayer.FSM.CurCastSkill == 0)
		{
			hostPlayer.EnterPrepareFighting();
			if (UESkill.GetSkillMoveType(skill.GetEssence()) != SkillMoveType.CAN_MOVE && hostPlayer.FSM.GetCurStateAs_Enchant() == null)
			{
				hostPlayer.FSM.ChangeCurState(STATE_ID.STATE_ENCHANT, EVENT_ID.EVENT_UNKNOWN);
			}
		}
		return CHK_CAST_RET.CAST_OK_SENT;
	}

	public bool DoSkillTraceCast(UESkill skill, long idTarget)
	{
		if (hostPlayer == null)
		{
			return false;
		}
		UEHostInstr uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_CASTSKILL);
		uEHostInstr.SetSkillCastParam(skill, idTarget);
		hostPlayer.FSM.AfterMoveInstr = uEHostInstr;
		if (hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_HP_TRACE) != EVENT_RET.PROCESSED)
		{
			return false;
		}
		return true;
	}

	public void OnCmd_ObjectPerformSkill(UEGSS2CObjPerformSkill cmd)
	{
		if (cmd == null || hostPlayer.IsDead())
		{
			return;
		}
		if (UEShortcutMan.Get() != null)
		{
			UEShortcutSet normalSCSet = UEShortcutMan.Get().GetNormalSCSet();
			UEShortcutSkill uEShortcutSkill = ((normalSCSet == null) ? null : (normalSCSet.GetShortcut(0) as UEShortcutSkill));
			UERobot robot = UEGlobal.GetRobot();
			if (robot != null && uEShortcutSkill != null && robot.IsRunning() && uEShortcutSkill.GetSkillID() == cmd.skill)
			{
				robot._skillCnt.Reset();
			}
		}
		UESkill uESkill = null;
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			uESkill = hostUser.UserSkillMan.GetSkill(cmd.skill);
		}
		if (uESkill == null)
		{
			return;
		}
		SkillExpTypes.SKILL_PROCESS processByIndex = uESkill.GetProcessByIndex(cmd.stage);
		if (processByIndex == null)
		{
			return;
		}
		bool flag = cmd.stage == 0;
		if (cmd.stage == 0)
		{
			if (uESkill.GetEssence().time_display_type == 2 || uESkill.GetEssence().time_display_type == 1)
			{
				UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
				if (progerssMan != null)
				{
					progerssMan.Show(UEProgressMan.DlgProgressType.Skill, 0f, (float)uESkill.GetEssence().pray_time / 1000f, uESkill.GetSkillName());
				}
			}
			if (UEShortcutMan.Get().GetServantShortCut() == null || UEShortcutMan.Get().GetServantShortCut().GetSkillID() != cmd.skill)
			{
				UEShortcutSet uEShortcutSet = null;
				uEShortcutSet = ((!hostPlayer.IsUsingShapedSkill()) ? UEShortcutMan.Get().GetNormalSCSet() : UEShortcutMan.Get().GetChangedSCSet());
				UEShortcutSkill uEShortcutSkill2 = uEShortcutSet.GetShortCutBySkill(cmd.skill) as UEShortcutSkill;
				if (uEShortcutSkill2 != null)
				{
					UEShortcut shortcut = uEShortcutSet.GetShortcut(0);
					if (shortcut != uEShortcutSkill2 && uEShortcutSkill2 != null && uEShortcutSkill2.GetShortcutCellDic().Count > 1)
					{
						DlgSkillSequence dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillSequence>();
						if (dialog != null)
						{
							dialog.ShowSkillSeq(uEShortcutSkill2, cmd.skill);
						}
					}
				}
			}
		}
		if (flag)
		{
			byte chargePerform = 0;
			if (!uESkill.IsChargeSkill(ref chargePerform))
			{
				UEShortcutMan.Get().SetShortcutTime(cmd.skill, true);
			}
			else if (cmd.charge_time != 0)
			{
				UEShortcutMan.Get().SetShortcutTime(cmd.skill, true);
				return;
			}
		}
		if (!UESkill.IsInstant(uESkill.GetEssence()))
		{
			hostPlayer.FSM.CurCastSkill = cmd.skill;
		}
		uESkill.SetParam(cmd.actParam);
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
		PERFORM_PARAM pERFORM_PARAM = new PERFORM_PARAM();
		pERFORM_PARAM.skill = uESkill;
		pERFORM_PARAM.iSklLvl = cmd.level;
		pERFORM_PARAM.nPerform = cmd.stage;
		pERFORM_PARAM.nPerfCycleCount = cmd.cycle_count;
		pERFORM_PARAM.iPerfTime = cmd.perform_time;
		pERFORM_PARAM.wChargeTime = cmd.charge_time;
		pERFORM_PARAM.wChargeMax = cmd.charge_time_max;
		pERFORM_PARAM.target = cmd.target;
		hostPlayer.DoPerformStateTrans(pERFORM_PARAM, pERFORM_PARAM.target, pvCastPos, pvMovePos);
	}

	public void OnCmd_InterruptSkill(UEGSS2CInterruptSkill cmd)
	{
		if (hostPlayer == null)
		{
			return;
		}
		UEShortcutMan.Get().SetShortcutTime(cmd.idSkill, false);
		UEHostStateEnchant curStateAs_Enchant = hostPlayer.FSM.GetCurStateAs_Enchant();
		if (curStateAs_Enchant != null)
		{
			uint num = 3000u;
			long selTarget = hostPlayer.GetSelTarget();
			if (UENetDef.IsNPCID(selTarget))
			{
				UENPC nPC = UEGlobal.GetNPC(selTarget);
				if (nPC != null && nPC.IsBoss())
				{
					num *= 2;
				}
			}
			hostPlayer.LockFaceTo(selTarget, num);
		}
		hostPlayer.FSM.CurCastSkill = 0u;
		hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_INTERRUPT_SKILL);
		if (hostPlayer.QTEMan.lastSendQTESkillId == cmd.idSkill && hostPlayer.InQTEState)
		{
			hostPlayer.QTEMan.ShowQTE();
		}
		DlgSkillSequence dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillSequence>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.StopSkill(cmd.idSkill);
		}
		UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
		progerssMan.Hide(UEProgressMan.DlgProgressType.Skill);
	}

	public void OnAttackDamage(long idAttacker, long idVictim, int fAtkDmg)
	{
		long cID = hostPlayer.CID;
		if (m_bInComboState || m_iCurHitCount > 0)
		{
			bool flag = false;
			if (idAttacker == cID)
			{
				flag = true;
			}
			if (flag)
			{
				m_fTotalComboAtkDmg += fAtkDmg;
			}
		}
	}

	public long AutoSelectTarget()
	{
		long num = 0L;
		float fMinDist = 999f;
		UERobot robot = UEGlobal.GetRobot();
		if (robot != null && robot.IsRunning() && robot.GetConfig().bFixFightPos)
		{
			fMinDist = robot.GetCurFightRange();
		}
		bool flag = hostPlayer.IsInLeagueWarState() && UEPlayerUtil.IsHostInLeagueWarRegion();
		if (hostPlayer.DuelInfo.DuelState == UEPlayer.DUEL_INFO.DUEL_STATE.STATE_IN_DUEL)
		{
			num = hostPlayer.DuelInfo.DuelTarget;
		}
		if (num == 0 && (UEPlayerUtil.IsHostInPVPInstance() || (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetCurPKMask() == UENetDef.PVP_ATTACK_MODEL.PVPMODEL_CONSORTIA) || flag))
		{
			float num2 = 999f;
			UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
			Dictionary<long, UEElsePlayer> playerDict = playerMan.GetPlayerDict();
			if (playerMan == null || playerDict == null)
			{
				num = 0L;
			}
			else if (flag)
			{
				num = hostPlayer.GetTabSelLeagueWarPlayer(num2, false);
			}
			else
			{
				List<long> list = new List<long>(playerDict.Keys);
				for (int i = 0; i < list.Count; i++)
				{
					UEElsePlayer uEElsePlayer = playerDict[list[i]];
					long cID = uEElsePlayer.CID;
					if (UEGlobal.GetHostPlayer().AttackableJudgeByID(cID) == TARGET_JUDGE.JUDGE_OK)
					{
						float distToHost = uEElsePlayer.DistToHost;
						if (((robot != null && robot.IsRunning()) || uEElsePlayer.IsInViewFrustum()) && distToHost < num2)
						{
							num2 = distToHost;
							num = cID;
						}
					}
				}
			}
		}
		if (num == 0 && !flag)
		{
			num = hostPlayer.GetTabSelNPC(fMinDist, new List<long>());
		}
		if (num == 0 && robot != null && robot.IsRunning() && UEPlayerUtil.IsHostInPVEInstance())
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				UETaskDef.ActiveTask activeRegionTask = hostTaskMan.GetActiveRegionTask();
				if (activeRegionTask != null)
				{
					UETaskUtil.HandleTaskHelpOperation(activeRegionTask.taskTID);
				}
			}
		}
		return num;
	}

	private Vector3 GetSkillPushDir()
	{
		if (hostPlayer == null)
		{
			return Vector3.zero;
		}
		UEHostFSM.MovePushInfo pushInfo = hostPlayer.FSM.PushInfo;
		return (!pushInfo.ValidPush) ? hostPlayer.GetDir() : pushInfo.PushDir;
	}
}
