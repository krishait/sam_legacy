using System;

public class DlgAchievementCell : DlgFoldingScrollCell
{
	public UILabel _mainCategoryName;

	public UISprite _mainCategoryBg;

	public UISprite _categoryIcon;

	public UILabel _progressLabel;

	public DlgGridView _subCategoryGridView;

	public DlgAdventureAchieve.InnerData _data;

	private Action<DlgAdventureAchieve.InnerData, int> _clickSubCategoryCallBack;

	private bool isSubCategoryReady;

	private int curIndex = -1;

	public void Init(int index, DlgAdventureAchieve.InnerData data, Action<DlgAdventureAchieve.InnerData, int> clickSubCategoryCallBack)
	{
		_data = data;
		_clickSubCategoryCallBack = clickSubCategoryCallBack;
		base.Index = index;
		RefreshData();
	}

	private void RefreshData()
	{
		if (_data == null || _data._mainCategoryData == null)
		{
			return;
		}
		if (_categoryIcon != null)
		{
			UEUITools.SetSpriteName(_categoryIcon, _data._mainCategoryData.typeIcon);
		}
		if (_mainCategoryName != null)
		{
			_mainCategoryName.text = _data._mainCategoryData.name;
		}
		if (_data._mainCategoryData.subCategoryList.Count <= 1)
		{
			_enableFolding = false;
		}
		if (_progressLabel != null)
		{
			if (_data._mainCategoryData.id == 0)
			{
				_progressLabel.text = string.Empty;
			}
			else
			{
				_progressLabel.text = UIUtility.GetProgressText(_data.categoryFinishedAchievementCount, _data.categoryAchievementMaxCount);
			}
		}
		bool isShow = false;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			for (int i = 0; i < _data._mainCategoryData.subCategoryList.Count; i++)
			{
				DlgAdventureAchieve.SubCategory subCategory = _data._mainCategoryData.subCategoryList[i];
				for (int j = 0; j < subCategory.achievementList.Count; j++)
				{
					if (hostTaskMan.CanGetTaskAward(subCategory.achievementList[j]))
					{
						isShow = true;
					}
				}
			}
		}
		ShowRedPoint(isShow, RedPointType.Yellow);
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgAchievementGridCell component = cell.GetComponent<DlgAchievementGridCell>();
		if (component != null && _data != null && _data._mainCategoryData != null && _data._mainCategoryData.subCategoryList != null && index < _data._mainCategoryData.subCategoryList.Count)
		{
			component.Init(index, _data._mainCategoryData.subCategoryList[index]);
		}
	}

	public void CreateSubCategories()
	{
		if (_data == null || _data._mainCategoryData == null || _data._mainCategoryData.subCategoryList == null)
		{
			return;
		}
		if (curIndex < 0)
		{
			int num = _data._mainCategoryData.subCategoryList.Count;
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
	}
}
