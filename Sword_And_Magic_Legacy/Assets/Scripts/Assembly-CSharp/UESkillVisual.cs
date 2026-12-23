using System.Collections.Generic;
using GNETSKILL;
using UEEngine;
using UENPCDef;
using UEPlayerDef;
using UnityEngine;

public class UESkillVisual
{
	public enum MoveSourceType
	{
		NONE = 0,
		SKILL = 1,
		CONTROLLED = 2
	}

	public enum MoveType
	{
		LINEAR = 0,
		TELEPORT = 1,
		JUMP = 2,
		NONE = 3
	}

	public enum MoveDir
	{
		forward = 0,
		backward = 1
	}

	public class CurSkillInfo
	{
		public int idSkill;

		public bool isLastProcess;

		public bool isCtrlCameraFace;

		public SkillCameraFaceAdjustType curSkillCamAdjType;

		public float cam_modify_pitch;

		public float cam_modify_yaw;

		public float cam_modify_distance;

		public float cam_modify_pitch_speed;

		public float cam_modify_yaw_speed;

		public float cam_modify_distance_speed;

		public float saved_cam_dis;

		public float saved_cam_yaw;

		public float saved_cam_pitch;

		public bool isInitOver;

		public bool isFinished;

		public UECounter _processCounter = new UECounter();
	}

	public class MoveParam
	{
		public MoveSourceType moveSrcType;

		public MoveDir moveDir;

		public bool isPlayedOnGround;

		public MoveType moveType;

		public UECounter moveCnt = new UECounter();

		public Vector3 fromPos;

		public Vector3 toPos;

		public Vector3 moveDirH;

		public Vector3 lastRealPos;

		public float speedH;

		public float speedVStart;

		public float upTime;

		public float floatTime;

		public float downTime;

		public float gravityUp;

		public float gravityDown;

		public float maxHeight;

		public float curHeight;
	}

	private CurSkillInfo playInfo;

	private MoveParam moveInfo;

	private UEObject creature;

	private float lastHeight;

	public UESkillVisual(UEObject creature)
	{
		this.creature = creature;
		playInfo = new CurSkillInfo();
		moveInfo = new MoveParam();
		lastHeight = -1f;
	}

	public bool IsCurSkillValid()
	{
		if (playInfo.isInitOver && !playInfo.isFinished)
		{
			return true;
		}
		return false;
	}

	public bool IsControlCamFace()
	{
		if (!IsCurSkillValid())
		{
			return false;
		}
		return playInfo.isCtrlCameraFace;
	}

