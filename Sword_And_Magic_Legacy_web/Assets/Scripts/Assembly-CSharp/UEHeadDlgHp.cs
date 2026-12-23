using UnityEngine;

public class UEHeadDlgHp : UEHeadDlgBase
{
	public const float HP_COMMON_ALP = 0.6f;

	public bool AlwaysShow;

	private DlgHPProgress mProgress;

	private UIWidget mWidget;

	private float mHideDelay = 3f;

	private bool mWaitToHide;

	private float mDelayTime;

	private bool mIsCurrentSelect;

	public UEHeadDlgHp(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		mProgress = lableMan.CreateDlgHp();
		mDlgObj = mProgress.gameObject;
		mWidget = mDlgObj.GetComponent<UIWidget>();
	}

	public override float GetHeight()
	{
		return 16f;
	}

	public override void Show(bool isShows)
	{
		if (isShows)
		{
			if (!IsShow())
			{
				mDlgObj.SetActive(true);
				mWaitToHide = false;
				HeadDlgMan.UpdatePos();
				Tick();
			}
		}
		else if (IsShow() && !AlwaysShow)
		{
			mDlgObj.SetActive(false);
			mWaitToHide = false;
			HeadDlgMan.UpdatePos();
		}
	}

	public void ShowOnce()
	{
		if (!AlwaysShow)
		{
			if (!IsShow())
			{
				Show(true);
			}
			mWaitToHide = true;
			mDelayTime = mHideDelay;
		}
	}

	public void SetSelect(bool select)
	{
		mIsCurrentSelect = select;
	}

	public override void Tick()
	{
		base.Tick();
		if (!IsShow())
		{
			return;
		}
		if (mWaitToHide)
		{
			mDelayTime -= Time.deltaTime;
			if (mDelayTime < 0f)
			{
				mDlgObj.SetActive(false);
				mWaitToHide = false;
			}
		}
		if (HeadDlgMan.OwnerObj == null)
		{
			return;
		}
		if (HeadDlgMan.OwnerObj is UEElsePlayer)
		{
			UEElsePlayer uEElsePlayer = HeadDlgMan.OwnerObj as UEElsePlayer;
			if (uEElsePlayer.MaxHP != 0)
			{
				mProgress.SetValue(uEElsePlayer.CurHP, uEElsePlayer.MaxHP);
			}
			if (uEElsePlayer.MaxHP > 0)
			{
				mWidget.alpha = 0.6f;
			}
			else
			{
				mWidget.alpha = 0f;
			}
		}
		if (!(HeadDlgMan.OwnerObj is UENPC))
		{
			return;
		}
		UENPC uENPC = HeadDlgMan.OwnerObj as UENPC;
		if (uENPC.MaxHP != 0)
		{
			mProgress.SetValue(uENPC.CurHP, uENPC.MaxHP);
		}
		if (uENPC.MaxHP > 0)
		{
			if (mIsCurrentSelect)
			{
				mWidget.alpha = 1f;
			}
			else
			{
				mWidget.alpha = 0.6f;
			}
		}
		else
		{
			mWidget.alpha = 0f;
		}
	}

	public override void clear()
	{
		base.clear();
		AlwaysShow = false;
		SetSelect(false);
		if (mProgress != null)
		{
			mProgress.Clear();
		}
	}
}
