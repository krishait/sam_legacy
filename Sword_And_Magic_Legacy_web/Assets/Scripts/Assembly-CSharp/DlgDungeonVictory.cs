using System.Collections.Generic;

public class DlgDungeonVictory : DlgPanel
{
	public UIPlayTween Playtween;

	public DlgGridView awards_Views;

	public int dropCount = 10;

	public DlgButton leave_Btn;

	private UEDungeon.DUNGEON_TOWER_MODE towerMode = UEDungeon.DUNGEON_TOWER_MODE.Invalid;

	private List<UEIvtrItem> dropItems = new List<UEIvtrItem>();

	public override void OnInit()
	{
		base.OnInit();
		if (awards_Views != null)
		{
			awards_Views.gameObject.SetActive(false);
		}
		if (leave_Btn != null)
		{
			leave_Btn.SetOnClickCallback(LeaveBtnOnClick);
			leave_Btn.gameObject.SetActive(false);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		Playtween.ResetTween(true);
		Playtween.onFinished.Add(new EventDelegate(TweenFinish));
		Playtween.Play(true);
	}

	public void ShowVictory(UEDungeon.DUNGEON_TOWER_MODE mode, List<UEIvtrItem> items)
	{
		towerMode = mode;
		dropItems.Clear();
		dropItems.AddRange(items);
		if (towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
		{
			if (leave_Btn != null)
			{
				leave_Btn.gameObject.SetActive(true);
			}
			if (dropItems != null && dropItems.Count > 0)
			{
				int num = 0;
				num = ((dropItems.Count <= dropCount) ? dropItems.Count : dropCount);
				awards_Views.gameObject.SetActive(true);
				awards_Views.Clear();
				awards_Views.Init(num, CreateOneStarPrize, SelectOnStarPrice);
				awards_Views.UpdateView();
			}
			else
			{
				awards_Views.gameObject.SetActive(false);
			}
		}
	}

	private void CreateOneStarPrize(DlgGridCell cell, int index)
	{
		DlgTowerAwardCell dlgTowerAwardCell = cell as DlgTowerAwardCell;
		if (dlgTowerAwardCell != null && towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge && dropItems != null && dropItems.Count > index && index >= 0)
		{
			dlgTowerAwardCell.SetData(dropItems[index].Tid, dropItems[index].Count, false);
		}
	}

	private void SelectOnStarPrice(DlgGridCell cell, int index)
	{
		DlgTowerAwardCell dlgTowerAwardCell = cell as DlgTowerAwardCell;
		if (dlgTowerAwardCell != null && dropItems != null && dropItems.Count > index && index >= 0)
		{
			UIUtility.ShowIvtrItemHover(dropItems[index]);
		}
	}

	public static void LeaveBtnOnClick()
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

	private void TweenFinish()
	{
		if (towerMode != UEDungeon.DUNGEON_TOWER_MODE.Challenge)
		{
			Close();
		}
	}
}
