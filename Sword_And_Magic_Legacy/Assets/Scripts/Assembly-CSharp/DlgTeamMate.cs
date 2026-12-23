using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

internal class DlgTeamMate : DlgPanel
{
	public DlgGridView _gridView;

	public UIPlayTween _playTween1;

	public UIPlayTween _playTween2;

	public TweenTransform _tweenTranOper;

	public TweenTransform _tweenTranCon;

	public DlgTeamMateHostOp OperateHostCon;

	public DlgTeamMateMemberOp OperateMemberCon;

	public DlgButton InviteAllBtn;

	public DlgButton CollectBtn;

	public DlgButton QuitBtn;

	public DlgButton DismissBtn;

	public DlgButton ObserveBtn;

	public DlgButton DeliverBtn;

	public DlgButton KickoutBtn;

	public DlgButton FriendBtn;

	public DlgButton MsgBtn;

	public DlgButton TargetBtn;

	public UILabel MemberNameLabel;

	private UETeam teamData;

	private int memberIndex;

	private bool isShowOperate;

	private bool isTweenIng;

	private int selectIndex = -1;

	private long selectRoleID;

	public override void OnInit()
	{
		base.OnInit();
		EventDelegate item = new EventDelegate(this, "PlayTweenOverMember");
		_playTween2.onFinished.Add(item);
		if (InviteAllBtn != null)
		{
			InviteAllBtn.SetOnClickCallback(OperateClickInviteAllBtn);
		}
		if (CollectBtn != null)
		{
			CollectBtn.SetOnClickCallback(OperateClickCollect);
		}
		if (QuitBtn != null)
		{
			QuitBtn.SetOnClickCallback(OperateClickQuit);
		}
		if (DismissBtn != null)
		{
			DismissBtn.SetOnClickCallback(OperateClickDismiss);
		}
		if (ObserveBtn != null)
		{
			ObserveBtn.SetOnClickCallback(OperateClickObserve);
		}
		if (DeliverBtn != null)
		{
			DeliverBtn.SetOnClickCallback(OperateClickDeliver);
		}
		if (KickoutBtn != null)
		{
			KickoutBtn.SetOnClickCallback(OperateClickKickout);
		}
		if (FriendBtn != null)
		{
			FriendBtn.SetOnClickCallback(OpearteClickFriend);
		}
		if (MsgBtn != null)
		{
			MsgBtn.SetOnClickCallback(OperateClickMsg);
		}
		if (TargetBtn != null)
		{
			TargetBtn.SetOnClickCallback(OperateClickTarget);
		}
		if (OperateHostCon != null)
		{
			OperateHostCon.Show(false);
		}
		if (OperateMemberCon != null)
		{
			OperateMemberCon.Show(false);
		}
	}

