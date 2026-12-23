using GNET.Rpcdata;
using UnityEngine;

internal class DlgTeamMateCell : DlgGridCell
{
	public GameObject[] OffLine_Disable;

	public GameObject[] OffLine_Gray;

	public GameObject[] OtherLine_Disable;

	public GameObject[] OtherLine_Gray;

	public GameObject[] Far_Disable;

	public GameObject[] Far_Gray;

	public GameObject[] Near_Disable;

	public GameObject[] Near_Gray;

	public DlgButton _addBtn;

	public DlgButton _member;

	public GameObject _memberInfo;

	public UILabel _nameLabel;

	public UILabel _lvLabel;

	public UISprite _professionSp;

	public UILabel LineLabel;

	public GameObject Gather;

	public LinkLabelClick LinkClick;

	public UILabel GatherLabel;

	public UISprite _leaderIcon;

	public GameObject _tweenAnchorFrom;

	public GameObject _tweenAnchorTo;

	public UISlider _hpBar;

	public DlgGridView _parent;

	public GameObject TargetRoot;

	public UILabel TargetNamelLabel;

	public DlgButton TargetBtn;

	public long playerId;

	public TeamMember selectInfo;

	public UETeamMan.MEMBERSTATE MemberStatus;

	public bool IsLeader;

	private long mLeaderId;

	private long mTargetId;

	private ChatMsg mGatherMsg;

	private bool mIsShowGather;

	private int mGatherTime;

	private int mShowTime = 10;

	public override void OnInit()
	{
		base.OnInit();
		_addBtn.SetOnClickCallback(AddBtnClick);
		_member.SetOnClickCallback(MemberClick);
		if (TargetBtn != null)
		{
			TargetBtn.SetOnClickCallback(TargetClick);
		}
		if (LinkClick != null)
		{
			LinkClick.Init(OnClickLink);
		}
		if (Gather != null)
		{
			Gather.SetActive(false);
		}
	}

	public void SetData(TeamMember member, long leaderId)
	{
		if (member == null)
		{
			_addBtn.Show(true);
			_member.Show(false);
			ShowHideOperate(false);
			playerId = 0L;
			selectInfo = null;
			IsLeader = false;
			Gather.SetActive(false);
			mTargetId = -1L;
		}
		else
		{
			_addBtn.Show(false);
			_member.Show(true);
			playerId = member.roleid;
			selectInfo = member;
			_nameLabel.text = member.name.getString("UNICODE");
			_lvLabel.text = member.level.ToString();
			IsLeader = member.roleid == leaderId;
			mLeaderId = leaderId;
			UEUITools.SetSpriteName(_professionSp, UEPlayerUtil.GetProfIcon(member.prof));
			mTargetId = -1L;
			SetLineInfo();
		}
	}

	public void InitUI()
	{
		ShowLeader(IsLeader);
		bool flag = UEGlobal.GetHostPlayer().CID == mLeaderId;
		UpDateMemberState();
	}

	private void ShowLeader(bool isLeader)
	{
		if (_leaderIcon != null)
		{
			_leaderIcon.gameObject.SetActive(isLeader);
		}
	}

