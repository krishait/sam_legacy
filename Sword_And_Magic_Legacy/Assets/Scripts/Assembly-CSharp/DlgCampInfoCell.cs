using GNET.Rpcdata;

public class DlgCampInfoCell : DlgGridCell
{
	public UILabel RankLabel;

	public UISprite Icon;

	public UILabel NameLabel;

	public UILabel CampLabel;

	public UILabel ScoreLabel;

	public void SetInfo(CampRoleRank info)
	{
		if (RankLabel != null)
		{
			RankLabel.text = info.rank.ToString();
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetHeadIcon(info.prof, info.gender));
		}
		if (NameLabel != null)
		{
			NameLabel.text = info.name.getString("UNICODE");
		}
		if (ScoreLabel != null)
		{
			ScoreLabel.text = info.score.ToString();
		}
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && CampLabel != null)
		{
			CampLabel.text = UECampBattleMan.GetCampName((UECampBattleMan.CAMP_ENUM)info.camp_id);
			if (info.camp_id != 0)
			{
				CampLabel.color = UECampBattleMan.GetCampColor((UECampBattleMan.CAMP_ENUM)info.camp_id);
			}
		}
	}
}
