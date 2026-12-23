using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEMaidStateFunritureInteraction : UEMaidState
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

	public UEMaidStateFunritureInteraction(UEMaidFSM fsm)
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
		if (mMaid != null)
		{
			mMaid.EndFurnitureInteraction();
		}
		ResetState();
	}

	public void RoteToInteract(UEHomeFurnitureObjBase furnitureobj, bool isEnter)
	{
		mfurnitureObj = furnitureobj;
		isEnterHome = isEnter;
		state = ((!isEnterHome) ? State.ROTE_AND_PREPARE : State.IDLE);
		if (mMaid == null || mMaid.GetActiveEntity() == null || mfurnitureObj == null || furnitureobj.InteractOperate == null || mCount == null || mMaid.furnitureInteract == null)
		{
			return;
		}
		UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = furnitureobj.InteractOperate.GetFurnitureHang(mMaid.furnitureInteract.hangInteractId) as UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT;
		if (fURNITTURE_HANG_POINT_INTERACT != null)
		{
			Transform modelTransform = mMaid.GetActiveEntity().GetModelTransform("CC_Ride");
			if (modelTransform != null)
			{
				mMaid.SetDestDir(fURNITTURE_HANG_POINT_INTERACT.GetHangRoteDir(modelTransform, mMaid.ObjTransform));
				mCount.Reset();
			}
		}
	}

	public override bool Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mfurnitureObj != null && mfurnitureObj.InteractOperate != null && mMaid != null && mMaid.furnitureInteract != null && mfurnitureObj.GetActiveEntity() != null && mMaid.GetActiveEntity() != null && mfurnitureObj.mModelLoadAll)
		{
			int hangInteractId = mMaid.furnitureInteract.hangInteractId;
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
						if (mMaid != null)
						{
							state = State.BEGIN;
							mMaid.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
							mMaid.PlayAction(PLAYER_ACTION.ACT_HOME_WALK_STOP, false, true);
							mCount.Reset();
						}
					}
					else
					{
						mMaid.PlayAction(PLAYER_ACTION.ACT_HOME_WALK);
					}
					break;
				case State.BEGIN:
					if (!isBeginPlayOnce)
					{
						isBeginPlayOnce = true;
						UELogMan.LogError("INTERATION begin");
						if (mMaid != null && mfurnitureObj != null && mfurnitureObj.GetActiveEntity() != null && mMaid.GetActiveEntity() != null)
						{
							mfurnitureObj.GetActiveEntity().AddEntityAttacher(UEModelBoneDef.HomeFurnitureHanger[hangInteractId], mMaid.GetActiveEntity(), UEModelBoneDef.HHHomeFurniture[hangInteractId], "CC_Ride");
							mMaid.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation, true);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.beginning_operation, true);
							mMaid.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation, true);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.circular_operation, true);
							UELogMan.LogError(string.Concat("家具动作:", fURNITTURE_HANG_POINT_INTERACT.beginning_operation, " 人物动作: ", fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation));
						}
					}
					else
					{
						bool flag3 = false;
						bool flag4 = false;
						string playerActionName2 = UEGlobal.GetActionNames().GetPlayerActionName(fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation);
						if (mMaid != null && mMaid.GetActiveEntity() != null && !mMaid.GetActiveEntity().IsActionPlaying(playerActionName2))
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
						if (isEnterHome && mMaid != null && mfurnitureObj != null && mfurnitureObj.GetActiveEntity() != null && mMaid.GetActiveEntity() != null)
						{
							mfurnitureObj.GetActiveEntity().AddEntityAttacher(UEModelBoneDef.HomeFurnitureHanger[hangInteractId], mMaid.GetActiveEntity(), UEModelBoneDef.HHHomeFurniture[hangInteractId], "CC_Ride");
							mMaid.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation, true);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.circular_operation, true);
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
						if (mMaid != null && mfurnitureObj != null && mfurnitureObj.GetActiveEntity() != null && mMaid.GetActiveEntity() != null)
						{
							mMaid.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.ending_operation);
							mMaid.GetActiveEntity().StopChannelActionForce(UEACTIONLAYER.STANDBY_LAYER);
						}
						break;
					}
					bool flag = false;
					bool flag2 = false;
					string playerActionName = UEGlobal.GetActionNames().GetPlayerActionName(fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation);
					if (mMaid != null && mMaid.GetActiveEntity() != null && !mMaid.GetActiveEntity().IsActionPlaying(playerActionName))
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
