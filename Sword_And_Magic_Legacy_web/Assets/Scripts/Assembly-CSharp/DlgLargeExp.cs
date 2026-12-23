using UnityEngine;

public class DlgLargeExp : DlgChild, UETipTweenMan.ITipTween
{
	public float _labelIncDuration;

	public float _bezierDuration;

	public float _progressIncDuration;

	public GameObject _bottomAnchor;

	public Transform _positionLoad;

	public int TweenGroupTaskExp = 30;

	public int TweenGroupExpHide = 31;

	public int TweenGroupHide = 32;

	public TweenPosition _labelSlideHide;

	public UILabel _expLabel;

	public UIPanel _expPanel;

	public Transform _bgLoad;

	private UISlider mExpProgress;

	public GameObject _effectStartLoad;

	public GameObject _effectEndLoad;

	public GameObject SpeedUpNode;

	public UILabel SpeedExpLabel;

	public string _effectStars;

	private PLAYER_LEVELEXP_CONFIG mLevelUpExp;

	private DATA_TYPE mDataType;

	private int mLevel;

	private float mDelExp;

	private float mCurExp;

	public long CurLevelNeedExp;

	public bool IsPlaying;

	private bool mIsPlaying31Group;

	private bool mLabeNeedTick;

	private float mStart;

	private float mEnd;

	private float mStep;

	private bool mWaitBegin;

	public float _waitTime;

	private long mCurWaitTime;

	private uint mFlyBegin;

	private bool mFlying;

	private bool mProgressTick;

	private float mStartExp;

	private float mStepExp;

	private Vector3 mFrontLoc;

	private bool mIsRight;

	private IncExp mCurCmd;

	private float mAddExpPer;

	public float NextTipTime = 1f;

	public DlgLargeExp()
	{
		mDelExp = 0f;
		mCurExp = 0f;
		IsPlaying = false;
		mLabeNeedTick = false;
		mStart = 0f;
		mEnd = 0f;
		mStep = 0f;
		mProgressTick = false;
		mStartExp = 0f;
		mStepExp = 0f;
		CurLevelNeedExp = 0L;
		mLevel = 0;
		mFlying = false;
		mIsRight = true;
		mIsPlaying31Group = false;
		mWaitBegin = false;
		mCurWaitTime = UETimeUtil.GetMilliSecond();
	}

