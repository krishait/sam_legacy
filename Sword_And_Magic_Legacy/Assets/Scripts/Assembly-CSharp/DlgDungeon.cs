using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgDungeon : DlgPanel
{
	public enum BUTTON_TYPE_FOR_HELPHINT
	{
		INVALID = 0,
		SINGLE = 1,
		MULTI = 2,
		SWEEP = 3,
		NORMAL = 4,
		HARD = 5,
		HELL = 6,
		INFERNO = 7
	}

	public DlgFoldingScrollView _scrollView;

	public DlgScrollView _scrollViewTab;

	public UILabel _vitalLabel;

	public DlgButton VitalBtn;

	public DlgButton HelpBtn;

	public DlgButton ScrolBtn;

	public float scrolSpeed = 0.2f;

	public float scrolHidehideLimit = 0.98f;

	private List<List<UIDataDungeon>> mLstsDungeon;

	private int mShowTabIndex;

	private string[] tabNames;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetDungeon() == null)
		{
			return;
		}
		mLstsDungeon = UEGlobal.GetDungeon().LstsDungeon;
		tabNames = new string[mLstsDungeon.Count];
		for (int i = 0; i < tabNames.Length; i++)
		{
			tabNames[i] = UEGlobal.GetUIDataMan().GetExcel(UIDataType.Dungeon).GetSheetName(i);
		}
		if (UEGlobal.GetConfig() != null)
		{
			mShowTabIndex = UEGlobal.GetConfig().GetDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGDUNGEON);
		}
		if (tabNames != null && tabNames.Length > 0)
		{
			_scrollViewTab.Init(tabNames.Length, OnCreateTabCell, OnSelectTabCell);
			_scrollViewTab.UpdateView(mShowTabIndex);
			if (_vitalLabel != null && UEGlobal.GetHostTreasure() != null)
			{
				_vitalLabel.text = UEGlobal.GetHostTreasure().GetVitalStr();
			}
			if (VitalBtn != null)
			{
				VitalBtn.SetOnClickCallback(OnVitalHandler);
			}
			if (HelpBtn != null)
			{
				HelpBtn.SetOnClickCallback(HelpBtnHandler);
			}
			if (ScrolBtn != null)
			{
				ScrolBtn.Show(true);
				ScrolBtn.SetKeepPressTickCallback(OnKeepPressScrolBtnCallBack);
			}
		}
	}

	private int GetDefaultIndex()
	{
		int num = 0;
		if (_scrollViewTab != null && mLstsDungeon != null)
		{
			List<UIDataDungeon> list = mLstsDungeon[_scrollViewTab.CurSelectlIndex];
			num = list.Count;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].level_req > UEGlobal.GetHostPlayerLevel())
				{
					num = ((i > 0) ? (i - 1) : 0);
					break;
				}
			}
		}
		if (num > 0)
		{
			num--;
		}
		return num;
	}

	public override void OnShow()
	{
		base.OnShow();
		CheckRegisterFlag();
		List<DlgGridCell> cellList = _scrollView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgDungeonCell dlgDungeonCell = cellList[i] as DlgDungeonCell;
			if (dlgDungeonCell != null)
			{
				dlgDungeonCell.RefreshTeamRegisterInfo();
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (_vitalLabel != null && UEGlobal.GetHostTreasure() != null)
		{
			_vitalLabel.text = UEGlobal.GetHostTreasure().GetVitalStr();
		}
		if (_scrollViewTab != null && ScrolBtn != null)
		{
			if (_scrollViewTab.GetProgress() >= scrolHidehideLimit)
			{
				ScrolBtn.Show(false);
			}
			else
			{
				ScrolBtn.Show(true);
			}
		}
	}

	public void FocusOn(int tabIndex, uint instanceTID)
	{
		_scrollViewTab.SelectCell(tabIndex);
		for (int i = 0; i < mLstsDungeon[_scrollViewTab.CurSelectlIndex].Count; i++)
		{
			UIDataDungeon uIDataDungeon = mLstsDungeon[_scrollViewTab.CurSelectlIndex][i];
			if (uIDataDungeon != null && uIDataDungeon.id == (int)instanceTID)
			{
				_scrollView.SelectCell(i);
				break;
			}
		}
	}

	public void OnCreateTabCell(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (dlgTabCell != null && dlgTabCell._name != null && tabNames != null && tabNames.Length > index && index >= 0)
		{
			dlgTabCell._name.text = tabNames[index];
		}
	}

	public void OnSelectTabCell(DlgGridCell item, int index)
	{
		_scrollView.Init(mLstsDungeon[_scrollViewTab.CurSelectlIndex].Count, OnCreateScrollCell);
		_scrollView.UpdateView();
		_scrollView.ScrollToCell(GetDefaultIndex());
		mShowTabIndex = index;
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgDungeonCell component = item.GetComponent<DlgDungeonCell>();
		if (component != null)
		{
			component.Init(index, mLstsDungeon[_scrollViewTab.CurSelectlIndex][index]);
		}
	}

	public void CheckRegisterFlag()
	{
		List<DlgGridCell> cellList = _scrollViewTab.GetCellList();
		bool flag = false;
		for (int i = 0; i < cellList.Count; i++)
		{
			Transform cellComponent = cellList[i].GetCellComponent<Transform>(0);
			if (cellComponent == null)
			{
				continue;
			}
			flag = false;
			for (int j = 0; j < mLstsDungeon[i].Count; j++)
			{
				UIDataDungeon uIDataDungeon = mLstsDungeon[i][j];
				if (uIDataDungeon != null && UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().IsRegisteDungeon(uIDataDungeon.mp_id, UETeamPlatformBaseMan.ClientPlatformType.TEAM_INSTANCE))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				cellComponent.gameObject.SetActive(true);
			}
			else
			{
				cellComponent.gameObject.SetActive(false);
			}
		}
	}

	public DlgDungeonCell GetCurrentSelectCell()
	{
		DlgDungeonCell result = null;
		DlgGridCell cell = _scrollView.GetCell(_scrollView.CurSelectlIndex);
		if (cell != null)
		{
			result = cell.GetComponent<DlgDungeonCell>();
		}
		return result;
	}

	public DlgDungeonCell GetDungeonCell(uint mapId)
	{
		if (_scrollViewTab != null && mLstsDungeon != null && _scrollView != null && _scrollViewTab.CurSelectlIndex < mLstsDungeon.Count)
		{
			List<UIDataDungeon> list = mLstsDungeon[_scrollViewTab.CurSelectlIndex];
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].mp_id == mapId || list[i].sp_id == mapId)
				{
					DlgGridCell cell = _scrollView.GetCell(i);
					if (cell != null)
					{
						return cell.GetComponent<DlgDungeonCell>();
					}
					return null;
				}
			}
		}
		return null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		string[] array = str.Split('#');
		if (array.Length <= 0 || string.IsNullOrEmpty(array[0]))
		{
			return;
		}
		int result;
		if (int.TryParse(array[0], out result) && _scrollViewTab != null)
		{
			_scrollViewTab.SelectAndScrollToCell(result);
		}
		uint result2;
		if (array.Length > 1 && !string.IsNullOrEmpty(array[1]) && uint.TryParse(array[1], out result2) && result2 != 0)
		{
			SelectDungeonCell(result2);
		}
		if (array.Length <= 2 || string.IsNullOrEmpty(array[2]))
		{
			return;
		}
		int result3 = 0;
		if (int.TryParse(array[2], out result3) && result3 == 1)
		{
			DlgDungeonCell dlgDungeonCell = _scrollView.GetSelectedCell() as DlgDungeonCell;
			if (dlgDungeonCell != null)
			{
				dlgDungeonCell.ShowOperateFlag();
			}
		}
	}

	public void ScrollToDungeonCell(uint instanceID)
	{
		int cellIndex = GetCellIndex(instanceID);
		if (cellIndex >= 0 && _scrollView != null)
		{
			_scrollView.ScrollToCell(cellIndex);
		}
	}

	public void SelectDungeonCell(uint instanceID)
	{
		int cellIndex = GetCellIndex(instanceID);
		if (cellIndex >= 0 && _scrollView != null)
		{
			_scrollView.SelectCell(cellIndex);
		}
	}

	private int GetCellIndex(uint instanceID)
	{
		for (int i = 0; i < mLstsDungeon.Count; i++)
		{
			if (mLstsDungeon[i] == null)
			{
				continue;
			}
			for (int j = 0; j < mLstsDungeon[i].Count; j++)
			{
				if (mLstsDungeon[i][j] != null && (mLstsDungeon[i][j].sp_id == instanceID || mLstsDungeon[i][j].mp_id == instanceID))
				{
					if (_scrollViewTab != null)
					{
						_scrollViewTab.SelectCell(i);
					}
					if (_scrollView != null)
					{
						return j;
					}
				}
			}
		}
		return -1;
	}

	public override DlgCellBase GetCellByID(uint instanceID)
	{
		int cellIndex = GetCellIndex(instanceID);
		if (cellIndex >= 0 && _scrollView != null)
		{
			_scrollView.GetCell(cellIndex);
		}
		return null;
	}

	private void OnVitalHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgDungeonHelp>();
	}

	public Transform GetDungeonButton(uint dungeon, int Buttontype)
	{
		DlgDungeonCell dungeonCell = GetDungeonCell(dungeon);
		if (dungeonCell == null)
		{
			UELogMan.LogError("helphint error: dungeon:" + dungeon + "Buttontype:" + Buttontype);
			return null;
		}
		switch (Buttontype)
		{
		case 4:
			if (_scrollViewTab.GetCell(0) != null)
			{
				return _scrollViewTab.GetCell(0).transform;
			}
			break;
		case 5:
			if (_scrollViewTab.GetCell(1) != null)
			{
				return _scrollViewTab.GetCell(1).transform;
			}
			break;
		case 6:
			if (_scrollViewTab.GetCell(2) != null)
			{
				return _scrollViewTab.GetCell(2).transform;
			}
			break;
		case 7:
			if (_scrollViewTab.GetCell(3) != null)
			{
				return _scrollViewTab.GetCell(3).transform;
			}
			break;
		case 1:
			if (dungeonCell != null)
			{
				if (dungeonCell.NormalEnterBtn != null && dungeonCell.NormalEnterBtn.IsShow())
				{
					return dungeonCell.NormalEnterBtn.transform;
				}
				if (dungeonCell.HellEnterBtn != null && dungeonCell.HellEnterBtn.IsShow())
				{
					return dungeonCell.HellEnterBtn.transform;
				}
			}
			break;
		case 2:
			if (dungeonCell != null)
			{
				if (dungeonCell.NormalTeamEnterBtn != null && dungeonCell.NormalTeamEnterBtn.IsShow())
				{
					return dungeonCell.NormalTeamEnterBtn.transform;
				}
				if (dungeonCell.HellTeamEnterBtn != null && dungeonCell.HellTeamEnterBtn.IsShow())
				{
					return dungeonCell.HellTeamEnterBtn.transform;
				}
			}
			break;
		case 3:
			if (dungeonCell != null && dungeonCell.NormalWipeoutBtn != null && dungeonCell.NormalWipeoutBtn.IsShow())
			{
				return dungeonCell.NormalWipeoutBtn.transform;
			}
			break;
		}
		UELogMan.LogError("helphint error: dungeon:" + dungeon + "Buttontype:" + Buttontype);
		return null;
	}

	private void OnKeepPressScrolBtnCallBack()
	{
		if (_scrollViewTab != null && scrolSpeed >= 0f)
		{
			_scrollViewTab.ScrollByDelta(0f - scrolSpeed);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (UEGlobal.GetConfig() != null)
		{
			UEGlobal.GetConfig().SaveDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGDUNGEON, mShowTabIndex);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mLstsDungeon = null;
	}
}
