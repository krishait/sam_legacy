using UnityEngine;

internal class DlgServerLevelUp : DlgPanel, UETipTweenMan.ITipTween
{
	public UILabel ServerLevel;

	public UILabel ServerLevelBg;

	public int FirstPlayTweenID = 2;

	public float _waitTime;

	private bool mFinish;

	public float NextTipTime = 2.1f;

	protected override void Tick()
	{
		base.Tick();
		if (mFinish)
		{
			_waitTime -= Time.deltaTime;
			if (_waitTime < 0f)
			{
				FinishTween();
			}
		}
	}

	public bool CanShow()
	{
		int serverStage = UEGlobal.GetHostPlayer().ServerStage;
		string text = null;
		if (serverStage >= 1)
		{
			text = string.Format(UEGlobal.GetString("SERVER_LEVEL" + (serverStage + 1)));
			if (text != null && ServerLevel != null && ServerLevelBg != null)
			{
				ServerLevel.text = text;
				ServerLevelBg.text = text;
				return true;
			}
			return false;
		}
		text = null;
		return false;
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	private void OpenFinish()
	{
		mFinish = true;
	}

	private void FinishTween()
	{
		Close();
	}

	public float GetNextTipTime()
	{
		return NextTipTime;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		mFinish = false;
		UEUITools.PlayTween(this, FirstPlayTweenID, true, "OpenFinish", true);
	}
}