	public override void OnInit()
	{
		base.OnInit();
		Hide();
		mLevelUpExp = (PLAYER_LEVELEXP_CONFIG)UEGlobal.GetDataMan().GetData(385u, ID_SPACE.ID_SPACE_CONFIG, out mDataType);
		mFlyBegin = UETimeUtil.GetMilliSecond();
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && _effectStars != null && _effectStartLoad != null)
		{
			uIMan.AddEffect(_effectStars, _effectStartLoad.transform);
		}
		_effectStartLoad.SetActive(false);
	}

	public override void OnShow()
	{
		base.OnShow();
		_effectStartLoad.SetActive(false);
		if (SpeedUpNode != null)
		{
			SpeedUpNode.SetActive(false);
		}
	}

	public void GetCurLevelNeedExp(int level)
	{
		if (mLevelUpExp != null && mDataType == DATA_TYPE.DT_PLAYER_LEVELEXP_CONFIG)
		{
			CurLevelNeedExp = mLevelUpExp.player_levels[level].need_exp;
		}
	}

	public void PlayTween(IncExp inc, Vector3 pos)
	{
		IsPlaying = true;
		mCurCmd = inc;
		mLevel = inc.curLevel;
		mCurExp = inc.curExp;
		mDelExp = inc.expInc;
		LabelBeginInc(mCurCmd.expInc / 2, mCurCmd.expInc, _labelIncDuration);
		bool flag = UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().IsInExpSpeedUp();
		mAddExpPer = UEGlobal.GetHostPlayerExpRatio();
		int num = ((mAddExpPer != 0f) ? Mathf.FloorToInt(mStart / mAddExpPer * (mAddExpPer - 1f)) : 0);
		if (SpeedUpNode != null)
		{
			SpeedUpNode.SetActive(flag && num > 0);
		}
		UEUITools.PlayTween(this, TweenGroupTaskExp);
		GetCurLevelNeedExp(mLevel);
		if (mExpProgress == null)
		{
			DlgExpProgress dialog = UEGlobal.GetUIMan().GetDialog<DlgExpProgress>();
			if (dialog != null)
			{
				mExpProgress = dialog.ExpProgress;
			}
		}
		if (mExpProgress != null)
		{
			float value = mCurExp / (float)CurLevelNeedExp;
			mExpProgress.value = value;
		}
	}

	public void LabelBeginInc(float start, float end, float times)
	{
		mStart = start;
		mEnd = end;
		mStep = (end - start) / times;
		mLabeNeedTick = true;
	}

	private Vector3 GetEffectLocalPos()
	{
		if (mExpProgress != null)
		{
			return new Vector3((mExpProgress.value - 0.5f) * (float)mExpProgress.foregroundWidget.width + _bottomAnchor.transform.localPosition.x, _bottomAnchor.transform.localPosition.y + mExpProgress.transform.localPosition.y, 0f);
		}
		return Vector3.zero;
	}

	public void EffectFly()
	{
		_effectStartLoad.SetActive(true);
		_effectStartLoad.transform.position = _positionLoad.position;
		_effectEndLoad.transform.localPosition = GetEffectLocalPos();
		if (GetEffectLocalPos() == Vector3.zero)
		{
			_effectStartLoad.SetActive(false);
		}
		Vector3 position = _effectStartLoad.transform.position;
		Vector3 position2 = _effectEndLoad.transform.position;
		Vector3 vector = position2 - position;
		UEUITools.MoveOnRandomBezier(v3: new Vector3(0.5f * vector.x + position.x, position.y, 0f), v4: new Vector3(position2.x, position.y + 0.5f * vector.y, 0f), obj: _effectStartLoad, fromPos: position, toPos: position2, flyTime: _bezierDuration);
		mFlyBegin = UETimeUtil.GetMilliSecond();
		mFlying = true;
		mIsPlaying31Group = false;
	}

	public void StartProgressInc()
	{
		GetCurLevelNeedExp(mLevel);
		mStepExp = mDelExp / _progressIncDuration;
		mProgressTick = true;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mLabeNeedTick)
		{
			if (_labelSlideHide == null || _effectStartLoad == null || _effectEndLoad == null || _labelSlideHide == null)
			{
				return;
			}
			if (mStart < mEnd)
			{
				mStart += mStep * Time.deltaTime;
				if (mStart > mEnd)
				{
					mStart = mEnd;
				}
			}
			else
			{
				mLabeNeedTick = false;
				mWaitBegin = true;
				mCurWaitTime = UETimeUtil.GetMilliSecond();
			}
			_expLabel.text = "EXP+" + (int)mStart/*cast due to constrained. prefix*/;
			if (mAddExpPer > 0f && SpeedExpLabel != null)
			{
				int num = Mathf.FloorToInt(mStart / mAddExpPer * (mAddExpPer - 1f));
				if (num > 0)
				{
					SpeedExpLabel.text = "+" + num;
				}
				else
				{
					SpeedExpLabel.text = string.Empty;
				}
			}
		}
		if ((float)(UETimeUtil.GetMilliSecond() - mCurWaitTime) > _waitTime * 1000f && mWaitBegin)
		{
			mWaitBegin = false;
			_effectStartLoad.transform.position = _positionLoad.position;
			_effectStartLoad.SetActive(true);
			UEUITools.PlayTween(this, TweenGroupExpHide, true, "EffectFly");
			mIsPlaying31Group = true;
		}
		if ((float)(UETimeUtil.GetMilliSecond() - mFlyBegin) > _bezierDuration * 1000f && mFlying)
		{
			StartProgressInc();
			mFlying = false;
		}
		if (mProgressTick)
		{
			if (mExpProgress == null)
			{
				FinishPlay();
				return;
			}
			if (mStartExp < mDelExp && mCurExp < (float)CurLevelNeedExp)
			{
				mStartExp += mStepExp * Time.deltaTime;
				mCurExp += mStepExp * Time.deltaTime;
				if (mStartExp > mDelExp)
				{
					mCurExp = mCurExp - mStartExp + mDelExp;
				}
				if (mCurExp >= (float)CurLevelNeedExp)
				{
					mCurExp -= CurLevelNeedExp;
					mLevel++;
					GetCurLevelNeedExp(mLevel);
				}
			}
			else
			{
				mProgressTick = false;
				mStartExp = 0f;
				UEUITools.PlayTween(this, TweenGroupHide, true, "FinishPlay");
			}
			_effectStartLoad.transform.localPosition = GetEffectLocalPos();
			float value = mCurExp / (float)CurLevelNeedExp;
			mExpProgress.value = value;
		}
		if (mIsPlaying31Group)
		{
			_effectStartLoad.transform.position = _positionLoad.position;
		}
	}

	public void FinishPlay()
	{
		IsPlaying = false;
		_effectStartLoad.SetActive(false);
		Hide();
		UEGlobal.GetUIMan().HideDialog<DlgCommonExp>();
	}

	public float GetNextTipTime()
	{
		return NextTipTime;
	}
}
