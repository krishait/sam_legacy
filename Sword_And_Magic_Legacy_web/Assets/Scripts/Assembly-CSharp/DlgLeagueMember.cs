using System.Collections.Generic;
using GNET;
using GNET.Common;
using GNET.Rpcdata;

public class DlgLeagueMember : DlgPanel
{
	public DlgFoldingScrollView MemberScrollView;

	public DlgButton QuitBtn;

	public DlgButton ResignBtn;

	public DlgButton DismissBtn;

	public DlgButton RecoverBtn;

	public DlgButton PageDownBtn;

	public DlgButton PageUpBtn;

	public UILabel PageLabel;

	public uint Page;

	public uint PageTotal;

	private RpcDataVector<LeagueMemberInfo> mMembers;

	public long mLastOpID = -1L;

	public bool mExpand;

	private LeagueImpeachApply_Re accuseData;

	public override void OnInit()
	{
		base.OnInit();
		if (QuitBtn != null)
		{
			QuitBtn.SetOnClickCallback(QuitBtnOnClick);
		}
		if (ResignBtn != null)
		{
			ResignBtn.SetOnClickCallback(ResignBtnOnClick);
		}
		if (DismissBtn != null)
		{
			DismissBtn.SetOnClickCallback(DismissBtnOnClick);
		}
		if (RecoverBtn != null)
		{
			RecoverBtn.SetOnClickCallback(RecoverBtnOnClick);
		}
	}

