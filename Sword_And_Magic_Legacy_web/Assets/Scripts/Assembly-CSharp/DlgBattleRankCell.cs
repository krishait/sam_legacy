using UnityEngine;

public class DlgBattleRankCell : DlgGridCell
{
	public UISprite RankSp1;

	public UISprite RankSp2;

	public UILabel RankLabel;

	public UISprite Icon;

	public UILabel NameLabel;

	public UILabel KillLabel;

	public UILabel ScoreLabel;

	public GameObject SelfFlag;

	public void SetInfo(UEPlayerTransformMan.PlayerScoreInfo info, int rank)
	{
		if (RankSp1 != null)
		{
			UEUITools.SetSpriteName(RankSp1, UEPlayerUtil.GetRankSprite(rank + 1));
		}
		if (RankSp2 != null)
		{
			UEUITools.SetSpriteName(RankSp2, UEPlayerUtil.GetRankSprite(rank + 1));
		}
		if (RankLabel != null)
		{
			RankLabel.text = (rank + 1).ToString();
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetHeadIcon(info.prof, info.gender));
		}
		if (NameLabel != null)
		{
			NameLabel.text = info.name;
		}
		if (KillLabel != null)
		{
			KillLabel.text = info.kill_player_num.ToString();
		}
		if (ScoreLabel != null)
		{
			ScoreLabel.text = info.score.ToString();
		}
		if (SelfFlag != null)
		{
			SelfFlag.SetActive(info.roleId == UEGlobal.GetHostPlayerID());
		}
	}

	public void SetInfo(UEGSS2CBattleResult.battle_info info, int rank)
	{
		if (RankSp1 != null)
		{
			UEUITools.SetSpriteName(RankSp1, UEPlayerUtil.GetRankSprite(rank + 1));
		}
		if (RankSp2 != null)
		{
			UEUITools.SetSpriteName(RankSp2, UEPlayerUtil.GetRankSprite(rank + 1));
		}
		if (RankLabel != null)
		{
			RankLabel.text = (rank + 1).ToString();
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetHeadIcon(info.prof, info.gender));
		}
		if (NameLabel != null)
		{
			NameLabel.text = info.name;
		}
		if (KillLabel != null)
		{
			KillLabel.text = info.kill_player_num.ToString();
		}
		if (ScoreLabel != null)
		{
			ScoreLabel.text = info.score.ToString();
		}
		if (SelfFlag != null)
		{
			SelfFlag.SetActive(info.roleId == UEGlobal.GetHostPlayerID());
		}
	}
}
