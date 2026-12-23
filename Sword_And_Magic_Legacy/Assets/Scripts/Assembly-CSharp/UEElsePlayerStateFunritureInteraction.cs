using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEElsePlayerStateFunritureInteraction : UEElsePlayerState
{
	public enum State
	{
		NONE = 0,
		ROTE_AND_PREPARE = 1,
		BEGIN = 2,
		IDLE = 3,
		END = 4
	}

	public State state;

	public bool isEnterHome;

	public UEHomeFurnitureObjBase mfurnitureObj;

	private UECounter mCount = new UECounter();

	private const int SET_DIR_TIME = 500;

	public bool isBeginPlayOnce;

	public bool isCyclePlayOnce;

	public bool isEndPlayOnce;

	public UEElsePlayerStateFunritureInteraction(UEElsePlayerFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_FURNITURE_INTERACTION;
		ResetState();
	}

	public override void ResetState()
	{
		mCount.period = 500u;
		mCount.Reset();
		state = State.NONE;
		isBeginPlayOnce = false;
		isCyclePlayOnce = false;
		isEndPlayOnce = false;
		isEnterHome = false;
		base.ResetState();
	}

	public override EVENT_RET OnEvent_FrunitureInteraction()
	{
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
		if (mElsePlayer != null)
		{
			mElsePlayer.EndFurnitureInteraction();
		}
		ResetState();
	}

	public void RoteToInteract(UEHomeFurnitureObjBase furnitureobj, bool isEnter)
	{
		mfurnitureObj = furnitureobj;
		isEnterHome = isEnter;
		state = ((!isEnterHome) ? State.ROTE_AND_PREPARE : State.IDLE);
		if (mElsePlayer == null || mElsePlayer.GetActiveEntity() == null || mfurnitureObj == null || furnitureobj.InteractOperate == null || mCount == null || mElsePlayer.furnitureInteract == null)
		{
			return;
		}
		UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = furnitureobj.InteractOperate.GetFurnitureHang(mElsePlayer.furnitureInteract.hangInteractId) as UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT;
		if (fURNITTURE_HANG_POINT_INTERACT != null)
		{
			Transform modelTransform = mElsePlayer.GetActiveEntity().GetModelTransform("CC_Ride");
			if (modelTransform != null)
			{
				mElsePlayer.SetDestDir(fURNITTURE_HANG_POINT_INTERACT.GetHangRoteDir(modelTransform, mElsePlayer.ObjTransform));
				mCount.Reset();
			}
		}
	}

	public override bool Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mfurnitureObj != null && mfurnitureObj.InteractOperate != null && mElsePlayer != null && mElsePlayer.furnitureInteract != null && mfurnitureObj.GetActiveEntity() != null && mElsePlayer.GetActiveEntity() != null && mfurnitureObj.mModelLoadAll)
		{
			int hangInteractId = mElsePlayer.furnitureInteract.hangInteractId;
			UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = mfurnitureObj.InteractOperate.GetFurnitureHang(hangInteractId) as UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT;
			if (fURNITTURE_HANG_POINT_INTERACT != null)
			{
				switch (state)
				{
				case State.ROTE_AND_PREPARE:
					if (mCount == null)
					{
						break;
					}
					if (mCount.IncCounter(deltime))
					{
						if (mElsePlayer != null)
						{
							state = State.BEGIN;
							mElsePlayer.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
							mElsePlayer.PlayAction(PLAYER_ACTION.ACT_HOME_WALK_STOP, false, true);
							mCount.Reset();
						}
					}
					else
					{
						mElsePlayer.PlayAction(PLAYER_ACTION.ACT_HOME_WALK);
					}
					break;
				case State.BEGIN:
					if (!isBeginPlayOnce)
					{
						isBeginPlayOnce = true;
						UELogMan.LogError("INTERATION begin");
						if (mfurnitureObj != null && mElsePlayer != null && mfurnitureObj.GetActiveEntity() != null && mElsePlayer.GetActiveEntity() != null)
						{
							mfurnitureObj.GetActiveEntity().AddEntityAttacher(UEModelBoneDef.HomeFurnitureHanger[hangInteractId], mElsePlayer.GetActiveEntity(), UEModelBoneDef.HHHomeFurniture[hangInteractId], "CC_Ride");
							mElsePlayer.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation, true);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.beginning_operation, true);
							mElsePlayer.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation, true);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.circular_operation, true);
							UELogMan.LogError(string.Concat("家具动作:", fURNITTURE_HANG_POINT_INTERACT.beginning_operation, " 人物动作: ", fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation));
						}
					}
					else
					{
						bool flag3 = false;
						bool flag4 = false;
						string playerActionName2 = UEGlobal.GetActionNames().GetPlayerActionName(fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation);
						if (mElsePlayer.GetActiveEntity() != null && !mElsePlayer.GetActiveEntity().IsActionPlaying(playerActionName2))
						{
							flag4 = true;
						}
						string nPCActionName2 = UEGlobal.GetActionNames().GetNPCActionName(fURNITTURE_HANG_POINT_INTERACT.beginning_operation);
						if (mfurnitureObj != null && mfurnitureObj.GetActiveEntity() != null && !mfurnitureObj.GetActiveEntity().IsActionPlaying(nPCActionName2))
						{
							flag3 = true;
						}
						if (flag3 && flag4)
						{
							state = State.IDLE;
						}
					}
					break;
				case State.IDLE:
					if (!isCyclePlayOnce)
					{
						if (isEnterHome && mElsePlayer != null && mfurnitureObj != null && mfurnitureObj.GetActiveEntity() != null && mElsePlayer.GetActiveEntity() != null)
						{
							mfurnitureObj.GetActiveEntity().AddEntityAttacher(UEModelBoneDef.HomeFurnitureHanger[hangInteractId], mElsePlayer.GetActiveEntity(), UEModelBoneDef.HHHomeFurniture[hangInteractId], "CC_Ride");
							mElsePlayer.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.circular_operation);
						}
						isCyclePlayOnce = true;
						UELogMan.LogMsg("INTERATION Cycle");
					}
					break;
				case State.END:
				{
					if (!isEndPlayOnce)
					{
						isEndPlayOnce = true;
						UELogMan.LogError("INTERATION END");
						if (mfurnitureObj != null && mElsePlayer != null && mfurnitureObj.GetActiveEntity() != null && mElsePlayer.GetActiveEntity() != null)
						{
							mElsePlayer.GetActiveEntity().StopChannelActionForce(UEACTIONLAYER.STANDBY_LAYER);
							mElsePlayer.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.ending_operation);
						}
						break;
					}
					bool flag = false;
					bool flag2 = false;
					string playerActionName = UEGlobal.GetActionNames().GetPlayerActionName(fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation);
					if (mElsePlayer != null && mElsePlayer.GetActiveEntity() != null && !mElsePlayer.GetActiveEntity().IsActionPlaying(playerActionName))
					{
						flag2 = true;
					}
					string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(fURNITTURE_HANG_POINT_INTERACT.ending_operation);
					if (mfurnitureObj != null && mfurnitureObj.GetActiveEntity() != null && !mfurnitureObj.GetActiveEntity().IsActionPlaying(nPCActionName))
					{
						flag = true;
					}
					if (flag && flag2)
					{
						ChangeToStand();
					}
					break;
				}
				}
			}
		}
		return true;
	}
}