	public void ShowSkillVisual(EventParamPerform param)
	{
		if (param == null)
		{
			return;
		}
		StopSkill();
		playInfo.isFinished = false;
		SkillExpTypes.SKILL_ESSENCE essence = param.skill.GetEssence();
		SkillExpTypes.SKILL_PROCESS processByIndex = param.skill.GetProcessByIndex(param.nPerform);
		if (essence == null || processByIndex == null)
		{
			return;
		}
		playInfo.idSkill = param.skill.GetSkillID();
		playInfo.isLastProcess = param.nPerform == essence.process_id.Length - 1;
		if (processByIndex.player_dir_adjust == 1)
		{
			creature.LockFaceTo(0L, 0u);
			if (param.movePos != UEGlobal.INVALID_POS)
			{
				Vector3 dir = param.movePos - creature.GetPos();
				dir.y = 0f;
				if (dir.magnitude > 0.01f)
				{
					if (creature.IsPlayer())
					{
						creature.SetDestDir(dir, 0u);
					}
					else
					{
						creature.SetDestDir(dir);
					}
				}
			}
			else if (param.skill.GetSelectType() == SKILL_SELECT_TYPE.SELECT_TARGET_BEGIN && param.nPerform == 0)
			{
				Vector3 dir2 = creature.GetDir();
				creature.GetHDirToSelTarget(ref dir2);
				if (creature.IsPlayer())
				{
					creature.SetDestDir(dir2, 0u);
				}
				else
				{
					creature.SetDestDir(dir2);
				}
			}
		}
		else if (param.nPerform == 0 && param.skill.GetSelectType() == SKILL_SELECT_TYPE.SELECT_TARGET)
		{
			uint time = 10000u;
			creature.LockFaceTo(param.idTarget, time);
			if (creature.IsPlayer())
			{
				Vector3 dir3 = creature.GetDir();
				creature.GetHDirToSelTarget(ref dir3);
				creature.SetDestDir(dir3, 0u);
			}
		}
		if (creature.IsHostPlayer())
		{
			if (UEGlobal.GetConfig().GameSet.modifyCamWhenCastSkill)
			{
				playInfo.curSkillCamAdjType = (SkillCameraFaceAdjustType)processByIndex.camera_adjust;
				if (playInfo.curSkillCamAdjType != SkillCameraFaceAdjustType.NONE && playInfo.curSkillCamAdjType != SkillCameraFaceAdjustType.RESERVED)
				{
					playInfo.isCtrlCameraFace = true;
					UEGameCamCtrl gameCamCtrl = UEGlobal.GetCamCtrlMan().GetGameCamCtrl();
					if (gameCamCtrl != null)
					{
						playInfo.saved_cam_dis = gameCamCtrl.GetDestDistance();
						playInfo.saved_cam_pitch = gameCamCtrl.GetDestPitch();
						playInfo.saved_cam_yaw = gameCamCtrl.GetDestYaw();
					}
				}
				else
				{
					playInfo.isCtrlCameraFace = false;
				}
			}
			SkillCameraFaceAdjustType curSkillCamAdjType = playInfo.curSkillCamAdjType;
			if (curSkillCamAdjType == SkillCameraFaceAdjustType.CAM_ANIMATION)
			{
				string name = processByIndex.GetName();
				if (!string.IsNullOrEmpty(name))
				{
					UEGlobal.GetGameRun().CamCtrlMan.PlayCamAnimation(new List<string> { name }, UEGlobal.GetHostPlayer(), true);
				}
			}
		}
		playInfo._processCounter.Reset();
		playInfo._processCounter.period = param.dwDuration;
		string actName = param.skill.GetActName(param.nPerform);
		if (!string.IsNullOrEmpty(actName))
		{
			UEEntity entity = null;
			UEPlayer uEPlayer = null;
			if (param.idTarget > 0)
			{
				if (UENetDef.IsNPCID(param.idTarget))
				{
					UENPC nPC = UEGlobal.GetNPC(param.idTarget);
					if (nPC != null)
					{
						entity = nPC.GetActiveEntity();
					}
				}
				else if (UENetDef.IsPlayerID(param.idTarget))
				{
					uEPlayer = UEGlobal.GetPlayer(param.idTarget);
					if (uEPlayer != null)
					{
						entity = uEPlayer.PlayerEntity;
					}
				}
			}
			SkillATTParam att = new SkillATTParam(entity, param.castPos);
			creature.PlaySkillAction(actName, true, param.skill.GetActTime(param.nPerform), att);
			if (uEPlayer != null)
			{
				SkillATTParam att2 = new SkillATTParam(entity, param.castPos);
				if (uEPlayer.Servant != null)
				{
					uEPlayer.Servant.PlaySkillAction(param.skill.GetServantActName(param.nPerform), true, param.skill.GetServantActTime(), att2);
				}
				SkillATTParam att3 = new SkillATTParam(entity, param.castPos);
				if (uEPlayer.Following != null)
				{
					uEPlayer.Following.PlaySkillAction(param.skill.GetFollowingActName(param.nPerform), true, param.skill.GetFollowingActTime(), att3);
				}
			}
		}
		if (processByIndex.move_type != 0 && param.movePos != UEGlobal.INVALID_POS)
		{
			MoveParam moveParam = new MoveParam();
			moveParam.moveSrcType = MoveSourceType.SKILL;
			moveParam.moveType = (MoveType)processByIndex.move_style;
			moveParam.moveCnt.period = param.dwDuration;
			float num = (float)param.dwDuration * 0.001f;
			moveParam.fromPos = creature.GetPos();
			moveParam.toPos = param.movePos;
			moveParam.lastRealPos = moveParam.fromPos;
			moveParam.moveDirH = moveParam.toPos - moveParam.fromPos;
			moveParam.moveDirH.y = 0f;
			moveParam.speedH = moveParam.moveDirH.magnitude / num;
			moveParam.moveDirH.Normalize();
			if (moveParam.moveType == MoveType.JUMP)
			{
				moveParam.upTime = num * 0.7f;
				float num2 = num * 0.15f;
				moveParam.maxHeight = processByIndex.move_param;
				moveParam.gravityUp = moveParam.maxHeight * 2f / (moveParam.upTime * moveParam.upTime);
				moveParam.speedVStart = moveParam.gravityUp * moveParam.upTime;
				moveParam.gravityDown = moveParam.maxHeight * 2f / (num2 * num2);
				moveParam.floatTime = num - num2;
			}
			PlayMoveParam(moveParam);
		}
		playInfo.isInitOver = true;
	}

