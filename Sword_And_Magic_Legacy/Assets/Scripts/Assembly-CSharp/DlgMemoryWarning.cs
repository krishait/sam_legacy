public class DlgMemoryWarning : DlgPanel
{
	public DlgButton ShowBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (ShowBtn != null)
		{
			ShowBtn.SetOnClickCallback(ClickHandler);
		}
	}

	private void ClickHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMemoryDeficiency>();
		Close();
	}
}
