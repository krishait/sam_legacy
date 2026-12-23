using UEEngine;

public class DlgWelfarePackageCell : DlgScrollCell
{
	public UIPanel ArrowPanel;

	private DlgWelfarePackageActivity ActivityPanel;

	public void Init(UEWelfareBase welfare)
	{
		if (welfare == null)
		{
			UELogMan.LogError("activity(UEWelfareActivity) is null");
			return;
		}
		ActivityPanel = UEGlobal.GetUIMan().OpenDialog<DlgWelfarePackageActivity>(true);
		if (ActivityPanel != null)
		{
			UEMonoTools.SetChildIdentity(base.gameObject, ActivityPanel.gameObject, false);
			UIPanel panel = ActivityPanel.Panel;
			if (panel != null && ArrowPanel != null)
			{
				panel.depth = ArrowPanel.depth - 1;
				ActivityPanel.InitActivity(welfare);
			}
			else
			{
				UELogMan.LogError("parentPanel == null, " + ActivityPanel.name);
			}
		}
		else
		{
			UELogMan.LogError("DlgWelfarePackageActivity : ActivityPanel is null .");
		}
	}
}
