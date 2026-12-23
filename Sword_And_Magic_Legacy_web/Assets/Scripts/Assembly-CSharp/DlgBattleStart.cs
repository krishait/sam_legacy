using UnityEngine;

public class DlgBattleStart : DlgPanel
{
	public UILabel TimeLabel;

	private float mCutDownTime;

	private bool beginTick;

	private int preTime;

	private float mDetailTime;

	public void SetCutDownTime(int time)
	{
		mCutDownTime = time;
		mDetailTime = time;
		beginTick = true;
		if (UEGlobal.GetGame() != null)
		{
			preTime = UEGlobal.GetGame().GetServGMTTime();
		}
		if (TimeLabel != null)
		{
			TimeLabel.text = ((int)mCutDownTime/*cast due to constrained. prefix*/).ToString();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (!beginTick || UEGlobal.GetGame() == null)
		{
			return;
		}
		int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
		if (servGMTTime > preTime)
		{
			mCutDownTime -= servGMTTime - preTime;
			preTime = servGMTTime;
			if (mCutDownTime <= 0f)
			{
				Close();
				return;
			}
			if (TimeLabel != null)
			{
				TimeLabel.text = ((int)mCutDownTime/*cast due to constrained. prefix*/).ToString();
			}
		}
		mDetailTime -= Time.deltaTime;
		if (mDetailTime < 0f)
		{
			Close();
		}
	}
}
