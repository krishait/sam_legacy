using UnityEngine;

public class DlgLevelUp : DlgPanel, UETipTweenMan.ITipTween
{
	public UILabel LevelLabel;

	public GameObject ExpSpeedUpFlag;

	public int FirstPlayTweenID = 1;

	public float _waitTime;

	private bool mFinish;

	public float NextTipTime = 1f;

	protected override void Tick()
	{
		base.Tick();
		if (LevelLabel.text != UEGlobal.GetHostPlayerLevel().ToString())
		{
			LevelLabel.text = UEGlobal.GetHostPlayerLevel().ToString();
		}
		if (mFinish)
		{
			_waitTime -= Time.deltaTime;
			if (_waitTime < 0f)
			{
				FinishTween();
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (LevelLabel != null)
		{
			LevelLabel.text = UEGlobal.GetHostPlayerLevel().ToString();
		}
		if (ExpSpeedUpFlag != null)
		{
			bool flag = UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().IsInExpSpeedUp();
			ExpSpeedUpFlag.SetActive(flag);
		}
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
		UEUITools.PlayTween(this, FirstPlayTweenID, true, "OpenFinish", true);
	}
}
