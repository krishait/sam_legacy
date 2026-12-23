using UnityEngine;

internal class DlgSceneOpen : DlgPanel
{
	public UIPlayTween _OpenPlayTween;

	public float _ShowUITime;

	public UILabel NameLabelCn;

	public UILabel NameLabelEn;

	public GameObject OwnerLeagueObj;

	public UILabel OwnerLeagueLabel;

	private float mPlayTime;

	private bool mTweenFinish;

	private bool mIsShowUI;

	private string mLeagueName;

	protected override void Awake()
	{
		if (_OpenPlayTween != null && _OpenPlayTween.onFinished != null)
		{
			_OpenPlayTween.resetOnPlay = true;
			EventDelegate item = new EventDelegate(this, "OnFinish");
			_OpenPlayTween.onFinished.Add(item);
			Replay();
		}
	}

	public void Replay()
	{
		mPlayTime = 0f;
		mTweenFinish = false;
		mIsShowUI = false;
		if (UEGlobal.GetInsanceConf() != null && UEGlobal.GetCurWorld() != null)
		{
			InstanceInfo instanceInfo = UEGlobal.GetInsanceConf().GetInstanceInfo(UEGlobal.GetCurWorld().InstanceID);
			if (NameLabelCn != null && instanceInfo != null)
			{
				NameLabelCn.text = instanceInfo.Name;
			}
			if (NameLabelEn != null && instanceInfo != null)
			{
				NameLabelEn.text = instanceInfo.NameEn;
			}
		}
		if (_OpenPlayTween != null)
		{
			_OpenPlayTween.Play(true);
		}
	}

	private void OnFinish()
	{
		if (_OpenPlayTween != null && _OpenPlayTween.onFinished != null)
		{
			_OpenPlayTween.onFinished.Clear();
		}
		mTweenFinish = true;
	}

	protected override void Tick()
	{
		base.Tick();
		if (OwnerLeagueLabel != null && UEGlobal.GetSceneInfoMan() != null && UEGlobal.GetLeagueMan() != null)
		{
			mLeagueName = UEGlobal.GetLeagueMan().GetLeagueName(UEGlobal.GetSceneInfoMan().OwnerLeagueID);
			OwnerLeagueLabel.text = string.Format(UEGlobal.GetString("LEAGUE_SCENE_OWNER"), mLeagueName);
			if (OwnerLeagueObj != null)
			{
				OwnerLeagueObj.SetActive(!string.IsNullOrEmpty(mLeagueName));
			}
		}
		mPlayTime += Time.deltaTime;
		if (mPlayTime >= _ShowUITime && !mIsShowUI)
		{
			mIsShowUI = true;
			UIUtility.ShowOrHideMainUI(true);
		}
		if (mIsShowUI && mTweenFinish)
		{
			UEGlobal.GetUIMan().CloseDialog<DlgSceneOpen>();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UIUtility.ShowOrHideMainUI(false);
	}

	public bool CanShowMainUI()
	{
		return mIsShowUI;
	}
}
