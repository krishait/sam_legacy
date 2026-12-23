public class DlgHorcruxCondtionCell : DlgGridCell
{
	public DlgInventoryItem NeedItem;

	public DlgButton ItemBtn;

	public UILabel DescLabel;

	public UILabel NumLabel;

	private UnLockCondition mUnlockCondition;

	public void SetInfo(UnLockCondition unlockCondition)
	{
		mUnlockCondition = unlockCondition;
		int cur = 0;
		int max = 0;
		unlockCondition.GetProgress(ref cur, ref max);
		switch (mUnlockCondition.UType)
		{
		case UEHostHorcrux.UnlockConditionType.item:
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
		case UEHostHorcrux.UnlockConditionType.task:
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
				DescLabel.text = string.Format(UEGlobal.GetString("HORCRUX_CONDITION_DESC"), UEGlobal.GetDataMan().GetTextByID(unlockCondition.TaskDesc));
			}
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				DescLabel.text += unlockCondition.TaskId;
			}
			break;
		case UEHostHorcrux.UnlockConditionType.horcruxNum:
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
				DescLabel.text = UEGlobal.GetString("HORCRUX_CONDITION_NUM");
			}
			break;
		case UEHostHorcrux.UnlockConditionType.horcrux:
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
				DescLabel.text = unlockCondition.GetHorcruxDesc();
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
