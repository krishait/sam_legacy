using System.Collections.Generic;
using UnityEngine;

public class DlgFightPower : DlgPanel, UETipTweenMan.ITipTween
{
	private enum PERIOD
	{
		PERIOD_DEFAULT = 0,
		PERIOD_ZERO = 1,
		PERIOD_FIRST = 2,
		PERIOD_SECOND = 3
	}

	public UILabel _lab;

	public UILabel _addLabel;

	public UILabel _incValTweenLabel;

	public List<UISprite> Icons;

	public UILabel _decLabel;

	public UILabel _decValTweenLabel;

	public List<UISprite> Icons2;

	public float _MaxTime = 2f;

	public float _normalStep = 4f;

	public float _waitTime = 3f;

	private float mCurStep;

	private float mPrePower;

	private float mPreBegin;

	private int mCurPower;

	private bool mPowerAdd;

	private float mWaiteTime;

	private float mLastTime;

	private PERIOD mPeriod;

	public float NextTipTime = 1f;

	public void SetPower(int prePower, int curPower)
	{
		if (prePower == curPower)
		{
			return;
		}
		if (curPower > prePower)
		{
			mPowerAdd = true;
		}
		else
		{
			mPowerAdd = false;
		}
		Show();
		mWaiteTime = 0f;
		mLastTime = 0f;
		if (mPeriod == PERIOD.PERIOD_DEFAULT)
		{
			mPrePower = prePower;
			mCurPower = curPower;
			mPreBegin = prePower;
			mPeriod = PERIOD.PERIOD_ZERO;
			UEUITools.PlayTween(base.gameObject, 0);
		}
		else if (mPeriod == PERIOD.PERIOD_FIRST)
		{
			mPrePower = prePower;
			mCurPower = curPower;
			mPreBegin = prePower;
			mPeriod = PERIOD.PERIOD_ZERO;
			UEUITools.PlayTween(_lab, 0);
		}
		else
		{
			mCurPower = curPower;
			mPeriod = PERIOD.PERIOD_ZERO;
			UEUITools.PlayTween(_lab, 0);
		}
		if (_addLabel != null)
		{
			_addLabel.gameObject.SetActive(false);
			_addLabel.text = (mCurPower - (int)mPreBegin).ToString();
		}
		if (_incValTweenLabel != null)
		{
			_incValTweenLabel.gameObject.SetActive(false);
			_incValTweenLabel.text = (mCurPower - (int)mPreBegin).ToString();
		}
		if (Icons != null)
		{
			for (int i = 0; i < Icons.Count; i++)
			{
				if (Icons[i] != null)
				{
					Icons[i].gameObject.SetActive(false);
				}
			}
		}
		if (_decLabel != null)
		{
			_decLabel.gameObject.SetActive(false);
			_decLabel.text = ((int)mPreBegin - mCurPower).ToString();
		}
		if (_decValTweenLabel != null)
		{
			_decValTweenLabel.gameObject.SetActive(false);
			_decValTweenLabel.text = ((int)mPreBegin - mCurPower).ToString();
		}
		if (Icons2 != null)
		{
			for (int j = 0; j < Icons2.Count; j++)
			{
				if (Icons2[j] != null)
				{
					Icons2[j].gameObject.SetActive(false);
				}
			}
		}
		float num = Mathf.Abs((float)(mCurPower - (int)mPrePower) / _normalStep);
		if (num > _MaxTime)
		{
			mCurStep = (float)(mCurPower - (int)mPrePower) / _MaxTime;
		}
		else if (mPowerAdd)
		{
			mCurStep = Mathf.Abs(_normalStep);
		}
		else
		{
			mCurStep = 0f - Mathf.Abs(_normalStep);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mPrePower != (float)mCurPower)
		{
			mPrePower += mCurStep * Time.deltaTime;
			if (mPowerAdd)
			{
				mPrePower = ((!(mPrePower > (float)mCurPower)) ? mPrePower : ((float)mCurPower));
			}
			else
			{
				mPrePower = ((!(mPrePower < (float)mCurPower)) ? mPrePower : ((float)mCurPower));
			}
			if (_lab != null)
			{
				_lab.text = ((int)mPrePower/*cast due to constrained. prefix*/).ToString();
			}
			mLastTime += Time.deltaTime;
			if (!(mLastTime > _MaxTime - 0.5f) || mPeriod == PERIOD.PERIOD_FIRST)
			{
				return;
			}
			if (mPowerAdd)
			{
				if (_incValTweenLabel != null)
				{
					_incValTweenLabel.gameObject.SetActive(true);
				}
				if (_addLabel != null)
				{
					_addLabel.gameObject.SetActive(true);
				}
				if (Icons != null)
				{
					for (int i = 0; i < Icons.Count; i++)
					{
						if (Icons[i] != null)
						{
							Icons[i].gameObject.SetActive(true);
						}
					}
				}
				mPeriod = PERIOD.PERIOD_FIRST;
				UEUITools.ResetTween(base.gameObject, 1, true);
				UEUITools.PlayTween(base.gameObject, 1);
				return;
			}
			if (_decLabel != null)
			{
				_decLabel.gameObject.SetActive(true);
			}
			if (_decValTweenLabel != null)
			{
				_decValTweenLabel.gameObject.SetActive(true);
			}
			if (Icons2 != null)
			{
				for (int j = 0; j < Icons2.Count; j++)
				{
					if (Icons2[j] != null)
					{
						Icons2[j].gameObject.SetActive(true);
					}
				}
			}
			mPeriod = PERIOD.PERIOD_FIRST;
			UEUITools.ResetTween(base.gameObject, 1, true);
			UEUITools.PlayTween(base.gameObject, 1);
		}
		else
		{
			mWaiteTime += Time.deltaTime;
			if (mWaiteTime > _waitTime && mPeriod != PERIOD.PERIOD_SECOND)
			{
				mPeriod = PERIOD.PERIOD_SECOND;
				UEUITools.PlayTween(this, 2, true, "OnTweenOver");
			}
		}
	}

	public void OnTweenOver()
	{
		Close();
	}

	public float GetNextTipTime()
	{
		return NextTipTime;
	}
}
