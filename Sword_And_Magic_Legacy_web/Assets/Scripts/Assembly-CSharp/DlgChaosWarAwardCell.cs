using UnityEngine;

public class DlgChaosWarAwardCell : MonoBehaviour
{
	public UILabel AwardRankLabel;

	public UILabel RankLabel;

	public UILabel ItemLabel_Main;

	public DlgButton ItemBtn_Main;

	public UILabel ItemLabel_Secondary;

	public DlgButton ItemBtn_Secondary;

	private uint mItemId_Main;

	private uint mItemID_Secondary;

	public void SetInfo(DlgChaosBattleAward.CHAOSWAR_AWARD_INFO info)
	{
		mItemId_Main = info.ItemId_Main;
		mItemID_Secondary = info.ItemId_Secondary;
		if (AwardRankLabel != null)
		{
			AwardRankLabel.text = string.Format(UEGlobal.GetString("BATTLE_AWARD_RANK"), info.AwardRank);
		}
		if (RankLabel != null)
		{
			RankLabel.text = string.Format(UEGlobal.GetString("BATTLE_AWARD_RANK_SECTION"), info.MinRank, info.MaxRank);
		}
		if (ItemLabel_Main != null)
		{
			ItemLabel_Main.text = info.ItemNum_Main.ToString();
		}
		if (ItemBtn_Main != null)
		{
			ItemBtn_Main.SetOnClickCallback(ItemMainClickHandler);
		}
		if (ItemLabel_Secondary != null)
		{
			ItemLabel_Secondary.text = info.ItemNum_Secondary.ToString();
		}
		if (ItemBtn_Secondary != null)
		{
			ItemBtn_Secondary.SetOnClickCallback(ItemSecondaryClickHandler);
		}
	}

	private void ItemMainClickHandler()
	{
		UIUtility.ShowIvtrItemHover(mItemId_Main);
	}

	private void ItemSecondaryClickHandler()
	{
		UIUtility.ShowIvtrItemHover(mItemID_Secondary);
	}
}
