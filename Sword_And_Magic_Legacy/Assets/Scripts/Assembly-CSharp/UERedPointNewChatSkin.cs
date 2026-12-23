public class UERedPointNewChatSkin : UERedPointNewBase
{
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

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}
}
