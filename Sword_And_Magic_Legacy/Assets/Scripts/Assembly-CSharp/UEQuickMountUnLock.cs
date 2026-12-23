public class UEQuickMountUnLock : UEQuickActionBase
{
	public uint mountID;

	public UEQuickMountUnLock(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.MOUNT_UNLOCK, quickActionMan)
	{
	}

	public override void SetData(object data)
	{
		mountID = (uint)data;
	}

	public override void DoAction()
	{
		DlgMinionMain dlgMinionMain = UEGlobal.GetUIMan().OpenDialog<DlgMinionMain>();
		if (!(dlgMinionMain != null))
		{
			return;
		}
		if (dlgMinionMain._gridViewTab != null)
		{
			dlgMinionMain._gridViewTab.SelectCell(1);
		}
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			MountDisPlayType mountDisPlayType = hostMount.GetMountDisPlayType((int)mountID);
			DlgMountSecondPage dialog = UEGlobal.GetUIMan().GetDialog<DlgMountSecondPage>();
			if (dialog != null && mountDisPlayType >= MountDisPlayType.Mount && mountDisPlayType < MountDisPlayType.Count)
			{
				dialog.SelectPanel((int)mountDisPlayType, 0);
			}
			DlgMount dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog2 != null)
			{
				dialog2.Select(mountID);
			}
		}
	}

	public override uint GetID()
	{
		return mountID;
	}

	public override bool CanShow()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level < UEDataUtil.GetSpecialIDConfig().quick_action_lvl_unlock_mount)
		{
			return false;
		}
		return true;
	}
}
