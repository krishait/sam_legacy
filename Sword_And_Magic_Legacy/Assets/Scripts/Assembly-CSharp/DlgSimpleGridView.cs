using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgSimpleGridView : DlgGridViewBase
{
	public DlgGrid _uiGrid;

	public bool _manualSelectCell;

	public string _cellNamePre = "CellNamePre";

	public string _cellNamePost = "CellNamePost";

	public int _tabCellCount = 5;

	public int _FirstCellIndex;

	public List<DlgGridCell> _manualCellList;

	public void Init(DelegateCellEvent initCellCallback = null, DelegateCellEvent selectCellCallback = null)
	{
		List<DlgGridCell> list = new List<DlgGridCell>();
		if (!_manualSelectCell)
		{
			if (_uiGrid != null)
			{
				_uiGrid.hideInactive = false;
				List<Transform> childList = _uiGrid.GetChildList();
				for (int i = 0; i < childList.Count; i++)
				{
					list.Add(childList[i].GetComponent<DlgGridCell>());
				}
			}
		}
		else
		{
			if (_manualCellList == null || _manualCellList.Count == 0)
			{
				_manualCellList = FindCellList();
			}
			if (_manualCellList == null)
			{
				UELogMan.LogError("_manualCellList == null");
			}
			for (int j = 0; j < _manualCellList.Count; j++)
			{
				list.Add(_manualCellList[j]);
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			DlgGridCell dlgGridCell = list[k];
			dlgGridCell.Index = k;
			dlgGridCell.ParentView = this;
			dlgGridCell.Init();
		}
		Init(list, selectCellCallback);
		for (int l = 0; l < list.Count; l++)
		{
			if (initCellCallback != null)
			{
				initCellCallback(list[l], l);
			}
		}
	}

	private List<DlgGridCell> FindCellList()
	{
		DlgGridCell[] componentsInChildren = UEMonoTools.GetComponentsInChildren<DlgGridCell>(base.gameObject, true);
		List<DlgGridCell> list = new List<DlgGridCell>();
		for (int i = 0; i < _tabCellCount; i++)
		{
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j].name.Contains(_cellNamePre + (i + _FirstCellIndex) + _cellNamePost))
				{
					list.Add(componentsInChildren[j]);
					break;
				}
			}
		}
		return list;
	}

	protected override void ChangeView()
	{
		if (_uiGrid == null)
		{
			_uiGrid = UEMonoTools.GetComponentInChildren<DlgGrid>(base.gameObject, true);
			if (_uiGrid == null)
			{
				UELogMan.LogError("_uiGrid == null");
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (_manualCellList != null)
		{
			_manualCellList.Clear();
			_manualCellList = null;
		}
	}
}
