using AnimationOrTween;
using UnityEngine;

public class DlgFoldingScrollCell : DlgScrollCell
{
	public Transform _tweenTrans;

	public bool _enableFolding = true;

	protected TweenAlpha mTweenAlpha;

	protected TweenScale mTweenScale;

	protected bool mIsFolding = true;

	protected float mFoldingTime;

	public bool isFoldFinish;

	public bool IsFolding
	{
		get
		{
			return mIsFolding;
		}
		set
		{
			mIsFolding = value;
		}
	}

	protected bool IsHaveChildContent
	{
		set
		{
			_enableFolding = value;
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		UIPlayTween component = GetComponent<UIPlayTween>();
		if (component != null)
		{
			component.trigger = Trigger.None;
			component.playDirection = Direction.Forward;
		}
		if (_tweenTrans != null)
		{
			mTweenAlpha = UEMonoTools.GetComponent<TweenAlpha>(_tweenTrans.gameObject, true);
			if (mTweenAlpha != null)
			{
				mTweenAlpha.tweenGroup = -2;
			}
			mTweenScale = UEMonoTools.GetComponent<TweenScale>(_tweenTrans.gameObject, true);
			if (mTweenScale != null)
			{
				mTweenScale.tweenGroup = -2;
			}
		}
		ShowTweenObj(false);
	}

	public override void OnSelected(bool isSelected)
	{
		base.OnSelected(isSelected);
		if (!_enableFolding)
		{
			return;
		}
		if (mIsFolding)
		{
			if (!isSelected)
			{
				return;
			}
			PlayExtendTween(true);
			mIsFolding = false;
			DlgFoldingScrollView dlgFoldingScrollView = base.ParentView as DlgFoldingScrollView;
			if (dlgFoldingScrollView != null)
			{
				dlgFoldingScrollView.NotifyStartExtend(true);
				if (dlgFoldingScrollView._scrollToCellOnExtend)
				{
					dlgFoldingScrollView.DelayScrollToCell(base.Index, true);
				}
			}
			OnExtend(true);
		}
		else
		{
			PlayExtendTween(false);
			DlgFoldingScrollView dlgFoldingScrollView2 = base.ParentView as DlgFoldingScrollView;
			if (dlgFoldingScrollView2 != null)
			{
				dlgFoldingScrollView2.NotifyStartExtend(false);
			}
			mIsFolding = true;
			OnExtend(false);
		}
	}

	private void PlayExtendTween(bool isForward)
	{
		ShowTweenObj(true);
		if (_tweenTrans != null)
		{
			UEUITools.PlayTween(this, -2, isForward, "PlayTweenCallback");
		}
	}

	private void PlayTweenCallback()
	{
		OnExtendFinished(!mIsFolding);
	}

	public void SetFoldingTime(float foldingTime)
	{
		mFoldingTime = foldingTime;
		if (mTweenAlpha != null)
		{
			mTweenAlpha.duration = mFoldingTime;
		}
		if (mTweenScale != null)
		{
			mTweenScale.duration = mFoldingTime;
		}
	}

	public virtual void OnExtend(bool isExtend)
	{
		isFoldFinish = false;
		ProcessAllDefaultTween();
		if (isExtend)
		{
			ShowTweenObj(true);
		}
	}

	protected void OnExtendFinished(bool isExtend)
	{
		isFoldFinish = true;
		if (!isExtend)
		{
			ShowTweenObj(false);
		}
	}

	protected void ShowTweenObj(bool isShow)
	{
		if (_tweenTrans != null)
		{
			_tweenTrans.gameObject.SetActive(isShow);
		}
	}
}
