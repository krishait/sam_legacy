using System.Collections.Generic;

public class UERedPointWingUpgrade : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].wing_limit))
			{
				return false;
			}
			UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
			List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
			for (int i = 0; i < lstWing.Count; i++)
			{
				uint tid = lstWing[i].tid;
				if (hostWing.CanWingUpgradeOrBreak(tid))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgMinionMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog != null)
		{
			AddBtn(dialog._gridViewTab.GetCell(2));
		}
	}
}
