public class DlgLeagueDinnerPush : DlgLeagueActivityPush
{
	protected override void ChooseTarget()
	{
		UELeagueDinner.IsWaitingNav = true;
		UEC2SDlv.SetLeagueActivity(UELeagueActivityMan.LeagueActivityType.Dinner, 0, 0);
	}

	protected override void ShowNotify()
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_DINNER_NOT_READY"));
	}

	protected override bool HasAuthority()
	{
		return UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_DINNER_APPLY);
	}
}
