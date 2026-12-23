using System.Collections.Generic;
using UnityEngine;

public class DlgMountSecondPage : DlgPanel
{
	private enum TabLevelEnum
	{
		FirstLevel = 0,
		SecondLevel = 1,
		Count = 2
	}

	public DlgScrollView _firstLevelView;

	public DlgScrollView _secondLevelView;

	public int _disPlayTabCount = 4;

	private const int indexLevelNum = 2;

	private int[] selectIndex = new int[2] { -1, -1 };

	private bool isFirstlevelTabChanged = true;

	private DlgPanel[] childs = new DlgPanel[10];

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
	}

	private void InitPanel()
	{
		InitEmpty();
		if (_firstLevelView != null)
		{
			int cellCount = ((6 < _disPlayTabCount || _disPlayTabCount < 0) ? 6 : _disPlayTabCount);
			_firstLevelView.Init(cellCount, OnFirstLevelTabCellCreate, OnFirstLevelTabCellSelect);
			_firstLevelView.UpdateView(0);
		}
		UpdateUnlockState();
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

	private void SetSelectIndex(TabLevelEnum Index, int IndexValue)
	{
		if (selectIndex == null)
		{
			return;
		}
		switch (Index)
		{
		case TabLevelEnum.FirstLevel:
			if (selectIndex[0] != IndexValue)
			{
				isFirstlevelTabChanged = true;
			}
			selectIndex[0] = IndexValue;
			break;
		case TabLevelEnum.SecondLevel:
			if (Index == TabLevelEnum.SecondLevel)
			{
				selectIndex[1] = IndexValue;
			}
			break;
		}
	}

	private void OnFirstLevelTabCellCreate(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (dlgTabCell != null)
		{
			if (6 > index && index >= 0)
			{
				string str = "MOUNT_TAB_FIRSTLEVEL_" + (index + 1);
				dlgTabCell.Init(UEGlobal.GetString(str));
			}
			else
			{
				dlgTabCell.Init(string.Empty);
			}
		}
	}

	private void OnFirstLevelTabCellSelect(DlgGridCell item, int index)
	{
		if (index == selectIndex[0])
		{
			return;
		}
		if (6 > index && index >= 0)
		{
			SetSelectIndex(TabLevelEnum.FirstLevel, index);
			if (_secondLevelView != null)
			{
				_secondLevelView.Init(6, OnSecondLevelTabCellCreate, OnSecondLevelTabCellSelect);
				_secondLevelView.UpdateView(0);
			}
		}
		else
		{
			InitPanel();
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

	private void OnSecondLevelTabCellCreate(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (dlgTabCell != null)
		{
			if (6 > selectIndex[0] && selectIndex[0] >= 0)
			{
				string str = "MOUNT_TAB" + (index + 1);
				dlgTabCell.Init(UEGlobal.GetString(str));
			}
			else
			{
				InitEmpty();
			}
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
		if (6 > selectIndex[0] && selectIndex[0] >= 0)
		{
			switch ((MountType)index)
			{
			case MountType.MOUNT:
			{
				ReleaseChildPanel();
				SetSelectIndex(TabLevelEnum.SecondLevel, 0);
				DlgMount dlgMount2 = UEGlobal.GetUIMan().OpenDialog<DlgMount>();
				childs[index] = dlgMount2;
				if (dlgMount2 != null)
				{
					dlgMount2.InitDisPlayDataAndPanel((MountDisPlayType)selectIndex[0]);
				}
				break;
			}
			case MountType.MOUNTCREST:
				if (UEGlobal.GetMountSealMan() != null && UEGlobal.GetMountSealMan().GetFirstCanEquipMountId() > 0)
				{
					ReleaseChildPanel();
					SetSelectIndex(TabLevelEnum.SecondLevel, 1);
					DlgMountSeal dlgMountSeal = UEGlobal.GetUIMan().OpenDialog<DlgMountSeal>();
					childs[index] = dlgMountSeal;
					if (dlgMountSeal != null)
					{
						dlgMountSeal.InitDisPlayDataAndPanel((MountDisPlayType)selectIndex[0]);
					}
					break;
				}
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_SEAL_CAN_NOT_OPEN"));
				if (_secondLevelView != null)
				{
					ReleaseChildPanel();
					SetSelectIndex(TabLevelEnum.SecondLevel, 0);
					DlgMount dlgMount3 = UEGlobal.GetUIMan().OpenDialog<DlgMount>();
					childs[0] = dlgMount3;
					if (dlgMount3 != null)
					{
						dlgMount3.InitDisPlayDataAndPanel((MountDisPlayType)selectIndex[0]);
					}
					_secondLevelView.SelectAndScrollToCell(0, false, false);
				}
				break;
			case MountType.MOUNTSLOT:
				if (UEGlobal.GetMountSealMan() != null && UEGlobal.GetMountSealMan().GetFirstCanEquipMountId() > 0)
				{
					ReleaseChildPanel();
					SetSelectIndex(TabLevelEnum.SecondLevel, 2);
					DlgMountSealUpgrade dlgMountSealUpgrade = UEGlobal.GetUIMan().OpenDialog<DlgMountSealUpgrade>();
					childs[index] = dlgMountSealUpgrade;
					if (dlgMountSealUpgrade != null)
					{
						dlgMountSealUpgrade.InitDisPlayDataAndPanel((MountDisPlayType)selectIndex[0]);
					}
					break;
				}
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_SLOT_CAN_NOT_OPEN"));
				if (_secondLevelView != null)
				{
					ReleaseChildPanel();
					SetSelectIndex(TabLevelEnum.SecondLevel, 0);
					DlgMount dlgMount = UEGlobal.GetUIMan().OpenDialog<DlgMount>();
					childs[0] = dlgMount;
					if (dlgMount != null)
					{
						dlgMount.InitDisPlayDataAndPanel((MountDisPlayType)selectIndex[0]);
					}
					_secondLevelView.SelectAndScrollToCell(0, false, false);
				}
				break;
			case MountType.MOUNTCOMMONCULTIVATE:
			{
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate3 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(TabLevelEnum.SecondLevel, 3);
				childs[index] = dlgCommonCultivate3;
				if (dlgCommonCultivate3 != null)
				{
					dlgCommonCultivate3.Init(UECommonCultivateDef.CultivateStorageType.MOUNT, selectIndex[0]);
				}
				break;
			}
			case MountType.MOUNTCOMMONCULTIVATE1:
			{
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate2 = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(TabLevelEnum.SecondLevel, 4);
				childs[index] = dlgCommonCultivate2;
				if (dlgCommonCultivate2 != null)
				{
					dlgCommonCultivate2.Init(UECommonCultivateDef.CultivateStorageType.MOUNT1, selectIndex[0]);
				}
				break;
			}
			case MountType.MOUNTCOMMONCULTIVATE2:
			{
				ReleaseChildPanel();
				DlgCommonCultivate dlgCommonCultivate = UEGlobal.GetUIMan().OpenDialog<DlgCommonCultivate>();
				SetSelectIndex(TabLevelEnum.SecondLevel, 5);
				childs[index] = dlgCommonCultivate;
				if (dlgCommonCultivate != null)
				{
					dlgCommonCultivate.Init(UECommonCultivateDef.CultivateStorageType.MOUNT2, selectIndex[0]);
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

	public void SelectPanelOnlySecondLevel(int SecondLevelIndex)
	{
		if (_firstLevelView != null && _secondLevelView != null && SecondLevelIndex >= 0)
		{
			if (selectIndex[0] >= 0 && selectIndex[0] < 6)
			{
				_secondLevelView.SelectAndScrollToCell(SecondLevelIndex);
				return;
			}
			InitPanel();
			_secondLevelView.SelectAndScrollToCell(SecondLevelIndex);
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
		for (int num = 6; i < num; i++)
		{
			MountDisPlayType mountDisPlayType = (MountDisPlayType)i;
			SetRedPointMountBtns(mountDisPlayType);
			SetRedPointDic(CanShowRedPointMount(mountDisPlayType), GetMountRedPointType());
			SetRedPointFreeMountLotteryBtns(mountDisPlayType);
			SetRedPointDic(CanShowRedPointFreeMountLottery(mountDisPlayType), GetFreeMountLotteryRedPointType());
			SetRedPointMountEquipBtns(mountDisPlayType);
			SetRedPointDic(CanShowRedPoinMountEquip(mountDisPlayType), GetMountEquipRedPointType());
			SetRedPointMountEquipUpgradeBtns(mountDisPlayType);
			SetRedPointDic(CanShowRedPointMountEquipUpgrade(mountDisPlayType), GetMountEquipUpgradeRedPointType());
			SetRedPointMountUpgradeBtns(mountDisPlayType);
			SetRedPointDic(CanShowRedPointMountUpgrade(mountDisPlayType), GetMountUpgradeRedPointType());
			SetRedPointMountCommonCultivateBtns(mountDisPlayType);
			SetRedPointDic(CanShowRedPointMountCommonCultivate(mountDisPlayType), GetMountCommonCultivateRedPointType());
			SetRedPointMountCommonCultivate1Btns(mountDisPlayType);
			SetRedPointDic(CanShowRedPointMountCommonCultivate1(mountDisPlayType), GetMountCommonCultivate1RedPointType());
			SetRedPointMountCommonCultivate2Btns(mountDisPlayType);
			SetRedPointDic(CanShowRedPointMountCommonCultivate2(mountDisPlayType), GetMountCommonCultivate2RedPointType());
		}
		ShowRedPoint();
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

	private bool CanShowRedPointMount(MountDisPlayType type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].mount_limit))
			{
				return false;
			}
			UEHostMount hostMount = UEGlobal.GetHostUser().HostMount;
			List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
			if (lstMount != null)
			{
				for (int i = 0; i < lstMount.Count; i++)
				{
					if (lstMount[i] == null)
					{
						continue;
					}
					int tid = (int)lstMount[i].tid;
					if (type == MountDisPlayType.All)
					{
						if (hostMount.CanMountBeTimeActive(tid) || hostMount.CanMountUnlock(tid))
						{
							return true;
						}
					}
					else if (lstMount[i].disPlayType == (int)type && (hostMount.CanMountBeTimeActive(tid) || hostMount.CanMountUnlock(tid)))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointMountBtns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
	}

	private DlgButton.RedPointType GetMountRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}

	private bool CanShowRedPointFreeMountLottery(MountDisPlayType type)
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null && specialIDConfig.mount_equip_unlock_level <= UEGlobal.GetHostPlayerLevel() && UEGlobal.GetMountSealMan() != null && UEGlobal.GetMountSealMan().GetFirstCanEquipMountId(type) >= 0 && UEGlobal.GetLottery() != null)
		{
			return UEGlobal.GetLottery().CanFreeLotteryMount();
		}
		return false;
	}

	private void SetRedPointFreeMountLotteryBtns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 1));
	}

	private DlgButton.RedPointType GetFreeMountLotteryRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}

	private bool CanShowRedPoinMountEquip(MountDisPlayType type)
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			return hostMount.isAnyMountHaveEmptySlot(type);
		}
		return true;
	}

	private void SetRedPointMountEquipBtns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 1));
	}

	private DlgButton.RedPointType GetMountEquipRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointMountEquipUpgrade(MountDisPlayType type)
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			return hostMount.isAnyMountEquipCanUpgrade(type);
		}
		return true;
	}

	private void SetRedPointMountEquipUpgradeBtns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 1));
	}

	private DlgButton.RedPointType GetMountEquipUpgradeRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointMountUpgrade(MountDisPlayType type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].mount_limit))
			{
				return false;
			}
			UEHostMount hostMount = UEGlobal.GetHostUser().HostMount;
			List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
			if (lstMount != null)
			{
				for (int i = 0; i < lstMount.Count; i++)
				{
					if (lstMount[i] == null)
					{
						continue;
					}
					if (type == MountDisPlayType.All)
					{
						int tid = (int)lstMount[i].tid;
						if (hostMount.CanMountBeUpgraded(tid))
						{
							return true;
						}
					}
					else if (lstMount[i].disPlayType == (int)type)
					{
						int tid2 = (int)lstMount[i].tid;
						if (hostMount.CanMountBeUpgraded(tid2))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointMountUpgradeBtns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 0));
	}

	private DlgButton.RedPointType GetMountUpgradeRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointMountCommonCultivate(MountDisPlayType type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].mount_limit))
			{
				return false;
			}
			List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
			if (lstMount != null)
			{
				for (int i = 0; i < lstMount.Count; i++)
				{
					if (lstMount[i] == null)
					{
						continue;
					}
					if (type == MountDisPlayType.All)
					{
						uint tid = lstMount[i].tid;
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.MOUNT, tid))
						{
							return true;
						}
					}
					else if (lstMount[i].disPlayType == (int)type)
					{
						uint tid2 = lstMount[i].tid;
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.MOUNT, tid2, lstMount[i].disPlayType))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointMountCommonCultivateBtns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 3));
	}

	private DlgButton.RedPointType GetMountCommonCultivateRedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointMountCommonCultivate1(MountDisPlayType type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].mount_limit))
			{
				return false;
			}
			List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
			if (lstMount != null)
			{
				for (int i = 0; i < lstMount.Count; i++)
				{
					if (lstMount[i] == null)
					{
						continue;
					}
					if (type == MountDisPlayType.All)
					{
						uint tid = lstMount[i].tid;
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.MOUNT1, tid))
						{
							return true;
						}
					}
					else if (lstMount[i].disPlayType == (int)type)
					{
						uint tid2 = lstMount[i].tid;
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.MOUNT1, tid2, lstMount[i].disPlayType))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointMountCommonCultivate1Btns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 4));
	}

	private DlgButton.RedPointType GetMountCommonCultivate1RedPointType()
	{
		return DlgButton.RedPointType.Red;
	}

	private bool CanShowRedPointMountCommonCultivate2(MountDisPlayType type)
	{
		if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostUser() != null)
		{
			List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].mount_limit))
			{
				return false;
			}
			List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
			if (lstMount != null)
			{
				for (int i = 0; i < lstMount.Count; i++)
				{
					if (lstMount[i] == null)
					{
						continue;
					}
					if (type == MountDisPlayType.All)
					{
						uint tid = lstMount[i].tid;
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.MOUNT2, tid))
						{
							return true;
						}
					}
					else if (lstMount[i].disPlayType == (int)type)
					{
						uint tid2 = lstMount[i].tid;
						if (UECommonCultivateUtil.GetCultivateInfoCanShowRed(UECommonCultivateDef.CultivateStorageType.MOUNT2, tid2, lstMount[i].disPlayType))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void SetRedPointMountCommonCultivate2Btns(MountDisPlayType type)
	{
		tempBtns.Clear();
		tempBtns.Add(GetFirstLevelTabByIndex((int)type));
		tempBtns.Add(GetSecondLevelTabByIndex((int)type, 5));
	}

	private DlgButton.RedPointType GetMountCommonCultivate2RedPointType()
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
			if (num >= 0 && num < 6 && num2 >= 0)
			{
				SelectPanel(num, num2);
			}
		}
	}
}
