using System;
using GNET;
using GNET.Rpcdata;
using UnityEngine;

public class DlgLeagueMemberCell : DlgFoldingScrollCell
{
	public UISprite ProfIcon;

	public UILabel PlayerName;

	public UILabel LvLabel;

	public UILabel CasteLabel;

	public UILabel ContributionLabel;

	public UILabel OnlineTimeLabel;

	public LeagueMemberInfo Member;

	public DlgButton TeamBtn;

	public DlgButton ImproveBtn;

	public DlgButton DeclineBtn;

	public DlgButton FireBtn;

	public DlgButton TransBtn;

	public DlgButton FriendBtn;

	public DlgButton MailBtn;

	public DlgButton AccuseBtn;

	public DlgButton ObserveBtn;

	public GameObject Back1;

	public GameObject Back2;

	public Vector4 SelfColor;

	public void Init(LeagueMemberInfo member)
	{
		Member = member;
		if (Member == null)
		{
			return;
		}
		if (PlayerName != null)
		{
			PlayerName.text = UEDataUtil.UnmarshalString(Member.name);
		}
		if (LvLabel != null)
		{
			LvLabel.text = Member.level.ToString();
		}
		if (CasteLabel != null && UEGlobal.GetHostLeague() != null && UEGlobal.GetHostLeague().GetDetail() != null)
		{
			CasteLabel.text = UEGlobal.GetHostLeague().GetDetail().GetCasteName((LEAGUE_CASTES)member.caste);
		}
		if (ContributionLabel != null)
		{
			if (member.roleid == UEGlobal.GetHostPlayerID())
			{
				ContributionLabel.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_CONTRIBUTION_TOTAL).ToString();
			}
			else
			{
				ContributionLabel.text = member.contribution_total.ToString();
			}
		}
		if (OnlineTimeLabel != null)
		{
			if (member.status == 1)
			{
				OnlineTimeLabel.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_ONLINE"), UEGlobal.GetServerListMan().CurLineID);
			}
			else
			{
				TimeSpan timeSpan = UEGlobal.GetGame().GetServLocalTime().Subtract(UETimeUtil.UtcToServerTime((int)member.offline_time));
				if (timeSpan.Days > 0)
				{
					OnlineTimeLabel.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_DAY"), timeSpan.Days);
				}
				else if (timeSpan.Hours > 0)
				{
					OnlineTimeLabel.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_HOUR"), timeSpan.Hours);
				}
				else if (timeSpan.Minutes > 0)
				{
					OnlineTimeLabel.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_MINUTE"), timeSpan.Minutes);
				}
				else if (timeSpan.Seconds > 0)
				{
					OnlineTimeLabel.text = string.Format(UEGlobal.GetString("LEAGUE_LINE_APPLY_SECOND"), timeSpan.Seconds);
				}
			}
		}
		if (member.status == 0)
		{
			PlayerName.SetGray(true);
			LvLabel.SetGray(true);
			CasteLabel.SetGray(true);
			ContributionLabel.SetGray(true);
			OnlineTimeLabel.SetGray(true);
			ProfIcon.SetGray(true);
		}
		else
		{
			PlayerName.SetGray(false);
			LvLabel.SetGray(false);
			CasteLabel.SetGray(false);
			ContributionLabel.SetGray(false);
			OnlineTimeLabel.SetGray(false);
			ProfIcon.SetGray(false);
		}
		if (TeamBtn != null)
		{
			TeamBtn.SetOnClickCallback(TeamBtnClicked);
		}
		if (ImproveBtn != null)
		{
			ImproveBtn.SetOnClickCallback(CommissionPromoteOnClick);
		}
		if (DeclineBtn != null)
		{
			DeclineBtn.SetOnClickCallback(CommissionDeclineOnClick);
		}
		if (FireBtn != null)
		{
			FireBtn.SetOnClickCallback(ExpelBtnOnClick);
		}
		if (TransBtn != null)
		{
			TransBtn.SetOnClickCallback(DemiseBtnOnClick);
		}
		if (ObserveBtn != null)
		{
			ObserveBtn.SetOnClickCallback(ObserveBtnOnClick);
		}
		if (FriendBtn != null)
		{
			FriendBtn.SetOnClickCallback(FriendBtnOnClick);
		}
		if (MailBtn != null)
		{
			MailBtn.SetOnClickCallback(MailBtnOnClick);
		}
		if (AccuseBtn != null)
		{
			AccuseBtn.SetOnClickCallback(OnAccuseBtnClick);
		}
		if (ProfIcon != null)
		{
			UEUITools.SetSpriteName(ProfIcon, UEPlayerUtil.GetProfIcon(member.prof));
		}
		SetBtnEnable();
		if (Member.roleid == UEGlobal.GetHostPlayerID())
		{
			PlayerName.color = new Color(SelfColor.x, SelfColor.y, SelfColor.z, SelfColor.w);
			LvLabel.color = new Color(SelfColor.x, SelfColor.y, SelfColor.z, SelfColor.w);
			CasteLabel.color = new Color(SelfColor.x, SelfColor.y, SelfColor.z, SelfColor.w);
			ContributionLabel.color = new Color(SelfColor.x, SelfColor.y, SelfColor.z, SelfColor.w);
			OnlineTimeLabel.color = new Color(SelfColor.x, SelfColor.y, SelfColor.z, SelfColor.w);
		}
	}

	public void TeamBtnClicked()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEC2SDlv.TeamInvite(Member.roleid);
		}
	}

	public void CommissionPromoteOnClick()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null && Member.caste + 1 <= 4 && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestCommission(Member.roleid, (byte)(Member.caste + 1));
		}
	}

	public void CommissionDeclineOnClick()
	{
		if (Member.caste - 1 >= 0 && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestCommission(Member.roleid, (byte)(Member.caste - 1));
		}
	}

	public void ResignBtnOnClick()
	{
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestResign();
		}
	}

	public void ExpelBtnOnClick()
	{
		DlgMsgBox.DelegateMsgBox msgBoxCallBack = (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK && UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestExpel((long)info1);
			}
		};
		string text = string.Format(UEGlobal.GetString("LEAGUE_EXPEL_SURE"), UEDataUtil.UnmarshalString(Member.name));
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, string.Empty, msgBoxCallBack, Member.roleid);
	}

	public void DemiseBtnOnClick()
	{
		DlgMsgBox.DelegateMsgBox msgBoxCallBack = (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK && UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestDemise((long)info1);
			}
		};
		string text = string.Format(UEGlobal.GetString("LEAGUE_DEMISE"), UEDataUtil.UnmarshalString(Member.name));
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, text, string.Empty, msgBoxCallBack, Member.roleid);
	}

	public void ObserveBtnOnClick()
	{
		UEObserveMan.Get().Name = Member.name.getString("UNICODE");
		UEObserveMan.Get().ObservePlayerId = Member.roleid;
		UEC2SCmd.CmdPlayerEquipDetail(Member.roleid);
	}

	public void FriendBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEC2SDlv.AddFriend(Member.roleid);
		}
	}

	public void MailBtnOnClick()
	{
		DlgMailEdit dlgMailEdit = UEGlobal.GetUIMan().OpenDialog<DlgMailEdit>();
		if (dlgMailEdit != null)
		{
			dlgMailEdit.SetReceiver(Member.roleid, UEDataUtil.UnmarshalString(Member.name));
		}
	}

	public void OnAccuseBtnClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("LEAGUE_ACCUSE_SURE")), string.Empty, AccuseSureCallBack);
	}

	private void AccuseSureCallBack(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.ApplyLeagueAccuse();
		}
	}

	public void SetBtnEnable()
	{
		if (Member.roleid != UEGlobal.GetHostPlayerID())
		{
			if (Member.status == 0)
			{
				TeamBtn.SetEnable(false);
				ObserveBtn.SetEnable(false);
			}
			else
			{
				TeamBtn.SetEnable(true);
				ObserveBtn.SetEnable(true);
			}
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail != null)
		{
			LEAGUE_CASTES caste = detail.GetCaste(UEGlobal.GetHostPlayerID());
			if (Member.caste >= 1 && caste == LEAGUE_CASTES.CASTE_CHAIRMAN)
			{
				TransBtn.SetEnable(true);
			}
			else
			{
				TransBtn.SetEnable(false);
			}
			if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_EXPEL) && (int)caste > (int)Member.caste)
			{
				FireBtn.SetEnable(true);
			}
			else
			{
				FireBtn.SetEnable(false);
			}
			if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_APPOINT) && (int)caste > Member.caste + 1 && Member.caste < 5)
			{
				ImproveBtn.SetEnable(true);
			}
			else
			{
				ImproveBtn.SetEnable(false);
			}
			if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_DEMOTION) && (int)caste > (int)Member.caste && Member.caste > 0)
			{
				DeclineBtn.SetEnable(true);
			}
			else
			{
				DeclineBtn.SetEnable(false);
			}
		}
	}

	public void SetAccuseBtnEnable(LeagueImpeachApply_Re accuseinfo = null)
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
		LEAGUE_CASTES caste = detail.GetCaste(UEGlobal.GetHostPlayerID());
		if (Member.caste != 5 || !(FireBtn != null) || !(AccuseBtn != null))
		{
			return;
		}
		FireBtn.Show(false);
		AccuseBtn.Show(true);
		if (accuseinfo != null)
		{
			if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_ACCUSE) && accuseinfo.can_impeach == 1 && accuseinfo.impeached == 0)
			{
				AccuseBtn.SetEnable(true);
			}
			else
			{
				AccuseBtn.SetEnable(false);
			}
		}
		else
		{
			AccuseBtn.SetEnable(false);
		}
	}

	public override void OnSelected(bool isSelected)
	{
		if (Member == null || Member.roleid != UEGlobal.GetHostPlayerID())
		{
			base.OnSelected(isSelected);
		}
	}
}
