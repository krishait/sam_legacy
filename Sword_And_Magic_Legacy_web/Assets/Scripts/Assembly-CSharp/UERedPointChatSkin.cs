public class UERedPointChatSkin : UERedPointBase
{
	public override bool CanShow()
	{
		UEHostUserChatSkin hostChatSkin = UEGlobal.GetHostUser().HostChatSkin;
		if (hostChatSkin != null)
		{
			return hostChatSkin.HasAnyUnlockableSkin();
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		DlgChatNormal dialog = UEGlobal.GetUIMan().GetDialog<DlgChatNormal>();
		if (dialog != null)
		{
			DlgChatInput dialog2 = dialog.GetDialog<DlgChatInput>();
			if (dialog2 != null)
			{
				AddBtn(dialog2.UnifiedBtn);
				AddBtn(dialog2.ChatSkinBtn);
			}
		}
	}
}
