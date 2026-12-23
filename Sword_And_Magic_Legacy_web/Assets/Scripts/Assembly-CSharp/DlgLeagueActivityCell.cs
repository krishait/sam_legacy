public class DlgLeagueActivityCell : DlgActivityInfoCell
{
	public DlgButton HelpBtn;

	public UISprite Icon;

	public override void OnInit()
	{
		base.OnInit();
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnOnClick);
		}
	}

	private void HelpBtnOnClick()
	{
		DlgLeagueActivityHelp dlgLeagueActivityHelp = UEGlobal.GetUIMan().OpenDialog<DlgLeagueActivityHelp>();
		if (dlgLeagueActivityHelp != null)
		{
			dlgLeagueActivityHelp.ShowHelp(base.Index);
		}
	}

	protected override void UpdateTask()
	{
		base.UpdateTask();
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, CommonUtility.GetFileName(mActivity.GetTaskIcon(base.Index), false));
		}
	}

	protected override void CloseParentDlg()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgLeagueMain>();
	}

	protected override void ShowDoing(bool isShow)
	{
		base.ShowDoing(isShow);
		if (base.Index < 2)
		{
			ShowRedPoint(isShow, RedPointType.TimeLimit);
		}
	}
}
