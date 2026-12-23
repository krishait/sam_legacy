using GNET.Rpcdata;

public class DlgRankCampPersonalCell : DlgRankCell
{
	public UILabel CampLabel;

	public UILabel CampScoreLabel;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (CampLabel != null)
		{
			CampLabel.text = UECampBattleMan.GetCampName((UECampBattleMan.CAMP_ENUM)data.show1);
			CampLabel.color = UECampBattleMan.GetCampColor((UECampBattleMan.CAMP_ENUM)data.show1);
		}
		if (CampScoreLabel != null)
		{
			CampScoreLabel.text = data.value.ToString();
		}
	}

	protected override void ResetUI()
	{
		base.ResetUI();
		if (CampLabel != null)
		{
			CampLabel.text = string.Empty;
		}
		if (CampScoreLabel != null)
		{
			CampScoreLabel.text = string.Empty;
		}
	}
}
