using System.Collections.Generic;

public class DlgAdventureLevel : DlgPanel
{
	public enum AdventureStarRank
	{
		Normal = 0,
		Gold = 1
	}

	public DlgFoldingScrollView _scrollView;

	public DlgSimpleTabView _tabView;

	public DlgButton HelpBtn;

	private List<UIDataAdventure> _adventureData = new List<UIDataAdventure>();

	private AdventureStarRank curRank;

	private int mShowTabIndex;

	public override void OnInit()
	{
		base.OnInit();
		_adventureData = UIDataUtil.GetLstAdventure();
		if (UEGlobal.GetConfig() != null)
		{
			mShowTabIndex = UEGlobal.GetConfig().GetDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGADVENTURELEVEL);
		}
		_tabView.Init(SelectCellBack);
		_tabView.UpdateView(mShowTabIndex);
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
	}

	private void SelectCellBack(DlgGridCell cell, int index)
	{
		curRank = (AdventureStarRank)index;
		RefreshUI(true);
		mShowTabIndex = index;
	}

	public AdventureStarRank GetCurRank()
	{
		return curRank;
	}

	private void RefreshUI(bool isInit = false)
	{
		if (_adventureData == null)
		{
			return;
		}
		_scrollView.Init(_adventureData.Count, OnCreateScrollCell);
		int defaultSelectedIndex = -1;
		if (isInit)
		{
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null && _adventureData != null)
			{
				for (int i = 0; i < _adventureData.Count; i++)
				{
					uint taskID = (uint)((curRank != AdventureStarRank.Normal) ? _adventureData[i].hard_id : _adventureData[i].simple_id);
					if (!hostTaskMan.IsTaskComplete(taskID))
					{
						defaultSelectedIndex = i;
						break;
					}
				}
			}
		}
		_scrollView.UpdateView(defaultSelectedIndex);
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_adventureData != null)
		{
			DlgAdventureCell component = item.GetComponent<DlgAdventureCell>();
			if (component != null)
			{
				component.Init(index, _adventureData[index], UpdateAdventure, curRank);
			}
		}
	}

	private void UpdateAdventure(uint taskID)
	{
		UEC2SCmd.UEGSC2STaskNotify(1, taskID);
	}

	public void RefreshTaskCell(uint taskID, bool getAward = false)
	{
		if (_adventureData == null)
		{
			return;
		}
		for (int i = 0; i < _adventureData.Count; i++)
		{
			DlgGridCell cell = _scrollView.GetCell(i);
			if (cell == null)
			{
				continue;
			}
			DlgAdventureCell dlgAdventureCell = cell as DlgAdventureCell;
			if (!(dlgAdventureCell == null))
			{
				dlgAdventureCell.RefreshData();
				if ((_adventureData[i].simple_id == taskID || _adventureData[i].hard_id == taskID) && getAward)
				{
					dlgAdventureCell.PlayFinishTween(taskID);
				}
			}
		}
	}

	public void FocusOnTask(uint taskID)
	{
		if (_adventureData == null)
		{
			return;
		}
		for (int i = 0; i < _adventureData.Count; i++)
		{
			if (_adventureData[i].simple_id == taskID)
			{
				if (_tabView != null)
				{
					_tabView.SelectCell(0);
				}
				if (_scrollView != null)
				{
					_scrollView.UpdateView(i);
				}
				break;
			}
			if (_adventureData[i].hard_id == taskID)
			{
				if (_tabView != null)
				{
					_tabView.SelectCell(1);
				}
				if (_scrollView != null)
				{
					_scrollView.UpdateView(i);
				}
				break;
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < _tabView.GetCellCount())
		{
			_tabView.SelectCell(num);
			_tabView.UpdateView(num);
		}
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgAdventureHelp>();
	}

	public DlgGridCell GetTab(AdventureStarRank tab)
	{
		if (_tabView != null)
		{
			return _tabView.GetCell((int)tab);
		}
		return null;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (UEGlobal.GetConfig() != null)
		{
			UEGlobal.GetConfig().SaveDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGADVENTURELEVEL, mShowTabIndex);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_adventureData = null;
	}
}
