public class DlgCheckBox : DlgButton
{
	public delegate void DelegateCheckBox(bool isChecked);

	public SelectChange[] CheckedChanges;

	public bool DefaultChecked;

	public bool isClickSetCheck = true;

	private bool mIsChecked;

	private DelegateCheckBox mCheckCallback;

	protected override void Awake()
	{
		base.Awake();
		SetDefaultChecked();
		isClickSetCheck = true;
	}

	public void SetOnCheckCallback(DelegateCheckBox callback)
	{
		mCheckCallback = callback;
	}

	protected override void OnClick()
	{
		base.OnClick();
		if (isClickSetCheck)
		{
			SetChecked(!mIsChecked);
		}
	}

	public void SetChecked(bool isChecked, bool invokeCallback = true)
	{
		mIsChecked = isChecked;
		for (int i = 0; i < CheckedChanges.Length; i++)
		{
			CheckedChanges[i].Select(isChecked);
		}
		if (invokeCallback && mCheckCallback != null)
		{
			mCheckCallback(isChecked);
		}
	}

	public bool IsChecked()
	{
		return mIsChecked;
	}

	public void SetDefaultChecked()
	{
		SetChecked(DefaultChecked, false);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCheckCallback = null;
	}
}
