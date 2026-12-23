using UEWelfare;

public class DlgWelfareSingleOper : DlgWelfareBase
{
	public DlgWelfareBatchAwardCellBase BatchAwardCell;

	public UILabel LeftTimeLabel;

	protected int mCurSelectIndex;

	public override void OnInit()
	{
		base.OnInit();
		if (BatchAwardCell != null)
		{
			BatchAwardCell.OnInit();
		}
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (mActivity != null)
		{
			int awardIndex = mActivity.GetAwardIndex();
			if (mActivity.GetAwardStateByIndex(awardIndex) == BatchAwardState.Unfinished)
			{
				mCurSelectIndex = awardIndex;
			}
			else if (mActivity.HasUngetedAward())
			{
				mCurSelectIndex = mActivity.GetFirstUngetedAwardIndex();
			}
			else if (awardIndex + 1 < mActivity.GetAwardCount())
			{
				mCurSelectIndex = awardIndex + 1;
			}
		}
		else
		{
			mCurSelectIndex = 0;
		}
		UpdateCurAward();
	}

	protected virtual void UpdateCurAward()
	{
		if (mActivity != null && BatchAwardCell != null && mActivity.GetAwards() != null && mCurSelectIndex >= 0 && mCurSelectIndex < mActivity.GetAwards().Count)
		{
			BatchAwardCell.Index = mCurSelectIndex;
			BatchAwardCell.Init(mActivity.GetAwards()[mCurSelectIndex]);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (LeftTimeLabel != null && mActivity != null)
		{
			int num = -1;
			num = ((mCurSelectIndex != 0 || mActivity.GetState() != UEWelfareBase.ActivityState.Delay) ? ((mCurSelectIndex - mActivity.GetAwardIndex()) * UETimeUtil.GetOneDayTotalSeconds() - UETimeUtil.GetTodayPassSeconds(true)) : mActivity.GetDelayLeftSeconds());
			if (num > 0)
			{
				LeftTimeLabel.text = UIUtility.TimeToString(num);
			}
			else
			{
				LeftTimeLabel.text = string.Empty;
			}
		}
	}
}
