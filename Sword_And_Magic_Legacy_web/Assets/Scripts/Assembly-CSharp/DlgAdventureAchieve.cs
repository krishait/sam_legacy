using System.Collections.Generic;
using UEEngine;

public class DlgAdventureAchieve : DlgPanel
{
	public enum CategoryType
	{
		MAIN = 0,
		SUB = 1
	}

	public enum AchievementCellState
	{
		NORMAL = 0,
		GET_AWARD = 1,
		FINISHED = 2
	}

	public class AchievementDetailParam
	{
		public uint _achievementID;

		public string _name;

		public string _des;

		public uint _curScore;

		public uint _maxScore;

		public AchievementCellState _needGetAward;

		public AwardType _awardType1;

		public long _awardCount1;

		public long _awardID1;

		public AwardType _awardType2;

		public long _awardCount2;

		public long _awardID2;

		public void SetAwardValue(AwardType type, long count, long id = 0L)
		{
			if (_awardType1 == AwardType.None)
			{
				_awardType1 = type;
				_awardCount1 = count;
				_awardID1 = id;
			}
			else if (_awardType2 == AwardType.None)
			{
				_awardType2 = type;
				_awardCount2 = count;
				_awardID2 = id;
			}
		}
	}

	public class MainCategory
	{
		public int id;

		public string name;

		public string typeIcon;

		public List<SubCategory> subCategoryList = new List<SubCategory>();
	}

	public class SubCategory
	{
		public int id;

		public string name;

		public string typeIcon;

		public int curFinishedCount;

		public int maxCount;

		public List<uint> achievementList = new List<uint>();
	}

	public class InnerData
	{
		public MainCategory _mainCategoryData;

		public int categoryFinishedAchievementCount;

		public int categoryAchievementMaxCount;
	}

	public DlgFoldingScrollView _categoryScrollView;

	public DlgScrollView _achievementDetailView;

	private List<InnerData> _data = new List<InnerData>();

	private List<AchievementDetailParam> _curAchievementDetail = new List<AchievementDetailParam>();

	private List<AchievementDetailParam> _normalList = new List<AchievementDetailParam>();

	private List<AchievementDetailParam> _finishedList = new List<AchievementDetailParam>();

	private List<AchievementDetailParam> _recentAchievementDetail = new List<AchievementDetailParam>();

	private List<AchievementDetailParam> _recentAchievementSortList = new List<AchievementDetailParam>();

	private List<uint> _canGetAwardAchievementList = new List<uint>();

	private int mainCategoryID = -1;

	private int subCategoryIndex = -1;

	public const int OVERVIEW_INDEX = 0;

	public override void OnInit()
	{
		base.OnInit();
		RefreshAllAchievementData();
		RefreshCategoryList();
	}

	public DlgGridCell GetRecentFinishedCell()
	{
		if (_categoryScrollView != null)
		{
			return _categoryScrollView.GetCell(0);
		}
		return null;
	}

	private void RefreshCategoryList()
	{
		_categoryScrollView.Init(_data.Count, OnCreateCategoryScrollCell, OnSelectCategoryScrollCell);
		_categoryScrollView.UpdateView(0);
	}

	private void ResetSavedIndex()
	{
		mainCategoryID = -1;
		subCategoryIndex = -1;
	}

