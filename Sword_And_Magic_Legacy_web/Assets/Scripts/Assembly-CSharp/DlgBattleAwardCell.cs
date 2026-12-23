using UnityEngine;

public class DlgBattleAwardCell : MonoBehaviour
{
	public UILabel AwardRankLabel;

	public UILabel RankLabel;

	public GameObject ExpNode;

	public UILabel ExpLabel;

	public GameObject ItemNode;

	public UILabel ItemLabel;

	public DlgButton ItemBtn;

	private uint mItemId;

	public void SetInfo(DlgBattleAward.AWARD_INFO info)
	{
		mItemId = info.ItemId;
		if (AwardRankLabel != null)
		{
			AwardRankLabel.text = string.Format(UEGlobal.GetString("BATTLE_AWARD_RANK"), info.AwardRank);
		}
		if (RankLabel != null)
		{
			RankLabel.text = string.Format(UEGlobal.GetString("BATTLE_AWARD_RANK_SECTION"), info.MinRank, info.MaxRank);
		}
		if (ExpNode != null)
		{
			ExpNode.SetActive(info.Exp > 0);
		}
		if (ExpLabel != null)
		{
			ExpLabel.text = info.Exp.ToString();
		}
		if (ItemNode != null)
		{
			ItemNode.SetActive(info.ItemNum > 0);
		}
		if (ItemLabel != null)
		{
			ItemLabel.text = info.ItemNum.ToString();
		}
		if (ItemBtn != null)
		{
			ItemBtn.SetOnClickCallback(ItemClickHandler);
		}
	}

	private void ItemClickHandler()
	{
		UIUtility.ShowIvtrItemHover(mItemId);
	}
}
