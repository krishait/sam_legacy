public class UEQuickActiveFlash : UEQuickActionBase
{
	public int maxEffectLv;

	public UEQuickActiveFlash(UEQuickActionMan quickActionMan)
		: base(UEQuickActionMan.ActionType.ACTIVE_FLASH, quickActionMan)
	{
	}

	public override void SetData(object data)
	{
		maxEffectLv = (int)data;
	}

	public override void DoAction()
	{
		DlgSkinMain dlgSkinMain = UEGlobal.GetUIMan().OpenDialog<DlgSkinMain>();
		if (dlgSkinMain != null)
		{
			dlgSkinMain.FocusFlashTab();
		}
		DlgFlash dialog = UEGlobal.GetUIMan().GetDialog<DlgFlash>();
		if (dialog != null)
		{
			dialog.FocusOnFlash(maxEffectLv);
		}
	}

	public override uint GetID()
	{
		return (uint)maxEffectLv;
	}

	public override bool CanShow()
	{
		if (UEDataUtil.GetSpecialIDConfig() != null && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Level < UEDataUtil.GetSpecialIDConfig().quick_action_lvl_active_flash)
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer().MaxActiveEffectLvl >= maxEffectLv)
		{
			return false;
		}
		return true;
	}
}
