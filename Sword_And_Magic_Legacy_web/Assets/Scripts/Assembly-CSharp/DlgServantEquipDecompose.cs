using System.Collections.Generic;

public class DlgServantEquipDecompose : DlgPanel
{
	public enum SelectColor
	{
		Purple = 4,
		ORANGE = 5,
		RED = 6,
		PINK = 7
	}

	public DlgScrollView EquipView;

	public DlgScrollView PieceView;

	public DlgCheckBox PurpleCheckBox;

	public DlgCheckBox OrangeCheckBox;

	public DlgCheckBox RedCheckBox;

	public DlgCheckBox PinkCheckBox;

	public DlgButton DecomposeBtn;

	public int EquipMaxLimit = 150;

	private UEHostServant mHostServant;

	private List<UEHostServant.ServantEquipSelectInfo> mEquipList;

	private bool isOrangeCheck;

	private bool isPurpleCheck;

	private bool isRedCheck;

	private bool isPinkCheck;

	private Dictionary<uint, int> mPieceItemDic = new Dictionary<uint, int>();

	private List<uint> mPieceItemLst = new List<uint>();

	public override void OnInit()
	{
		base.OnInit();
		if (PurpleCheckBox != null)
		{
			PurpleCheckBox.SetOnCheckCallback(OnCheckPurpleBox);
			PurpleCheckBox.SetChecked(false, false);
		}
		if (OrangeCheckBox != null)
		{
			OrangeCheckBox.SetOnCheckCallback(OnCheckOrangeBox);
			OrangeCheckBox.SetChecked(false, false);
		}
		if (RedCheckBox != null)
		{
			RedCheckBox.SetOnCheckCallback(OnCheckRedBox);
			RedCheckBox.SetChecked(false, false);
		}
		if (PinkCheckBox != null)
		{
			PinkCheckBox.SetOnCheckCallback(OnCheckPinkBox);
			PinkCheckBox.SetChecked(false, false);
		}
		if (DecomposeBtn != null)
		{
			DecomposeBtn.SetOnClickCallback(OnClickDecomposeBtn);
		}
		mHostServant = UEGlobal.GetHostServant();
		if (mHostServant != null)
		{
			isOrangeCheck = false;
			isPurpleCheck = false;
			isRedCheck = false;
			isPinkCheck = false;
			mEquipList = mHostServant.GetHostServantEquip(true);
			RefreshEquipInfos();
			RefreshEquipView();
		}
	}

	private void OnCheckPurpleBox(bool isCheck)
	{
		isPurpleCheck = isCheck;
		CheckByColor(SelectColor.Purple, isPurpleCheck);
		RefreshEquipView();
	}

	private void OnCheckOrangeBox(bool isCheck)
	{
		isOrangeCheck = isCheck;
		CheckByColor(SelectColor.ORANGE, isOrangeCheck);
		RefreshEquipView();
	}

	private void OnCheckRedBox(bool isCheck)
	{
		isRedCheck = isCheck;
		CheckByColor(SelectColor.RED, isRedCheck);
		RefreshEquipView();
	}

	private void OnCheckPinkBox(bool isCheck)
	{
		isPinkCheck = isCheck;
		CheckByColor(SelectColor.PINK, isPinkCheck);
		RefreshEquipView();
	}