	public void PlayMoveParam(MoveParam moveParam)
	{
		if (moveParam == null)
		{
			return;
		}
		creature.SetServerPos(moveParam.toPos);
		if (moveInfo.moveSrcType != MoveSourceType.NONE)
		{
			lastHeight = moveInfo.curHeight;
		}
		else
		{
			lastHeight = -1f;
		}
		if (moveParam.moveSrcType == MoveSourceType.CONTROLLED)
		{
			Vector3 dir = moveParam.toPos - moveParam.fromPos;
			dir.y = 0f;
			if (dir.magnitude >= 0.01f)
			{
				if (moveParam.moveDir == MoveDir.backward)
				{
					dir *= -1f;
				}
				creature.LockFaceTo(0L, 0u);
				creature.SetDestDir(dir, 0u);
			}
		}
		moveInfo = moveParam;
	}

	public bool IsCtrlCamDist()
	{
		if (!IsCurSkillValid() || !playInfo.isCtrlCameraFace)
		{
			return false;
		}
		if (playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.FAR_CAM_DISTANCE || playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.NEAR_CAM_DISTANCE)
		{
			return true;
		}
		return false;
	}

	public float SetCamDist(float curDist, float farDist, float nearDist)
	{
		if (!IsCurSkillValid() || !playInfo.isCtrlCameraFace)
		{
			return curDist;
		}
		if (playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.FAR_CAM_DISTANCE)
		{
			return farDist;
		}
		if (playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.NEAR_CAM_DISTANCE)
		{
			return nearDist;
		}
		return curDist;
	}

	public void Tick(uint delTime)
	{
		TickProcessTime(delTime);
		TickMove(delTime);
	}

