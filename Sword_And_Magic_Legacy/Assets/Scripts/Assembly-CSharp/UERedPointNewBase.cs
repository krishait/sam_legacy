public abstract class UERedPointNewBase : UERedPointBase
{
	private bool mIsShow;

	public void ShowRedPoint(bool isShow)
	{
		mIsShow = isShow;
	}

	public override bool CanShow()
	{
		return mIsShow;
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.New;
	}
}
