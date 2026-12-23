using System.Collections.Generic;
using UnityEngine;

public class DlgHorcruxMain : DlgPanel
{
	public enum FirstLevelTab
	{
		Horcrux = 0,
		GodHorcrux = 1,
		Count = 2
	}

	public enum TaskTab
	{
		Tab_Horcrux = 0,
		Tab_HorcruxLattice = 1,
		Tab_HorcruxCommonCultivate = 2,
		Tab_HorcruxCommonCultivate1 = 3,
		Tab_Count = 4
	}

	public DlgScrollView _firstLevelView;

	public DlgScrollView _secondLevelView;

	private const int indexLevelNum = 2;

	private int[] selectIndex = new int[2] { -1, -1 };

	private bool isFirstlevelTabChanged = true;

	private DlgPanel[] childs = new DlgPanel[10];

	public int curHorcIndex;

	public DlgButton HelpBtn;

	private UECounter redPointRefreshCounter = new UECounter();

	private const int redPointRefreshPeriod = 500;

	private List<DlgButton> tempBtns = new List<DlgButton>();

	private Dictionary<DlgButton, UERedPointMan.BtnState> mBtnDic = new Dictionary<DlgButton, UERedPointMan.BtnState>();

	public override void OnPostInit()
	{
		base.OnPostInit();
		curHorcIndex = 0;
		redPointRefreshCounter.period = 500u;
		redPointRefreshCounter.Reset();
		redPointRefreshCounter.pause = false;
		InitPanel();
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(() =>
			{
				UEGlobal.GetUIMan().OpenDialog<DlgHorcruxHelp>();
			});
		}
	}

	private void InitPanel()
	{
		InitEmpty();
		if (_firstLevelView != null)
		{
			_firstLevelView.Init(2, OnFirstLevelTabCellCreate, OnFirstLevelTabCellSelect);
			_firstLevelView.UpdateView(0);
		}
		UpdateUnlockState();
	}

	private void UpdateUnlockState()
	{
		UIUnlockMan instance = UIUnlockMan.GetInstance();
		if (instance != null)
		{
			instance.CheckLock(this);
		}
	}

	private void InitEmpty()
	{
		ReleaseChildPanel();
		ResetSelectState();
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
				dlgTabCell.Init(UEGlobal.GetString("HORCRUX_TAB_FIRSTLEVEL_1"));
				break;
			case 1:
				dlgTabCell.Init(UEGlobal.GetString("HORCRUX_TAB_FIRSTLEVEL_2"));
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
		curHorcIndex = 0;
		switch (index)
		{
		case 0:
			SetSelectIndex(0, 0);
			if (_secondLevelView != null)
			{
				_secondLevelView.Init(4, OnSecondLevelTabCellCreate, OnSecondLevelTabCellSelect);
				_secondLevelView.UpdateView(0);
			}
			break;
		case 1:
			SetSelectIndex(0, 1);
			if (_secondLevelView != null)
			{
				_secondLevelView.Init(4, OnSecondLevelTabCellCreate, OnSecondLevelTabCellSelect);
				_secondLevelView.UpdateView(0);
			}
			break;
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
			switch ((TaskTab)index)
			{
			case TaskTab.Tab_Horcrux:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab1"));
				break;
			case TaskTab.Tab_HorcruxLattice:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab2"));
				break;
			case TaskTab.Tab_HorcruxCommonCultivate:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab3"));
				break;
			case TaskTab.Tab_HorcruxCommonCultivate1:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab4"));
				break;
			}
		}
		else if (selectIndex[0] == 1)
		{
			switch ((TaskTab)index)
			{
			case TaskTab.Tab_Horcrux:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab1"));
				break;
			case TaskTab.Tab_HorcruxLattice:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab2"));
				break;
			case TaskTab.Tab_HorcruxCommonCultivate:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab3"));
				break;
			case TaskTab.Tab_HorcruxCommonCultivate1:
				dlgTabCell.Init(UEGlobal.GetString("Horcrux_Tab4"));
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
			switch ((TaskTab)index)
			{
			case TaskTab.Tab_Horcrux:
			{
				ReleaseChildPanel();
				SetSelectIndex(1, 0);
				DlgHorcrux dlgHorcrux = UEGlobal.GetUIMan().OpenDialog<DlgHorcrux>();
				if (dlgHorcrux != null)
				{
					dlgHorcrux.InitDisPlayDataAndPanel(HorcruxUIType.Horcrux);
					childs[index] = dlgHorcrux;
					dlgHorcrux.HorScrollView.SelectCell(curHorcIndex);
				}
				break;
			}
			case TaskTab.Tab_HorcruxLattice:
			{
				ReleaseChildPanel();
				SetSelectIndex(1, 1);
				DlgHorcruxLattice dlgHorcruxLattice = UEGlobal.GetUIMan().OpenDialog<DlgHorcruxLattice>();
				if (dlgHorcruxLattice != null)
				{
					dlgHorcruxLattice.InitDisPlayDataAndPanel(HorcruxUIType.Horcrux);
					childs[index] = dlgHorcruxLattice;
					dlgHorcruxLattice.HorScrollView.SelectCell(curHorcIndex);
				}
				break;
			}
			case TaskTab.Tab_HorcruxCommonCultivate:
			{
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate2 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 2);
				childs[index] = dlgCommonCultivate2;
				if (dlgCommonCultivate2 != null)
				{
					dlgCommonCultivate2.Init(UECommonCultivateDef.CultivateStorageType.HORCRUX);
				}
				break;
			}
			case TaskTab.Tab_HorcruxCommonCultivate1:
			{
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 3);
				childs[index] = dlgCommonCultivate;
				if (dlgCommonCultivate != null)
				{
					dlgCommonCultivate.Init(UECommonCultivateDef.CultivateStorageType.HORCRUX1);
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
			switch ((TaskTab)index)
			{
			case TaskTab.Tab_Horcrux:
			{
				ReleaseChildPanel();
				SetSelectIndex(1, 0);
				DlgHorcrux dlgHorcrux2 = UEGlobal.GetUIMan().OpenDialog<DlgHorcrux>();
				if (dlgHorcrux2 != null)
				{
					dlgHorcrux2.InitDisPlayDataAndPanel(HorcruxUIType.GodHorcrux);
					childs[index] = dlgHorcrux2;
					dlgHorcrux2.HorScrollView.SelectCell(curHorcIndex);
				}
				break;
			}
			case TaskTab.Tab_HorcruxLattice:
			{
				ReleaseChildPanel();
				SetSelectIndex(1, 1);
				DlgHorcruxLattice dlgHorcruxLattice2 = UEGlobal.GetUIMan().OpenDialog<DlgHorcruxLattice>();
				if (dlgHorcruxLattice2 != null)
				{
					dlgHorcruxLattice2.InitDisPlayDataAndPanel(HorcruxUIType.GodHorcrux);
					childs[index] = dlgHorcruxLattice2;
					dlgHorcruxLattice2.HorScrollView.SelectCell(curHorcIndex);
				}
				break;
			}
			case TaskTab.Tab_HorcruxCommonCultivate:
			{
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate4 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 2);
				childs[index] = dlgCommonCultivate4;
				if (dlgCommonCultivate4 != null)
				{
					dlgCommonCultivate4.Init(UECommonCultivateDef.CultivateStorageType.HORCRUX, 1);
				}
				break;
			}
			case TaskTab.Tab_HorcruxCommonCultivate1:
			{
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate3 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(1, 3);
				childs[index] = dlgCommonCultivate3;
				if (dlgCommonCultivate3 != null)
				{
					dlgCommonCultivate3.Init(UECommonCultivateDef.CultivateStorageType.HORCRUX1, 1);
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
		if (_firstLevelView != null)
		{
			_firstLevelView.SelectAndScrollToCell(FirstLevelIndex);
			if (_secondLevelView != null)
			{
				_secondLevelView.SelectAndScrollToCell(SecondLevelIndex);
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
			HorcruxUIType horcruxUIType = (HorcruxUIType)i;
			SetRedPointHorcruxBtns(horcruxUIType);
			SetRedPointDic(CanShowRedPointHorcrux(horcruxUIType), GetHorcruxRedPointType());
			SetRedPointHorcruxYellowBtns(horcruxUIType);
			SetRedPointDic(CanShowRedPointHorcruxYellow(horcruxUIType), GetHorcruxYellowRedPointType());
			SetRedPointHorcruxLatticeBtns(horcruxUIType);
			SetRedPointDic(CanShowRedPointHorcruxLattice(horcruxUIType), GetHorcruxLatticeRedPointType());
			SetRedPointHorcruxCommonCultivateBtns(horcruxUIType);
			SetRedPointDic(CanShowRedPointHorcruxCommonCultivate(horcruxUIType), GetHorcruxCommonCultivateRedPointType());
			SetRedPointHorcruxCommonCultivate1Btns(horcruxUIType);
			SetRedPointDic(CanShowRedPointHorcruxCommonCultivate1(horcruxUIType), GetHorcruxCommonCultivate1RedPointType());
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

	private bool CanShowRedPointHorcrux(HorcruxUIType type)
	{
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan != null)
		{
			for (int i = 0; i < hostHorcruxMan.UnlockHorList.Count; i++)
			{
				if (hostHorcruxMan.UnlockHorList[i] == null)
				{
					continue;
				}
				UIDataHorcrux horcruxUIData = hostHorcruxMan.GetHorcruxUIData(hostHorcruxMan.UnlockHorList[i].HorcruxId);
				if (type == HorcruxUIType.All)
				{
					if (hostHorcruxMan.UnlockHorList[i].CheckUpgrade() || hostHorcruxMan.UnlockHorList[i].CheckBreak())
					{
						return true;
					}
				}
				else if (horcruxUIData != null && horcruxUIData.displayType == (int)type && (hostHorcruxMan.UnlockHorList[i].CheckUpgrade() || hostHorcruxMan.UnlockHorList[i].CheckBreak()))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void SetRedPointHorcruxBtns(HorcruxUIType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
	}

	private DlgButton.RedPointType GetHorcruxRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointHorcruxYellow(HorcruxUIType type)
	{
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan == null)
		{
			return false;
		}
		List<UIDataHorcrux> lstHorcrux = UIDataUtil.GetLstHorcrux();
		if (lstHorcrux == null)
		{
			return false;
		}
		for (int i = 0; i < lstHorcrux.Count; i++)
		{
			if (lstHorcrux[i] == null)
			{
				continue;
			}
			bool flag = false;
			if (type == HorcruxUIType.All)
			{
				flag = true;
			}
			else if (lstHorcrux[i].displayType == (int)type)
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			UnlockHorInfo unlockHorInfoById = hostHorcruxMan.GetUnlockHorInfoById(lstHorcrux[i].tid);
			if (unlockHorInfoById != null)
			{
				continue;
			}
			List<UnLockCondition> unlockCondition = hostHorcruxMan.GetUnlockCondition(lstHorcrux[i].tid);
			bool flag2 = true;
			for (int j = 0; j < unlockCondition.Count; j++)
			{
				if (!unlockCondition[j].CanActive())
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				return true;
			}
		}
		return false;
	}

	private void SetRedPointHorcruxYellowBtns(HorcruxUIType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
	}

	private DlgButton.RedPointType GetHorcruxYellowRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}

	private bool CanShowRedPointHorcruxLattice(HorcruxUIType type)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			List<UIDataHorcrux> lstHorcrux = UIDataUtil.GetLstHorcrux();
			if (lstHorcrux != null)
			{
				for (int i = 0; i < lstHorcrux.Count; i++)
				{
					if (lstHorcrux[i] == null)
					{
						continue;
					}
					bool flag = false;
					if (type == HorcruxUIType.All)
					{
						flag = true;
					}
					else if (lstHorcrux[i].displayType == (int)type)
					{
						flag = true;
					}
					if (!flag)
					{
						continue;
					}
					for (int j = 0; j < 8; j++)
					{
						if (hostHorcruxLatticeMan.CanUnlockNode((int)lstHorcrux[i].tid, j) || hostHorcruxLatticeMan.CanUpgradeNode((int)lstHorcrux[i].tid, j))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointHorcruxLatticeBtns(HorcruxUIType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 1));
	}

	private DlgButton.RedPointType GetHorcruxLatticeRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointHorcruxCommonCultivate(HorcruxUIType type)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			List<UIDataHorcrux> lstHorcrux = UIDataUtil.GetLstHorcrux();
			if (lstHorcrux != null)
			{
				for (int i = 0; i < lstHorcrux.Count; i++)
				{
					if (lstHorcrux[i] == null)
					{
						continue;
					}
					if (type == HorcruxUIType.All)
					{
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.HORCRUX, lstHorcrux[i].tid))
						{
							return true;
						}
					}
					else if (lstHorcrux[i].displayType == (int)type && UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.HORCRUX, lstHorcrux[i].tid, lstHorcrux[i].displayType))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointHorcruxCommonCultivateBtns(HorcruxUIType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 2));
	}

	private DlgButton.RedPointType GetHorcruxCommonCultivateRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointHorcruxCommonCultivate1(HorcruxUIType type)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			List<UIDataHorcrux> lstHorcrux = UIDataUtil.GetLstHorcrux();
			if (lstHorcrux != null)
			{
				for (int i = 0; i < lstHorcrux.Count; i++)
				{
					if (lstHorcrux[i] == null)
					{
						continue;
					}
					if (type == HorcruxUIType.All)
					{
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.HORCRUX1, lstHorcrux[i].tid))
						{
							return true;
						}
					}
					else if (lstHorcrux[i].displayType == (int)type && UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.HORCRUX1, lstHorcrux[i].tid, lstHorcrux[i].displayType))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointHorcruxCommonCultivate1Btns(HorcruxUIType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 2));
	}

	private DlgButton.RedPointType GetHorcruxCommonCultivate1RedPointType()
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
