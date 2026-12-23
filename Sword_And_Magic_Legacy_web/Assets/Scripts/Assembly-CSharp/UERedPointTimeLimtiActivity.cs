using System.Collections.Generic;

public class UERedPointTimeLimtiActivity : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].activity_limit))
		{
			return false;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return false;
		}
		if (UEGlobal.GetActivityMan() == null)
		{
			return false;
		}
		List<uint> relateChildTasks = UEGlobal.GetActivityMan().GetActivity(UEActivity.GetLimitTimeActivityID()).GetRelateChildTasks();
		for (int i = 0; i < relateChildTasks.Count; i++)
		{
			if (relateChildTasks[i] != 0 && hostTaskMan.GetActiveTaskByID(relateChildTasks[i]) != null)
			{
				return true;
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null)
		{
			AddBtn(dialog._openMainButtons);
		}
		UEActivityMan activityMan = UEGlobal.GetActivityMan();
		int limitTimeActivityID = UEActivity.GetLimitTimeActivityID();
		UEActivity activity = activityMan.GetActivity(limitTimeActivityID);
		if (activity.GetParentType() == ACTIVITY_PARENT_TYPE.NORMAL)
		{
			DlgMainMenu dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog2 != null)
			{
				AddBtn(dialog2._activeButton);
			}
			DlgActivityMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgActivityMain>();
			if (dialog3 != null)
			{
				AddBtn(dialog3.GetCell(DlgActivityMain.ActivityTab.ACTIVITY_NORMAL));
			}
			DlgActivity dialog4 = UEGlobal.GetUIMan().GetDialog<DlgActivity>();
			if (dialog4 != null)
			{
				DlgActivityCell activityCellByID = dialog4.GetActivityCellByID(limitTimeActivityID);
				if (activityCellByID != null)
				{
					AddBtn(activityCellByID);
				}
			}
		}
		else
		{
			if (activity.GetParentType() != ACTIVITY_PARENT_TYPE.NORMAL)
			{
				return;
			}
			DlgMainMenu dialog5 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog5 != null)
			{
				AddBtn(dialog5.ButtonPVP);
			}
			DlgArenaMain dialog6 = UEGlobal.GetUIMan().GetDialog<DlgArenaMain>();
			if (dialog6 != null)
			{
				AddBtn(dialog6.GetTab(DlgArenaMain.TabType.COMPETITIVE));
			}
			DlgArenaChoice dialog7 = UEGlobal.GetUIMan().GetDialog<DlgArenaChoice>();
			if (dialog7 != null)
			{
				DlgActivityCell activityCellByID2 = dialog7.GetActivityCellByID(limitTimeActivityID);
				if (activityCellByID2 != null)
				{
					AddBtn(activityCellByID2);
				}
			}
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.TimeLimit;
	}
}
