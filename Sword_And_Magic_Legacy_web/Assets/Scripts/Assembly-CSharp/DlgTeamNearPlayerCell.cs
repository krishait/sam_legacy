public class DlgTeamNearPlayerCell : DlgScrollCell
{
	public UILabel _nameLabel;

	public UILabel _UILabel;

	public UISprite _professionSp;

	public DlgButton InviteBtn;

	public DlgButton ApplyBtn;

	public DlgButton AddFriendBtn;

	public UILabel ProLabel;

	public UILabel GenderLabel;

	private DlgTeamNearPlayer.Near_Info playerInfo;

	public override void OnInit()
	{
		base.OnInit();
		if (InviteBtn != null)
		{
			InviteBtn.SetOnClickCallback(AddBtnClick);
		}
		if (ApplyBtn != null)
		{
			ApplyBtn.SetOnClickCallback(ApplyBtnClick);
		}
		if (AddFriendBtn != null)
		{
			AddFriendBtn.SetOnClickCallback(AddFriendClick);
		}
	}

	public void setData(DlgTeamNearPlayer.Near_Info member, int type)
	{
		if (member == null)
		{
			return;
		}
		playerInfo = member;
		_nameLabel.text = member.Name;
		UEUITools.SetSpriteName(_professionSp, UEPlayerUtil.GetHeadIcon(member.Profession, member.Gender));
		_UILabel.text = member.Level.ToString();
		if (ProLabel != null)
		{
			ProLabel.text = UEPlayerUtil.GetProfessionName(member.Profession);
		}
		if (GenderLabel != null)
		{
			GenderLabel.text = UEPlayerUtil.GetGenderName(member.Gender);
		}
		switch (member.RecommendType)
		{
		case DlgTeamNearPlayer.Recommend_Type.near_player:
			if (InviteBtn != null)
			{
				InviteBtn.Show(true);
			}
			if (ApplyBtn != null)
			{
				ApplyBtn.Show(false);
			}
			break;
		case DlgTeamNearPlayer.Recommend_Type.near_team:
			if (InviteBtn != null)
			{
				InviteBtn.Show(false);
			}
			if (ApplyBtn != null)
			{
				ApplyBtn.Show(true);
			}
			break;
		case DlgTeamNearPlayer.Recommend_Type.friend:
		{
			bool flag = false;
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(member.RoleId);
			if (hostPlayer != null && hostPlayer.Team == null && elsePlayer != null && elsePlayer.TeamState == UEElsePlayer.ELSEPLAYER_TEAMSTATE.INTEAM_STATE_LEADER)
			{
				flag = true;
			}
			if (InviteBtn != null)
			{
				InviteBtn.Show(!flag);
			}
			if (ApplyBtn != null)
			{
				ApplyBtn.Show(flag);
			}
			break;
		}
		}
	}

	public void AddBtnClick()
	{
		if (!UETeamMan.CheckTeamLimit(true) && playerInfo != null)
		{
			UEC2SDlv.TeamInvite(playerInfo.RoleId);
		}
	}

	private void ApplyBtnClick()
	{
		if (!UETeamMan.CheckTeamLimit(true) && playerInfo != null)
		{
			UEC2SDlv.TeamApply(playerInfo.RoleId);
		}
	}

	public void AddFriendClick()
	{
		if (!UETeamMan.CheckTeamLimit(true) && playerInfo != null)
		{
			UEC2SDlv.AddFriend(playerInfo.RoleId);
		}
	}
}
