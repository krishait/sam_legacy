public class DlgPlayerTransformAwardCell : DlgGridCell
{
	public UILabel AwardRankLabel;

	public UILabel RankLabel;

	public UILabel ItemNum_Label;

	public UISprite Item_Sprite;

	public DlgButton Item_Btn;

	private DlgPlayerTransformAward.PlAYER_TRANSFORM_AWARD_INFO mAwardInfo;

	private DATA_ESSENCE itemConfig;

	public void SetInfo(DlgPlayerTransformAward.PlAYER_TRANSFORM_AWARD_INFO info)
	{
		if (info == null)
		{
			return;
		}
		mAwardInfo = info;
		DATA_TYPE dt;
		itemConfig = UEGlobal.GetGame().DataMan.GetData(info.ItemId, ID_SPACE.ID_SPACE_ESSENCE, out dt) as DATA_ESSENCE;
		if (itemConfig != null)
		{
			if (AwardRankLabel != null)
			{
				AwardRankLabel.text = string.Format(UEGlobal.GetString("BATTLE_AWARD_RANK"), info.AwardRank);
			}
			if (RankLabel != null)
			{
				RankLabel.text = string.Format(UEGlobal.GetString("BATTLE_AWARD_RANK_SECTION"), info.MinRank, info.MaxRank);
			}
			if (ItemNum_Label != null)
			{
				ItemNum_Label.text = info.ItemNum.ToString();
			}
			if (Item_Sprite != null)
			{
				UEUITools.SetSpriteName(Item_Sprite, UIUtility.GetIconName(itemConfig.item_prop.icon_path));
			}
			if (Item_Btn != null)
			{
				Item_Btn.SetOnClickCallback(ItemMainClickHandler);
			}
		}
	}

	private void ItemMainClickHandler()
	{
		if (mAwardInfo != null)
		{
			UIUtility.ShowIvtrItemHover(mAwardInfo.ItemId);
		}
	}
}
