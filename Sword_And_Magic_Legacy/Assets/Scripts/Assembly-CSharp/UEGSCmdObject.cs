public class UEGSCmdObject
{
	public static int On_GSCmd_OBJECT_LEAVE_SLICE(UEGSCmd gsCmd)
	{
		UEGSS2CLeaveSlice uEGSS2CLeaveSlice = gsCmd as UEGSS2CLeaveSlice;
		if (uEGSS2CLeaveSlice.id == UEGlobal.GetHostPlayerID())
		{
			return 1;
		}
		if (UENetDef.IsPlayerID(uEGSS2CLeaveSlice.id))
		{
			UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
			if (playerMan != null)
			{
				playerMan.ElsePlayerLeave(uEGSS2CLeaveSlice.id, false);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CLeaveSlice.id))
		{
			UENPCMan nPCMan = UEGlobal.GetNPCMan();
			if (nPCMan != null)
			{
				nPCMan.NPCDisappear(uEGSS2CLeaveSlice.id);
			}
		}
		else if (UENetDef.IsMatterID(uEGSS2CLeaveSlice.id))
		{
			UEMatterMan matterMan = UEGlobal.GetMatterMan();
			if (matterMan != null)
			{
				matterMan.MatterLeave(uEGSS2CLeaveSlice.id);
			}
		}
		else if (UENetDef.IsSubObjID(uEGSS2CLeaveSlice.id))
		{
			UESubObjMan subObjMan = UEGlobal.GetSubObjMan();
			if (subObjMan != null)
			{
				subObjMan.SubObjLeave(uEGSS2CLeaveSlice.id);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_LEAVE_WORLD(UEGSCmd gsCmd)
	{
		UEGSS2CObjectLeaveWorld uEGSS2CObjectLeaveWorld = gsCmd as UEGSS2CObjectLeaveWorld;
		if (uEGSS2CObjectLeaveWorld.id == UEGlobal.GetHostPlayerID())
		{
			return 1;
		}
		if (UENetDef.IsPlayerID(uEGSS2CObjectLeaveWorld.id))
		{
			UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
			if (playerMan != null)
			{
				playerMan.ElsePlayerLeave(uEGSS2CObjectLeaveWorld.id, true);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CObjectLeaveWorld.id))
		{
			UENPCMan nPCMan = UEGlobal.GetNPCMan();
			if (nPCMan != null)
			{
				nPCMan.NPCLeave(uEGSS2CObjectLeaveWorld.id);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_MOVE(UEGSCmd gsCmd)
	{
		UEGSS2CObjectMove uEGSS2CObjectMove = gsCmd as UEGSS2CObjectMove;
		if (uEGSS2CObjectMove.id == UEGlobal.GetHostPlayerID())
		{
			return 1;
		}
		if (UENetDef.IsPlayerID(uEGSS2CObjectMove.id))
		{
			if (uEGSS2CObjectMove.id != UEGlobal.GetHostPlayerID())
			{
				UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CObjectMove.id);
				if (uEElsePlayer != null)
				{
					uEElsePlayer.On_GSCmd_OBJECT_MOVE(uEGSS2CObjectMove);
				}
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CObjectMove.id))
		{
			UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CObjectMove.id);
			if (uENPC != null)
			{
				uENPC.On_GSCmd_OBJECT_MOVE(uEGSS2CObjectMove);
			}
		}
		else if (UENetDef.IsSubObjID(uEGSS2CObjectMove.id))
		{
			UESubObj subObj = UEGlobal.GetSubObj(uEGSS2CObjectMove.id);
			if (subObj != null)
			{
				subObj.On_GSCmd_OBJECT_MOVE(uEGSS2CObjectMove);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_DISAPPEAR(UEGSCmd gsCmd)
	{
		UEGSS2CObjectDisappear uEGSS2CObjectDisappear = gsCmd as UEGSS2CObjectDisappear;
		if (uEGSS2CObjectDisappear.idObj == UEGlobal.GetHostPlayerID())
		{
			return 1;
		}
		if (UENetDef.IsPlayerID(uEGSS2CObjectDisappear.idObj))
		{
			UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
			if (playerMan != null)
			{
				playerMan.ElsePlayerDisappear(uEGSS2CObjectDisappear.idObj);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CObjectDisappear.idObj))
		{
			UENPCMan nPCMan = UEGlobal.GetNPCMan();
			if (nPCMan != null)
			{
				nPCMan.NPCDisappear(uEGSS2CObjectDisappear.idObj, true);
			}
		}
		else if (UENetDef.IsMatterID(uEGSS2CObjectDisappear.idObj))
		{
			UEMatterMan matterMan = UEGlobal.GetMatterMan();
			if (matterMan != null)
			{
				matterMan.MatterDisappear(uEGSS2CObjectDisappear.idObj);
			}
		}
		else if (UENetDef.IsSubObjID(uEGSS2CObjectDisappear.idObj))
		{
			UESubObjMan subObjMan = UEGlobal.GetSubObjMan();
			if (subObjMan != null)
			{
				subObjMan.SubObjLeave(uEGSS2CObjectDisappear.idObj, false);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_START_ATTACK(UEGSCmd gsCmd)
	{
		UEGSS2CObjectStartAttack uEGSS2CObjectStartAttack = gsCmd as UEGSS2CObjectStartAttack;
		return 0;
	}

	public static int On_GSCmd_OUTOF_SIGHT_LIST(UEGSCmd gsCmd)
	{
		UEGSS2COutofSightList uEGSS2COutofSightList = gsCmd as UEGSS2COutofSightList;
		for (int i = 0; i < uEGSS2COutofSightList.idList.Length; i++)
		{
			long num = uEGSS2COutofSightList.idList[i];
			if (num == UEGlobal.GetHostPlayerID())
			{
				return 1;
			}
			if (UENetDef.IsPlayerID(num))
			{
				UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
				if (playerMan != null)
				{
					playerMan.ElsePlayerLeave(num, false);
				}
			}
			else if (UENetDef.IsNPCID(num))
			{
				UENPCMan nPCMan = UEGlobal.GetNPCMan();
				if (nPCMan != null)
				{
					nPCMan.NPCDisappear(num);
				}
			}
			else if (UENetDef.IsMatterID(num))
			{
				UEMatterMan matterMan = UEGlobal.GetMatterMan();
				if (matterMan != null)
				{
					matterMan.MatterDisappear(num);
				}
			}
			else if (UENetDef.IsSubObjID(num))
			{
				UESubObjMan subObjMan = UEGlobal.GetSubObjMan();
				if (subObjMan != null)
				{
					subObjMan.SubObjLeave(num);
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_STOP_MOVE(UEGSCmd gsCmd)
	{
		UEGSS2CObjectStopMove uEGSS2CObjectStopMove = gsCmd as UEGSS2CObjectStopMove;
		return 0;
	}

	public static int On_GSCmd_OBJECT_BE_ATTACKED(UEGSCmd gsCmd)
	{
		UEGSS2CObjBeAttacked uEGSS2CObjBeAttacked = gsCmd as UEGSS2CObjBeAttacked;
		long victim = uEGSS2CObjBeAttacked.victim;
		if (victim == UEGlobal.GetHostPlayerID())
		{
			UEGlobal.GetHostPlayer().OnCmd_ObjectBeAttacked(uEGSS2CObjBeAttacked);
		}
		else if (UENetDef.IsPlayerID(victim))
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(victim);
			if (elsePlayer != null)
			{
				elsePlayer.OnCmd_ObjectBeAttacked(uEGSS2CObjBeAttacked);
			}
		}
		else if (UENetDef.IsNPCID(victim))
		{
			UENPC nPC = UEGlobal.GetNPC(victim);
			if (nPC != null)
			{
				nPC.OnCmd_ObjectBeAttacked(uEGSS2CObjBeAttacked);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_SEAL_CHANGE(UEGSCmd gsCmd)
	{
		UEGSS2CObjetSealChange uEGSS2CObjetSealChange = gsCmd as UEGSS2CObjetSealChange;
		if (uEGSS2CObjetSealChange.who == UEGlobal.GetHostPlayerID())
		{
			return 1;
		}
		if (UENetDef.IsNPCID(uEGSS2CObjetSealChange.who))
		{
			UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CObjetSealChange.who);
			if (uENPC != null)
			{
				uENPC.States = uEGSS2CObjetSealChange.objectState;
				if (uEGSS2CObjetSealChange.isOn > 0)
				{
					uENPC.SetServerPos(uEGSS2CObjetSealChange.pos);
					if (uENPC.DoHaveState(2147483648uL) || uENPC.DoHaveState(268435456uL))
					{
						UENPCStateControlled curStateAs_Controlled = uENPC.FSM.GetCurStateAs_Controlled();
						if (curStateAs_Controlled == null)
						{
							uENPC.FSM.OnEvent(EVENT_ID.EVENT_CONTROLLED);
						}
					}
				}
			}
		}
		else if (UENetDef.IsPlayerID(uEGSS2CObjetSealChange.who))
		{
			UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CObjetSealChange.who);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.States = uEGSS2CObjetSealChange.objectState;
				if (uEGSS2CObjetSealChange.isOn > 0 && (uEElsePlayer.DoHaveState(2147483648uL) || uEElsePlayer.DoHaveState(268435456uL)))
				{
					uEElsePlayer.SetServerPos(uEGSS2CObjetSealChange.pos);
					UEElsePlayerStateControlled curStateAs_Controlled2 = uEElsePlayer.FSM.GetCurStateAs_Controlled();
					if (curStateAs_Controlled2 == null)
					{
						uEElsePlayer.FSM.OnEvent(EVENT_ID.EVENT_CONTROLLED);
					}
				}
			}
		}
		return 0;
	}

	public static int On_GSCmd_UPDATE_BUFF_VISUAL(UEGSCmd gsCmd)
	{
		UEGSS2CUpdateBuffVisualState uEGSS2CUpdateBuffVisualState = gsCmd as UEGSS2CUpdateBuffVisualState;
		if (uEGSS2CUpdateBuffVisualState.who == UEGlobal.GetHostPlayerID())
		{
			UEGlobal.GetHostPlayer().SetNewBuffVisualStates(uEGSS2CUpdateBuffVisualState.buffVisualState);
		}
		else if (UENetDef.IsPlayerID(uEGSS2CUpdateBuffVisualState.who))
		{
			UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CUpdateBuffVisualState.who);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.SetNewBuffVisualStates(uEGSS2CUpdateBuffVisualState.buffVisualState);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CUpdateBuffVisualState.who))
		{
			UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CUpdateBuffVisualState.who);
			if (uENPC != null)
			{
				uENPC.SetNewBuffVisualStates(uEGSS2CUpdateBuffVisualState.buffVisualState);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_BUFF_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CObjectBuffNotify uEGSS2CObjectBuffNotify = gsCmd as UEGSS2CObjectBuffNotify;
		if (uEGSS2CObjectBuffNotify.id == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.SetBuff(uEGSS2CObjectBuffNotify);
			}
		}
		else if (UENetDef.IsPlayerID(uEGSS2CObjectBuffNotify.id))
		{
			UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CObjectBuffNotify.id);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.SetBuff(uEGSS2CObjectBuffNotify);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CObjectBuffNotify.id))
		{
			UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CObjectBuffNotify.id);
			if (uENPC != null)
			{
				uENPC.SetBuff(uEGSS2CObjectBuffNotify);
			}
		}
		else if (UENetDef.IsSubObjID(uEGSS2CObjectBuffNotify.id))
		{
			UESubObj subObj = UEGlobal.GetSubObj(uEGSS2CObjectBuffNotify.id);
			if (subObj != null)
			{
				subObj.SetBuff(uEGSS2CObjectBuffNotify);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_BUFF_TAKE_EFFECT(UEGSCmd gsCmd)
	{
		UEGSS2CObjectBuffTakeEffect uEGSS2CObjectBuffTakeEffect = gsCmd as UEGSS2CObjectBuffTakeEffect;
		if (uEGSS2CObjectBuffTakeEffect.id == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.OnBuffTakeEffect(uEGSS2CObjectBuffTakeEffect.buff);
			}
		}
		else if (UENetDef.IsPlayerID(uEGSS2CObjectBuffTakeEffect.id))
		{
			UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CObjectBuffTakeEffect.id);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.OnBuffTakeEffect(uEGSS2CObjectBuffTakeEffect.buff);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CObjectBuffTakeEffect.id))
		{
			UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CObjectBuffTakeEffect.id);
			if (uENPC != null)
			{
				uENPC.OnBuffTakeEffect(uEGSS2CObjectBuffTakeEffect.buff);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_FIGHT_BUBBLE_NOTIFY(UEGSCmd gsCmd)
	{
		UEGSS2CObjectFightBubbleNotify uEGSS2CObjectFightBubbleNotify = gsCmd as UEGSS2CObjectFightBubbleNotify;
		if (uEGSS2CObjectFightBubbleNotify.id == UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.OnFightBubbleNotify(uEGSS2CObjectFightBubbleNotify.flags);
			}
		}
		else if (UENetDef.IsPlayerID(uEGSS2CObjectFightBubbleNotify.id))
		{
			UEElsePlayer uEElsePlayer = UEGlobal.SeekOutElsePlayer(uEGSS2CObjectFightBubbleNotify.id);
			if (uEElsePlayer != null)
			{
				uEElsePlayer.OnFightBubbleNotify(uEGSS2CObjectFightBubbleNotify.flags);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CObjectFightBubbleNotify.id))
		{
			UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CObjectFightBubbleNotify.id);
			if (uENPC != null)
			{
				uENPC.OnFightBubbleNotify(uEGSS2CObjectFightBubbleNotify.flags);
			}
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_BE_HURT(UEGSCmd gsCmd)
	{
		UEGSS2CObjectBeHurt uEGSS2CObjectBeHurt = gsCmd as UEGSS2CObjectBeHurt;
		long num = 0L;
		long num2 = 0L;
		if (uEGSS2CObjectBeHurt.self_is_attacker)
		{
			num = UEGlobal.GetHostPlayerID();
			num2 = uEGSS2CObjectBeHurt.attackerId;
		}
		else
		{
			num = uEGSS2CObjectBeHurt.attackerId;
			num2 = UEGlobal.GetHostPlayerID();
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				if (UENetDef.IsSubObjID(uEGSS2CObjectBeHurt.attackerId))
				{
					UESubObj subObj = UEGlobal.GetSubObj(uEGSS2CObjectBeHurt.attackerId);
					if (subObj != null && subObj.ObjInfo.ownerID > 0)
					{
						hostPlayer.SetLatestAttacker(subObj.ObjInfo.ownerID);
					}
				}
				else
				{
					hostPlayer.SetLatestAttacker(uEGSS2CObjectBeHurt.attackerId);
				}
			}
		}
		UEObjectUtil.ShowDamageInfo(num, num2, uEGSS2CObjectBeHurt.damage, UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL);
		return 0;
	}

	public static int On_GSCmd_OBJECT_SNEAK(UEGSCmd gsCmd)
	{
		UEGSS2CObjectSneak uEGSS2CObjectSneak = gsCmd as UEGSS2CObjectSneak;
		UEObject uEObject = UEGlobal.GetObject(uEGSS2CObjectSneak.idObject);
		if (uEObject != null)
		{
			uEObject.SetSneak(uEGSS2CObjectSneak.sneak);
		}
		return 0;
	}

	public static int On_GSCmd_OBJECT_CHANGE_SHAPE(UEGSCmd gsCmd)
	{
		UEGSS2CObjectChangeShape uEGSS2CObjectChangeShape = gsCmd as UEGSS2CObjectChangeShape;
		if (UENetDef.IsPlayerID(uEGSS2CObjectChangeShape.object_id))
		{
			UEPlayer player = UEGlobal.GetPlayer(uEGSS2CObjectChangeShape.object_id);
			if (player != null)
			{
				player.ChangeShape(uEGSS2CObjectChangeShape.shape_tid);
			}
		}
		else if (UENetDef.IsNPCID(uEGSS2CObjectChangeShape.object_id))
		{
			UENPC uENPC = UEGlobal.SeekOutNPC(uEGSS2CObjectChangeShape.object_id);
			if (uENPC != null)
			{
				uENPC.ChangeShape(uEGSS2CObjectChangeShape.shape_tid);
			}
		}
		return 0;
	}

	public static void RegistGSCmdObject(UEGSCmdHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterCmdHandler(8, On_GSCmd_OBJECT_LEAVE_SLICE);
			handler.RegisterCmdHandler(14, On_GSCmd_OBJECT_LEAVE_WORLD);
			handler.RegisterCmdHandler(10, On_GSCmd_OBJECT_MOVE);
			handler.RegisterCmdHandler(16, On_GSCmd_OBJECT_DISAPPEAR);
			handler.RegisterCmdHandler(17, On_GSCmd_OBJECT_START_ATTACK);
			handler.RegisterCmdHandler(29, On_GSCmd_OUTOF_SIGHT_LIST);
			handler.RegisterCmdHandler(30, On_GSCmd_OBJECT_STOP_MOVE);
			handler.RegisterCmdHandler(45, On_GSCmd_OBJECT_BE_ATTACKED);
			handler.RegisterCmdHandler(60, On_GSCmd_OBJECT_SEAL_CHANGE);
			handler.RegisterCmdHandler(61, On_GSCmd_UPDATE_BUFF_VISUAL);
			handler.RegisterCmdHandler(50, On_GSCmd_OBJECT_BUFF_NOTIFY);
			handler.RegisterCmdHandler(51, On_GSCmd_OBJECT_BUFF_TAKE_EFFECT);
			handler.RegisterCmdHandler(202, On_GSCmd_OBJECT_FIGHT_BUBBLE_NOTIFY);
			handler.RegisterCmdHandler(46, On_GSCmd_OBJECT_BE_HURT);
			handler.RegisterCmdHandler(26, On_GSCmd_OBJECT_SNEAK);
			handler.RegisterCmdHandler(38, On_GSCmd_OBJECT_CHANGE_SHAPE);
		}
	}
}
