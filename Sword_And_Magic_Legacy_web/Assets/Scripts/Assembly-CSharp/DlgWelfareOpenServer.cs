public class DlgWelfareOpenServer : DlgWelfareSingleAward
{
	public DlgButton ClearBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (ClearBtn != null)
		{
			ClearBtn.SetOnClickCallback(ClearBtnOnClick);
		}
	}

	private void ClearBtnOnClick()
	{
		if (mActivity == null)
		{
			return;
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("WELFARE_OEPN_SERVER_CLEAR"), string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
		{
			if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				UEC2SCmd.ClearOpenServerActivity();
			}
		});
	}
}