	public void AddBtnClick()
	{
		if (UETeamMan.CheckTeamLimit(true))
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && (hostPlayer.Team == null || hostPlayer.Team.TeamType == UETeam.Team_Type.Team_type_Freedom))
		{
			UEGlobal.GetUIMan().OpenDialog<DlgTeamNearPlayer>();
			DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
			if (dialog != null)
			{
				dialog.HideOperate();
			}
		}
	}

	private void MemberClick()
	{
		OnClickCell();
	}

	public void ShowHideOperate(bool b)
	{
	}

	public void TargetClick()
	{
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(playerId);
		if (elsePlayer != null && elsePlayer.GetSelTarget() != 0 && elsePlayer.GetSelTarget() != UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.UCSelectTarget(elsePlayer.GetSelTarget(), true);
			}
		}
	}

	public void SetMemberInfoActive(bool active)
	{
		_memberInfo.SetActive(active);
	}

	public void RefreshLeader(long leaderId)
	{
		mLeaderId = leaderId;
		ShowHideOperate(false);
		IsLeader = playerId == leaderId;
		ShowLeader(IsLeader);
		bool flag = UEGlobal.GetHostPlayer().CID == mLeaderId;
	}

	public void RefreshMemberInfo(TeamMemberInfo memberInfo)
	{
		_hpBar.value = (float)memberInfo.hp / (float)memberInfo.max_hp;
	}

	public void RefreshMember()
	{
		_lvLabel.text = selectInfo.level.ToString();
	}

	public void SetLineState(int lineId)
	{
		SetLineInfo();
		UpDateMemberState();
	}

	private void SetLineInfo()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null && LineLabel != null)
		{
			switch (hostPlayer.Team.GetTeamMemberStatu(playerId))
			{
			case UETeamMan.MEMBERSTATE.IN_DUNGEON:
				LineLabel.text = UEGlobal.GetString("PLAYER_IN_DUNGEON");
				break;
			case UETeamMan.MEMBERSTATE.HOME_LAND:
				LineLabel.text = UEGlobal.GetString("PLAYER_IN_HOMELAND");
				break;
			case UETeamMan.MEMBERSTATE.ROBOT:
				LineLabel.text = UEGlobal.GetString("ROLE_ROBOT");
				break;
			default:
				LineLabel.text = string.Format(UEGlobal.GetString("ROLE_LINE"), selectInfo.line_id.ToString());
				break;
			}
		}
	}

	public void RefreshDistance()
	{
		UpDateMemberState();
	}

	private void UpDateMemberState()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			UETeamMan.MEMBERSTATE teamMemberStatu = hostPlayer.Team.GetTeamMemberStatu(playerId);
			if (MemberStatus == teamMemberStatu)
			{
				return;
			}
			MemberStatus = teamMemberStatu;
		}
		DisableGameObjects(OffLine_Disable, true);
		GrayGameObjects(OffLine_Gray, false);
		DisableGameObjects(OtherLine_Disable, true);
		GrayGameObjects(OtherLine_Gray, false);
		DisableGameObjects(Far_Disable, true);
		GrayGameObjects(Far_Gray, false);
		DisableGameObjects(Near_Disable, true);
		GrayGameObjects(Near_Gray, false);
		switch (MemberStatus)
		{
		case UETeamMan.MEMBERSTATE.OFF_LINE:
			DisableGameObjects(OffLine_Disable, false);
			GrayGameObjects(OffLine_Gray, true);
			break;
		case UETeamMan.MEMBERSTATE.IN_DUNGEON:
		case UETeamMan.MEMBERSTATE.OHTER_LINE:
		case UETeamMan.MEMBERSTATE.HOME_LAND:
		case UETeamMan.MEMBERSTATE.ROBOT:
			DisableGameObjects(OtherLine_Disable, false);
			GrayGameObjects(OtherLine_Gray, true);
			SetLineInfo();
			break;
		case UETeamMan.MEMBERSTATE.FAR_AWAY:
			DisableGameObjects(Far_Disable, false);
			GrayGameObjects(Far_Gray, true);
			break;
		case UETeamMan.MEMBERSTATE.NEAR:
			DisableGameObjects(Near_Disable, false);
			GrayGameObjects(Near_Gray, true);
			break;
		}
	}

	private void DisableGameObjects(GameObject[] gs, bool isShow)
	{
		if (gs == null)
		{
			return;
		}
		for (int i = 0; i < gs.Length; i++)
		{
			if (gs[i] != null)
			{
				gs[i].SetActive(isShow);
			}
		}
	}

	public void GrayGameObjects(GameObject[] gs, bool isGray)
	{
		if (gs == null)
		{
			return;
		}
		for (int i = 0; i < gs.Length; i++)
		{
			if (gs[i] != null)
			{
				UEUITools.SetGameObjectGray(gs[i], isGray);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mIsShowGather)
		{
			int num = UETimeUtil.GetTime() - mGatherTime;
			if (num > mShowTime)
			{
				mIsShowGather = false;
				if (Gather != null)
				{
					Gather.SetActive(false);
				}
				if (_memberInfo != null)
				{
					_memberInfo.SetActive(true);
				}
			}
		}
		if (TargetRoot != null && TargetNamelLabel != null && MemberStatus == UETeamMan.MEMBERSTATE.NEAR)
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(playerId);
			if (elsePlayer != null && elsePlayer.GetSelTarget() != playerId)
			{
				if (mTargetId != elsePlayer.GetSelTarget())
				{
					mTargetId = elsePlayer.GetSelTarget();
					UEObject uEObject = UEGlobal.GetObject(mTargetId);
					if (uEObject != null && uEObject is UENPC)
					{
						TargetNamelLabel.text = (uEObject as UENPC).Name;
						TargetRoot.SetActive(true);
					}
					else if (uEObject != null && uEObject is UEPlayer)
					{
						TargetNamelLabel.text = (uEObject as UEPlayer).Name;
						TargetRoot.SetActive(true);
					}
					else
					{
						TargetRoot.SetActive(false);
					}
				}
			}
			else
			{
				TargetRoot.SetActive(false);
			}
		}
		else if (TargetRoot != null)
		{
			TargetRoot.SetActive(false);
		}
	}

	public void ShowGather(ChatMsg msg)
	{
		mIsShowGather = true;
		mGatherTime = UETimeUtil.GetTime();
		mGatherMsg = msg;
		if (GatherLabel != null)
		{
			GatherLabel.text = msg.msg;
		}
		if (Gather != null)
		{
			Gather.SetActive(true);
		}
		if (_memberInfo != null)
		{
			_memberInfo.SetActive(false);
		}
	}

	public void HideGahter()
	{
		if (mIsShowGather)
		{
			mIsShowGather = false;
			if (Gather != null)
			{
				Gather.SetActive(false);
			}
		}
	}

	private void OnClickLink(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			UELinkTeamCoord uELinkTeamCoord = UEEditItemBase.Unserialize(url, true) as UELinkTeamCoord;
			if (uELinkTeamCoord != null)
			{
				uELinkTeamCoord.DoLink();
			}
		}
	}
}
