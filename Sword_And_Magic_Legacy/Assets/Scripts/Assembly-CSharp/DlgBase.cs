public class DlgBase : DlgObject
{
	protected bool mIsInited;

	protected bool mIsShow;

	public virtual void Init()
	{
		if (!mIsInited)
		{
			mIsInited = true;
			mIsShow = false;
		}
	}

	public override void Hide()
	{
		base.Hide();
		mIsShow = false;
	}

	public override bool Show()
	{
		base.Show();
		mIsShow = true;
		return true;
	}

	public void ToggleShow()
	{
		if (!IsShow())
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	public override bool IsShow()
	{
		return mIsShow;
	}
}
