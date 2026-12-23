using System;

public class DlgNotice : DlgPanel
{
	public UILabel Title;

	public DlgScrollTextView Notice;

	public DlgButton Button;

	private Action mOnClickCallBack;

	public override void OnCreate()
	{
		base.OnCreate();
		if (Button != null)
		{
			Button.SetOnClickCallback(OnClick);
		}
	}

	public bool SetNotice(string notice, Action callback)
	{
		if (null == Notice)
		{
			return false;
		}
		mOnClickCallBack = callback;
		if (Notice != null)
		{
			Notice.SetText(notice);
		}
		Show();
		return true;
	}

	private void OnClick()
	{
		if (mOnClickCallBack != null)
		{
			mOnClickCallBack();
		}
		Hide();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mOnClickCallBack = null;
	}
}
