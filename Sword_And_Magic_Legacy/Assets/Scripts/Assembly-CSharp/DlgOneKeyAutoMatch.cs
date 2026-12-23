using System.Collections.Generic;

public class DlgOneKeyAutoMatch : DlgPanel
{
	public DlgButton RegisteBtn;

	public DlgGridView DungeonView;

	private bool NeedSetPref;

	private List<UIDataAutoMatch> mCurShowData;

	private UEDungeon mDungeon;

	public override void OnPostInit()
	{
		base.OnPostInit();
		NeedSetPref = false;
		mDungeon = UEGlobal.GetDungeon();
		GetShowData();
		if (DungeonView != null)
		{
			DungeonView.Init(mCurShowData.Count, DungeonCellCreate, DungeonCellSelect);
			DungeonView.UpdateView();
		}
		if (RegisteBtn != null)
		{
			RegisteBtn.SetOnClickCallback(OnRegisteClick);
		}
	}

	private void GetShowData()
	{
		List<UIDataAutoMatch> lstAutoMatch = UIDataUtil.GetLstAutoMatch();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		mCurShowData = new List<UIDataAutoMatch>();
		for (int i = 0; i < lstAutoMatch.Count; i++)
		{
			if (hostPlayerLevel >= lstAutoMatch[i].ShowMinLv && hostPlayerLevel <= lstAutoMatch[i].ShowMaxLv)
			{
				mCurShowData.Add(lstAutoMatch[i]);
			}
		}
	}

	private void DungeonCellCreate(DlgGridCell cell, int index)
	{
		DlgAutoMatchCell dlgAutoMatchCell = cell as DlgAutoMatchCell;
		if (!(dlgAutoMatchCell == null) && mDungeon != null)
		{
			List<uint> autoMatchSelectPref = mDungeon.GetAutoMatchSelectPref();
			List<uint> autoMatchDeletePref = mDungeon.GetAutoMatchDeletePref();
			dlgAutoMatchCell.SetInfo(mCurShowData[index], autoMatchSelectPref.Contains(mCurShowData[index].DungeonId), autoMatchDeletePref.Contains(mCurShowData[index].DungeonId));
		}
	}

	private void DungeonCellSelect(DlgGridCell cell, int index)
	{
		DlgAutoMatchCell dlgAutoMatchCell = cell as DlgAutoMatchCell;
		if (dlgAutoMatchCell == null)
		{
			return;
		}
		dlgAutoMatchCell.ChangeCheckState();
		NeedSetPref = true;
		if (mDungeon != null)
		{
			if (dlgAutoMatchCell.IsCheck())
			{
				mDungeon.AddAutoMatchSelectPref(dlgAutoMatchCell.GetDungeonId());
			}
			else
			{
				mDungeon.ReduceAutoDeletePref(dlgAutoMatchCell.GetDungeonId());
			}
		}
	}

	private void OnRegisteClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (DungeonView == null || mDungeon == null || hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ONLY_LEADER_CAN")));
			return;
		}
		List<DlgGridCell> cellList = DungeonView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgAutoMatchCell dlgAutoMatchCell = cellList[i] as DlgAutoMatchCell;
			if (!(dlgAutoMatchCell == null) && dlgAutoMatchCell.IsCheck())
			{
				mDungeon.AddAutoMatchDungeon(dlgAutoMatchCell.GetDungeonId(), dlgAutoMatchCell.GetDungeonType());
			}
		}
		mDungeon.AutoMatchDungeon();
		Close();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (NeedSetPref && mDungeon != null)
		{
			mDungeon.SetAutoMatchPref();
		}
	}
}