	private void OperateClickInviteAllBtn()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null && UEGlobal.GetHostPlayer() != null)
		{
			List<TeamMember> memberList = UEGlobal.GetHostPlayer().Team.memberList;
			for (int i = 0; i < memberList.Count; i++)
			{
				hostMount.MountMultiInvite(memberList[i].roleid);
			}
		}
	}

	private void OperateClickCollect()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		UEHomeLandObjMan homeLandObjMan = UEGlobal.GetHomeLandObjMan();
		UELinkCoordBase uELinkCoordBase;
		if (homelandMan != null && homelandMan.GetHostHomeInfo() != null && homeLandObjMan != null && homelandMan.IsInHomeInstance())
		{
			if (homelandMan.CurrentHouseOwnerId != UEGlobal.GetHostPlayerID())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_ONLY_HOST_CAN_SEND_POS"));
				return;
			}
			Vector3 homeLandObjPos = homeLandObjMan.GetHomeLandObjPos(homelandMan.CurrentLandMarkTid, UEHomeLandObjType.Just_For_Pathfinding);
			uELinkCoordBase = UELinkCoordBase.CreateLinkItem(UEEditItemType.TeamCoord, homeLandObjPos, homelandMan.GetHostHomeInfo().world_id, 1);
			string text = UEGlobal.GetString("TEAM_GATHER") + uELinkCoordBase.GetText();
		}
		else
		{
			uELinkCoordBase = UELinkCoordBase.CreateLinkItem(UEEditItemType.TeamCoord, hostPlayer.GetPos(), UEGlobal.GetGameRun().GameWorld.InstanceID);
		}
		if (uELinkCoordBase != null)
		{
			string pszText = UEGlobal.GetString("TEAM_GATHER") + uELinkCoordBase.GetText();
			if (UEGlobal.GetChatMan() != null)
			{
				UEGlobal.GetChatMan().SendMsg(pszText, UENetDef.ChatChannel.TEAM, -1, -1);
			}
		}
	}

	private void OperateClickQuit()
	{
		if (UEGlobal.GetBloodArenaMan().IsInBloodArenaInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID_LEAVE"));
		}
		else
		{
			UEC2SDlv.TeamLeave();
		}
	}

	private void OperateClickDismiss()
	{
		if (teamData.TeamType == UETeam.Team_Type.Team_type_Freedom)
		{
			if (UEGlobal.GetBloodArenaMan().IsInBloodArenaInstance())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID_DISMISS"));
			}
			else
			{
				UEC2SDlv.TeamDismiss();
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_NOT_DISMISS"));
		}
	}

	private void OperateClickObserve()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
		TeamMember memberById = teamData.GetMemberById(dlgTeamMateCell.playerId);
		if (memberById != null)
		{
			string text = memberById.name.getString("UNICODE");
			UEObserveMan.Get().Name = text;
			UEObserveMan.Get().ObservePlayerId = dlgTeamMateCell.playerId;
			UEC2SCmd.CmdPlayerEquipDetail(dlgTeamMateCell.playerId);
		}
	}

	private void OperateClickDeliver()
	{
		DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
		if (dlgTeamMateCell.MemberStatus == UETeamMan.MEMBERSTATE.OFF_LINE)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_DELIVER_ERRO"));
		}
		else
		{
			UEC2SDlv.TeamAbdicate(dlgTeamMateCell.playerId);
		}
	}

	private void OperateClickKickout()
	{
		if (teamData.TeamType == UETeam.Team_Type.Team_type_Freedom)
		{
			if (UEGlobal.GetBloodArenaMan().IsInBloodArenaInstance())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID_KICK"));
				return;
			}
			DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
			UEC2SDlv.TeamKickOut(dlgTeamMateCell.playerId);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_NOT_KICKOUT"));
		}
	}

	private void OpearteClickFriend()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
		if (dlgTeamMateCell != null)
		{
			UEC2SDlv.AddFriend(dlgTeamMateCell.playerId);
		}
		FriendBtn.Show(false);
		if (MsgBtn != null)
		{
			MsgBtn.Show(true);
		}
	}

	private void OperateClickMsg()
	{
		DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
		if (dlgTeamMateCell != null)
		{
			DlgChatMain.ChatWithFriend(dlgTeamMateCell.playerId);
		}
	}

	private void OperateClickTarget()
	{
		DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
		if (!(dlgTeamMateCell != null))
		{
			return;
		}
		UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(dlgTeamMateCell.playerId);
		if (elsePlayer != null && elsePlayer.GetSelTarget() != 0)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.UCSelectTarget(elsePlayer.GetSelTarget(), true);
			}
		}
	}

	protected override void OnClickOuterArea()
	{
		if (isShowOperate)
		{
			DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
			if (dlgTeamMateCell != null)
			{
				HideOperate();
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateTeamList();
	}

	public void UpdateTeamList()
	{
		if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR)
		{
			if (_gridView != null)
			{
				_gridView.Init(0, CreateCell, SelectCell);
				_gridView.UpdateView();
				HideOperate();
			}
		}
		else
		{
			if (UEGlobal.GetHostPlayer() == null)
			{
				return;
			}
			teamData = UEGlobal.GetHostPlayer().Team;
			int num = 0;
			if (teamData == null)
			{
				num = 1;
			}
			else
			{
				num = teamData.memberList.Count;
				if (num >= 5)
				{
					num = 4;
				}
				if (teamData.GetLeaderId() == UEGlobal.GetHostPlayerID())
				{
					SetOperateState(true);
				}
				else
				{
					SetOperateState(false);
				}
			}
			memberIndex = 0;
			_gridView.Init(num, CreateCell, SelectCell);
			_gridView.UpdateView();
			if (!isShowOperate)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < num - 1; i++)
			{
				DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(i) as DlgTeamMateCell;
				if (dlgTeamMateCell != null && dlgTeamMateCell.playerId == selectRoleID)
				{
					flag = ((selectIndex != i) ? true : false);
					break;
				}
			}
			if (flag)
			{
				HideOperate();
			}
		}
	}

	private void CreateCell(DlgGridCell dlgGridcell, int index)
	{
		DlgTeamMateCell dlgTeamMateCell = dlgGridcell as DlgTeamMateCell;
		if (teamData != null && teamData.memberList.Count > memberIndex && teamData.memberList[memberIndex].roleid == UEGlobal.GetHostPlayerID())
		{
			memberIndex++;
		}
		if (teamData == null || teamData.memberList.Count <= memberIndex)
		{
			dlgTeamMateCell.SetData(null, 0L);
			return;
		}
		dlgTeamMateCell.SetData(teamData.memberList[memberIndex], teamData.GetLeaderId());
		dlgTeamMateCell.InitUI();
		memberIndex++;
	}

	private void SelectCell(DlgGridCell dlgGridcell, int index)
	{
		if (UEGlobal.IsServerCentral())
		{
			bool flag = false;
			UEDungeon dungeon = UEGlobal.GetDungeon();
			if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)
			{
				flag = true;
			}
			UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
			if (campBattleMan.IsInCampBattleMap())
			{
				flag = true;
			}
			if (!flag)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
				return;
			}
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			if (teamData == null)
			{
				return;
			}
			DlgTeamMateCell dlgTeamMateCell = dlgGridcell as DlgTeamMateCell;
			if (dlgTeamMateCell == null || dlgTeamMateCell.selectInfo == null || isTweenIng)
			{
				return;
			}
			isTweenIng = true;
			if (!isShowOperate)
			{
				ShowOperate(dlgTeamMateCell);
				return;
			}
			if (selectIndex == index)
			{
				HideOperate();
				return;
			}
			DlgTeamMateCell dlgTeamMateCell2 = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
			_tweenTranCon.from = dlgTeamMateCell2._tweenAnchorTo.transform;
			_tweenTranCon.to = dlgTeamMateCell._tweenAnchorTo.transform;
			_playTween2.resetOnPlay = true;
			_playTween2.Play(true);
			selectIndex = index;
			selectRoleID = dlgTeamMateCell.playerId;
			dlgTeamMateCell2.SetMemberInfoActive(true);
			dlgTeamMateCell.SetMemberInfoActive(false);
			if (MemberNameLabel != null)
			{
				MemberNameLabel.text = UEGlobal.GetPlayerName(dlgTeamMateCell.playerId, false);
			}
			SetFriendOperate(dlgTeamMateCell.playerId);
		}
	}

	private void ShowOperate(DlgTeamMateCell cell)
	{
		if (!(OperateHostCon == null) && !(OperateMemberCon == null) && !(_playTween1 == null))
		{
			OperateMemberCon.Show(true);
			OperateHostCon.Show(true);
			OperateMemberCon.transform.position = cell._tweenAnchorTo.transform.position;
			_tweenTranOper.from = cell._tweenAnchorFrom.transform;
			_tweenTranOper.to = cell._tweenAnchorTo.transform;
			EventDelegate item = new EventDelegate(this, "PlayTweenShowOver");
			_playTween1.onFinished.Clear();
			_playTween1.onFinished.Add(item);
			_playTween1.Play(true);
			cell.SetMemberInfoActive(false);
			cell.HideGahter();
			if (MemberNameLabel != null)
			{
				MemberNameLabel.text = UEGlobal.GetPlayerName(cell.playerId, false);
			}
			selectRoleID = cell.playerId;
			selectIndex = cell.Index;
			SetFriendOperate(cell.playerId);
		}
	}

	private void SetFriendOperate(long friendID)
	{
		UEFriendMan.FRIEND fRIEND = ((UEGlobal.GetFriendMan() == null) ? null : UEGlobal.GetFriendMan().GetFriendByID(friendID));
		if (fRIEND != null)
		{
			if (FriendBtn != null)
			{
				FriendBtn.Show(false);
			}
			if (MsgBtn != null)
			{
				MsgBtn.Show(true);
			}
		}
		else
		{
			if (FriendBtn != null)
			{
				FriendBtn.Show(true);
			}
			if (MsgBtn != null)
			{
				MsgBtn.Show(false);
			}
		}
	}

	public void HideOperate()
	{
		if (OperateHostCon == null || OperateMemberCon == null)
		{
			return;
		}
		if (isShowOperate && _playTween1 != null)
		{
			DlgTeamMateCell dlgTeamMateCell = _gridView.GetCell(selectIndex) as DlgTeamMateCell;
			if (dlgTeamMateCell != null)
			{
				dlgTeamMateCell.SetMemberInfoActive(true);
			}
			EventDelegate item = new EventDelegate(this, "PlayTweenHideOver");
			_playTween1.onFinished.Clear();
			_playTween1.onFinished.Add(item);
			_playTween1.Play(false);
		}
		selectRoleID = 0L;
		selectIndex = -1;
	}

	private void SetOperateState(bool isLeader)
	{
		if (isLeader)
		{
			InviteAllBtn.Show(true);
			CollectBtn.Show(true);
			DismissBtn.Show(true);
			DeliverBtn.Show(true);
			KickoutBtn.Show(true);
		}
		else
		{
			InviteAllBtn.Show(false);
			CollectBtn.Show(false);
			DismissBtn.Show(false);
			DeliverBtn.Show(false);
			KickoutBtn.Show(false);
		}
	}

	public void RefreshMemberInfo(RpcDataVector<TeamMemberInfo> infos)
	{
		for (int i = 0; i < infos.Count; i++)
		{
			TeamMemberInfo teamMemberInfo = infos[i] as TeamMemberInfo;
			DlgTeamMateCell cellByRoleId = GetCellByRoleId(teamMemberInfo.roleid);
			if (cellByRoleId != null)
			{
				cellByRoleId.RefreshMemberInfo(teamMemberInfo);
				cellByRoleId.RefreshDistance();
			}
		}
	}

	public void RefreshMember(long roleid)
	{
		DlgTeamMateCell cellByRoleId = GetCellByRoleId(roleid);
		if (cellByRoleId != null)
		{
			cellByRoleId.RefreshMember();
		}
	}

	public void RefreshLeader(long newLeaderId)
	{
		List<DlgGridCell> cellList = _gridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			(cellList[i] as DlgTeamMateCell).RefreshLeader(newLeaderId);
		}
		bool operateState = UEGlobal.GetHostPlayerID() == newLeaderId;
		SetOperateState(operateState);
	}

	public void OnOffLine(long roleId, int lineId)
	{
		List<DlgGridCell> cellList = _gridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgTeamMateCell dlgTeamMateCell = cellList[i] as DlgTeamMateCell;
			if (dlgTeamMateCell.playerId == roleId)
			{
				dlgTeamMateCell.SetLineState(lineId);
			}
		}
	}

	private DlgTeamMateCell GetCellByRoleId(long roleId)
	{
		List<DlgGridCell> cellList = _gridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			if ((cellList[i] as DlgTeamMateCell).playerId == roleId)
			{
				return cellList[i] as DlgTeamMateCell;
			}
		}
		return null;
	}

	private void PlayTweenShowOver()
	{
		isShowOperate = true;
		isTweenIng = false;
	}

	private void PlayTweenHideOver()
	{
		isShowOperate = false;
		isTweenIng = false;
		OperateMemberCon.Show(false);
		OperateHostCon.Show(false);
	}

	private void PlayTweenOverMember()
	{
		isTweenIng = false;
	}

	public void ReceiveGatherInfo(ChatMsg msg)
	{
		if (isShowOperate)
		{
			HideOperate();
		}
		if (!(_gridView != null))
		{
			return;
		}
		List<DlgGridCell> cellList = _gridView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgTeamMateCell dlgTeamMateCell = cellList[i] as DlgTeamMateCell;
			if (dlgTeamMateCell != null && dlgTeamMateCell.IsLeader)
			{
				dlgTeamMateCell.ShowGather(msg);
			}
		}
	}

	public void Clear()
	{
		teamData = null;
		if (_gridView != null)
		{
			_gridView.Clear();
		}
		HideOperate();
	}

	private void ClearCellCreate(DlgGridCell cell, int index)
	{
		DlgTeamMateCell dlgTeamMateCell = cell as DlgTeamMateCell;
		if (dlgTeamMateCell != null)
		{
			dlgTeamMateCell.SetData(null, 0L);
		}
	}
}
