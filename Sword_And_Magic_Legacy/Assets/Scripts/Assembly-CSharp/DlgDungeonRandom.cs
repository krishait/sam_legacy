using System.Collections.Generic;

public class DlgDungeonRandom : DlgPanel
{
	public DlgButton CancelBtn;

	public DlgButton RegisteBtn;

	public DlgGridView TaskGridView;

	private List<uint> mTaskIds;

	public override void OnInit()
	{
		base.OnInit();
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelClickHandler);
		}
		if (RegisteBtn != null)
		{
			RegisteBtn.SetOnClickCallback(RegisteClickHandler);
		}
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null)
		{
			mTaskIds = clientSpecialConf.RandomDungeonTaskId;
		}
		if (mTaskIds != null && TaskGridView != null)
		{
			TaskGridView.Init(mTaskIds.Count, TaskCellCreate);
			TaskGridView.UpdateView();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshRegisterState();
	}

	private void TaskCellCreate(DlgGridCell cell, int index)
	{
		DlgDungeonRandomCell dlgDungeonRandomCell = cell as DlgDungeonRandomCell;
		if (dlgDungeonRandomCell != null)
		{
			dlgDungeonRandomCell.SetInfo(mTaskIds[index]);
		}
	}

	private void CancelClickHandler()
	{
		UEGlobal.GetTeamDungeonMan().DoRegisterCancel(0u);
	}

	private void RegisteClickHandler()
	{
		UETeamDungeonMan teamDungeonMan = UEGlobal.GetTeamDungeonMan();
		if (teamDungeonMan != null && (teamDungeonMan.IsHaveRegistType(UETeamPlatformBaseMan.ClientPlatformType.TEAM_INSTANCE) || teamDungeonMan.IsHaveRegistType(UETeamPlatformBaseMan.ClientPlatformType.ACTIVITY_INSTANCE)))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("DUNGEON_CANCEL_TEAM_TIP"), UEGlobal.GetString("DUNGEON_REGISTER"), RejectCallback);
		}
		else
		{
			UEGlobal.GetTeamDungeonMan().DoRegister(0u, 1);
		}
	}

	private void RejectCallback(DlgMsgBox.MB_BUTTON btn, object tid = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.GetTeamDungeonMan().DoRegister(0u, 1);
		}
	}

	public void RefreshRegisterState()
	{
		bool flag = false;
		UETeamDungeonMan teamDungeonMan = UEGlobal.GetTeamDungeonMan();
		if (teamDungeonMan != null)
		{
			for (int i = 0; i < teamDungeonMan.RegisterInfoList.Count; i++)
			{
				if (teamDungeonMan.RegisterInfoList[i].type == UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE && teamDungeonMan.RegisterInfoList[i].state != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister)
				{
					flag = true;
				}
			}
		}
		if (CancelBtn != null)
		{
			CancelBtn.Show(flag);
		}
		if (RegisteBtn != null)
		{
			RegisteBtn.Show(!flag);
		}
	}

	public void RefreshTask()
	{
		if (!(TaskGridView != null))
		{
			return;
		}
		for (int i = 0; i < TaskGridView.GetCellCount(); i++)
		{
			DlgDungeonRandomCell dlgDungeonRandomCell = TaskGridView.GetCell(i) as DlgDungeonRandomCell;
			if (dlgDungeonRandomCell != null)
			{
				dlgDungeonRandomCell.RefreshTaskState();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mTaskIds = null;
	}
}
