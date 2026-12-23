using System.Collections.Generic;

public class DlgRanksMainCell : DlgFoldingScrollCell
{
	public DlgGridView SubScrollView;

	public UILabel NameLabel;

	private List<UIDataRank> mDataList = new List<UIDataRank>();

	private int mPreSelectedIndex = -1;

	private int mParentIndex = -1;

	private int mFirstCreate;

	public void Init(int index, UIDataRank data, List<UIDataRank> subDataList)
	{
		mDataList = subDataList;
		if (NameLabel != null)
		{
			NameLabel.text = data.name;
		}
	}

	public void CreateCell(int index)
	{
		mParentIndex = index;
		if (SubScrollView != null)
		{
			if (mDataList == null)
			{
				SubScrollView.Init(0, OnCreatCell, OnSelectCell);
				SubScrollView.UpdateView();
			}
			else
			{
				SubScrollView.Init(mDataList.Count, OnCreatCell, OnSelectCell);
				SubScrollView.UpdateView(0);
			}
		}
	}

	public void OnCreatCell(DlgGridCell cell, int index)
	{
		DlgRanksMainGridCell componentInChildren = cell.GetComponentInChildren<DlgRanksMainGridCell>();
		if (componentInChildren != null && mDataList != null)
		{
			componentInChildren.Init(index, mDataList[index]);
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (mDataList == null)
		{
			return;
		}
		DlgRanksList dialog = UEGlobal.GetUIMan().GetDialog<DlgRanksList>();
		if (dialog == null)
		{
			return;
		}
		UIDataRank uIDataRank = mDataList[index];
		dialog.HideAllSubUI(dialog.GetIndex(uIDataRank.fromIndex, index));
		if (uIDataRank.fromIndex == 0 && index <= 2)
		{
			DlgRankPlayerFightPoint dialog2 = UEGlobal.GetUIMan().GetDialog<DlgRankPlayerFightPoint>();
			if (dialog2 != null)
			{
				if (dialog2.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog2.Show();
				switch (index)
				{
				case 2:
					dialog2.Init(4);
					break;
				case 1:
					dialog2.Init(3);
					break;
				case 0:
					dialog2.Init(2);
					break;
				}
			}
			else
			{
				DlgRankPlayerFightPoint dlgRankPlayerFightPoint = UEGlobal.GetUIMan().OpenDialog<DlgRankPlayerFightPoint>();
				dialog.AddSubUI(0, dlgRankPlayerFightPoint);
				switch (index)
				{
				case 2:
					dlgRankPlayerFightPoint.Init(4);
					break;
				case 1:
					dlgRankPlayerFightPoint.Init(3);
					break;
				case 0:
					dlgRankPlayerFightPoint.Init(2);
					break;
				}
			}
		}
		else if (uIDataRank.fromIndex == 0 && index == 3)
		{
			DlgRankMountFightPoint dialog3 = UEGlobal.GetUIMan().GetDialog<DlgRankMountFightPoint>();
			if (dialog3 != null)
			{
				if (dialog3.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog3.Show();
				dialog3.Init(5);
			}
			else
			{
				DlgRankMountFightPoint dlgRankMountFightPoint = UEGlobal.GetUIMan().OpenDialog<DlgRankMountFightPoint>();
				dialog.AddSubUI(12, dlgRankMountFightPoint);
				dlgRankMountFightPoint.Init(5);
			}
		}
		else if (uIDataRank.fromIndex == 0 && index == 4)
		{
			DlgRankWingFightPoint dialog4 = UEGlobal.GetUIMan().GetDialog<DlgRankWingFightPoint>();
			if (dialog4 != null)
			{
				if (dialog4.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog4.Show();
				dialog4.Init(6);
			}
			else
			{
				DlgRankWingFightPoint dlgRankWingFightPoint = UEGlobal.GetUIMan().OpenDialog<DlgRankWingFightPoint>();
				dialog.AddSubUI(13, dlgRankWingFightPoint);
				dlgRankWingFightPoint.Init(6);
			}
		}
		else if (uIDataRank.fromIndex == 0 && index == 5)
		{
			DlgRankServentFightPoint dialog5 = UEGlobal.GetUIMan().GetDialog<DlgRankServentFightPoint>();
			if (dialog5 != null)
			{
				if (dialog5.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog5.Show();
				dialog5.Init(7);
			}
			else
			{
				DlgRankServentFightPoint dlgRankServentFightPoint = UEGlobal.GetUIMan().OpenDialog<DlgRankServentFightPoint>();
				dialog.AddSubUI(14, dlgRankServentFightPoint);
				dlgRankServentFightPoint.Init(7);
			}
		}
		else if (uIDataRank.fromIndex == 0 && index == 6)
		{
			DlgRankHorcruxFightPoint dialog6 = UEGlobal.GetUIMan().GetDialog<DlgRankHorcruxFightPoint>();
			if (dialog6 != null)
			{
				if (dialog6.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog6.Show();
				dialog6.Init(26);
			}
			else
			{
				DlgRankHorcruxFightPoint dlgRankHorcruxFightPoint = UEGlobal.GetUIMan().OpenDialog<DlgRankHorcruxFightPoint>();
				dialog.AddSubUI(16, dlgRankHorcruxFightPoint);
				dlgRankHorcruxFightPoint.Init(26);
			}
		}
		else if (uIDataRank.fromIndex == 0 && index == 7)
		{
			DlgRankMilitaryTitleFightPoint dialog7 = UEGlobal.GetUIMan().GetDialog<DlgRankMilitaryTitleFightPoint>();
			if (dialog7 != null)
			{
				if (dialog7.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog7.Show();
				dialog7.Init(27);
			}
			else
			{
				DlgRankMilitaryTitleFightPoint dlgRankMilitaryTitleFightPoint = UEGlobal.GetUIMan().OpenDialog<DlgRankMilitaryTitleFightPoint>();
				dialog.AddSubUI(17, dlgRankMilitaryTitleFightPoint);
				dlgRankMilitaryTitleFightPoint.Init(27);
			}
		}
		else if (uIDataRank.fromIndex == 1)
		{
			if (index == 0)
			{
				DlgRankPlayerlevel dialog8 = UEGlobal.GetUIMan().GetDialog<DlgRankPlayerlevel>();
				if (dialog8 != null)
				{
					if (dialog8.IsShow() && mPreSelectedIndex == index)
					{
						return;
					}
					dialog8.Show();
					dialog8.Init(1);
				}
				else
				{
					DlgRankPlayerlevel dlgRankPlayerlevel = UEGlobal.GetUIMan().OpenDialog<DlgRankPlayerlevel>();
					dialog.AddSubUI(1, dlgRankPlayerlevel);
					dlgRankPlayerlevel.Init(1);
				}
			}
			else
			{
				DlgRankOccupationLevel dialog9 = UEGlobal.GetUIMan().GetDialog<DlgRankOccupationLevel>();
				if (dialog9 != null)
				{
					if (dialog9.IsShow() && mPreSelectedIndex == index)
					{
						return;
					}
					dialog9.Show();
					switch (index)
					{
					case 1:
						dialog9.Init(8);
						break;
					case 2:
						dialog9.Init(10);
						break;
					case 3:
						dialog9.Init(9);
						break;
					case 4:
						dialog9.Init(11);
						break;
					case 5:
						dialog9.Init(16);
						break;
					case 6:
						dialog9.Init(24);
						break;
					}
				}
				else
				{
					DlgRankOccupationLevel dlgRankOccupationLevel = UEGlobal.GetUIMan().OpenDialog<DlgRankOccupationLevel>();
					dialog.AddSubUI(15, dlgRankOccupationLevel);
					switch (index)
					{
					case 1:
						dlgRankOccupationLevel.Init(8);
						break;
					case 2:
						dlgRankOccupationLevel.Init(10);
						break;
					case 3:
						dlgRankOccupationLevel.Init(9);
						break;
					case 4:
						dlgRankOccupationLevel.Init(11);
						break;
					case 5:
						dlgRankOccupationLevel.Init(16);
						break;
					case 6:
						dlgRankOccupationLevel.Init(24);
						break;
					}
				}
			}
		}
		else if (uIDataRank.fromIndex == 6)
		{
			int requestID = 0;
			switch (index)
			{
			case 0:
				requestID = 13;
				break;
			case 1:
				requestID = 6013;
				break;
			}
			DlgRankFlower dialog10 = UEGlobal.GetUIMan().GetDialog<DlgRankFlower>();
			if (dialog10 != null)
			{
				if (dialog10.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog10.Show();
				dialog10.Init(requestID);
			}
			else
			{
				DlgRankFlower dlgRankFlower = UEGlobal.GetUIMan().OpenDialog<DlgRankFlower>();
				dialog.AddSubUI(6, dlgRankFlower);
				dlgRankFlower.Init(requestID);
			}
		}
		else if (uIDataRank.fromIndex == 9)
		{
			int requestID2 = 18;
			DlgRankCampPersonal dialog11 = UEGlobal.GetUIMan().GetDialog<DlgRankCampPersonal>();
			if (dialog11 != null)
			{
				if (dialog11.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog11.Show();
				dialog11.Init(requestID2);
			}
			else
			{
				DlgRankCampPersonal dlgRankCampPersonal = UEGlobal.GetUIMan().OpenDialog<DlgRankCampPersonal>();
				dlgRankCampPersonal.Init(requestID2);
				dialog.AddSubUI(9, dlgRankCampPersonal);
			}
		}
		else if (uIDataRank.fromIndex == 11)
		{
			DlgRankHundredTower dialog12 = UEGlobal.GetUIMan().GetDialog<DlgRankHundredTower>();
			if (dialog12 != null)
			{
				if (dialog12.IsShow() && mPreSelectedIndex == index)
				{
					return;
				}
				dialog12.Show();
				switch (index)
				{
				case 0:
					dialog12.Init(19);
					break;
				case 1:
					dialog12.Init(20);
					break;
				case 2:
					dialog12.Init(21);
					break;
				case 3:
					dialog12.Init(22);
					break;
				case 4:
					dialog12.Init(23);
					break;
				case 5:
					dialog12.Init(25);
					break;
				}
			}
			else
			{
				DlgRankHundredTower dlgRankHundredTower = UEGlobal.GetUIMan().OpenDialog<DlgRankHundredTower>();
				dialog.AddSubUI(11, dlgRankHundredTower);
				switch (index)
				{
				case 0:
					dlgRankHundredTower.Init(19);
					break;
				case 1:
					dlgRankHundredTower.Init(20);
					break;
				case 2:
					dlgRankHundredTower.Init(21);
					break;
				case 3:
					dlgRankHundredTower.Init(22);
					break;
				case 4:
					dlgRankHundredTower.Init(23);
					break;
				case 5:
					dlgRankHundredTower.Init(25);
					break;
				}
			}
		}
		mPreSelectedIndex = index;
	}

	public override void OnSelected(bool isSelected)
	{
		if (mIndex == 0)
		{
			mFirstCreate++;
			if (mFirstCreate == 2)
			{
				base.IsFolding = false;
			}
		}
		if (mDataList == null && isSelected)
		{
			_enableFolding = false;
		}
		base.OnSelected(isSelected);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mDataList = null;
	}

	public void SelectCell(int index)
	{
		if (SubScrollView != null)
		{
			SubScrollView.SelectCell(index);
		}
	}
}
