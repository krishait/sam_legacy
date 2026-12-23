public class UERedPointRedPacket : UERedPointBase
{
	public override bool CanShow()
	{
		UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
		if (redPacketMan != null)
		{
			return redPacketMan.HasUnReceivedRedPacket();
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
				AddBtn(dialog2.RedPacketBtn);
			}
		}
	}
}
