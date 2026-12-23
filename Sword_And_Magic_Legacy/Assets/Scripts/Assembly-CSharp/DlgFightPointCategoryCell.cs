using System;

public class DlgFightPointCategoryCell : DlgFoldingScrollCell
{
	public UILabel _mainCategoryName;

	public UISprite _mainCategoryBg;

	public UISprite _categoryIcon;

	public UILabel _progressLabel;

	public DlgGridView _subCategoryGridView;

	public DlgFightPoint.FightPowerMainCategory _data;

	private Action<DlgFightPoint.FightPowerMainCategory, int> _clickSubCategoryCallBack;

	private int curIndex = -1;

	public void Init(int index, DlgFightPoint.FightPowerMainCategory data, Action<DlgFightPoint.FightPowerMainCategory, int> clickSubCategoryCallBack)
	{
		_data = data;
		_clickSubCategoryCallBack = clickSubCategoryCallBack;
		base.Index = index;
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (_data == null)
		{
			return;
		}
		if (_categoryIcon != null)
		{
			if (string.IsNullOrEmpty(_data.data.icon))
			{
				_categoryIcon.spriteName = string.Empty;
			}
			else
			{
				UEUITools.SetSpriteName(_categoryIcon, _data.data.icon);
			}
		}
		if (_mainCategoryName != null)
		{
			_mainCategoryName.text = _data.data.name;
		}
		if (_data.subLst.Count <= 1)
		{
			_enableFolding = false;
		}
		else
		{
			_enableFolding = true;
		}
		if (_progressLabel != null)
		{
			_progressLabel.text = string.Empty;
		}
	}

	public void CreateSubCategories()
	{
		if (_data == null || _data == null || _data.subLst == null || _data.subLst.Count < 0)
		{
			return;
		}
		if (curIndex < 0)
		{
			int num = _data.subLst.Count;
			if (num <= 1)
			{
				num = 0;
			}
			if (_subCategoryGridView != null)
			{
				_subCategoryGridView.Init(num, OnCreateScrollCell, OnSelectScrollCell);
				_subCategoryGridView.UpdateView(0);
			}
		}
		else if (_subCategoryGridView != null)
		{
			_subCategoryGridView.SelectCell(curIndex);
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgFightPointSubCategoryCell component = cell.GetComponent<DlgFightPointSubCategoryCell>();
		if (component != null && _data != null && _data != null && _data.subLst != null && index < _data.subLst.Count)
		{
			component.Init(index, _data.subLst[index]);
		}
	}

	private void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		curIndex = index;
		if (_clickSubCategoryCallBack != null && _data != null)
		{
			_clickSubCategoryCallBack(_data, index);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_clickSubCategoryCallBack = null;
		_data = null;
	}
}
