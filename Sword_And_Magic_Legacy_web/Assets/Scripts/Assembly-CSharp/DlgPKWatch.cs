using System.Collections.Generic;

internal class DlgPKWatch : DlgPanel
{
	public DlgGridView GridViewLeft;

	public DlgGridView GridViewRight;

	private int mLeftCellIndex;

	private int mRightCellIndex;

	public override void OnInit()
	{
		base.OnInit();
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateTeamList(UEPKWatchMan.PK_TEAM.LEFT);
		UpdateTeamList(UEPKWatchMan.PK_TEAM.RIGHT);
	}

	public void UpdateTeamList(UEPKWatchMan.PK_TEAM team)
	{
		UEPKWatchMan pKWatchMan = UEGlobal.GetPKWatchMan();
		if (pKWatchMan == null)
		{
			return;
		}
		mLeftCellIndex = 0;
		mRightCellIndex = 0;
		List<UEPKMemberInfo> pKTeamMembers = pKWatchMan.GetPKTeamMembers(UEPKWatchMan.PK_TEAM.LEFT);
		if (GridViewLeft != null)
		{
			if (pKTeamMembers == null || pKTeamMembers.Count == 0)
			{
				GridViewLeft.Init(0, CreateCellLeft);
				GridViewLeft.UpdateView();
			}
			else
			{
				GridViewLeft.Init(pKTeamMembers.Count, CreateCellLeft);
				GridViewLeft.UpdateView();
			}
		}
		List<UEPKMemberInfo> pKTeamMembers2 = pKWatchMan.GetPKTeamMembers(UEPKWatchMan.PK_TEAM.RIGHT);
		if (pKTeamMembers2 == null || pKTeamMembers2.Count == 0)
		{
			if (GridViewRight != null)
			{
				GridViewRight.Init(0, CreateCellRight);
				GridViewRight.UpdateView();
			}
		}
		else
		{
			GridViewRight.Init(pKTeamMembers2.Count, CreateCellRight);
			GridViewRight.UpdateView();
		}
	}

	private void CreateCellLeft(DlgGridCell dlgGridcell, int index)
	{
		DlgPKWatchCell dlgPKWatchCell = dlgGridcell as DlgPKWatchCell;
		UEPKWatchMan pKWatchMan = UEGlobal.GetPKWatchMan();
		if (pKWatchMan != null)
		{
			List<UEPKMemberInfo> pKTeamMembers = pKWatchMan.GetPKTeamMembers(UEPKWatchMan.PK_TEAM.LEFT);
			if (pKTeamMembers == null || pKTeamMembers.Count <= mLeftCellIndex)
			{
				dlgPKWatchCell.SetData(null);
				return;
			}
			dlgPKWatchCell.SetData(pKTeamMembers[mLeftCellIndex]);
			dlgPKWatchCell.InitUI();
			mLeftCellIndex++;
		}
	}

	private void CreateCellRight(DlgGridCell dlgGridcell, int index)
	{
		DlgPKWatchCell dlgPKWatchCell = dlgGridcell as DlgPKWatchCell;
		UEPKWatchMan pKWatchMan = UEGlobal.GetPKWatchMan();
		if (pKWatchMan != null)
		{
			List<UEPKMemberInfo> pKTeamMembers = pKWatchMan.GetPKTeamMembers(UEPKWatchMan.PK_TEAM.RIGHT);
			if (pKTeamMembers == null || pKTeamMembers.Count <= mRightCellIndex)
			{
				dlgPKWatchCell.SetData(null);
				return;
			}
			dlgPKWatchCell.SetData(pKTeamMembers[mRightCellIndex]);
			dlgPKWatchCell.InitUI();
			mRightCellIndex++;
		}
	}

	public void RefreshMember(UEPKWatchMan.PK_TEAM team, long roleid)
	{
		UEPKWatchMan pKWatchMan = UEGlobal.GetPKWatchMan();
		if (pKWatchMan == null)
		{
			return;
		}
		UEPKMemberInfo pKMemberInfo = pKWatchMan.GetPKMemberInfo(team, roleid);
		if (pKMemberInfo != null)
		{
			DlgPKWatchCell cellByRoleId = GetCellByRoleId(team, roleid);
			if (cellByRoleId != null)
			{
				cellByRoleId.RefreshMemberInfo(pKMemberInfo);
			}
		}
	}

	private DlgPKWatchCell GetCellByRoleId(UEPKWatchMan.PK_TEAM team, long roleid)
	{
		List<DlgGridCell> list = ((team != UEPKWatchMan.PK_TEAM.LEFT) ? GridViewRight.GetCellList() : GridViewLeft.GetCellList());
		for (int i = 0; i < list.Count; i++)
		{
			if ((list[i] as DlgPKWatchCell).playerId == roleid)
			{
				return list[i] as DlgPKWatchCell;
			}
		}
		return null;
	}

	public void Clear()
	{
		if (GridViewLeft != null)
		{
			GridViewLeft.Clear();
		}
		if (GridViewRight != null)
		{
			GridViewRight.Clear();
		}
	}

	private void ClearCellCreate(DlgGridCell cell, int index)
	{
		DlgPKWatchCell dlgPKWatchCell = cell as DlgPKWatchCell;
		if (dlgPKWatchCell != null)
		{
			dlgPKWatchCell.SetData(null);
		}
	}
}
