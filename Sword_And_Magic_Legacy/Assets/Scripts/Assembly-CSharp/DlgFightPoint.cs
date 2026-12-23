using System.Collections.Generic;
using UnityEngine;

public class DlgFightPoint : DlgPanel
{
	public enum FightPowerCategoryType
	{
		MAIN = 0,
		SUB = 1,
		TASK = 2
	}

	public class FightPowerMainCategory
	{
		public UIDataFightPointConf data;

		public int id;

		public List<FightPowerTaskCategory> taskLst = new List<FightPowerTaskCategory>();

		public List<FightPowerSubCategory> subLst = new List<FightPowerSubCategory>();

		public List<uint> GetMainTaskIdLst()
		{
			List<uint> list = new List<uint>();
			if (taskLst != null && taskLst.Count > 0)
			{
				for (int i = 0; i < taskLst.Count; i++)
				{
					if (taskLst[i] != null)
					{
						list.Add(taskLst[i].taskId);
					}
				}
				if (list.Count == 0)
				{
					return null;
				}
				return list;
			}
			return null;
		}
	}

	public class FightPowerSubCategory
	{
		public UIDataFightPointConf data;

		public int id;

		public List<FightPowerTaskCategory> taskLst = new List<FightPowerTaskCategory>();

		public List<uint> GetTaskIdLst()
		{
			List<uint> list = new List<uint>();
			if (taskLst != null && taskLst.Count > 0)
			{
				for (int i = 0; i < taskLst.Count; i++)
				{
					if (taskLst[i] != null)
					{
						list.Add(taskLst[i].taskId);
					}
				}
				if (list.Count == 0)
				{
					return null;
				}
				return list;
			}
			return null;
		}
	}

	public class FightPowerTaskCategory
	{
		public UIDataFightPointConf data;

		public int id;

		public uint taskId;
	}

	public enum FightPointTaskState
	{
		NORMAL = 0,
		FINISHED = 1,
		NOTASK = 2
	}

	public class FightPointDetailParam
	{
		public FightPowerTaskCategory taskdata;

		public uint _curScore;

		public uint _maxScore;

		public FightPointTaskState taskState;

		public UIDataFightPointConf fightPointConf
		{
			get
			{
				if (taskdata != null)
				{
					return taskdata.data;
				}
				return null;
			}
		}

		public uint taskId
		{
			get
			{
				if (taskdata != null)
				{
					return taskdata.taskId;
				}
				return 0u;
			}
		}
	}

	public DlgFoldingScrollView _categoryScrollView;

	public DlgScrollView _fightPointDetailView;

	private List<FightPowerMainCategory> mMainBranch = new List<FightPowerMainCategory>();

	private List<UIDataFightPointConf> mOriData;

	private List<FightPointDetailParam> mCurAchievementDetail = new List<FightPointDetailParam>();

	private List<FightPointDetailParam> mNormalList = new List<FightPointDetailParam>();

	private List<FightPointDetailParam> mFinishedList = new List<FightPointDetailParam>();

	private List<FightPointDetailParam> mNoTaskList = new List<FightPointDetailParam>();

	private int mHostLevel;

	private UECounter refreshCount = new UECounter();

	private const uint refreshPeroid = 4000u;

	private bool isDataInitSucceed;

	private int mainCategoryID = -1;

	private int subCategoryIndex = -1;

	public override void OnInit()
	{
		base.OnInit();
		RefreshPanel();
	}

	private void RefreshPanel()
	{
		InitData();
		RefreshCategoryList();
	}

	private void InitData()
	{
		isDataInitSucceed = false;
		mOriData = UIDataUtil.GetLstFightPointConf();
		if (mOriData != null)
		{
			mHostLevel = UEGlobal.GetHostPlayerLevel();
			InitMainAndSubBranch();
			ResetSavedIndex();
			refreshCount.period = 4000u;
			refreshCount.pause = false;
			refreshCount.Reset();
			isDataInitSucceed = true;
		}
	}

