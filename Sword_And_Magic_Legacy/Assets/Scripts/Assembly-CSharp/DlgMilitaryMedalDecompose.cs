using System.Collections.Generic;

public class DlgMilitaryMedalDecompose : DlgPanel
{
	public enum SelectColor
	{
		Blue = 3,
		Purple = 4
	}

	public DlgScrollView MedalView;

	public UILabel PowerLabel;

	public DlgCheckBox BlueCheckBox;

	public DlgCheckBox PurpleCheckBox;

	public DlgButton DecomposeBtn;

	public int MedalMaxLimit = 150;

	private UEMilitaryTitleMan mMilitaryTitleMan;

	private List<MedalSelectInfo> mMedalList;

	private bool isBlueCheck;

	private bool isPurpleCheck;

	public override void OnInit()
	{
		base.OnInit();
		if (BlueCheckBox != null)
		{
			BlueCheckBox.SetOnCheckCallback(OnCheckBlueBox);
			BlueCheckBox.SetChecked(false, false);
		}
		if (PurpleCheckBox != null)
		{
			PurpleCheckBox.SetOnCheckCallback(OnCheckPurpleBox);
			PurpleCheckBox.SetChecked(false, false);
		}
		if (DecomposeBtn != null)
		{
			DecomposeBtn.SetOnClickCallback(OnClickDecomposeBtn);
		}
		mMilitaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (mMilitaryTitleMan != null)
		{
			isBlueCheck = false;
			isPurpleCheck = false;
			mMedalList = mMilitaryTitleMan.GetHostMedals(false, true);
			RefreshMedalInfos();
			RefreshMedalView();
		}
	}

	private void OnCheckBlueBox(bool isCheck)
	{
		isBlueCheck = isCheck;
		CheckByColor(SelectColor.Blue, isBlueCheck);
		RefreshMedalView();
	}

	private void OnCheckPurpleBox(bool isCheck)
	{
		isPurpleCheck = isCheck;
		CheckByColor(SelectColor.Purple, isPurpleCheck);
		RefreshMedalView();
	}

	private void OnClickDecomposeBtn()
	{
		List<MedalSelectInfo> checkList = GetCheckList();
		if (checkList != null)
		{
			if (CheckDecomposeOrangeMedal(checkList))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("MEDAL_CAN_NOT_DECOMPOSE"), string.Empty, DecomposeConfirm);
			}
			else
			{
				Decompose();
			}
		}
	}

	private bool CheckDecomposeOrangeMedal(List<MedalSelectInfo> list)
	{
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].medal.Quality >= 5 && list[i].medal.reinforceLv > 1)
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
		List<MedalSelectInfo> checkList = GetCheckList();
		ushort[] slotsInList = GetSlotsInList(checkList);
		if (slotsInList.Length > 0)
		{
			UEC2SCmd.MilitaryMedalDecompose(slotsInList);
		}
	}

	private ushort[] GetSlotsInList(List<MedalSelectInfo> list)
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

	private void RefreshMedalView()
	{
		if (mMedalList != null)
		{
			if (MedalView != null)
			{
				int cellCount = ((mMedalList.Count >= MedalMaxLimit) ? MedalMaxLimit : mMedalList.Count);
				MedalView.Init(cellCount, OnCreateMedalCell, OnSelectMedalCell);
				MedalView.UpdateView();
				MedalView.SetOnLongPressCallback(OnLongPressCell);
			}
			RefreshEmpowerNum();
		}
	}

	private void OnCreateMedalCell(DlgGridCell cell, int index)
	{
		DlgMedalItem cellComponent = cell.GetCellComponent<DlgMedalItem>(0);
		if (cellComponent != null)
		{
			cellComponent.Init(mMedalList[index].medal, mMedalList[index].stackNum);
			cellComponent.ShowSelectBg(mMedalList[index].isCheck);
		}
	}

	private void OnSelectMedalCell(DlgGridCell cell, int index)
	{
		bool flag = !mMedalList[index].isCheck;
		mMedalList[index].isCheck = flag;
		DlgMedalItem cellComponent = cell.GetCellComponent<DlgMedalItem>(0);
		if (cellComponent != null)
		{
			cellComponent.ShowSelectBg(flag);
		}
		RefreshEmpowerNum();
	}

	public void OnLongPressCell(DlgGridCell cell, int index)
	{
		if (index < mMedalList.Count && mMedalList[index].medal != null)
		{
			UIUtility.ShowIvtrItemHover(mMedalList[index].medal);
		}
	}

	private void RefreshMedalInfos()
	{
		if (mMedalList != null)
		{
			CheckByColor(SelectColor.Blue, isBlueCheck);
			CheckByColor(SelectColor.Purple, isPurpleCheck);
			CheckExperience();
		}
	}

	public void CheckByColor(SelectColor color, bool Check)
	{
		if (mMedalList == null)
		{
			return;
		}
		int num = ((mMedalList.Count >= MedalMaxLimit) ? MedalMaxLimit : mMedalList.Count);
		for (int i = 0; i < num; i++)
		{
			if (mMedalList[i].medal != null && mMedalList[i].medal.Quality == (int)color)
			{
				mMedalList[i].isCheck = Check;
			}
		}
	}

	private void CheckExperience()
	{
		if (mMedalList == null)
		{
			return;
		}
		int num = ((mMedalList.Count >= MedalMaxLimit) ? MedalMaxLimit : mMedalList.Count);
		for (int i = 0; i < num; i++)
		{
			if (mMedalList[i].medal != null && mMedalList[i].medal.isExperience)
			{
				mMedalList[i].isCheck = true;
			}
		}
	}

	private void RefreshEmpowerNum()
	{
		int empowerNum = GetEmpowerNum();
		if (PowerLabel != null)
		{
			PowerLabel.text = empowerNum.ToString();
		}
	}

	private int GetEmpowerNum()
	{
		int num = 0;
		List<MedalSelectInfo> checkList = GetCheckList();
		if (checkList != null)
		{
			for (int i = 0; i < checkList.Count; i++)
			{
				num += checkList[i].medal.GetCurrentDecomposeMeritorious() * checkList[i].stackNum;
			}
		}
		return num;
	}

	private List<MedalSelectInfo> GetCheckList()
	{
		List<MedalSelectInfo> list = new List<MedalSelectInfo>();
		if (mMedalList == null)
		{
			return list;
		}
		for (int i = 0; i < mMedalList.Count; i++)
		{
			if (mMedalList[i].isCheck)
			{
				list.Add(mMedalList[i]);
			}
		}
		return list;
	}

	public void DecomposeMedalRe()
	{
		Close();
	}
}
