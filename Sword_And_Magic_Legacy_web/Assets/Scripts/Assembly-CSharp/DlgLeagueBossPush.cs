public class DlgLeagueBossPush : DlgLeagueActivityPush
{
	protected override void ReadyBtnOnClick()
	{
		StartNavgate();
	}

	protected override void ChooseTarget()
	{
	}

	protected override void ShowNotify()
	{
	}

	protected override bool HasAuthority()
	{
		return UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_SUMMON_BOSS);
	}
}
