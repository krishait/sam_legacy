using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgWelfareMultiAwardContinue : DlgWelfareMultiAward
{
	[Serializable]
	public class AwardPostion
	{
		public List<Vector3> pos;
	}

	public DlgGridView BatchAwardGridView;

	public UIProgressBar ProgressBar;

	public List<AwardPostion> CellPos;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (UEGlobal.GetWelfareMan() != null && mActivity != null && mActivity.GetAwards() != null && ProgressBar != null)
		{
			int num = mActivity.GetAwards().Count - 1;
			int awardIndex = mActivity.GetAwardIndex();
			float value = ((num > 0) ? ((float)awardIndex / (float)num) : 0f);
			ProgressBar.value = value;
		}
	}

	protected override void RefreshBatchAwardView()
	{
		if (BatchAwardGridView != null)
		{
			BatchAwardGridView.Init(mWelfare.GetAwards().Count, OnCreateWelfareCell);
			BatchAwardGridView.UpdateView();
			RefreshCellPos();
		}
	}

	private void RefreshCellPos()
	{
		for (int i = 0; i < BatchAwardGridView.GetCellCount(); i++)
		{
			if (CellPos != null && mActivity.GetAwards().Count <= CellPos.Count && CellPos[mActivity.GetAwards().Count - 1].pos != null && i < CellPos[mActivity.GetAwards().Count - 1].pos.Count)
			{
				BatchAwardGridView.GetCell(i).transform.localPosition = CellPos[mActivity.GetAwards().Count - 1].pos[i];
			}
		}
	}
}
