using System.Reflection;
using UEWelfare;

public class DlgWelfareSingleAward : DlgWelfareBase
{
	public DlgWelfareBatchAwardCell BatchAwardCell;

	protected BatchAward mBatchAward;

	public override void OnInit()
	{
		base.OnInit();
		if (BatchAwardCell != null)
		{
			BatchAwardCell.OnInit();
		}
		PropertyInfo[] properties = GetType().GetProperties();
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (UEGlobal.GetWelfareMan() != null && mActivity != null && mActivity.GetAwards() != null)
		{
			mBatchAward = mActivity.GetSingleAward();
			if (BatchAwardCell != null)
			{
				BatchAwardCell.Show(mBatchAward != null);
				BatchAwardCell.Init(mBatchAward);
			}
		}
	}
}
