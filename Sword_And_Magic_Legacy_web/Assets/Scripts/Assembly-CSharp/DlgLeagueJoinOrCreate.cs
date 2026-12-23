public class DlgLeagueJoinOrCreate : DlgPanel
{
	public DlgButton CreateBtn;

	public DlgButton JoinBtn;

	public override void OnInit()
	{
		base.OnInit();
		CreateBtn.SetOnClickCallback(CreateBtnOnClick);
		JoinBtn.SetOnClickCallback(JoinBtnOnClick);
	}

	private void CreateBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueCreate>();
		Close();
	}

	private void JoinBtnOnClick()
	{
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestGetLeagueList(0);
		}
	}
}