	private void RefreshAllAchievementData()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		_canGetAwardAchievementList.Clear();
		Dictionary<int, UIDataBase> dataDic = UEGlobal.GetUIDataMan().GetDataDic(UIDataType.Achievement);
		if (dataDic == null)
		{
			return;
		}
		_data.Clear();
		Dictionary<int, UIDataBase>.Enumerator enumerator = dataDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UIDataAchievement uIDataAchievement = enumerator.Current.Value as UIDataAchievement;
			if (uIDataAchievement == null || uIDataAchievement.type != 0)
			{
				continue;
			}
			MainCategory mainCategory = new MainCategory();
			mainCategory.id = uIDataAchievement.id;
			mainCategory.name = uIDataAchievement.name;
			mainCategory.typeIcon = uIDataAchievement.typeIcon;
			InnerData innerData = new InnerData();
			innerData._mainCategoryData = mainCategory;
			if (!string.IsNullOrEmpty(uIDataAchievement.included_sub_category))
			{
				string[] array = uIDataAchievement.included_sub_category.Split(',');
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						int result = -1;
						if (!int.TryParse(array[i], out result))
						{
							continue;
						}
						UIDataBase value = null;
						if (!dataDic.TryGetValue(result, out value) || value == null)
						{
							continue;
						}
						UIDataAchievement uIDataAchievement2 = value as UIDataAchievement;
						if (uIDataAchievement2 == null || string.IsNullOrEmpty(uIDataAchievement2.included_achievements))
						{
							continue;
						}
						string[] array2 = uIDataAchievement2.included_achievements.Split(',');
						if (array2 == null)
						{
							continue;
						}
						SubCategory subCategory = new SubCategory();
						subCategory.id = uIDataAchievement2.id;
						subCategory.name = uIDataAchievement2.name;
						subCategory.typeIcon = uIDataAchievement2.typeIcon;
						for (int j = 0; j < array2.Length; j++)
						{
							uint result2 = 0u;
							if (!uint.TryParse(array2[j], out result2))
							{
								continue;
							}
							subCategory.achievementList.Add(result2);
							UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(result2);
							if (taskTempByID == null)
							{
								UELogMan.LogError("task temp error ! id = " + result2);
								continue;
							}
							if (hostTaskMan.IsTaskComplete(result2))
							{
								innerData.categoryFinishedAchievementCount++;
								subCategory.curFinishedCount++;
							}
							if (hostTaskMan.CanGetTaskAward(result2))
							{
								_canGetAwardAchievementList.Add(result2);
							}
							subCategory.maxCount++;
							innerData.categoryAchievementMaxCount++;
						}
						mainCategory.subCategoryList.Add(subCategory);
					}
				}
			}
			_data.Add(innerData);
		}
		UpdateOverviewData();
	}

	private void OnCreateCategoryScrollCell(DlgGridCell cell, int index)
	{
		DlgAchievementCell component = cell.GetComponent<DlgAchievementCell>();
		if (component != null)
		{
			component.Init(index, _data[index], RefreshDetailedInfo);
		}
	}

	private void OnSelectCategoryScrollCell(DlgGridCell cell, int index)
	{
		if (index < 0 || index >= _data.Count)
		{
			return;
		}
		if (index == 0)
		{
			RefreshOverview();
			return;
		}
		DlgAchievementCell dlgAchievementCell = cell as DlgAchievementCell;
		if (dlgAchievementCell != null)
		{
			dlgAchievementCell.CreateSubCategories();
		}
		MainCategory mainCategoryData = _data[index]._mainCategoryData;
		if (mainCategoryData.subCategoryList.Count == 1)
		{
			RefreshDetailedInfo(_data[index], 0);
		}
	}

	private void RefreshOverview()
	{
		ResetSavedIndex();
		if (_recentAchievementDetail != null)
		{
			_achievementDetailView.Init(_recentAchievementDetail.Count, OnCreateRecentAchievementScrollCell);
			_achievementDetailView.UpdateView();
		}
	}

	private void UpdateOverviewData()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		List<UETaskDef.TaskFinishCounterEntry> recentFinishedAchievement = hostTaskMan.GetRecentFinishedAchievement();
		if (recentFinishedAchievement == null)
		{
			return;
		}
		_recentAchievementDetail.Clear();
		_recentAchievementSortList.Clear();
		for (int i = 0; i < recentFinishedAchievement.Count; i++)
		{
			uint achievementID = 0u;
			if (taskMan.IsGroupIDPointToAchievementTask((int)recentFinishedAchievement[i].groupID, ref achievementID))
			{
				AchievementDetailParam achievementDetailParam = CreateNewParam(achievementID);
				if (achievementDetailParam != null && achievementDetailParam._needGetAward != AchievementCellState.GET_AWARD)
				{
					_recentAchievementSortList.Add(achievementDetailParam);
				}
			}
		}
		for (int j = 0; j < _recentAchievementSortList.Count; j++)
		{
			_recentAchievementDetail.Add(_recentAchievementSortList[j]);
		}
		_recentAchievementSortList.Clear();
	}

	private AchievementDetailParam CreateNewParam(uint achievementID)
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return null;
		}
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(achievementID);
		if (taskTempByID == null)
		{
			return null;
		}
		bool flag = hostTaskMan.IsTaskComplete(achievementID);
		AchievementDetailParam achievementDetailParam = new AchievementDetailParam();
		achievementDetailParam._achievementID = achievementID;
		achievementDetailParam._name = taskMan.GetTaskNameStringByID(taskTempByID.taskName, taskTempByID.taskId);
		achievementDetailParam._des = taskMan.GetTaskDesc(taskTempByID.taskId);
		if (!flag)
		{
			UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(achievementID);
			if (activeTaskByID != null)
			{
				achievementDetailParam._curScore = activeTaskByID.GetCurrentScore();
			}
			else
			{
				achievementDetailParam._curScore = 0u;
			}
		}
		else
		{
			achievementDetailParam._curScore = taskTempByID.targetTotalScore;
		}
		achievementDetailParam._maxScore = taskTempByID.targetTotalScore;
		if (hostTaskMan.CanGetTaskAward(achievementDetailParam._achievementID))
		{
			achievementDetailParam._needGetAward = AchievementCellState.GET_AWARD;
		}
		else if (flag)
		{
			achievementDetailParam._needGetAward = AchievementCellState.FINISHED;
		}
		uint diamondAwardPoint = taskTempByID.GetDiamondAwardPoint();
		if (diamondAwardPoint != 0)
		{
			achievementDetailParam.SetAwardValue(AwardType.BindCash, diamondAwardPoint, 0L);
		}
		long goldAwardPoint = taskTempByID.GetGoldAwardPoint();
		if (goldAwardPoint > 0)
		{
			achievementDetailParam.SetAwardValue(AwardType.Money, goldAwardPoint, 0L);
		}
		uint achievementAwardPoint = taskTempByID.GetAchievementAwardPoint();
		if (achievementAwardPoint != 0)
		{
			achievementDetailParam.SetAwardValue(AwardType.AchievementPoint, achievementAwardPoint, 0L);
		}
		uint count = 1u;
		uint firstItemAwardID = taskTempByID.GetFirstItemAwardID(UEGlobal.GetHostPlayer().Profession, ref count);
		if (firstItemAwardID != 0)
		{
			achievementDetailParam.SetAwardValue(AwardType.Item, count, firstItemAwardID);
		}
		return achievementDetailParam;
	}

	private void RefreshDetailedInfo(InnerData innerdata, int index)
	{
		if (!IsClickDifferentCell(innerdata._mainCategoryData.id, index))
		{
			return;
		}
		mainCategoryID = innerdata._mainCategoryData.id;
		subCategoryIndex = index;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		_normalList.Clear();
		_finishedList.Clear();
		_curAchievementDetail.Clear();
		_achievementDetailView.Clear();
		List<uint> achievementList = innerdata._mainCategoryData.subCategoryList[index].achievementList;
		for (int i = 0; i < achievementList.Count; i++)
		{
			AchievementDetailParam achievementDetailParam = CreateNewParam(achievementList[i]);
			if (achievementDetailParam != null)
			{
				switch (achievementDetailParam._needGetAward)
				{
				case AchievementCellState.NORMAL:
					_normalList.Add(achievementDetailParam);
					break;
				case AchievementCellState.GET_AWARD:
					_curAchievementDetail.Add(achievementDetailParam);
					break;
				case AchievementCellState.FINISHED:
					_finishedList.Add(achievementDetailParam);
					break;
				}
			}
		}
		for (int j = 0; j < _normalList.Count; j++)
		{
			_curAchievementDetail.Add(_normalList[j]);
		}
		for (int k = 0; k < _finishedList.Count; k++)
		{
			_curAchievementDetail.Add(_finishedList[k]);
		}
		_achievementDetailView.Init(_curAchievementDetail.Count, OnCreateAchievementScrollCell);
		_achievementDetailView.UpdateView();
	}

	private void OnCreateRecentAchievementScrollCell(DlgGridCell cell, int index)
	{
		DlgAchievementContentCell component = cell.GetComponent<DlgAchievementContentCell>();
		if (component != null)
		{
			component.Init(index, _recentAchievementDetail[index], GetAwardCallBack);
		}
	}

	private void OnCreateAchievementScrollCell(DlgGridCell cell, int index)
	{
		DlgAchievementContentCell component = cell.GetComponent<DlgAchievementContentCell>();
		if (component != null)
		{
			component.Init(index, _curAchievementDetail[index], GetAwardCallBack);
		}
	}

	private bool IsClickDifferentCell(int mainID, int subIndex)
	{
		if (mainCategoryID == mainID && subCategoryIndex == subIndex)
		{
			return false;
		}
		return true;
	}

	private void GetAwardCallBack(uint achievementID)
	{
		UEC2SCmd.UEGSC2STaskNotify(1, achievementID);
	}

	public void AchievementDataUpdateCallBack(uint achievementID)
	{
		if (_data == null)
		{
			return;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		bool flag = false;
		if (_canGetAwardAchievementList != null && _canGetAwardAchievementList.Count > 0)
		{
			for (int i = 0; i < _canGetAwardAchievementList.Count; i++)
			{
				if (_canGetAwardAchievementList[i] == achievementID)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag || hostTaskMan.CanGetTaskAward(achievementID))
		{
			RefreshAllAchievementData();
			if (_categoryScrollView != null && _categoryScrollView.GetCellCount() > 0)
			{
				List<DlgGridCell> cellList = _categoryScrollView.GetCellList();
				if (cellList != null)
				{
					for (int j = 0; j < cellList.Count; j++)
					{
						OnCreateCategoryScrollCell(cellList[j], j);
					}
				}
			}
			if (_categoryScrollView.CurSelectlIndex == 0)
			{
				RefreshOverview();
			}
		}
		for (int k = 0; k < _curAchievementDetail.Count; k++)
		{
			if (_curAchievementDetail[k]._achievementID != achievementID)
			{
				continue;
			}
			for (int l = 0; l < _data.Count; l++)
			{
				if (mainCategoryID == _data[l]._mainCategoryData.id)
				{
					int index = subCategoryIndex;
					ResetSavedIndex();
					RefreshDetailedInfo(_data[l], index);
				}
			}
			break;
		}
	}

	public void FocusOnTask(uint taskID)
	{
		if (_data == null)
		{
			return;
		}
		for (int i = 0; i < _data.Count; i++)
		{
			MainCategory mainCategoryData = _data[i]._mainCategoryData;
			if (mainCategoryData == null)
			{
				continue;
			}
			for (int j = 0; j < mainCategoryData.subCategoryList.Count; j++)
			{
				SubCategory subCategory = mainCategoryData.subCategoryList[j];
				for (int k = 0; k < subCategory.achievementList.Count; k++)
				{
					if (subCategory.achievementList[k] != taskID)
					{
						continue;
					}
					_categoryScrollView.SelectCell(i);
					DlgGridCell cell = _categoryScrollView.GetCell(i);
					if (cell != null)
					{
						DlgAchievementCell dlgAchievementCell = cell as DlgAchievementCell;
						if (dlgAchievementCell != null)
						{
							dlgAchievementCell._subCategoryGridView.SelectCell(j);
						}
					}
					return;
				}
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_data = null;
		_curAchievementDetail = null;
		_normalList = null;
		_finishedList = null;
		_recentAchievementDetail = null;
		_recentAchievementSortList = null;
		_canGetAwardAchievementList = null;
	}
}