	private void OnClickDecomposeBtn()
	{
		List<UEHostServant.ServantEquipSelectInfo> checkList = GetCheckList();
		if (checkList != null)
		{
			if (CheckDecomposeRedEquip(checkList))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("SERVANT_EQUIP_CAN_NOT_DECOMPOSE"), string.Empty, DecomposeConfirm);
			}
			else
			{
				Decompose();
			}
		}
	}

	private bool CheckDecomposeRedEquip(List<UEHostServant.ServantEquipSelectInfo> list)
	{
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].ServantEquip.Quality >= 6 && list[i].ServantEquip.ReinforceLv > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void DecomposeConfirm(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			Decompose();
		}
	}

	private void Decompose()
	{
		List<UEHostServant.ServantEquipSelectInfo> checkList = GetCheckList();
		ushort[] slotsInList = GetSlotsInList(checkList);
		if (slotsInList.Length > 0)
		{
			UEC2SCmd.ServantEquipDecompose(slotsInList.Length, slotsInList);
		}
	}

	private ushort[] GetSlotsInList(List<UEHostServant.ServantEquipSelectInfo> list)
	{
		List<ushort> list2 = new List<ushort>();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add((ushort)list[i].Index);
			}
		}
		return list2.ToArray();
	}

	private void RefreshEquipView()
	{
		if (mEquipList != null)
		{
			if (EquipView != null)
			{
				int cellCount = ((mEquipList.Count >= EquipMaxLimit) ? EquipMaxLimit : mEquipList.Count);
				EquipView.Init(cellCount, OnCreateEquipCell, OnSelectEquipCell);
				EquipView.UpdateView();
				EquipView.SetOnLongPressCallback(OnLongPressCell);
			}
			RefreshEquipPieceNum();
		}
	}

	private void OnCreateEquipCell(DlgGridCell cell, int index)
	{
		DlgServantBagCell dlgServantBagCell = cell as DlgServantBagCell;
		if (dlgServantBagCell != null)
		{
			dlgServantBagCell.SetItem(mEquipList[index]);
			dlgServantBagCell.ShowSelectBg(mEquipList[index].isCheck);
		}
	}

	private void OnSelectEquipCell(DlgGridCell cell, int index)
	{
		bool flag = !mEquipList[index].isCheck;
		mEquipList[index].isCheck = flag;
		DlgServantBagCell dlgServantBagCell = cell as DlgServantBagCell;
		if (dlgServantBagCell != null)
		{
			dlgServantBagCell.ShowSelectBg(flag);
		}
		RefreshEquipPieceNum();
	}

	public void OnLongPressCell(DlgGridCell cell, int index)
	{
		if (index < mEquipList.Count && mEquipList[index].ServantEquip != null)
		{
			UIUtility.ShowIvtrItemHover(mEquipList[index].ServantEquip);
		}
	}

	private void RefreshEquipInfos()
	{
		if (mEquipList != null)
		{
			CheckByColor(SelectColor.Purple, isPurpleCheck);
			CheckByColor(SelectColor.ORANGE, isOrangeCheck);
			CheckByColor(SelectColor.RED, isRedCheck);
			CheckByColor(SelectColor.PINK, isPinkCheck);
			CheckPiece();
		}
	}

	public void CheckByColor(SelectColor color, bool Check)
	{
		if (mEquipList == null)
		{
			return;
		}
		int num = ((mEquipList.Count >= EquipMaxLimit) ? EquipMaxLimit : mEquipList.Count);
		for (int i = 0; i < num; i++)
		{
			if (mEquipList[i].ServantEquip != null && mEquipList[i].ServantEquip.Quality == (int)color)
			{
				mEquipList[i].isCheck = Check;
			}
		}
	}

	private void CheckPiece()
	{
		if (mEquipList == null)
		{
			return;
		}
		int num = ((mEquipList.Count >= EquipMaxLimit) ? EquipMaxLimit : mEquipList.Count);
		for (int i = 0; i < num; i++)
		{
			if (mEquipList[i].ServantEquip != null && mEquipList[i].ServantEquip.IsPiece)
			{
				mEquipList[i].isCheck = true;
			}
		}
	}

	private void RefreshEquipPieceNum()
	{
		RefreshEquipPieceItem();
		if (PieceView != null)
		{
			PieceView.Init(mPieceItemLst.Count, OnPieceCellCreate, OnPieceCellSelect);
			PieceView.UpdateView();
		}
	}

	private void OnPieceCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null)
		{
			uint num = mPieceItemLst[index];
			int count = (mPieceItemDic.ContainsKey(num) ? mPieceItemDic[num] : 0);
			cellComponent.SetItem(UEDataUtil.GetIvrtInfo(num), count);
		}
	}

	private void OnPieceCellSelect(DlgGridCell cell, int index)
	{
		UIUtility.ShowIvtrItemHover(mPieceItemLst[index]);
	}

	private void RefreshEquipPieceItem()
	{
		mPieceItemDic.Clear();
		mPieceItemLst.Clear();
		List<UEHostServant.ServantEquipSelectInfo> checkList = GetCheckList();
		if (checkList == null)
		{
			return;
		}
		uint itemId = 0u;
		int num = 0;
		for (int i = 0; i < checkList.Count; i++)
		{
			checkList[i].ServantEquip.GetCurrentDecomposePieces(ref itemId, ref num);
			if (itemId != 0 && num > 0)
			{
				if (mPieceItemDic.ContainsKey(itemId))
				{
					mPieceItemDic[itemId] += num;
					continue;
				}
				mPieceItemDic[itemId] = num;
				mPieceItemLst.Add(itemId);
			}
		}
		mPieceItemLst.Sort();
	}

	private List<UEHostServant.ServantEquipSelectInfo> GetCheckList()
	{
		List<UEHostServant.ServantEquipSelectInfo> list = new List<UEHostServant.ServantEquipSelectInfo>();
		if (mEquipList == null)
		{
			return list;
		}
		for (int i = 0; i < mEquipList.Count; i++)
		{
			if (mEquipList[i] != null && mEquipList[i].isCheck)
			{
				list.Add(mEquipList[i]);
			}
		}
		return list;
	}

	public void DecomposeRe()
	{
		Close();
	}
}
