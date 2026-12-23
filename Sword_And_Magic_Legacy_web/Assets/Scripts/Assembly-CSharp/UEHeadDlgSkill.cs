using UnityEngine;

public class UEHeadDlgSkill : UEHeadDlgBase
{
	private UISlider mSlider;

	private float mTotalTime;

	private float mCurTime;

	private TweenAlpha mTweenAlpha;

	private TweenPosition mTweenPosition;

	private bool mIsForword;

	private float mDefaultAlpha;

	private Vector3 mDefaultPostion;

	public UEHeadDlgSkill(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		mSlider = lableMan.CreateDlgSkillProgress();
		mDlgObj = mSlider.gameObject;
		mTweenAlpha = mDlgObj.GetComponent<TweenAlpha>();
		mTweenPosition = mDlgObj.GetComponent<TweenPosition>();
		EventDelegate item = new EventDelegate(TweenOver);
		mTweenAlpha.onFinished.Add(item);
		mDefaultAlpha = mSlider.alpha;
		mDefaultPostion = mSlider.transform.localPosition;
	}

	public void Init(bool forword, float totalTime, float curTime)
	{
		mIsForword = forword;
		mTotalTime = totalTime;
		mCurTime = curTime;
	}

	public override void Tick()
	{
		base.Tick();
		mCurTime += Time.deltaTime;
		if (mCurTime >= mTotalTime)
		{
			mSlider.value = 1f;
			mDlgObj.SetActive(false);
		}
		else if (mIsForword)
		{
			mSlider.value = mCurTime / mTotalTime;
		}
		else
		{
			mSlider.value = 1f - mCurTime / mTotalTime;
		}
	}

	public override void Show(bool isShow)
	{
		if (isShow)
		{
			mDlgObj.SetActive(true);
			mSlider.alpha = mDefaultAlpha;
			mSlider.transform.localPosition = mDefaultPostion;
		}
		else
		{
			mDlgObj.SetActive(false);
		}
	}

	public void Interrput()
	{
		mTweenAlpha.ResetToBeginning();
		mTweenPosition.ResetToBeginning();
		mTweenAlpha.Play(true);
		mTweenPosition.Play(true);
	}

	public override float GetHeight()
	{
		return 0f;
	}

	private void TweenReSet()
	{
		mTweenAlpha.enabled = false;
		mTweenPosition.enabled = false;
		mTweenAlpha.ResetToBeginning();
		mTweenPosition.ResetToBeginning();
	}

	private void TweenOver()
	{
		TweenReSet();
		mDlgObj.gameObject.SetActive(false);
	}
}
