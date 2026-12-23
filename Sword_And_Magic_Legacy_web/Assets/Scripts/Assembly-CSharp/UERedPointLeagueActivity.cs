using System;
using System.Collections.Generic;

public class UERedPointLeagueActivity : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().GetLeague() != null)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return false;
			}
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan == null)
			{
				return false;
			}
			if (UEGlobal.GetActivityMan() != null)
			{
				UEActivity activity = UEGlobal.GetActivityMan().GetActivity(UEActivity.GetLeagueActivityID());
				if (activity == null)
				{
					return false;
				}
				List<uint> relateChildTasks = activity.GetRelateChildTasks();
				int num = Math.Min(2, relateChildTasks.Count);
				for (int i = 0; i < num; i++)
				{
					UEHostTask.TaskState taskState = hostTaskMan.GetTaskState(relateChildTasks[i]);
					if (taskState == UEHostTask.TaskState.NotSelf_Acceptable || taskState == UEHostTask.TaskState.OnSelf_CannotGetPrize_CanTracing)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		UEActivityMan activityMan = UEGlobal.GetActivityMan();
		if (activityMan != null)
		{
			List<DlgButton> activeRedPoint = activityMan.GetActiveRedPoint(ACTIVITY_TYPE.LEAGUE_ACTIVITY);
			for (int i = 0; i < activeRedPoint.Count; i++)
			{
				AddBtn(activeRedPoint[i]);
			}
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.TimeLimit;
	}
}
