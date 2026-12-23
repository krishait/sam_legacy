using UEWelfare;
using UnityEngine;

public class DlgWelfareVipLimit : DlgWelfareBase
{
	public enum AwardShowState
	{
		None = 0,
		CurOnly = 1,
		NextOnly = 2,
		Both = 3
	}

	public DlgWelfareBatchAwardCell CurVipBatchAwardCell;

	public DlgWelfareBatchAwardCell NextVipBatchAwardCell;

	public DlgButton PreviewBtn;

	public GameObject[] NoneStateObjs;

	public GameObject[] CurOnlyStateObjs;

	public GameObject[] NextOnlyStateObjs;

	public GameObject[] BothStateObjs;

	private GameObject[][] mAwardStateObjs;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (UEGlobal.GetWelfareMan() == null || mActivity == null || mActivity.GetAwards() == null)
		{
			return;
		}
		if (PreviewBtn != null)
		{
			PreviewBtn.SetOnClickCallback(PreviewBtnOnClick);
		}
		mAwardStateObjs = new GameObject[4][] { NoneStateObjs, CurOnlyStateObjs, NextOnlyStateObjs, BothStateObjs };
		BatchAward curVipAward = mActivity.GetCurVipAward();
		BatchAward nextVipAward = mActivity.GetNextVipAward();
		if (curVipAward != null)
		{
			if (nextVipAward != null)
			{
				ShowAwardState(AwardShowState.Both);
			}
			else
			{
				ShowAwardState(AwardShowState.CurOnly);
			}
		}
		else if (nextVipAward != null)
		{
			ShowAwardState(AwardShowState.NextOnly);
		}
		else
		{
			ShowAwardState(AwardShowState.None);
		}
		if (CurVipBatchAwardCell != null && curVipAward != null)
		{
			CurVipBatchAwardCell.Init();
			CurVipBatchAwardCell.Init(curVipAward);
		}
		if (NextVipBatchAwardCell != null && nextVipAward != null)
		{
			NextVipBatchAwardCell.Init();
			NextVipBatchAwardCell.Init(nextVipAward);
		}
	}

	private void ShowAwardState(AwardShowState state)
	{
		if (mAwardStateObjs == null)
		{
			return;
		}
		for (int i = 0; i < mAwardStateObjs.Length; i++)
		{
			if (mAwardStateObjs[i] == null)
			{
				continue;
			}
			for (int j = 0; j < mAwardStateObjs[i].Length; j++)
			{
				if (mAwardStateObjs[i][j] != null)
				{
					mAwardStateObjs[i][j].SetActive(false);
				}
			}
		}
		if (state < AwardShowState.None || (int)state >= mAwardStateObjs.Length)
		{
			return;
		}
		for (int k = 0; k < mAwardStateObjs[(int)state].Length; k++)
		{
			if (mAwardStateObjs[(int)state][k] != null)
			{
				mAwardStateObjs[(int)state][k].SetActive(true);
			}
		}
	}

	private void PreviewBtnOnClick()
	{
		DlgWelfareVipLimitPreview dlgWelfareVipLimitPreview = UEGlobal.GetUIMan().OpenDialog<DlgWelfareVipLimitPreview>();
		if (dlgWelfareVipLimitPreview != null)
		{
			dlgWelfareVipLimitPreview.InitActivity(mActivity);
		}
	}
}
