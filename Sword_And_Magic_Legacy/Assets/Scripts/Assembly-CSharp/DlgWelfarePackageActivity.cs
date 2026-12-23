public class DlgWelfarePackageActivity : DlgWelfareSingleAward
{
	protected override string GetWelfareBg()
	{
		if (mActivity != null)
		{
			return mActivity.GetBgIcon(true);
		}
		return string.Empty;
	}
}
