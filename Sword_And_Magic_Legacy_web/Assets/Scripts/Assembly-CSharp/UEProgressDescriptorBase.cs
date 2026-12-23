public class UEProgressDescriptorBase
{
	private bool mActive;

	private bool mHideIfFull;

	private bool mAutoTitle;

	private bool mIsForward = true;

	private float mCur;

	private float mMax;

	private string mTitle;

	private UEProgressMan.DlgProgressType _type;

	private UEProgressMan.FullDelegate mFullCallback;

	public UEProgressDescriptorBase(UEProgressMan.DlgProgressType type)
	{
		mCur = 0f;
		mMax = 0f;
		_type = type;
	}

	public UEProgressMan.DlgProgressType GetProgressType()
	{
		return _type;
	}

	public float GetCurProgress()
	{
		return mCur;
	}

	public float GetMaxProgress()
	{
		return mMax;
	}

	public void SetCurProgress(float cur)
	{
		mCur = cur;
	}

	public void SetMaxProgress(float max)
	{
		mMax = max;
	}

	public bool IsActive()
	{
		return mActive;
	}

	public bool IsForward()
	{
		return mIsForward;
	}

	public void Show(float cur, float max, bool hideIfFull = true, bool froward = true, UEProgressMan.FullDelegate callback = null)
	{
		mCur = cur;
		mMax = max;
		mHideIfFull = hideIfFull;
		mActive = true;
		mAutoTitle = true;
		mIsForward = froward;
		mFullCallback = callback;
	}

	public void Show(float cur, float max, string title, bool hideIfFull = true, bool froward = true, UEProgressMan.FullDelegate callback = null)
	{
		mCur = cur;
		mMax = max;
		mHideIfFull = hideIfFull;
		mActive = true;
		mAutoTitle = false;
		mTitle = title;
		mIsForward = froward;
		mFullCallback = callback;
	}

	public void Hide()
	{
		mActive = false;
	}

	public void Tick(float detailTime)
	{
		float num = detailTime * 0.001f;
		mCur += num;
		if (mCur >= mMax)
		{
			mCur = mMax;
			if (mHideIfFull)
			{
				mActive = false;
			}
			if (mFullCallback != null)
			{
				mFullCallback();
			}
		}
	}

	public string GetTitle()
	{
		if (mAutoTitle)
		{
			UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
			if (progerssMan != null)
			{
				return progerssMan.GetDefaultTile(GetProgressType());
			}
			return string.Empty;
		}
		return mTitle;
	}

	public bool AutoTitle()
	{
		return mAutoTitle;
	}
}
