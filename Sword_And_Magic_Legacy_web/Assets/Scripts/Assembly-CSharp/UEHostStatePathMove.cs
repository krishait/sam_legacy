using UEEngine;
using UnityEngine;

public class UEHostStatePathMove : UEHostState
{
	protected uint mConfID;

	protected int mCheckIdx;

	protected UECounter mCntStay;

	protected bool mMove;

	protected bool mFinished;

	protected uint mQTEID;

	protected float oriCamDestDis;

	public Vector3 PushDir { get; private set; }

	public UEHostStatePathMove(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_PATHMOVE;
		ResetState();
	}

	public override void ResetState()
	{
		base.ResetState();
		if (mCntStay == null)
		{
			mCntStay = new UECounter();
		}
		mMove = false;
		mFinished = false;
	}

	public override bool Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mFinished)
		{
			ChangeToStand();
			return true;
		}
		uint realTickTime = UEGlobal.GetGame().RealTickTime;
		UEBezierWalker pathMoveWalker = mHostPlayer.PathMoveWalker;
		if (pathMoveWalker != null && pathMoveWalker.Walking)
		{
			pathMoveWalker.Tick(realTickTime);
			Vector3 moveDir = pathMoveWalker.GetMoveDir();
			SPECIAL_MOVE specialMoveFlag = pathMoveWalker.GetSpecialMoveFlag();
			if (mHostPlayer.PathMoveType == 0)
			{
				mHostPlayer.TickPathMoveGround(moveDir, specialMoveFlag);
			}
			else
			{
				mHostPlayer.TickPathMoveFlyPose(realTickTime, moveDir, specialMoveFlag);
			}
			mHostPlayer.CheckPathMove(realTickTime, false);
			Vector3 pos = pathMoveWalker.GetPos();
			mHostPlayer.SetPos(pos);
			mHostPlayer.MoveCtrl.AddMoveTime(realTickTime);
			mHostPlayer.MoveCtrl.UpdateMoveStamp(pos, moveDir, false, false, true, specialMoveFlag);
		}
		else
		{
			if (mMove)
			{
				mMove = false;
				SPECIAL_MOVE spmove = ((pathMoveWalker != null) ? pathMoveWalker.GetSpecialMoveFlag(true) : SPECIAL_MOVE.SPECIAL_PM_NONE);
				mHostPlayer.PlaySpecialPathMoveAction(spmove);
				mHostPlayer.CheckPathMove(realTickTime, true);
				mHostPlayer.MoveCtrl.AddMoveTime(realTickTime);
				mHostPlayer.MoveCtrl.UpdateMoveStamp(mHostPlayer.GetPos(), mHostPlayer.GetDir(), false, true, true, spmove);
				UEC2SCmd.CmdPathMoveSegEnd(mHostPlayer.PathMoveTID, mHostPlayer.PathMoveIndex);
			}
			mCntStay.IncCounter(realTickTime);
			if (mCntStay.IsFull())
			{
				UEWorld curWorld = UEGlobal.GetCurWorld();
				PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(mConfID);
				UEScnDataBezier uEScnDataBezier = null;
				mCheckIdx++;
				if (curWorld != null && pathMoveConfig != null && mCheckIdx >= 0 && mCheckIdx < 5 && pathMoveConfig.check_points[mCheckIdx].mapid == curWorld.InstanceID)
				{
					uEScnDataBezier = curWorld.GetScnData(ScnDataType.SDT_BEZIER, pathMoveConfig.check_points[mCheckIdx].path_id) as UEScnDataBezier;
				}
				if (uEScnDataBezier != null)
				{
					OnBeginPathMove();
					mHostPlayer.PathMoveSampleIndex = 0;
				}
				else
				{
					mFinished = true;
					Vector3 dir = mHostPlayer.GetDir();
					dir.y = 0f;
					dir.Normalize();
					mHostPlayer.SetDir(dir);
				}
			}
		}
		return true;
	}

	public override EVENT_RET OnEvent_PathMove()
	{
		mConfID = mObjFSM.Param.Pathmove.tidConf;
		mCheckIdx = mObjFSM.Param.Pathmove.idxChk;
		if (mHostPlayer.PrepareFighting)
		{
			mHostPlayer.LeavePrepareFighting();
		}
		OnBeginPathMove();
		oriCamDestDis = -1f;
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
		if (uEGameCamCtrl != null)
		{
			oriCamDestDis = uEGameCamCtrl.GetDestDistance();
			uEGameCamCtrl.SetGameCamParam(uEGameCamCtrl.GetRealMaxDistance(), uEGameCamCtrl.GetDestYaw(), uEGameCamCtrl.GetDestPitch());
		}
		return EVENT_RET.PROCESSED;
	}

	private void OnBeginPathMove()
	{
		int num = ((UEGlobal.GetCurWorld() != null) ? UEGlobal.GetCurWorld().InstanceID : 0);
		PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(mConfID);
		if (pathMoveConfig == null || mCheckIdx < 0 || mCheckIdx >= 5 || pathMoveConfig.check_points[mCheckIdx].mapid != num)
		{
			mFinished = true;
			return;
		}
		mHostPlayer.MoveInfo.JumpCnt = 0;
		if (!mHostPlayer.BindBezier(mConfID, mCheckIdx))
		{
			mFinished = true;
			return;
		}
		mCntStay.period = (uint)pathMoveConfig.check_points[mCheckIdx].stay_time_on_end;
		mCntStay.Reset();
		UEBezierWalker pathMoveWalker = mHostPlayer.PathMoveWalker;
		pathMoveWalker.StartWalk(false, true);
		Vector3 dir;
		float curspd;
		float deltaspd;
		if (pathMoveWalker.Walking && pathMoveWalker.GetMoveDirSpeed(out dir, out curspd, out deltaspd))
		{
			mHostPlayer.StartPathMovePose(dir);
		}
		mQTEID = pathMoveConfig.check_points[mCheckIdx].qte_id;
		if (mQTEID != 0)
		{
			mCntStay.period = 999999u;
		}
		mMove = true;
	}

	private void ChangeToStand()
	{
		PushDir = Vector3.zero;
		mHostPlayer.OnEndPathMove();
		mHostPlayer.MoveCD.ResetCDInfo();
		mHostPlayer.MoveInfo.PosLock = false;
		Vector3 dir = mHostPlayer.GetDir();
		dir.y = 0f;
		dir.Normalize();
		mHostPlayer.SetDestDir(dir);
		ChangeCurState(STATE_ID.STATE_STAND, EVENT_ID.EVENT_STAND);
	}

	public void OnResultQTE()
	{
		mCntStay.period = 0u;
	}

	public void ForceEndPathMove()
	{
		mFinished = true;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		mHostPlayer.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
		if (oriCamDestDis > 0f)
		{
			UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetCurCtrlAsGame());
			if (uEGameCamCtrl != null)
			{
				uEGameCamCtrl.SetGameCamParam(oriCamDestDis, 0f, 0f);
			}
		}
		UEGlobal.GetGameRun().PostMessage(302, 0, 1);
	}
}
