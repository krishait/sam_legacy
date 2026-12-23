using System.Collections.Generic;

public class UERedPointWing : UERedPointBase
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
				if (hostWing.CanWingBeTimeActive(tid) || hostWing.CanWingUnlock(tid))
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
			AddBtn(dialog2._minionButton);
		}
		DlgMinionMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog3 != null)
		{
			AddBtn(dialog3._gridViewTab.GetCell(2));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
