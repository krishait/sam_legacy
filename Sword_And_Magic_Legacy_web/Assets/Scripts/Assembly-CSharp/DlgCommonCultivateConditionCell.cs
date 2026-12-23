public class DlgCommonCultivateConditionCell : DlgGridCell
{
	public DlgInventoryItem NeedItem;

	public DlgButton ItemBtn;

	public UILabel DescLabel;

	public UILabel NumLabel;

	private UECultivateUnlockCondition mUnlockCondition;

	public void SetInfo(UECultivateUnlockCondition unlockCondition)
	{
		mUnlockCondition = unlockCondition;
		int cur = 0;
		int max = 0;
		unlockCondition.GetProgress(ref cur, ref max);
		switch (mUnlockCondition.UType)
		{
		case UECultivateUnlockCondition.UnlockConditionType.Item:
			if (NeedItem != null)
			{
				NeedItem.gameObject.SetActive(true);
				NeedItem.SetItem(unlockCondition.ItemId);
			}
			if (ItemBtn != null)
			{
				ItemBtn.Show();
				ItemBtn.SetOnClickCallback(ItemBtnOnClick);
			}
			if (DescLabel != null)
			{
				DescLabel.text = string.Empty;
			}
			break;
		case UECultivateUnlockCondition.UnlockConditionType.Task:
			if (NeedItem != null)
			{
				NeedItem.gameObject.SetActive(false);
			}
			if (ItemBtn != null)
			{
				ItemBtn.Hide();
			}
			if (DescLabel != null)
			{
				DescLabel.text = UEGlobal.GetDataMan().GetTextByID(unlockCondition.TaskDesc);
			}
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				DescLabel.text += unlockCondition.TaskId;
			}
			break;
		case UECultivateUnlockCondition.UnlockConditionType.System:
			if (NeedItem != null)
			{
				NeedItem.gameObject.SetActive(false);
			}
			if (ItemBtn != null)
			{
				ItemBtn.Hide();
			}
			if (DescLabel != null)
			{
				DescLabel.text = mUnlockCondition.GetUnlockDesc();
			}
			break;
		}
		if (NumLabel != null)
		{
			NumLabel.text = cur + "/" + max;
		}
	}

	private void ItemBtnOnClick()
	{
		if (mUnlockCondition != null)
		{
			UIUtility.ShowIvtrItemHover(mUnlockCondition.ItemId);
		}
	}
}
