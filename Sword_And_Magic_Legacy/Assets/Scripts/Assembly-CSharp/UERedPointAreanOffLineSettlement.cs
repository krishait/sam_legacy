using System;
using System.Collections.Generic;

public class UERedPointAreanOffLineSettlement : UERedPointBase
{
	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].arena_offLine_limit))
		{
			return false;
		}
		DateTime servDateTime = UETimeUtil.GetServDateTime();
		if (servDateTime.Hour == 20 && servDateTime.Minute >= 50 && servDateTime.Minute <= 59)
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
			List<DlgButton> activeRedPoint = activityMan.GetActiveRedPoint(ACTIVITY_TYPE.ARENA_OFFLINE);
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
