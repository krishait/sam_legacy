using UnityEngine;

public class DlgChaosBattleResult : DlgPanel
{
	public GameObject WinRoot;

	public GameObject LoseRoot;

	public UILabel RankLabel;

	public UILabel itemMainNum;

	public UILabel itemSeconaryNum;

	public UILabel itemMainRemaining;

	public UILabel CountDownLabel;

	public DlgButton LeaveBtn;

	public const int WinRank = 1;

	public int stayTime = 5000;

	public void Init(UEGSS2CChaosWarResult result)
	{
		if (result.roleid != UEGlobal.GetHostPlayerID())
		{
			return;
		}
		if (itemMainNum != null)
		{
			itemMainNum.text = result.item_num1.ToString();
		}
		if (itemSeconaryNum != null)
		{
			itemSeconaryNum.text = result.item_num2.ToString();
		}
		if (itemMainRemaining != null)
		{
			itemMainRemaining.text = result.item_remain_num1.ToString();
		}
		if (LeaveBtn != null)
		{
			LeaveBtn.SetOnClickCallback(LeaveBtnOnClick);
		}
		if (RankLabel != null)
		{
			RankLabel.text = string.Format(UEGlobal.GetString("CHAOS_WAR_RESULT_LOSE"), result.rank);
		}
		if (WinRoot != null && LoseRoot != null)
		{
			WinRoot.SetActive(result.rank == 1);
			LoseRoot.SetActive(result.rank != 1);
		}
		if (UEGlobal.GetDungeon() != null)
		{
			if (result.rank == 1)
			{
				UEGlobal.GetDungeon().SetCounterInfo(true, 7250u);
			}
			else if (stayTime > 0)
			{
				UEGlobal.GetDungeon().SetCounterInfoByTime(true, (uint)stayTime);
			}
		}
	}

	public void SetCounterInfo(string strInfo)
	{
		if (CountDownLabel != null)
		{
			CountDownLabel.text = strInfo;
		}
	}

	private void LeaveBtnOnClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.UNSelectTarget();
		}
		UEC2SCmd.CmdLeaveInstance();
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			dungeon.EndDungeon();
		}
	}
}