	private void InitMainAndSubBranch()
	{
		if (mOriData == null)
		{
			return;
		}
		Dictionary<int, FightPowerMainCategory> dictionary = new Dictionary<int, FightPowerMainCategory>();
		Dictionary<int, FightPowerSubCategory> dictionary2 = new Dictionary<int, FightPowerSubCategory>();
		List<FightPowerSubCategory> list = new List<FightPowerSubCategory>();
		List<FightPowerTaskCategory> list2 = new List<FightPowerTaskCategory>();
		for (int i = 0; i < mOriData.Count; i++)
		{
			UIDataFightPointConf uIDataFightPointConf = mOriData[i];
			if (uIDataFightPointConf == null)
			{
				continue;
			}
			switch ((FightPowerCategoryType)uIDataFightPointConf.type)
			{
			case FightPowerCategoryType.MAIN:
				if (mHostLevel >= uIDataFightPointConf.lv_Num)
				{
					FightPowerMainCategory fightPowerMainCategory = new FightPowerMainCategory();
					fightPowerMainCategory.data = uIDataFightPointConf;
					fightPowerMainCategory.id = uIDataFightPointConf.id;
					dictionary.Add(uIDataFightPointConf.id, fightPowerMainCategory);
					mMainBranch.Add(fightPowerMainCategory);
				}
				break;
			case FightPowerCategoryType.SUB:
				if (mHostLevel >= uIDataFightPointConf.lv_Num)
				{
					FightPowerSubCategory fightPowerSubCategory = new FightPowerSubCategory();
					fightPowerSubCategory.data = uIDataFightPointConf;
					fightPowerSubCategory.id = uIDataFightPointConf.id;
					dictionary2.Add(uIDataFightPointConf.id, fightPowerSubCategory);
					list.Add(fightPowerSubCategory);
				}
				break;
			case FightPowerCategoryType.TASK:
				if (mHostLevel >= uIDataFightPointConf.lv_Num)
				{
					FightPowerTaskCategory fightPowerTaskCategory = new FightPowerTaskCategory();
					fightPowerTaskCategory.data = uIDataFightPointConf;
					fightPowerTaskCategory.id = uIDataFightPointConf.id;
					fightPowerTaskCategory.taskId = (uint)uIDataFightPointConf.taskID;
					list2.Add(fightPowerTaskCategory);
				}
				break;
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			FightPowerTaskCategory fightPowerTaskCategory2 = list2[j];
			if (fightPowerTaskCategory2 != null)
			{
				FightPowerMainCategory value;
				FightPowerSubCategory value2;
				if (dictionary.TryGetValue(fightPowerTaskCategory2.data.fromIndex, out value))
				{
					value.taskLst.Add(fightPowerTaskCategory2);
				}
				else if (dictionary2.TryGetValue(fightPowerTaskCategory2.data.fromIndex, out value2))
				{
					value2.taskLst.Add(fightPowerTaskCategory2);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			FightPowerMainCategory value3;
			if (list[k] != null && dictionary.TryGetValue(list[k].data.fromIndex, out value3))
			{
				value3.subLst.Add(list[k]);
			}
		}
	}

	private void ResetSavedIndex()
	{
		mainCategoryID = -1;
		subCategoryIndex = -1;
	}

	protected override void Tick()
	{
		base.Tick();
		if (refreshCount.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			refreshCount.Reset();
			if (mHostLevel != UEGlobal.GetHostPlayerLevel())
			{
				mHostLevel = UEGlobal.GetHostPlayerLevel();
				RefreshPanel();
			}
		}
	}

	private void RefreshCategoryList()
	{
		if (mMainBranch != null)
		{
			_categoryScrollView.Init(mMainBranch.Count, OnCreateCategoryScrollCell, OnSelectCategoryScrollCell);
			_categoryScrollView.UpdateView(0);
		}
	}

	private void OnCreateCategoryScrollCell(DlgGridCell cell, int index)
	{
		DlgFightPointCategoryCell dlgFightPointCategoryCell = cell as DlgFightPointCategoryCell;
		if (dlgFightPointCategoryCell != null && mMainBranch != null && index >= 0 && index < mMainBranch.Count)
		{
			dlgFightPointCategoryCell.Init(index, mMainBranch[index], RefreshDetailedInfo);
		}
	}

	private void OnSelectCategoryScrollCell(DlgGridCell cell, int index)
	{
		if (index >= 0 && index < mMainBranch.Count)
		{
			DlgFightPointCategoryCell dlgFightPointCategoryCell = cell as DlgFightPointCategoryCell;
			if (dlgFightPointCategoryCell != null)
			{
				dlgFightPointCategoryCell.CreateSubCategories();
			}
			FightPowerMainCategory fightPowerMainCategory = mMainBranch[index];
			if (fightPowerMainCategory.subLst.Count <= 1)
			{
				RefreshDetailedInfo(mMainBranch[index], 0);
			}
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

	private void RefreshDetailedInfo(FightPowerMainCategory maindata, int index)
	{
		if (maindata == null || index < 0 || !IsClickDifferentCell(maindata.id, index))
		{
			return;
		}
		mainCategoryID = maindata.id;
		subCategoryIndex = index;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return;
		}
		mNormalList.Clear();
		mFinishedList.Clear();
		mNoTaskList.Clear();
		mCurAchievementDetail.Clear();
		_fightPointDetailView.Clear();
		List<FightPowerTaskCategory> taskLst;
		if (maindata.subLst != null && maindata.subLst.Count > 0 && index >= 0)
		{
			if (maindata.subLst.Count <= index || maindata.subLst[index] == null)
			{
				return;
			}
			taskLst = maindata.subLst[index].taskLst;
		}
		else
		{
			taskLst = maindata.taskLst;
		}
		if (taskLst != null)
		{
			for (int i = 0; i < taskLst.Count; i++)
			{
				FightPointDetailParam fightPointDetailParam = CreateNewParam(taskLst[i]);
				if (fightPointDetailParam != null)
				{
					switch (fightPointDetailParam.taskState)
					{
					case FightPointTaskState.NORMAL:
						mNormalList.Add(fightPointDetailParam);
						break;
					case FightPointTaskState.NOTASK:
						mNoTaskList.Add(fightPointDetailParam);
						break;
					case FightPointTaskState.FINISHED:
						mFinishedList.Add(fightPointDetailParam);
						break;
					}
				}
			}
		}
		for (int j = 0; j < mNormalList.Count; j++)
		{
			mCurAchievementDetail.Add(mNormalList[j]);
		}
		for (int k = 0; k < mNoTaskList.Count; k++)
		{
			mCurAchievementDetail.Add(mNoTaskList[k]);
		}
		for (int l = 0; l < mFinishedList.Count; l++)
		{
			mCurAchievementDetail.Add(mFinishedList[l]);
		}
		_fightPointDetailView.Init(mCurAchievementDetail.Count, OnCreateAchievementScrollCell);
		_fightPointDetailView.UpdateView();
	}

	private void OnCreateAchievementScrollCell(DlgGridCell cell, int index)
	{
		DlgFightPointContentCell dlgFightPointContentCell = cell as DlgFightPointContentCell;
		if (dlgFightPointContentCell != null)
		{
			dlgFightPointContentCell.Init(index, mCurAchievementDetail[index], null);
		}
	}

	private FightPointDetailParam CreateNewParam(FightPowerTaskCategory taskinfo)
	{
		if (taskinfo == null)
		{
			return null;
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UETaskMan taskMan = UEGlobal.GetTaskMan();
		if (hostTaskMan == null || taskMan == null)
		{
			return null;
		}
		uint taskId = taskinfo.taskId;
		UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID(taskId);
		bool flag = false;
		if (taskTempByID != null)
		{
			flag = hostTaskMan.IsTaskComplete(taskId);
		}
		FightPointDetailParam fightPointDetailParam = new FightPointDetailParam();
		fightPointDetailParam.taskdata = taskinfo;
		if (taskTempByID != null)
		{
			if (!flag)
			{
				UETaskDef.ActiveTask activeTaskByID = hostTaskMan.GetActiveTaskByID(taskId);
				if (activeTaskByID != null)
				{
					fightPointDetailParam._curScore = activeTaskByID.GetCurrentScore();
				}
				else
				{
					fightPointDetailParam._curScore = 0u;
				}
			}
			else
			{
				fightPointDetailParam._curScore = taskTempByID.targetTotalScore;
			}
			fightPointDetailParam._maxScore = taskTempByID.targetTotalScore;
			if (flag)
			{
				fightPointDetailParam.taskState = FightPointTaskState.FINISHED;
			}
		}
		else
		{
			fightPointDetailParam.taskState = FightPointTaskState.NOTASK;
			fightPointDetailParam._maxScore = 0u;
			fightPointDetailParam._curScore = 0u;
		}
		return fightPointDetailParam;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMainBranch = null;
		mOriData = null;
		mCurAchievementDetail = null;
		mNormalList = null;
		mFinishedList = null;
		mNoTaskList = null;
	}
}
