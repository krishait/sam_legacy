using System.Collections.Generic;
using UnityEngine;

public class DlgChangeProfession : DlgPanel
{
	public DlgScrollView ProfessionScrollView;

	private List<UIDataSwitchProf> profSwitchOriDatas;

	private List<UIDataSwitchProf> profSwitchDatas = new List<UIDataSwitchProf>();

	private int hostProf = -1;

	private bool isDataValid;

	private PROF_SWITCH_CONFIG config;

	private int template_tid = 12235;

	private UECounter refreshCellCounter = new UECounter();

	private const int refreshCellPeroid = 500;

	public override void OnInit()
	{
		base.OnInit();
		RefreshPanelEmpty();
		InitData();
		Refresh();
	}

	protected override void Tick()
	{
		base.Tick();
		if (refreshCellCounter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (refreshCellCounter.IncCounter((uint)cnt))
			{
				RefreshCells();
				refreshCellCounter.Reset();
			}
		}
	}

	private void InitData()
	{
		profSwitchOriDatas = UIDataUtil.GetLstSwitchProf();
		refreshCellCounter.period = 500u;
		refreshCellCounter.Reset();
	}

	private void Refresh()
	{
		RefreshData();
		RefreshPanel();
	}

	private void RefreshData()
	{
		isDataValid = false;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		hostProf = hostPlayer.Profession;
		profSwitchDatas.Clear();
		if (profSwitchOriDatas != null)
		{
			for (int i = 0; i < profSwitchOriDatas.Count; i++)
			{
				if (profSwitchOriDatas[i] != null && profSwitchOriDatas[i].prof != hostProf)
				{
					profSwitchDatas.Add(profSwitchOriDatas[i]);
				}
			}
		}
		isDataValid = true;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshPanel();
	}

	public void RefreshPanel()
	{
		if (isDataValid)
		{
			if (profSwitchDatas != null && ProfessionScrollView != null)
			{
				ProfessionScrollView.Init(profSwitchDatas.Count, OnProfCellCreate, OnProfCellSelect);
				ProfessionScrollView.UpdateView();
			}
		}
		else
		{
			RefreshPanelEmpty();
		}
	}

	private void RefreshCells()
	{
		if (!(ProfessionScrollView != null))
		{
			return;
		}
		int cellCount = ProfessionScrollView.GetCellCount();
		if (cellCount <= 0)
		{
			return;
		}
		DlgGridCell dlgGridCell = null;
		DlgChangeProfessionCell dlgChangeProfessionCell = null;
		for (int i = 0; i < cellCount; i++)
		{
			dlgGridCell = ProfessionScrollView.GetCell(i);
			dlgChangeProfessionCell = dlgGridCell as DlgChangeProfessionCell;
			if (dlgChangeProfessionCell != null)
			{
				dlgChangeProfessionCell.RefreshCell();
			}
		}
	}

	private void RefreshPanelEmpty()
	{
		if (ProfessionScrollView != null)
		{
			ProfessionScrollView.Init(0, null);
			ProfessionScrollView.UpdateView();
		}
	}

	private void OnProfCellCreate(DlgGridCell cell, int index)
	{
		DlgChangeProfessionCell dlgChangeProfessionCell = cell as DlgChangeProfessionCell;
		if (isDataValid && dlgChangeProfessionCell != null && profSwitchDatas != null && index >= 0 && index < profSwitchDatas.Count)
		{
			dlgChangeProfessionCell.InitProfessionCell(profSwitchDatas[index]);
		}
	}

	private void OnProfCellSelect(DlgGridCell cell, int index)
	{
		if (!(ProfessionScrollView != null) || ProfessionScrollView.GetCellCount() <= 0)
		{
			return;
		}
		for (int i = 0; i < ProfessionScrollView.GetCellCount(); i++)
		{
			if (i != index)
			{
				DlgGridCell cell2 = ProfessionScrollView.GetCell(i);
				DlgChangeProfessionCell dlgChangeProfessionCell = cell2 as DlgChangeProfessionCell;
				if (dlgChangeProfessionCell != null)
				{
					dlgChangeProfessionCell.UnSelectedAllOption();
				}
			}
		}
	}

	public void OnChangeProfCmdRe(UEGSS2CSwitchProf_Re cmd)
	{
		if (cmd != null)
		{
			Debug.LogError("retCode: " + cmd.retcode);
		}
		if (cmd.retcode == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("PROF_CHANGE_SUCCESS"));
			Refresh();
		}
	}
}
