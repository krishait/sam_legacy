using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class UEHostStateFunritureInteraction : UEHostState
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

	public UEHomeFurnitureObjBase mfurnitureObj;

	private UECounter mCount = new UECounter();

	private const int SET_DIR_TIME = 200;

	public bool isBeginPlayOnce;

	public bool isCyclePlayOnce;

	public bool isEndPlayOnce;

	public bool endMsgSendOnce;

	public UEHostStateFunritureInteraction(UEHostFSM fsm)
		: base(fsm)
	{
		base.idState = STATE_ID.STATE_FURNITURE_INTERACTION;
		ResetState();
	}

	public override void ResetState()
	{
		mCount.period = 200u;
		mCount.Reset();
		state = State.NONE;
		isBeginPlayOnce = false;
		isCyclePlayOnce = false;
		isEndPlayOnce = false;
		endMsgSendOnce = false;
		base.ResetState();
	}

	public override EVENT_RET OnEvent_FrunitureInteraction()
	{
		if (mHostPlayer != null && mHostPlayer.PrepareFighting)
		{
			mHostPlayer.LeavePrepareFighting();
		}
		return EVENT_RET.PROCESSED;
	}

	public override void BeforeLeaveState(STATE_ID nextState, EVENT_ID evt)
	{
		base.BeforeLeaveState(nextState, evt);
		UEGlobal.GetUIMan().CloseDialog<DlgFurnitureExit>();
		if (mHostPlayer != null)
		{
			mHostPlayer.EndFurnitureInteraction();
		}
		ResetState();
	}

	public void RoteToInteract(UEHomeFurnitureObjBase furnitureobj, bool isEnter)
	{
		mfurnitureObj = furnitureobj;
		if (mHostPlayer == null || mHostPlayer.GetActiveEntity() == null || mfurnitureObj == null || furnitureobj.InteractOperate == null || mCount == null || mHostPlayer.furnitureInteract == null)
		{
			return;
		}
		UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = furnitureobj.InteractOperate.GetFurnitureHang(mHostPlayer.furnitureInteract.hangInteractId) as UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT;
		if (fURNITTURE_HANG_POINT_INTERACT != null)
		{
			Transform modelTransform = mHostPlayer.GetActiveEntity().GetModelTransform("CC_Ride");
			if (modelTransform != null)
			{
				mHostPlayer.SetDestDir(fURNITTURE_HANG_POINT_INTERACT.GetHangRoteDir(modelTransform, mHostPlayer.ObjTransform));
				state = State.ROTE_AND_PREPARE;
				mCount.Reset();
			}
		}
	}

	public override bool Tick(uint deltime)
	{
		base.Tick(deltime);
		if (mfurnitureObj != null && mfurnitureObj.InteractOperate != null && mHostPlayer.furnitureInteract != null)
		{
			int hangInteractId = mHostPlayer.furnitureInteract.hangInteractId;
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
						if (mHostPlayer != null)
						{
							state = State.BEGIN;
							mHostPlayer.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
							mHostPlayer.PlayAction(PLAYER_ACTION.ACT_HOME_WALK_STOP, false, true);
							mCount.Reset();
						}
					}
					else
					{
						mHostPlayer.PlayAction(PLAYER_ACTION.ACT_HOME_WALK);
					}
					break;
				case State.BEGIN:
					if (!isBeginPlayOnce)
					{
						isBeginPlayOnce = true;
						UELogMan.LogError("INTERATION begin");
						if (mfurnitureObj.GetActiveEntity() != null && mHostPlayer.GetActiveEntity() != null)
						{
							mfurnitureObj.GetActiveEntity().AddEntityAttacher(UEModelBoneDef.HomeFurnitureHanger[hangInteractId], mHostPlayer.GetActiveEntity(), UEModelBoneDef.HHHomeFurniture[hangInteractId], "CC_Ride");
							mHostPlayer.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation, true);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.beginning_operation, true);
							mHostPlayer.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation, true);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.circular_operation, true);
							UELogMan.LogError(string.Concat("家具动作:", fURNITTURE_HANG_POINT_INTERACT.beginning_operation, " 人物动作: ", fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation));
						}
					}
					else
					{
						bool flag3 = false;
						bool flag4 = false;
						string playerActionName2 = UEGlobal.GetActionNames().GetPlayerActionName(fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation);
						if (mHostPlayer.GetActiveEntity() != null && !mHostPlayer.GetActiveEntity().IsActionPlaying(playerActionName2))
						{
							flag4 = true;
						}
						string nPCActionName2 = UEGlobal.GetActionNames().GetNPCActionName(fURNITTURE_HANG_POINT_INTERACT.beginning_operation);
						if (mfurnitureObj.GetActiveEntity() != null && !mfurnitureObj.GetActiveEntity().IsActionPlaying(nPCActionName2))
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
				{
					if (!isCyclePlayOnce)
					{
						isCyclePlayOnce = true;
						UELogMan.LogMsg("INTERATION Cycle");
						if (fURNITTURE_HANG_POINT_INTERACT.circular_sound == 1)
						{
							UEWorld curWorld = UEGlobal.GetCurWorld();
							if (curWorld != null)
							{
								UEInstance insanceConf = UEGlobal.GetInsanceConf();
								if (insanceConf != null)
								{
									InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(curWorld.InstanceID);
									if (instanceInfo != null)
									{
										UEEngineRoot.SoundMan.StopMusic(instanceInfo.BackMusic);
									}
								}
							}
						}
						UELogMan.LogError(string.Concat("家具动作:", fURNITTURE_HANG_POINT_INTERACT.circular_operation, " 人物动作: ", fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation));
					}
					DlgFurnitureExit dialog = UEGlobal.GetUIMan().GetDialog<DlgFurnitureExit>();
					if (dialog == null)
					{
						dialog = UEGlobal.GetUIMan().OpenDialog<DlgFurnitureExit>();
						if (dialog != null)
						{
							FURNITURE_CONFIG.InteractEvent eventType = FURNITURE_CONFIG.InteractEvent.NONE;
							if (mfurnitureObj != null && mfurnitureObj.mFurnitureConfig != null)
							{
								eventType = (FURNITURE_CONFIG.InteractEvent)mfurnitureObj.mFurnitureConfig.furniture_interact_event;
							}
							dialog.SetEventType(eventType);
						}
					}
					if (!endMsgSendOnce && mHostFSM.PushInfo.JoystickPush)
					{
						UEC2SCmd.HomeInteractionEnd();
						endMsgSendOnce = true;
					}
					break;
				}
				case State.END:
					if (!isEndPlayOnce)
					{
						isEndPlayOnce = true;
						UELogMan.LogError("INTERATION END");
						UEGame game = UEGlobal.GetGame();
						if (game != null && game.MusicMan != null)
						{
							game.MusicMan.PlayDefaultMusic();
						}
						if (mfurnitureObj.GetActiveEntity() != null && mHostPlayer.GetActiveEntity() != null)
						{
							mHostPlayer.PlayAction(fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation);
							mfurnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.ending_operation);
							mHostPlayer.GetActiveEntity().StopChannelActionForce(UEACTIONLAYER.STANDBY_LAYER);
							UELogMan.LogError(string.Concat("家具动作:", fURNITTURE_HANG_POINT_INTERACT.ending_operation, " 人物动作: ", fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation));
						}
					}
					else
					{
						bool flag = false;
						bool flag2 = false;
						string playerActionName = UEGlobal.GetActionNames().GetPlayerActionName(fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation);
						if (mHostPlayer.GetActiveEntity() != null && !mHostPlayer.GetActiveEntity().IsActionPlaying(playerActionName))
						{
							flag2 = true;
						}
						string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(fURNITTURE_HANG_POINT_INTERACT.ending_operation);
						if (mfurnitureObj.GetActiveEntity() != null && !mfurnitureObj.GetActiveEntity().IsActionPlaying(nPCActionName))
						{
							flag = true;
						}
						if (flag && flag2)
						{
							ChangeToStand();
						}
					}
					break;
				}
			}
		}
		return true;
	}
}
