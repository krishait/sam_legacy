using System.Collections.Generic;
using UnityEngine;

public class DlgApocalypseMazeResult : DlgPanel
{
	public GameObject winNode;

	public GameObject loseNode;

	public GameObject award_Node;

	public DlgGridView awards_Views;

	public int dropCount = 10;

	public int TweenGroup;

	private int mDisplayTime = 3;

	private uint mStartTime;

	private bool mIsCountingDown;

	private DYNAMIC_INSTANCE_CONFIG conf;

	private List<DYNAMIC_INSTANCE_CONFIG.RewardItem> AwardItems = new List<DYNAMIC_INSTANCE_CONFIG.RewardItem>();

	private List<UEIvtrItem> dropItems = new List<UEIvtrItem>();

	public override void OnInit()
	{
		base.OnInit();
		if (winNode != null)
		{
			winNode.gameObject.SetActive(false);
		}
		if (loseNode != null)
		{
			loseNode.gameObject.SetActive(false);
		}
		if (award_Node != null)
		{
			award_Node.gameObject.SetActive(false);
		}
		mDisplayTime = int.MaxValue;
		mStartTime = 0u;
		mIsCountingDown = false;
	}

	public void ShowResult(bool isWin, List<UEIvtrItem> items, int instId)
	{
		if (items == null || instId <= 0)
		{
			return;
		}
		dropItems.Clear();
		dropItems.AddRange(items);
		InitAward();
		conf = UEDataUtil.GetDungeonConfig((uint)instId);
		if (conf != null)
		{
			StartCountDownAction((int)conf.count_down_on_finish);
		}
		else
		{
			StartCountDownAction(3);
		}
		if (isWin)
		{
			if (winNode != null)
			{
				winNode.gameObject.SetActive(true);
			}
			if (loseNode != null)
			{
				loseNode.gameObject.SetActive(false);
			}
		}
		else
		{
			if (winNode != null)
			{
				winNode.gameObject.SetActive(false);
			}
			if (loseNode != null)
			{
				loseNode.gameObject.SetActive(true);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mIsCountingDown)
		{
			float num = (UETimeUtil.GetMilliSecond() - mStartTime) / 1000;
			if (num >= (float)mDisplayTime)
			{
				FinishAction();
			}
		}
	}

	private void StartCountDownAction(int time)
	{
		mDisplayTime = time;
		mStartTime = UETimeUtil.GetMilliSecond();
		mIsCountingDown = true;
	}

	private void FinishAction()
	{
		mIsCountingDown = false;
		mStartTime = 0u;
		Close();
	}

	private void InitAward()
	{
		if (dropItems != null && dropItems.Count > 0)
		{
			int num = 0;
			num = ((dropItems.Count <= dropCount) ? dropItems.Count : dropCount);
			if (award_Node != null)
			{
				award_Node.gameObject.SetActive(true);
			}
			if (awards_Views != null)
			{
				awards_Views.Clear();
				awards_Views.Init(num, CreateOneStarPrize, SelectOnStarPrice);
				awards_Views.UpdateView();
			}
		}
		else if (award_Node != null)
		{
			award_Node.gameObject.SetActive(false);
		}
	}

	private void CreateOneStarPrize(DlgGridCell cell, int index)
	{
		DlgTowerAwardCell dlgTowerAwardCell = cell as DlgTowerAwardCell;
		if (dlgTowerAwardCell != null && dropItems != null && dropItems.Count > index && index >= 0)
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
}
