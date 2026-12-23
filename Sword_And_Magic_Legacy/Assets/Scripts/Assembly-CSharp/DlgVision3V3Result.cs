using UnityEngine;

public class DlgVision3V3Result : DlgPanel
{
	public UILabel timeLeftLabel;

	public GameObject victoryNode;

	public GameObject victoryTitleNode;

	public UILabel victorylabel;

	public GameObject failNode;

	public UILabel failTitleLable;

	public UILabel failLable;

	private bool isCountingDown;

	private int displayedTime;

	private uint starttime;

	private const float countdowntime = 10f;

	public override void OnInit()
	{
		base.OnInit();
		displayedTime = 0;
		SetCount(false);
		InitUI();
	}

	public void ShowResult(bool isvictroy, uint sectionindex)
	{
		if (isvictroy)
		{
			DisPlayFail(false);
			DisplayVictory(true);
		}
		else
		{
			DisPlayFail(true, sectionindex);
			DisplayVictory(false);
		}
		displayedTime = 10;
		starttime = UETimeUtil.GetMilliSecond();
		DisplayTime(displayedTime);
		SetCount(true);
	}

	protected override void Tick()
	{
		base.Tick();
		if (isCountingDown)
		{
			float num = (UETimeUtil.GetMilliSecond() - starttime) / 1000;
			if (num >= 10f)
			{
				DisplayTime(0);
				SetCount(false);
				Close();
			}
			else
			{
				displayedTime = 10 - (int)num;
				DisplayTime(displayedTime);
			}
		}
	}

	private void DisPlayFail(bool isdisplay, uint pass = 2u)
	{
		if (failNode != null)
		{
			failNode.SetActive(isdisplay);
		}
		if (failLable != null)
		{
			if (pass >= 1)
			{
				failLable.text = string.Format(UEGlobal.GetString("BLOOD_FAIL1"), pass + 1);
			}
			else
			{
				failLable.text = string.Format(UEGlobal.GetString("BLOOD_FAIL1"), 1);
			}
		}
	}

	private void DisplayVictory(bool isdisplay)
	{
		if (victoryNode != null)
		{
			victoryNode.SetActive(isdisplay);
		}
		if (victorylabel != null)
		{
			victorylabel.text = UEGlobal.GetString("BLOOD_SUCCESS");
		}
	}

	private void InitUI()
	{
		if (victoryNode != null)
		{
			victoryNode.SetActive(false);
		}
		if (victoryTitleNode != null)
		{
			victoryTitleNode.SetActive(true);
		}
		if (victorylabel != null)
		{
			victorylabel.gameObject.SetActive(true);
		}
		if (failNode != null)
		{
			failNode.SetActive(false);
		}
		if (failTitleLable != null)
		{
			failTitleLable.gameObject.SetActive(true);
		}
		if (failLable != null)
		{
			failLable.gameObject.SetActive(true);
		}
		if (timeLeftLabel != null)
		{
			timeLeftLabel.gameObject.SetActive(true);
		}
	}

	private void SetCount(bool iscounting)
	{
		isCountingDown = iscounting;
	}

	private void DisplayTime(int timeleft)
	{
		if (timeLeftLabel != null && timeleft >= 0)
		{
			timeLeftLabel.text = timeleft.ToString();
		}
	}
}
