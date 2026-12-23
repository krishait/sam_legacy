using System.Collections.Generic;

public class UeRedPointMount : UERedPointBase
{
	public override bool CanShow()
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].mount_limit))
			{
				return false;
			}
			UEHostMount hostMount = UEGlobal.GetHostUser().HostMount;
			List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
			for (int i = 0; i < lstMount.Count; i++)
			{
				int tid = (int)lstMount[i].tid;
				if (hostMount.CanMountBeTimeActive(tid) || hostMount.CanMountUnlock(tid))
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
			AddBtn(dialog3._gridViewTab.GetCell(1));
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
