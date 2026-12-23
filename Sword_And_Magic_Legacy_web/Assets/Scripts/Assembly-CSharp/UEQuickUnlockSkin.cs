public class UEQuickUnlockSkin : UEQuickActionBase
{
	public uint skinID;

	public UEQuickUnlockSkin(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.UNLOCK_SKIN, quickActionMan)
	{
	}

	public override void SetData(object data)
	{
		skinID = (uint)data;
	}

	public override void DoAction()
	{
		DlgSkinMain dlgSkinMain = UEGlobal.GetUIMan().OpenDialog<DlgSkinMain>();
		if (dlgSkinMain != null)
		{
			dlgSkinMain._gridViewTab.SelectCell(0);
			DlgSkin dialog = UEGlobal.GetUIMan().GetDialog<DlgSkin>();
			if (dialog != null)
			{
				dialog.SelectSkin(skinID);
			}
		}
	}

	public override uint GetID()
	{
		return skinID;
	}

	public override bool CanShow()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level < UEDataUtil.GetSpecialIDConfig().quick_action_lvl_unlock_skin)
		{
			return false;
		}
		if (UEGlobal.GetUserSkin() != null && !UEGlobal.GetUserSkin().CanUnlockSkin())
		{
			return false;
		}
		return true;
	}
}
