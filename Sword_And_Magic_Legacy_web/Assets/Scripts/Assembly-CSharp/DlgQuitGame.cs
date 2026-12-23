public class DlgQuitGame : DlgPanel
{
	public DlgButton BtnOK;

	public DlgButton BtnCancel;

	public override void OnInit()
	{
		base.OnInit();
		if (BtnOK != null)
		{
			BtnOK.SetOnClickCallback(OnClickOK);
		}
		if (BtnCancel != null)
		{
			BtnCancel.SetOnClickCallback(OnClickCancel);
		}
	}

	private void OnClickOK()
	{
		UEGlobal.ExitGame();
	}

	private void OnClickCancel()
	{
		Close();
	}
}
