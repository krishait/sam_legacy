public class DlgLeagueWar : DlgLeagueActivityBase
{
	protected override void OnSelectCell(DlgGridCell cell, int index)
	{
		DlgLeagueRank dlgLeagueRank = UEGlobal.GetUIMan().OpenDialog<DlgLeagueRank>();
		UEC2SCmd.GetLeagueKillerTopList(mInfos[index].GetID());
	}
}
