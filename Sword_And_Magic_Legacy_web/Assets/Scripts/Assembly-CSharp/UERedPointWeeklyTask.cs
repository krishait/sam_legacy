using System.Collections.Generic;

public class UERedPointWeeklyTask : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].task_limit))
			{
				return false;
			}
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (hostTaskMan == null || taskMan == null)
			{
				return false;
			}
			UETaskDef.ActiveTask activeMainTask = hostTaskMan.GetActiveMainTask();
			List<UIDataDailyTask> lstDailyTask = UIDataUtil.GetLstDailyTask();
			for (int i = 0; i < lstDailyTask.Count; i++)
			{
				int taskID = lstDailyTask[i].taskID;
				if (hostTaskMan.CanGetTaskAward((uint)taskID) && lstDailyTask[i].task_type == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgMainMenu dialog = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog != null)
		{
			AddBtn(dialog._dailyTaskButton);
		}
		DlgTaskMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgTaskMain>();
		if (dialog2 != null)
		{
			AddBtn(dialog2._gridViewTab.GetCell(2));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
