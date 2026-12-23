using System.Collections.Generic;

public class UEPKWatchMan
{
	public enum PK_TEAM
	{
		LEFT = 0,
		RIGHT = 1
	}

	private const int TEAM_1_BUFF_ID = 806;

	private const int TEAM_2_BUFF_ID = 807;

	private List<UEPKMemberInfo> mLstTeamMember1 = new List<UEPKMemberInfo>();

	private List<UEPKMemberInfo> mLstTeamMember2 = new List<UEPKMemberInfo>();

	public bool PKWatchOn { get; private set; }

	public void SetPKWatch(bool on)
	{
		if (PKWatchOn != on)
		{
			if (on)
			{
				ClearInfo();
				UEGlobal.GetUIMan().OpenDialog<DlgPKWatch>();
				PKWatchOn = on;
			}
			else
			{
				UEGlobal.GetUIMan().CloseDialog<DlgPKWatch>();
				PKWatchOn = on;
			}
		}
	}

	public List<UEPKMemberInfo> GetPKTeamMembers(PK_TEAM team)
	{
		switch (team)
		{
		case PK_TEAM.LEFT:
			return mLstTeamMember1;
		case PK_TEAM.RIGHT:
			return mLstTeamMember2;
		default:
			return null;
		}
	}

	public UEPKMemberInfo GetPKMemberInfo(PK_TEAM team, long roleid)
	{
		List<UEPKMemberInfo> list = ((team != PK_TEAM.LEFT) ? mLstTeamMember2 : mLstTeamMember1);
		return list.Find((UEPKMemberInfo o) => o.PlayerID == roleid);
	}

	public void ClearInfo()
	{
		if (mLstTeamMember1.Count > 0)
		{
			mLstTeamMember1.Clear();
		}
		if (mLstTeamMember2.Count > 0)
		{
			mLstTeamMember2.Clear();
		}
	}

	public void OnRecvMemInfo(UEGSS2CPlayerCompetitionInfo info)
	{
		if (info == null || info.buff_id == 0 || !PKWatchOn)
		{
			return;
		}
		UEPKMemberInfo uEPKMemberInfo = null;
		if (info.buff_id == 806)
		{
			uEPKMemberInfo = mLstTeamMember1.Find((UEPKMemberInfo o) => o.PlayerID == info.player_id);
			if (uEPKMemberInfo == null)
			{
				uEPKMemberInfo = new UEPKMemberInfo();
				uEPKMemberInfo.SetInfo(info);
				mLstTeamMember1.Add(uEPKMemberInfo);
				TeamInfoUpdata(PK_TEAM.LEFT);
			}
			else
			{
				uEPKMemberInfo.SetInfo(info);
				MemberInfoUpdate(PK_TEAM.LEFT, info.player_id);
			}
		}
		else if (info.buff_id == 807)
		{
			uEPKMemberInfo = mLstTeamMember2.Find((UEPKMemberInfo o) => o.PlayerID == info.player_id);
			if (uEPKMemberInfo == null)
			{
				uEPKMemberInfo = new UEPKMemberInfo();
				uEPKMemberInfo.SetInfo(info);
				mLstTeamMember2.Add(uEPKMemberInfo);
				TeamInfoUpdata(PK_TEAM.RIGHT);
			}
			else
			{
				uEPKMemberInfo.SetInfo(info);
				MemberInfoUpdate(PK_TEAM.RIGHT, info.player_id);
			}
		}
	}

	public void TeamInfoUpdata(PK_TEAM team)
	{
		DlgPKWatch dialog = UEGlobal.GetUIMan().GetDialog<DlgPKWatch>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.UpdateTeamList(team);
		}
	}

	public void MemberInfoUpdate(PK_TEAM team, long roleid)
	{
		DlgPKWatch dialog = UEGlobal.GetUIMan().GetDialog<DlgPKWatch>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshMember(team, roleid);
		}
	}

	public void Release()
	{
		ClearInfo();
		DlgPKWatch dialog = UEGlobal.GetUIMan().GetDialog<DlgPKWatch>();
		if (dialog != null)
		{
			dialog.Clear();
		}
	}
}
