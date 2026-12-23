using UEEngine;
using UENPCDef;
using UEPlayerDef;
using UnityEngine;

public class UEInteractFurnitureActionOperate : UEHangInteractOperate
{
	public class FURNITTURE_HANG_POINT_INTERACT : HANG_POINT_INTERACT
	{
		public NPC_ACTION beginning_operation;

		public NPC_ACTION ending_operation;

		public NPC_ACTION circular_operation;

		public int circular_sound;

		public PLAYER_ACTION personal_beginning_operation;

		public PLAYER_ACTION personal_ending_operation;

		public PLAYER_ACTION personal_circular_operation;

		public int end_face_to;

		public long isUsingPlayerId;
	}

	protected FURNITURE_CONFIG mFurnitureConfig;

	private const float INTERACTION_TRIGGER = 1.5f;

	public int MaxInterationNumSameTime;

	public UEHomeFurnitureObjBase furnitureObj;

	public UEInteractFurnitureActionOperate(UEHomeFurnitureObjBase obj)
		: base(obj)
	{
		furnitureObj = obj;
	}

	public int GetInteractionNum()
	{
		int num = 0;
		if (mObject != null && mObject.GetActiveEntity() != null)
		{
			for (int i = 0; i < UEModelBoneDef.HHHomeFurniture.Length; i++)
			{
				Transform modelTransform = mObject.GetActiveEntity().GetModelTransform(UEModelBoneDef.HHHomeFurniture[i]);
				if (modelTransform != null)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetInterationUsingNum()
	{
		int num = 0;
		if (mInteracts != null)
		{
			for (int i = 0; i < mInteracts.Count; i++)
			{
				FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = mInteracts[i] as FURNITTURE_HANG_POINT_INTERACT;
				if (fURNITTURE_HANG_POINT_INTERACT.isUsingPlayerId > 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public override void SetFurnitureHang()
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		mFurnitureConfig = dataMan.GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		if (mFurnitureConfig == null)
		{
			return;
		}
		InteractSize = GetInteractionNum();
		MaxInterationNumSameTime = mFurnitureConfig.interaction_number;
		for (int i = 0; i < InteractSize; i++)
		{
			FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = new FURNITTURE_HANG_POINT_INTERACT();
			fURNITTURE_HANG_POINT_INTERACT.beginning_operation = (NPC_ACTION)mFurnitureConfig.interation_infos[i].beginning_operation;
			fURNITTURE_HANG_POINT_INTERACT.ending_operation = (NPC_ACTION)mFurnitureConfig.interation_infos[i].ending_operation;
			fURNITTURE_HANG_POINT_INTERACT.circular_operation = (NPC_ACTION)mFurnitureConfig.interation_infos[i].circular_operation;
			fURNITTURE_HANG_POINT_INTERACT.personal_beginning_operation = (PLAYER_ACTION)mFurnitureConfig.interation_infos[i].personal_beginning_operation;
			fURNITTURE_HANG_POINT_INTERACT.personal_ending_operation = (PLAYER_ACTION)mFurnitureConfig.interation_infos[i].personal_ending_operation;
			if (mFurnitureConfig.interation_infos[i].personal_circular_operation == 0)
			{
				fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation = PLAYER_ACTION.ACT_INVALID;
			}
			else
			{
				fURNITTURE_HANG_POINT_INTERACT.personal_circular_operation = (PLAYER_ACTION)mFurnitureConfig.interation_infos[i].personal_circular_operation;
			}
			if (mFurnitureConfig.interation_infos[i].circular_sound > 0)
			{
				fURNITTURE_HANG_POINT_INTERACT.circular_sound = mFurnitureConfig.interation_infos[i].circular_sound;
			}
			fURNITTURE_HANG_POINT_INTERACT.end_face_to = mFurnitureConfig.interation_infos[i].end_face_to;
			if (mObject != null && mObject.GetActiveEntity() != null)
			{
				fURNITTURE_HANG_POINT_INTERACT.interactTransform = mObject.GetActiveEntity().GetModelTransform(UEModelBoneDef.HHHomeFurniture[i]);
			}
			mInteracts.Add(fURNITTURE_HANG_POINT_INTERACT);
		}
	}

	public override bool CanUse(int interactIndex)
	{
		if (GetInterationUsingNum() >= MaxInterationNumSameTime)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && (hostPlayer.BindMode == BIND_MODE.BIND_HUG || hostPlayer.BindMode == BIND_MODE.BIND_HUGGED))
		{
			return false;
		}
		if (mInteracts.Count > interactIndex && interactIndex >= 0)
		{
			FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = mInteracts[interactIndex] as FURNITTURE_HANG_POINT_INTERACT;
			if (fURNITTURE_HANG_POINT_INTERACT != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().furnitureInteract != null && fURNITTURE_HANG_POINT_INTERACT.isUsingPlayerId <= 0 && UEGlobal.GetHostPlayer().furnitureInteract.hangInteractId == -1 && fURNITTURE_HANG_POINT_INTERACT.DistToHostH < 1.5f)
			{
				string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(fURNITTURE_HANG_POINT_INTERACT.beginning_operation);
				string nPCActionName2 = UEGlobal.GetActionNames().GetNPCActionName(fURNITTURE_HANG_POINT_INTERACT.circular_operation);
				string nPCActionName3 = UEGlobal.GetActionNames().GetNPCActionName(fURNITTURE_HANG_POINT_INTERACT.ending_operation);
				if (!furnitureObj.GetActiveEntity().IsActionPlaying(nPCActionName) && !furnitureObj.GetActiveEntity().IsActionPlaying(nPCActionName2) && !furnitureObj.GetActiveEntity().IsActionPlaying(nPCActionName3))
				{
					return base.CanUse(interactIndex);
				}
			}
		}
		return false;
	}

	public override void InitEvent(int interactIndex)
	{
		if (mInteracts.Count > interactIndex && interactIndex >= 0)
		{
			DlgFurnitureMsg dlgFurnitureMsg = UEGlobal.GetUIMan().OpenDialog<DlgFurnitureMsg>();
			if (dlgFurnitureMsg != null && furnitureObj != null && mInteracts.Count > interactIndex && mInteracts[interactIndex] != null && mInteracts[interactIndex].interactTransform != null)
			{
				base.InitEvent(interactIndex);
				dlgFurnitureMsg.CreateFurnitureHangMsg(furnitureObj.MID, interactIndex, mInteracts[interactIndex].interactTransform.position, MoveToInteraction);
			}
		}
	}

	public override void DeleteEvent()
	{
		DlgFurnitureMsg dialog = UEGlobal.GetUIMan().GetDialog<DlgFurnitureMsg>();
		if (dialog != null && furnitureObj != null && effectInteractIndex >= 0 && mInteracts.Count > effectInteractIndex)
		{
			dialog.DeleteFurnitureHangMsg(furnitureObj.MID);
		}
		base.DeleteEvent();
	}

	public override void OnEvent()
	{
		base.OnEvent();
		if (mInteracts.Count > effectInteractIndex && effectInteractIndex >= 0)
		{
			DlgFurnitureMsg dlgFurnitureMsg = UEGlobal.GetUIMan().OpenDialog<DlgFurnitureMsg>();
			if (dlgFurnitureMsg != null && furnitureObj != null && effectInteractIndex >= 0 && mInteracts.Count > effectInteractIndex && mInteracts[effectInteractIndex].interactTransform != null)
			{
				dlgFurnitureMsg.CreateFurnitureHangMsg(furnitureObj.MID, effectInteractIndex, mInteracts[effectInteractIndex].interactTransform.position, MoveToInteraction);
			}
		}
	}

	private void MoveToInteraction()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			base.isEventActive = true;
			UEHostInstr uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_HOME_TRACE);
			uEHostInstr.targetPos = mInteracts[effectInteractIndex].interactTransform.position;
			hostPlayer.FSM.AfterMoveInstr = uEHostInstr;
			hostPlayer.FSM.AfterMoveInstr.idTarget = furnitureObj.MID;
			hostPlayer.FSM.OnEvent(EVENT_ID.EVENT_HP_TRACE);
		}
	}

	public void RequestInteration()
	{
		base.isEventActive = false;
		UEC2SCmd.HomeInteraction(furnitureObj.MID, effectInteractIndex, UEGlobal.GetHostPlayerID());
	}

	public override void Release()
	{
		if (furnitureObj.GetActiveEntity() != null)
		{
			for (int i = 0; i < mInteracts.Count; i++)
			{
				FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = mInteracts[i] as FURNITTURE_HANG_POINT_INTERACT;
				if (fURNITTURE_HANG_POINT_INTERACT == null)
				{
					continue;
				}
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null && hostPlayer.CID == fURNITTURE_HANG_POINT_INTERACT.isUsingPlayerId)
				{
					hostPlayer.EndFurnitureInteraction();
					continue;
				}
				UEPlayer player = UEGlobal.GetPlayer(fURNITTURE_HANG_POINT_INTERACT.isUsingPlayerId);
				if (player != null)
				{
					player.EndFurnitureInteraction();
				}
			}
		}
		base.Release();
	}
}
