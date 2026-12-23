using System.Collections.Generic;
using UnityEngine;

public class DlgWingMain : DlgPanel
{
	public enum FirstLevelTab
	{
		Wing = 0,
		GodWing = 1,
		Count = 2
	}

	public enum WingTab
	{
		WingTrain = 0,
		WingQuenching = 1,
		WingCommonCultivate = 2,
		WingCommonCultivate1 = 3,
		WingCommonCultivate2 = 4,
		Count = 5
	}

	public DlgTabView wing_Tab;

	public DlgScrollView _firstLevelView;

	public DlgScrollView _secondLevelView;

	public DlgButton HelpBtn;

	private const int indexLevelNum = 2;

	private int[] selectIndex = new int[2] { -1, -1 };

	private bool isFirstlevelTabChanged = true;

	private DlgPanel[] childs = new DlgPanel[10];

	private bool isCanOpenQuenchingPage;

	private UECounter redPointRefreshCounter = new UECounter();

	private const int redPointRefreshPeriod = 500;

	private List<DlgButton> tempBtns = new List<DlgButton>();

	private Dictionary<DlgButton, UERedPointMan.BtnState> mBtnDic = new Dictionary<DlgButton, UERedPointMan.BtnState>();

	public override void OnPostInit()
	{
		base.OnPostInit();
		redPointRefreshCounter.period = 500u;
		redPointRefreshCounter.Reset();
		redPointRefreshCounter.pause = false;
		InitPanel();
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnOnClick);
		}
	}

	private void InitEmpty()
	{
		ReleaseChildPanel();
		ResetSelectState();
	}

	private void InitPanel()
	{
		InitEmpty();
		if (_firstLevelView != null)
		{
			_firstLevelView.Init(2, OnFirstLevelTabCellCreate, OnFirstLevelTabCellSelect);
			_firstLevelView.UpdateView(0);
		}
		ReFreshQuenchingTab();
		UpdateUnlockState();
	}

	public void ReFreshQuenchingTab()
	{
		DlgGridCell dlgGridCell = null;
		bool flag = false;
		if (_firstLevelView != null)
		{
			flag = true;
			if (_secondLevelView != null)
			{
				dlgGridCell = _secondLevelView.GetCell(1);
			}
		}
		if (dlgGridCell == null)
		{
			return;
		}
		if (flag)
		{
			UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
			if (hostWing != null)
			{
				isCanOpenQuenchingPage = hostWing.GetCanQuenchingNum() > 0;
				dlgGridCell.SetGray(!isCanOpenQuenchingPage);
			}
			else
			{
				isCanOpenQuenchingPage = false;
				dlgGridCell.SetGray(true);
			}
		}
		else
		{
			dlgGridCell.SetGray(false);
		}
	}

	private void UpdateUnlockState()
	{
		UIUnlockMan instance = UIUnlockMan.GetInstance();
		if (instance != null)
		{
			instance.CheckLock(this);
		}
	}

	private void HelpBtnOnClick()
	{
	}

	private void ReleaseChildPanel()
	{
		for (int i = 0; i < childs.Length; i++)
		{
			if (childs[i] != null)
			{
				childs[i].Close();
				childs[i] = null;
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgWing>();
		UEGlobal.GetUIMan().CloseDialog<DlgWingRefinement>();
	}

	private void ResetSelectState()
	{
		if (selectIndex != null)
		{
			int i = 0;
			for (int num = selectIndex.Length; i < num; i++)
			{
				selectIndex[i] = -1;
			}
		}
		isFirstlevelTabChanged = true;
	}

	private void SetSelectIndex(int Index, int IndexValue)
	{
		if (selectIndex == null || Index < 0 || Index >= selectIndex.Length)
		{
			return;
		}
		switch (Index)
		{
		case 0:
			if (selectIndex[0] != IndexValue)
			{
				isFirstlevelTabChanged = true;
			}
			selectIndex[0] = IndexValue;
			break;
		case 1:
			selectIndex[1] = IndexValue;
			break;
		}
	}

	private void OnFirstLevelTabCellCreate(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (dlgTabCell != null)
		{
			switch (index)
			{
			case 0:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_FIRSTLEVEL_TAB1"));
				break;
			case 1:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_FIRSTLEVEL_TAB2"));
				break;
			}
		}
	}

	private void OnFirstLevelTabCellSelect(DlgGridCell item, int index)
	{
		if (index == selectIndex[0])
		{
			return;
		}
		switch (index)
		{
		case 0:
		{
			DlgWingRefinement dialog2 = UIManager.Instance.GetDialog<DlgWingRefinement>();
			if (dialog2 != null && selectIndex[1] == 1 && dialog2.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, 0, 0))
			{
				if (_firstLevelView != null)
				{
					_firstLevelView.SelectAndScrollToCell(selectIndex[0], false, false);
				}
				return;
			}
			SetSelectIndex(0, 0);
			if (_secondLevelView != null)
			{
				_secondLevelView.Init(5, OnSecondLevelTabCellCreate, OnSecondLevelTabCellSelect);
				_secondLevelView.UpdateView(0);
			}
			ReFreshQuenchingTab();
			break;
		}
		case 1:
		{
			DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
			if (dialog != null && selectIndex[1] == 1 && dialog.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, 1, 0))
			{
				if (_firstLevelView != null)
				{
					_firstLevelView.SelectAndScrollToCell(selectIndex[0], false, false);
				}
				return;
			}
			SetSelectIndex(0, 1);
			if (_secondLevelView != null)
			{
				_secondLevelView.Init(5, OnSecondLevelTabCellCreate, OnSecondLevelTabCellSelect);
				_secondLevelView.UpdateView(0);
			}
			ReFreshQuenchingTab();
			break;
		}
		default:
			InitPanel();
			break;
		}
		UpdateUnlockState();
	}

	private void OnSecondLevelTabCellCreate(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (!(dlgTabCell != null))
		{
			return;
		}
		if (selectIndex[0] == 0)
		{
			switch ((WingTab)index)
			{
			case WingTab.WingTrain:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB1"));
				break;
			case WingTab.WingQuenching:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB2"));
				break;
			case WingTab.WingCommonCultivate:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB3"));
				break;
			case WingTab.WingCommonCultivate1:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB4"));
				break;
			case WingTab.WingCommonCultivate2:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB5"));
				break;
			}
		}
		else if (selectIndex[0] == 1)
		{
			switch ((WingTab)index)
			{
			case WingTab.WingTrain:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB1"));
				break;
			case WingTab.WingQuenching:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB2"));
				break;
			case WingTab.WingCommonCultivate:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB3"));
				break;
			case WingTab.WingCommonCultivate1:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB4"));
				break;
			case WingTab.WingCommonCultivate2:
				dlgTabCell.Init(UEGlobal.GetString("WINGQUENCHING_TAB5"));
				break;
			}
		}
		else
		{
			InitEmpty();
		}
	}

	private void OnSecondLevelTabCellSelect(DlgGridCell item, int index)
	{
		if (!isFirstlevelTabChanged)
		{
			if (index == selectIndex[1])
			{
				return;
			}
		}
		else
		{
			isFirstlevelTabChanged = false;
		}
		if (selectIndex[0] == 0)
		{
			switch ((WingTab)index)
			{
			case WingTab.WingTrain:
			{
				DlgWingRefinement dialog5 = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog5 != null && selectIndex[1] == 1 && dialog5.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				SetSelectIndex(1, 0);
				DlgWing dlgWing = UEGlobal.GetUIMan().OpenDialog<DlgWing>();
				if (dlgWing != null)
				{
					childs[index] = dlgWing;
					dlgWing.InitWingDisPlayType(WING_UI_TYPE.Wing);
				}
				break;
			}
			case WingTab.WingQuenching:
				if (isCanOpenQuenchingPage)
				{
					int wingID = 0;
					DlgWing dialog4 = UEGlobal.GetUIMan().GetDialog<DlgWing>();
					if (dialog4 != null)
					{
						wingID = dialog4.mCurSelWingID;
					}
					ReleaseChildPanel();
					SetSelectIndex(1, 1);
					DlgWingRefinement dlgWingRefinement = UEGlobal.GetUIMan().OpenDialog<DlgWingRefinement>();
					if (dlgWingRefinement != null)
					{
						childs[index] = dlgWingRefinement;
						dlgWingRefinement.InitWingDisPlayType(WING_UI_TYPE.Wing);
						dlgWingRefinement.SelectWing(wingID);
					}
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_NOTOPEN"));
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(selectIndex[1], false, false);
					}
				}
				break;
			case WingTab.WingCommonCultivate:
			{
				DlgWingRefinement dialog2 = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog2 != null && selectIndex[1] == 1 && dialog2.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate2 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 2);
				childs[index] = dlgCommonCultivate2;
				if (dlgCommonCultivate2 != null)
				{
					dlgCommonCultivate2.Init(UECommonCultivateDef.CultivateStorageType.WING);
				}
				break;
			}
			case WingTab.WingCommonCultivate1:
			{
				DlgWingRefinement dialog3 = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog3 != null && selectIndex[1] == 1 && dialog3.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate3 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 3);
				childs[index] = dlgCommonCultivate3;
				if (dlgCommonCultivate3 != null)
				{
					dlgCommonCultivate3.Init(UECommonCultivateDef.CultivateStorageType.WING1);
				}
				break;
			}
			case WingTab.WingCommonCultivate2:
			{
				DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog != null && selectIndex[1] == 1 && dialog.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 4);
				childs[index] = dlgCommonCultivate;
				if (dlgCommonCultivate != null)
				{
					dlgCommonCultivate.Init(UECommonCultivateDef.CultivateStorageType.WING2);
				}
				break;
			}
			default:
				InitPanel();
				break;
			}
		}
		else if (selectIndex[0] == 1)
		{
			switch ((WingTab)index)
			{
			case WingTab.WingTrain:
			{
				DlgWingRefinement dialog10 = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog10 != null && selectIndex[1] == 1 && dialog10.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				SetSelectIndex(1, 0);
				DlgWing dlgWing2 = UEGlobal.GetUIMan().OpenDialog<DlgWing>();
				if (dlgWing2 != null)
				{
					childs[index] = dlgWing2;
					dlgWing2.InitWingDisPlayType(WING_UI_TYPE.GodWing);
				}
				break;
			}
			case WingTab.WingQuenching:
				if (isCanOpenQuenchingPage)
				{
					int wingID2 = 0;
					DlgWing dialog9 = UEGlobal.GetUIMan().GetDialog<DlgWing>();
					if (dialog9 != null)
					{
						wingID2 = dialog9.mCurSelWingID;
					}
					ReleaseChildPanel();
					SetSelectIndex(1, 1);
					DlgWingRefinement dlgWingRefinement2 = UEGlobal.GetUIMan().OpenDialog<DlgWingRefinement>();
					if (dlgWingRefinement2 != null)
					{
						childs[index] = dlgWingRefinement2;
						dlgWingRefinement2.InitWingDisPlayType(WING_UI_TYPE.GodWing);
						dlgWingRefinement2.SelectWing(wingID2);
					}
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_NOTOPEN"));
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(selectIndex[1], false, false);
					}
				}
				break;
			case WingTab.WingCommonCultivate:
			{
				DlgWingRefinement dialog7 = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog7 != null && selectIndex[1] == 1 && dialog7.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate5 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 2);
				childs[index] = dlgCommonCultivate5;
				if (dlgCommonCultivate5 != null)
				{
					dlgCommonCultivate5.Init(UECommonCultivateDef.CultivateStorageType.WING, 1);
				}
				break;
			}
			case WingTab.WingCommonCultivate1:
			{
				DlgWingRefinement dialog8 = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog8 != null && selectIndex[1] == 1 && dialog8.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate6 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 3);
				childs[index] = dlgCommonCultivate6;
				if (dlgCommonCultivate6 != null)
				{
					dlgCommonCultivate6.Init(UECommonCultivateDef.CultivateStorageType.WING1, 1);
				}
				break;
			}
			case WingTab.WingCommonCultivate2:
			{
				DlgWingRefinement dialog6 = UIManager.Instance.GetDialog<DlgWingRefinement>();
				if (dialog6 != null && selectIndex[1] == 1 && dialog6.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, selectIndex[0], 0))
				{
					if (_secondLevelView != null)
					{
						_secondLevelView.SelectAndScrollToCell(1, false, false);
					}
					break;
				}
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate4 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 4);
				childs[index] = dlgCommonCultivate4;
				if (dlgCommonCultivate4 != null)
				{
					dlgCommonCultivate4.Init(UECommonCultivateDef.CultivateStorageType.WING2, 1);
				}
				break;
			}
			default:
				InitPanel();
				break;
			}
		}
		else
		{
			InitPanel();
		}
	}

	public void SelectPanel(int FirstLevelIndex, int SecondLevelIndex)
	{
		if (!(_firstLevelView != null) || !(_secondLevelView != null) || FirstLevelIndex < 0 || FirstLevelIndex >= 2 || SecondLevelIndex < 0)
		{
			return;
		}
		DlgWingRefinement dialog = UIManager.Instance.GetDialog<DlgWingRefinement>();
		if (!(dialog != null) || selectIndex[1] != 1 || !dialog.CheckNeedToSave(DlgWingRefinement.NextOperationAfterGiveUpSaveResult.SwitchTab, FirstLevelIndex, SecondLevelIndex))
		{
			switch (SecondLevelIndex)
			{
			case 0:
				ReleaseChildPanel();
				ResetSelectState();
				_firstLevelView.SelectAndScrollToCell(FirstLevelIndex);
				break;
			case 1:
				ReleaseChildPanel();
				ResetSelectState();
				_firstLevelView.SelectAndScrollToCell(FirstLevelIndex);
				ReFreshQuenchingTab();
				UpdateUnlockState();
				_secondLevelView.SelectAndScrollToCell(SecondLevelIndex);
				break;
			}
		}
	}

	public DlgGridCell GetFirstLevelTabByIndex(int firstLeveIndex)
	{
		if (_firstLevelView != null)
		{
			return _firstLevelView.GetCell(firstLeveIndex);
		}
		return null;
	}

	public DlgGridCell GetSecondLevelTabByIndex(int firstLevelSelectState, int secondLevelIndex)
	{
		if (_firstLevelView != null && _firstLevelView.CurSelectlIndex == firstLevelSelectState && _secondLevelView != null)
		{
			return _secondLevelView.GetCell(secondLevelIndex);
		}
		return null;
	}

	protected override void Tick()
	{
		base.Tick();
		if (redPointRefreshCounter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			redPointRefreshCounter.IncCounter((uint)cnt);
			if (redPointRefreshCounter.IsFull())
			{
				RefreshRedPoint();
				redPointRefreshCounter.Reset();
			}
		}
	}

	private void RefreshRedPoint()
	{
		mBtnDic.Clear();
		int i = 0;
		for (int num = 2; i < num; i++)
		{
			WING_UI_TYPE wING_UI_TYPE = (WING_UI_TYPE)i;
			SetRedPointWingBtns(wING_UI_TYPE);
			SetRedPointDic(CanShowRedPointWing(wING_UI_TYPE), GetWingRedPointType());
			SetRedPointWingQuechingBtns(wING_UI_TYPE);
			SetRedPointDic(CanShowRedPointWingQueching(wING_UI_TYPE), GetWingQuechingRedPointType());
			SetRedPointWingUpgradeBtns(wING_UI_TYPE);
			SetRedPointDic(CanShowRedPointWingUpgrade(wING_UI_TYPE), GetWingUpradeRedPointType());
			SetRedPointWingCommonCultivateBtns(wING_UI_TYPE);
			SetRedPointDic(CanShowRedPointWingCommonCultivate(wING_UI_TYPE), GetWingCommonCultivateRedPointType());
			SetRedPointWingCommonCultivate1Btns(wING_UI_TYPE);
			SetRedPointDic(CanShowRedPointWingCommonCultivate1(wING_UI_TYPE), GetWingCommonCultivate1RedPointType());
			SetRedPointWingCommonCultivate2Btns(wING_UI_TYPE);
			SetRedPointDic(CanShowRedPointWingCommonCultivate2(wING_UI_TYPE), GetWingCommonCultivate2RedPointType());
			ShowRedPoint();
		}
	}

	private void ShowRedPoint()
	{
		Dictionary<DlgButton, UERedPointMan.BtnState>.Enumerator enumerator = mBtnDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Key != null)
			{
				enumerator.Current.Key.ShowRedPoint(enumerator.Current.Value.isShow, enumerator.Current.Value.redPointType);
			}
		}
	}

	private void SetRedPointDic(bool isShow, DlgButton.RedPointType type)
	{
		if (tempBtns == null)
		{
			return;
		}
		for (int i = 0; i < tempBtns.Count; i++)
		{
			if (!(tempBtns[i] != null))
			{
				continue;
			}
			UERedPointMan.BtnState value;
			if (mBtnDic.TryGetValue(tempBtns[i], out value))
			{
				if (!isShow)
				{
					continue;
				}
				if (value.isShow)
				{
					if (type > value.redPointType)
					{
						value.redPointType = type;
					}
				}
				else
				{
					value.redPointType = type;
				}
				value.isShow = true;
			}
			else
			{
				value = new UERedPointMan.BtnState();
				value.isShow = isShow;
				value.redPointType = type;
				mBtnDic.Add(tempBtns[i], value);
			}
		}
	}

	private bool CanShowRedPointWing(WING_UI_TYPE type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].wing_limit))
			{
				return false;
			}
			UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
			List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
			for (int i = 0; i < lstWing.Count; i++)
			{
				if (lstWing[i] == null)
				{
					continue;
				}
				uint tid = lstWing[i].tid;
				if (type == WING_UI_TYPE.All)
				{
					if (hostWing.CanWingBeTimeActive(tid) || hostWing.CanWingUnlock(tid))
					{
						return true;
					}
				}
				else if (lstWing[i].disPlayType == (int)type && (hostWing.CanWingBeTimeActive(tid) || hostWing.CanWingUnlock(tid)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SetRedPointWingBtns(WING_UI_TYPE type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
	}

	private DlgButton.RedPointType GetWingRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}

	private bool CanShowRedPointWingQueching(WING_UI_TYPE type)
	{
		if (UEGlobal.IsLimited(73))
		{
			return false;
		}
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
			if (hostWing != null && hostWing.GetCanQuenchingNum(type) > 0 && hostWing.isWingCanQuenching(5179))
			{
				return true;
			}
		}
		return false;
	}

	private void SetRedPointWingQuechingBtns(WING_UI_TYPE type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 1));
	}

	private DlgButton.RedPointType GetWingQuechingRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointWingUpgrade(WING_UI_TYPE type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].wing_limit))
			{
				return false;
			}
			UEHostWing hostWing = UEGlobal.GetHostUser().HostWing;
			List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
			for (int i = 0; i < lstWing.Count; i++)
			{
				uint tid = lstWing[i].tid;
				if (type == WING_UI_TYPE.All)
				{
					if (hostWing.CanWingUpgradeOrBreak(tid))
					{
						return true;
					}
				}
				else if (hostWing.CanWingUpgradeOrBreak(tid) && lstWing[i].disPlayType == (int)type)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SetRedPointWingUpgradeBtns(WING_UI_TYPE type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
	}

	private DlgButton.RedPointType GetWingUpradeRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointWingCommonCultivate(WING_UI_TYPE type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].wing_limit))
			{
				return false;
			}
			List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
			for (int i = 0; i < lstWing.Count; i++)
			{
				uint tid = lstWing[i].tid;
				if (type == WING_UI_TYPE.All)
				{
					if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.WING, tid))
					{
						return true;
					}
				}
				else if (lstWing[i].disPlayType == (int)type && UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.WING, tid, lstWing[i].disPlayType))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SetRedPointWingCommonCultivateBtns(WING_UI_TYPE type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 2));
	}

	private DlgButton.RedPointType GetWingCommonCultivateRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointWingCommonCultivate1(WING_UI_TYPE type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].wing_limit))
			{
				return false;
			}
			List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
			for (int i = 0; i < lstWing.Count; i++)
			{
				uint tid = lstWing[i].tid;
				if (type == WING_UI_TYPE.All)
				{
					if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.WING1, tid))
					{
						return true;
					}
				}
				else if (lstWing[i].disPlayType == (int)type && UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.WING1, tid, lstWing[i].disPlayType))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SetRedPointWingCommonCultivate1Btns(WING_UI_TYPE type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 3));
	}

	private DlgButton.RedPointType GetWingCommonCultivate1RedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointWingCommonCultivate2(WING_UI_TYPE type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].wing_limit))
			{
				return false;
			}
			List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
			for (int i = 0; i < lstWing.Count; i++)
			{
				uint tid = lstWing[i].tid;
				if (type == WING_UI_TYPE.All)
				{
					if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.WING2, tid))
					{
						return true;
					}
				}
				else if (lstWing[i].disPlayType == (int)type && UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.WING2, tid, lstWing[i].disPlayType))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SetRedPointWingCommonCultivate2Btns(WING_UI_TYPE type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 4));
	}

	private DlgButton.RedPointType GetWingCommonCultivate2RedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	public override void Close()
	{
		base.Close();
		InitEmpty();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		InitEmpty();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		string[] array = str.Split(',');
		if (array.Length >= 2)
		{
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			if (num >= 0 && num < 2 && num2 >= 0)
			{
				SelectPanel(num, num2);
			}
		}
	}
}
