using System.Collections.Generic;
using UEEngine;

public class UEQuickActionMan
{
	public enum ActionType
	{
		NONE = -1,
		NEW_EQUIP = 0,
		ACTIVE_SERVANT = 1,
		UNLOCK_SKIN = 2,
		ACTIVE_FLASH = 3,
		UPGRADE_ADVENTURE = 4,
		MOUNT_UNLOCK = 5,
		MOUNT_TIME_LIMIT_ACTIVE = 6,
		FREE_LOTTERY = 7,
		UNLOCK_SERVANT_ACTIVE_SKILL = 8,
		COUNT = 9
	}

	private Stack<UEQuickActionBase> mQuickActions = new Stack<UEQuickActionBase>();

	public UEQuickActionBase CreateQuickAction(ActionType type)
	{
		UEQuickActionBase result = null;
		switch (type)
		{
		case ActionType.NEW_EQUIP:
			result = new UEQuickNewEquip(this);
			break;
		case ActionType.ACTIVE_SERVANT:
			result = new UEQuickActiveServant(this);
			break;
		case ActionType.UNLOCK_SKIN:
			result = new UEQuickUnlockSkin(this);
			break;
		case ActionType.ACTIVE_FLASH:
			result = new UEQuickActiveFlash(this);
			break;
		case ActionType.UPGRADE_ADVENTURE:
			result = new UEQuickUpgradeAdventure(this);
			break;
		case ActionType.MOUNT_UNLOCK:
			result = new UEQuickMountUnLock(this);
			break;
		case ActionType.MOUNT_TIME_LIMIT_ACTIVE:
			result = new UEQuickMountTimeLimitActive(this);
			break;
		case ActionType.FREE_LOTTERY:
			result = new UEQuickFreeLottery(this);
			break;
		case ActionType.UNLOCK_SERVANT_ACTIVE_SKILL:
			result = new UEQuickActionServantActiveSkill(this);
			break;
		default:
			UELogMan.LogError("CreateQuickAction Error, type == " + type);
			break;
		}
		return result;
	}

	public bool ContainsOtherAction()
	{
		if (mQuickActions == null || mQuickActions.Count <= 0)
		{
			return false;
		}
		return true;
	}

	private void PopupOtherAction(ActionType action = ActionType.NONE)
	{
		UEQuickActionBase curAction = GetCurAction();
		if (curAction == null)
		{
			return;
		}
		if (curAction.CanShow())
		{
			DlgQuickAction dlgQuickAction = UEGlobal.GetUIMan().OpenDialog<DlgQuickAction>();
			if (dlgQuickAction != null)
			{
				dlgQuickAction.Init(curAction);
			}
		}
		else
		{
			FinishCurAction(false);
		}
	}

	public bool AddNewAction(ActionType action, object data)
	{
		UEQuickActionBase uEQuickActionBase = CreateQuickAction(action);
		if (uEQuickActionBase == null)
		{
			return false;
		}
		uEQuickActionBase.SetData(data);
		if (uEQuickActionBase.CanShow() && !mQuickActions.Contains(uEQuickActionBase))
		{
			mQuickActions.Push(uEQuickActionBase);
			if (mQuickActions.Count >= 1)
			{
				DlgQuickAction dlgQuickAction = UEGlobal.GetUIMan().OpenDialog<DlgQuickAction>();
				if (dlgQuickAction != null)
				{
					dlgQuickAction.Init(GetCurAction());
				}
			}
			return true;
		}
		return false;
	}

	public void Tick(uint deltime)
	{
		if (GetCurAction() != null)
		{
			GetCurAction().Tick(deltime);
		}
	}

	public void FinishCurAction(bool doAction)
	{
		UEGlobal.GetUIMan().CloseDialog<DlgQuickAction>();
		UEQuickActionBase curAction = GetCurAction();
		if (curAction != null)
		{
			if (doAction)
			{
				curAction.DoAction();
			}
			if (mQuickActions.Count > 0)
			{
				mQuickActions.Pop();
			}
			PopupOtherAction(curAction.type);
		}
	}

	public void StopCurAction(ActionType type)
	{
		UEQuickActionBase curAction = GetCurAction();
		if (curAction != null && curAction.type == ActionType.UNLOCK_SKIN)
		{
			FinishCurAction(false);
		}
	}

	public void PauseCounter(bool isPause)
	{
		if (GetCurAction() != null)
		{
			GetCurAction().PauseCounter(isPause);
		}
	}

	private UEQuickActionBase GetCurAction()
	{
		if (mQuickActions.Count > 0)
		{
			return mQuickActions.Peek();
		}
		return null;
	}
}
