using UnityEngine;

public class DlgVision3V3Win : DlgPanel
{
	public UILabel timeLeft_Label;

	public GameObject tween_Node;

	private const int tweenGroupID = 1;

	private UEGSS2CBloodArenaBuffChoose cmdinfo;

	private bool isCountingDown;

	private uint countdowntime;

	private uint starttime;

	private int displayedTime;

	public override void OnInit()
	{
		base.OnInit();
		isCountingDown = false;
		countdowntime = 0u;
		starttime = 0u;
		displayedTime = 0;
	}

	public void SetInfo(UEGSS2CBloodArenaBuffChoose info, uint time)
	{
		cmdinfo = info;
		isCountingDown = true;
		countdowntime = time;
		starttime = UETimeUtil.GetMilliSecond();
		if (tween_Node != null)
		{
			UEUITools.ResetTween(tween_Node, 1, true);
			UEUITools.PlayTween(tween_Node, 1);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (isCountingDown)
		{
			float num = (UETimeUtil.GetMilliSecond() - starttime) / 1000;
			if (num >= (float)countdowntime)
			{
				DisplayTime(0);
				FinishAction();
			}
			else
			{
				int timeleft = (int)countdowntime - (int)num;
				DisplayTime(timeleft);
			}
		}
	}

	private void FinishAction()
	{
		isCountingDown = false;
		countdowntime = 0u;
		starttime = 0u;
		displayedTime = 0;
		DlgVision3V3Buff dlgVision3V3Buff = UIManager.Instance.OpenDialog<DlgVision3V3Buff>();
		if (dlgVision3V3Buff != null)
		{
			dlgVision3V3Buff.UpdateBuff(cmdinfo);
		}
		Close();
	}

	private void DisplayTime(int timeleft)
	{
		if (timeleft != displayedTime)
		{
			displayedTime = timeleft;
			if (timeLeft_Label != null && timeleft >= 0)
			{
				timeLeft_Label.text = timeleft.ToString();
			}
		}
	}
}