	private void TickMove(uint delTime)
	{
		if (moveInfo.moveSrcType == MoveSourceType.NONE)
		{
			return;
		}
		if (!moveInfo.moveCnt.IncCounter(delTime))
		{
			switch (moveInfo.moveType)
			{
			case MoveType.LINEAR:
			case MoveType.JUMP:
			{
				float num = (float)moveInfo.moveCnt.counter * 0.001f;
				float num2 = 0f;
				Vector3 pos = creature.GetPos();
				if (moveInfo.moveType == MoveType.JUMP)
				{
					if (num <= moveInfo.upTime && num > 0f)
					{
						num2 = moveInfo.speedVStart * num - 0.5f * moveInfo.gravityUp * num * num;
						if (lastHeight > 0f)
						{
							num2 = lastHeight + (num2 - lastHeight) * num / moveInfo.upTime;
						}
					}
					else if (num <= moveInfo.floatTime)
					{
						lastHeight = -1f;
						num2 = moveInfo.maxHeight;
					}
					else if (num > moveInfo.floatTime && num <= moveInfo.downTime)
					{
						if (!moveInfo.isPlayedOnGround && moveInfo.downTime - num <= 0.3f)
						{
							if (creature.IsPlayer())
							{
								UEPlayer uEPlayer = creature as UEPlayer;
								if (uEPlayer != null)
								{
									uEPlayer.PlayAction(PLAYER_ACTION.ACT_LIE_TO_STAND);
								}
							}
							else if (creature.IsNPC())
							{
								UENPC uENPC = creature as UENPC;
								if (uENPC != null)
								{
									uENPC.PlayAction(NPC_ACTION.ACT_LIE_TO_STAND);
								}
							}
							moveInfo.isPlayedOnGround = true;
						}
						lastHeight = -1f;
						float num3 = num - moveInfo.floatTime;
						num2 = moveInfo.maxHeight - 0.5f * moveInfo.gravityDown * num3 * num3;
					}
					moveInfo.curHeight = num2;
				}
				else if (lastHeight > 0f)
				{
					num2 = lastHeight * (1f - (float)moveInfo.moveCnt.counter / ((float)moveInfo.moveCnt.period * 0.5f));
					if (num2 <= 0f)
					{
						lastHeight = -1f;
					}
					else
					{
						moveInfo.curHeight = num2;
					}
				}
				ObjectMoveCD objectMoveCD = new ObjectMoveCD();
				objectMoveCD.Pos = moveInfo.lastRealPos;
				objectMoveCD.Dir = moveInfo.moveDirH;
				objectMoveCD.Velocity = moveInfo.speedH;
				objectMoveCD.TimeSec = (float)delTime * 0.001f;
				objectMoveCD.TraceGnd = true;
				UECollision.ObjectGroundMove(objectMoveCD);
				pos = objectMoveCD.Pos;
				moveInfo.lastRealPos = pos;
				if (moveInfo.moveType == MoveType.JUMP || lastHeight > 0f)
				{
					pos.y += num2;
				}
				creature.SetPos(pos);
				break;
			}
			case MoveType.TELEPORT:
				creature.SetPos(moveInfo.toPos);
				moveInfo.moveSrcType = MoveSourceType.NONE;
				lastHeight = -1f;
				break;
			}
		}
		else
		{
			creature.SetPos(moveInfo.toPos);
			if (moveInfo.moveSrcType == MoveSourceType.CONTROLLED)
			{
				creature.LockFaceTo(creature.GetSelTarget(), 400u);
			}
			moveInfo.moveSrcType = MoveSourceType.NONE;
			lastHeight = -1f;
		}
	}

	public void StopSkillMove()
	{
		if (moveInfo.moveSrcType != MoveSourceType.NONE)
		{
			creature.SetPos(moveInfo.toPos);
			lastHeight = -1f;
			moveInfo.moveSrcType = MoveSourceType.NONE;
		}
	}

	private void TickProcessTime(uint delTime)
	{
		if (IsCurSkillValid() && playInfo._processCounter.IncCounter(delTime))
		{
			playInfo.isCtrlCameraFace = false;
			StopSkill();
		}
	}

	public bool IsMoving()
	{
		return moveInfo.moveSrcType != MoveSourceType.NONE;
	}

	public void StopSkill(bool forceStop = false)
	{
		if (!IsCurSkillValid())
		{
			return;
		}
		if (creature.IsHostPlayer())
		{
			if (playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.FAR_CAM_DISTANCE || playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.NEAR_CAM_DISTANCE || playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.RESERVED)
			{
				UEGameCamCtrl gameCamCtrl = UEGlobal.GetCamCtrlMan().GetGameCamCtrl();
				if (gameCamCtrl != null)
				{
					gameCamCtrl.SetGameCamParam(playInfo.saved_cam_dis, playInfo.saved_cam_yaw, playInfo.saved_cam_pitch);
				}
			}
			if ((playInfo.isLastProcess || forceStop) && playInfo.curSkillCamAdjType == SkillCameraFaceAdjustType.CAM_ANIMATION)
			{
				UEGlobal.GetGameRun().CamCtrlMan.StopCamAnimation();
			}
		}
		if (playInfo.isLastProcess || forceStop)
		{
			creature.StopLayerAction(UEACTIONLAYER.SKILL_LAYER);
		}
		playInfo.isInitOver = false;
		playInfo.isFinished = true;
	}

	public void StopSkillVisualForDead()
	{
		if (playInfo.isInitOver && !playInfo.isFinished)
		{
			creature.StopLayerAction(UEACTIONLAYER.SKILL_LAYER);
		}
	}
}
