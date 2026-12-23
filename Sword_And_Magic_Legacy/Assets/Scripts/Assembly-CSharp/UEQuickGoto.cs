public class UEQuickGoto
{
	public static int EVERY_GOTO_ITEM_NUM = 1;

	public void QuickGoto(bool isUseItem)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().IsAutoMoving() && UEGlobal.GetHostPlayer().FSM != null)
		{
			UEHostInstr afterMoveInstr = UEGlobal.GetHostPlayer().FSM.AfterMoveInstr;
			if (afterMoveInstr != null && UEGlobal.GetCurWorld() != null && UEGlobal.GetServerListMan() != null)
			{
				int worldID = ((afterMoveInstr.destInstanceID == UEGlobal.GetCurWorld().InstanceID) ? (-1) : afterMoveInstr.destInstanceID);
				int lineID = ((afterMoveInstr.lineID < 0) ? UEGlobal.GetServerListMan().CurLineID : afterMoveInstr.lineID);
				UEC2SCmd.QuickGoto(isUseItem, worldID, lineID, afterMoveInstr.targetPos);
			}
		}
	}

	public bool CheckCanQuickGotoHangRobot()
	{
		if (UEGlobal.GetRobot() == null)
		{
			return false;
		}
		if (UEGlobal.GetRobot().GetWorkState() != UERobot.WorkState.WORK_STATE_WAYBACK)
		{
			return false;
		}
		if (GetQuickGotoItemNum() < EVERY_GOTO_ITEM_NUM)
		{
			return false;
		}
		if (UEGlobal.GetConfig() == null || !UEGlobal.GetConfig().GameSet.autoQuickGotoWithItem)
		{
			return false;
		}
		return CheckCanQuickGotoNormal();
	}

	public int GetQuickGotoItemNum()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			if (hostPack != null)
			{
				return hostPack.GetItemTotalNum(UEDataUtil.GetSpecialIDConfig().quick_goto_item_id);
			}
		}
		return 0;
	}

	public bool CheckCanQuickGoto()
	{
		if (UEGlobal.GetHostPlayer() == null)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().PrepareFighting)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().Fighting)
		{
			return false;
		}
		if (!UEGlobal.GetHostPlayer().IsAutoMoving())
		{
			return false;
		}
		return CheckCanQuickGotoNormal();
	}

	private bool CheckCanQuickGotoNormal()
	{
		if (UEGlobal.GetHostPlayer() == null)
		{
			return false;
		}
		if (UEGlobal.GetCurWorld() == null)
		{
			return false;
		}
		if (!UEDistrictConf.IsQuickGoToUseCash() && GetQuickGotoItemNum() < EVERY_GOTO_ITEM_NUM)
		{
			return false;
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			return false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().IsInLeagueWarState())
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().IsPathMoving())
		{
			return false;
		}
		if (UEGlobal.GetClientSpecialConf() == null)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().FSM == null)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().FSM.AfterMoveInstr == null)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().FSM.AfterMoveInstr.isClickMap)
		{
			return false;
		}
		if (UEGlobal.IsLimited(UEGlobal.GetClientSpecialConf().QuickGotoGeneralLimitID))
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().isRidingMultiMountWithOther())
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().furnitureInteract != null && UEGlobal.GetHostPlayer().furnitureInteract.isInFurnitureInteraction())
		{
			return false;
		}
		for (int i = 0; i < UEGlobal.GetClientSpecialConf().QuickGotoForbidBuffIDs.Length; i++)
		{
			if (UEGlobal.GetHostPlayer().DoHaveBuff((uint)UEGlobal.GetClientSpecialConf().QuickGotoForbidBuffIDs[i]))
			{
				return false;
			}
		}
		int instanceID = UEGlobal.GetCurWorld().InstanceID;
		int num = (num = UEGlobal.GetHostPlayer().FSM.AfterMoveInstr.destInstanceID);
		if (UEGlobal.GetClientSpecialConf().QuickGotoForbidFromInstIDs != null)
		{
			for (int j = 0; j < UEGlobal.GetClientSpecialConf().QuickGotoForbidFromInstIDs.Length; j++)
			{
				if (UEGlobal.GetClientSpecialConf().QuickGotoForbidFromInstIDs[j] == instanceID)
				{
					return false;
				}
			}
		}
		if (UEGlobal.GetClientSpecialConf().QuickGotoForbidToInstIDs != null)
		{
			for (int k = 0; k < UEGlobal.GetClientSpecialConf().QuickGotoForbidToInstIDs.Length; k++)
			{
				if (UEGlobal.GetClientSpecialConf().QuickGotoForbidToInstIDs[k] == num)
				{
					return false;
				}
			}
		}
		if (UEGlobal.GetClientSpecialConf().QuickGotoForbidInInstIDs != null && instanceID == num)
		{
			for (int l = 0; l < UEGlobal.GetClientSpecialConf().QuickGotoForbidInInstIDs.Length; l++)
			{
				if (UEGlobal.GetClientSpecialConf().QuickGotoForbidInInstIDs[l] == instanceID)
				{
					return false;
				}
			}
		}
		return true;
	}
}
