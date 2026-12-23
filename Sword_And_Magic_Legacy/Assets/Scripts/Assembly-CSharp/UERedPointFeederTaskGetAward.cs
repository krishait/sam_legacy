using System.Collections.Generic;

public class UERedPointFeederTaskGetAward : UERedPointBase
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
			List<UETaskDef.ActiveTask> activeBranchTask = hostTaskMan.GetActiveBranchTask();
			if (activeMainTask != null && hostTaskMan.CanGetTaskAward(activeMainTask.taskTID))
			{
				return true;
			}
			for (int i = 0; i < activeBranchTask.Count; i++)
			{
				if (hostTaskMan.CanGetTaskAward(activeBranchTask[i].taskTID))
				{
					return true;
				}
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
		DlgMainMenu dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
		if (dialog2 != null)
		{
			AddBtn(dialog2._dailyTaskButton);
		}
		DlgTaskMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTaskMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(0));
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan != null && taskMan != null)
		{
			UETaskDef.ActiveTask activeMainTask = hostTaskMan.GetActiveMainTask();
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
