public class DlgNewFuncHint : DlgPanel
{
	public int mNewFuncId { get; set; }

	public override void OnShow()
	{
		base.OnShow();
		HelpInfo helpInfo = ((UEGlobal.GetHelpMan() == null) ? null : UEGlobal.GetHelpMan().GetCurHelpInfo());
	}
}
