using System.Collections.Generic;
using UEWelfare;

public class DlgWelfare : DlgPanel
{
	public DlgScrollView WelfareScrollView;

	protected List<UEWelfareBase> mWelfares;

	protected WelfareShowType mWelfareType;

	public void InitData(WelfareShowType type)
	{
		if (type == WelfareShowType.WELFARE_RECHARGE)
		{
			UEC2SCmd.ReportClientInfo(ClinetRepoprtType.WelfareActive);
		}
		mWelfareType = type;
		if (UEGlobal.GetWelfareMan() != null)
		{
			mWelfares = UEGlobal.GetWelfareMan().GetNormalActivitysInDate(mWelfareType);
			SortWelfareActivity();
			if (mWelfares != null && WelfareScrollView != null)
			{
				WelfareScrollView.Init(mWelfares.Count, OnCreateWelfareCell);
				WelfareScrollView.UpdateView(0);
			}
		}
	}

	private void OnCreateWelfareCell(DlgGridCell cell, int index)
	{
		DlgWelfareCell dlgWelfareCell = cell as DlgWelfareCell;
		if (dlgWelfareCell != null)
		{
			dlgWelfareCell.Init(mWelfares[index]);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (!(WelfareScrollView != null))
		{
			return;
		}
		for (int i = 0; i < WelfareScrollView.GetCellCount(); i++)
		{
			DlgWelfareCell dlgWelfareCell = WelfareScrollView.GetCell(i) as DlgWelfareCell;
			if (dlgWelfareCell != null)
			{
				dlgWelfareCell.CloseAllRefPanel();
			}
		}
	}

	public DlgButton GetSignInTab()
	{
		if (WelfareScrollView != null)
		{
			int activityIndex = GetActivityIndex(1);
			return WelfareScrollView.GetCell(activityIndex);
		}
		return null;
	}

	public DlgButton GetContiLoginTab()
	{
		if (WelfareScrollView != null)
		{
			int activityIndex = GetActivityIndex(2);
			return WelfareScrollView.GetCell(activityIndex);
		}
		return null;
	}

	public DlgButton GetLevelGiftTab()
	{
		if (WelfareScrollView != null)
		{
			int activityIndex = GetActivityIndex(3);
			return WelfareScrollView.GetCell(activityIndex);
		}
		return null;
	}

	public void SelectActivity(int activityID)
	{
		int activityIndex = GetActivityIndex(activityID);
		if (activityIndex >= 0 && WelfareScrollView != null)
		{
			WelfareScrollView.SelectAndScrollToCell(activityIndex);
		}
	}

	private int GetActivityIndex(int activityID)
	{
		if (mWelfares != null)
		{
			for (int i = 0; i < mWelfares.Count; i++)
			{
				if (mWelfares[i] != null && mWelfares[i].GetID() == activityID)
				{
					return i;
				}
			}
		}
		return -1;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mWelfares = null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (WelfareScrollView == null)
		{
			return;
		}
		string[] array = str.Split(',');
		int result;
		if (array.Length <= 2 || !int.TryParse(array[0], out result) || mWelfares == null || !(WelfareScrollView != null))
		{
			return;
		}
		int result2;
		int.TryParse(array[1], out result2);
		int result3;
		int.TryParse(array[2], out result3);
		for (int i = 0; i < mWelfares.Count; i++)
		{
			if (result == (int)mWelfares[i].GetWelfareType() && ((result == 0 && result2 == mWelfares[i].GetID()) || (result != 0 && result3 == mWelfares[i].GetWelfareID())))
			{
				WelfareScrollView.SelectAndScrollToCell(i);
				break;
			}
		}
	}

	public void SpecialShowRedPoint(bool red, int activityId)
	{
		if (mWelfares == null || !(WelfareScrollView != null))
		{
			return;
		}
		for (int i = 0; i < mWelfares.Count; i++)
		{
			if (mWelfares[i].GetID() == activityId)
			{
				DlgGridCell cell = WelfareScrollView.GetCell(i);
				if (cell != null)
				{
					cell.ShowRedPoint(red, DlgButton.RedPointType.Yellow);
				}
				break;
			}
		}
	}

	private void SortWelfareActivity()
	{
		if (mWelfares == null)
		{
			return;
		}
		for (int i = 1; i <= mWelfares.Count - 1; i++)
		{
			for (int j = 0; j < mWelfares.Count - i; j++)
			{
				if (j < 0 || j >= mWelfares.Count || j + 1 >= mWelfares.Count)
				{
					continue;
				}
				UEWelfareBase uEWelfareBase = mWelfares[j];
				UEWelfareBase uEWelfareBase2 = mWelfares[j + 1];
				if (uEWelfareBase != null && uEWelfareBase2 != null)
				{
					int rankNum = uEWelfareBase.GetRankNum();
					int rankNum2 = uEWelfareBase2.GetRankNum();
					int welfareID = uEWelfareBase.GetWelfareID();
					int welfareID2 = uEWelfareBase2.GetWelfareID();
					bool flag = false;
					if (rankNum < rankNum2)
					{
						flag = true;
					}
					else if (rankNum == rankNum2 && welfareID > welfareID2)
					{
						flag = true;
					}
					if (flag)
					{
						mWelfares[j] = uEWelfareBase2;
						mWelfares[j + 1] = uEWelfareBase;
					}
				}
			}
		}
	}
}
