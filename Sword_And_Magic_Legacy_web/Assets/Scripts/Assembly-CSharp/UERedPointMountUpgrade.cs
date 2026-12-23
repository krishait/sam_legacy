using System.Collections.Generic;

public class UERedPointMountUpgrade : UERedPointBase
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
				if (hostMount.CanMountBeUpgraded(tid))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf == null)
		{
			return;
		}
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (hostPlayerLevel < clientSpecialConf.MountRedPointLvLimit)
		{
			DlgMainMenu dialog = UEGlobal.GetUIMan().GetDialog<DlgMainMenu>();
			if (dialog != null)
			{
				AddBtn(dialog._minionButton);
			}
			DlgMinionMain dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
			if (dialog2 != null)
			{
				AddBtn(dialog2._gridViewTab.GetCell(1));
			}
		}
		else
		{
			DlgMinionMain dialog3 = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
			if (dialog3 != null)
			{
				AddBtn(dialog3._gridViewTab.GetCell(1));
			}
		}
	}
}
