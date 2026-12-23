using UnityEngine;

public class DlgLeagueRank : DlgPanel
{
	public UILabel NameLabel;

	public DlgScrollView ScrollView;

	public GameObject Root;

	private UECounter mCounter;

	private long mLeagueId;

	private UEGSS2CLeagueKillerTopList mInfo;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 10000u;
		mCounter.pause = false;
		if (Root != null)
		{
			Root.SetActive(false);
		}
	}

	public void RefreshInfo(UEGSS2CLeagueKillerTopList info)
	{
		if (Root != null)
		{
			Root.SetActive(true);
		}
		mInfo = info;
		mLeagueId = info.leagueId;
		if (NameLabel != null)
		{
			NameLabel.text = ((UEGlobal.GetLeagueMan() != null) ? UEGlobal.GetLeagueMan().GetLeagueName(mLeagueId) : string.Empty);
		}
		if (ScrollView != null)
		{
			ScrollView.Init(info.killerInfos.Length, CellCreate, CellSelect);
			ScrollView.UpdateView(0);
		}
	}

	private void CellCreate(DlgGridCell cell, int index)
	{
		DlgLeagueRankCell dlgLeagueRankCell = cell as DlgLeagueRankCell;
		if (dlgLeagueRankCell != null)
		{
			dlgLeagueRankCell.SetInfo(mInfo.killerInfos[index], index);
		}
	}

	private void CellSelect(DlgGridCell cell, int index)
	{
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null)
		{
			return;
		}
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter.IncCounter(cnt))
		{
			if (mLeagueId > 0)
			{
				UEC2SCmd.GetLeagueKillerTopList(mLeagueId);
			}
			mCounter.Reset();
		}
	}
}
