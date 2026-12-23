using System.Collections.Generic;

public class DlgLeagueBoss : DlgPanel
{
	public DlgScrollView BossScrollView;

	private List<UELeagueBoss> mLstBoss;

	public override void OnInit()
	{
		base.OnInit();
		if (BossScrollView != null && UEGlobal.GetLeagueBossMan() != null)
		{
			mLstBoss = UEGlobal.GetLeagueBossMan().GetBossLst();
			if (mLstBoss != null)
			{
				BossScrollView.Init(mLstBoss.Count, OnCreateCell);
				BossScrollView.UpdateView();
			}
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgLeagueBossCell dlgLeagueBossCell = cell as DlgLeagueBossCell;
		if (dlgLeagueBossCell != null && mLstBoss != null && index >= 0 && index < mLstBoss.Count)
		{
			dlgLeagueBossCell.SetData(mLstBoss[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mLstBoss = null;
	}
}
