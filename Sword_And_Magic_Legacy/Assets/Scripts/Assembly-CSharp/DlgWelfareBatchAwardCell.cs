public class DlgWelfareBatchAwardCell : DlgWelfareBatchAwardCellBase
{
	public DlgGridView AwardGridVeiw;

	public DlgScrollView AwardScrollView;

	public string EffectName;

	protected override void OnInitAward()
	{
		if (AwardGridVeiw != null && mBatchAward != null && mBatchAward.ProfAwards != null && mBatchAward.ProfAwards.Count > 0)
		{
			AwardGridVeiw.Init(getCount(), OnCreateAwardCell);
			AwardGridVeiw.UpdateView();
		}
		if (AwardScrollView != null && mBatchAward != null && mBatchAward.ProfAwards != null && mBatchAward.ProfAwards.Count > 0)
		{
			AwardScrollView.Init(getCount(), OnCreateAwardCell);
			AwardScrollView.UpdateView();
		}
		if (EffectNodes == null || string.IsNullOrEmpty(EffectName))
		{
			return;
		}
		for (int i = 0; i < EffectNodes.Length; i++)
		{
			if (EffectNodes[i] != null)
			{
				UEMonoTools.DestroyAllChildren(EffectNodes[i], false);
				UEGlobal.AddUIEffect(EffectName, EffectNodes[i].transform);
			}
		}
	}

	private void OnCreateAwardCell(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (!(dlgAwardCell != null))
		{
			return;
		}
		if (index < mBatchAward.ProfAwards.Count)
		{
			InitAwardCell(dlgAwardCell, mBatchAward.ProfAwards[index]);
		}
		else if (index >= mBatchAward.ProfAwards.Count)
		{
			InitAwardCell(dlgAwardCell, mExtraAward.ProfAwards[index - mBatchAward.ProfAwards.Count]);
		}
		if (mLifetimeCardActivity != null && mLifetimeCardActivity != null)
		{
			if (index == getCount() - 1)
			{
				dlgAwardCell.ShowLifetimeCardNotice(true);
				dlgAwardCell.ShowAwardAcceptedLable(ExtraAwardAcceptedFlags);
			}
			else
			{
				dlgAwardCell.ShowAwardAcceptedLable(NormalAwardAcceptedFlags);
			}
		}
	}

	private int getCount()
	{
		int num = mBatchAward.ProfAwards.Count;
		if (mExtraAward != null && mExtraAward.ProfAwards != null && mExtraAward.ProfAwards.Count > 0)
		{
			num += mExtraAward.ProfAwards.Count;
		}
		return num;
	}
}