	public void SetData()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return;
		}
		Page = hostLeague.MemberPageNow;
		PageTotal = hostLeague.MemberPageTotal;
		if (PageLabel != null)
		{
			PageLabel.text = string.Format("{0}/{1}", Page + 1, PageTotal);
		}
		if (PageUpBtn != null)
		{
			if (Page == 0)
			{
				PageUpBtn.SetEnable(false);
			}
			else
			{
				PageUpBtn.SetEnable(true);
			}
			PageUpBtn.SetOnClickCallback(OnPageUpClicked);
		}
		if (PageDownBtn != null)
		{
			if (Page + 1 == PageTotal)
			{
				PageDownBtn.SetEnable(false);
			}
			else
			{
				PageDownBtn.SetEnable(true);
			}
			PageDownBtn.SetOnClickCallback(OnPageDownClicked);
		}
		if (hostLeague.IsDetialed())
		{
			mMembers = hostLeague.GetDetail().GetLeagueMemberList();
			MemberScrollView.Clear();
			MemberScrollView.Init(mMembers.Count, OnCreateMemberCell);
			MemberScrollView.UpdateView();
			if (mExpand)
			{
				ExpandCell(mLastOpID);
			}
		}
		UpdateBtn();
		UEC2SDlv.GetLeagueAccuseInfo();
	}

	public void OnAccuseDataRe(LeagueImpeachApply_Re data)
	{
		accuseData = data;
		List<DlgGridCell> cellList = MemberScrollView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgLeagueMemberCell dlgLeagueMemberCell = cellList[i] as DlgLeagueMemberCell;
			if (dlgLeagueMemberCell != null && dlgLeagueMemberCell.Member.caste == 5)
			{
				dlgLeagueMemberCell.SetAccuseBtnEnable(accuseData);
				break;
			}
		}
	}

	private void OnCreateMemberCell(DlgGridCell cell, int index)
	{
		DlgLeagueMemberCell dlgLeagueMemberCell = cell as DlgLeagueMemberCell;
		if (!(dlgLeagueMemberCell != null))
		{
			return;
		}
		dlgLeagueMemberCell.Init(mMembers[index] as LeagueMemberInfo);
		if (index % 2 == 0)
		{
			if (dlgLeagueMemberCell.Back1 != null)
			{
				dlgLeagueMemberCell.Back1.SetActive(true);
			}
			if (dlgLeagueMemberCell.Back2 != null)
			{
				dlgLeagueMemberCell.Back2.SetActive(false);
			}
		}
		else
		{
			if (dlgLeagueMemberCell.Back1 != null)
			{
				dlgLeagueMemberCell.Back1.SetActive(false);
			}
			if (dlgLeagueMemberCell.Back2 != null)
			{
				dlgLeagueMemberCell.Back2.SetActive(true);
			}
		}
	}

	private void QuitBtnOnClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("LEAGUE_QUIT_SURE"), string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				if (UEGlobal.GetLeagueMan() != null)
				{
					UEGlobal.GetLeagueMan().RequestWithdrawLeague();
				}
				Close();
			}
		});
	}

	private void ResignBtnOnClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("LEAGUE_RESIGH_SURE"), string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				UEGlobal.GetLeagueMan().RequestResignLeague();
			}
		});
	}

	private void DismissBtnOnClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("LEAGUE_DISSMISS_SURE"), string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK && UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestDismissLeague();
			}
		});
	}

	public void RecoverBtnOnClick()
	{
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestRecoverLeague();
		}
	}

	public void UpdateBtn()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return;
		}
		LEAGUE_CASTES caste = hostLeague.GetDetail().GetCaste(UEGlobal.GetHostPlayerID());
		uint leagueStatus = hostLeague.GetLeagueStatus();
		DismissBtn.Show(false);
		QuitBtn.Show(false);
		ResignBtn.Show(false);
		RecoverBtn.Show(false);
		if ((leagueStatus & 0x20) != 0)
		{
			if (caste == LEAGUE_CASTES.CASTE_CHAIRMAN)
			{
				RecoverBtn.Show(true);
			}
			else if (caste >= LEAGUE_CASTES.CASTE_ELITE)
			{
				ResignBtn.Show(true);
				if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_UNDO_DISMISS))
				{
					RecoverBtn.Show(true);
				}
			}
			else
			{
				QuitBtn.Show(true);
				if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_UNDO_DISMISS))
				{
					RecoverBtn.Show(true);
				}
			}
		}
		else if (caste == LEAGUE_CASTES.CASTE_CHAIRMAN)
		{
			DismissBtn.Show(true);
		}
		else if (caste >= LEAGUE_CASTES.CASTE_ELITE)
		{
			ResignBtn.Show(true);
		}
		else
		{
			QuitBtn.Show(true);
		}
	}

	public void OnPageUpClicked()
	{
		if (Page - 1 >= 0 && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueMemberList(Page - 1);
		}
	}

	public void OnPageDownClicked()
	{
		if (Page + 1 <= PageTotal && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueMemberList(Page + 1);
		}
	}

	public void OnCasteChanged(long roleID, byte caste)
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return;
		}
		List<DlgGridCell> cellList = MemberScrollView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgLeagueMemberCell dlgLeagueMemberCell = cellList[i] as DlgLeagueMemberCell;
			if (dlgLeagueMemberCell != null && dlgLeagueMemberCell.Member.roleid == roleID)
			{
				dlgLeagueMemberCell.Member.caste = caste;
				dlgLeagueMemberCell.CasteLabel.text = detail.GetCasteName((LEAGUE_CASTES)caste);
				dlgLeagueMemberCell.SetBtnEnable();
				mLastOpID = roleID;
				mExpand = true;
				break;
			}
		}
		UEC2SDlv.GetLeagueAccuseInfo();
	}

	public void OnMemberChanged(LeagueMemberInfo info)
	{
		List<DlgGridCell> cellList = MemberScrollView.GetCellList();
		bool flag = false;
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgLeagueMemberCell dlgLeagueMemberCell = cellList[i] as DlgLeagueMemberCell;
			if (dlgLeagueMemberCell != null && dlgLeagueMemberCell.Member.roleid == info.roleid)
			{
				dlgLeagueMemberCell.Init(info);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			mMembers.Add(info);
			MemberScrollView.Init(mMembers.Count, OnCreateMemberCell);
			MemberScrollView.UpdateView();
		}
		UEC2SDlv.GetLeagueAccuseInfo();
	}

	private void ExpandCell(long id)
	{
		List<DlgGridCell> cellList = MemberScrollView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgLeagueMemberCell dlgLeagueMemberCell = cellList[i] as DlgLeagueMemberCell;
			DlgFoldingScrollCell dlgFoldingScrollCell = dlgLeagueMemberCell;
			if (dlgLeagueMemberCell != null && dlgLeagueMemberCell.Member.roleid == id && dlgFoldingScrollCell.IsFolding)
			{
				MemberScrollView.SelectCell(i);
				break;
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMembers = null;
	}
}
