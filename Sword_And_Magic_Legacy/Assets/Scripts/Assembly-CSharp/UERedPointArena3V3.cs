using System.Collections.Generic;

public class UERedPointArena3V3 : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].arena3v3_limit))
		{
			return false;
		}
		UEArenaMan arenaMan = UEGlobal.GetArenaMan();
		if (arenaMan != null && arenaMan.ArenaTimeOpen(false))
		{
			return true;
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		UEActivityMan activityMan = UEGlobal.GetActivityMan();
		if (activityMan != null)
		{
			List<DlgButton> activeRedPoint = activityMan.GetActiveRedPoint(ACTIVITY_TYPE.ARENA_3V3);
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
