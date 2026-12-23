using UEPlayerDef;
using UnityEngine;

public class DlgTargetMenu : DlgPanel
{
	public DlgButton _observeBtn;

	public DlgButton _friendInviteBtn;

	public DlgButton _friendMsgBtn;

	public DlgButton _leagueInviteBtn;

	public DlgButton _teamInviteBtn;

	public DlgButton _unSelectBtn;

	public DlgButton _hugBtn;

	public DlgButton _mailBtn;

	public DlgButton _engagedBtn;

	public DlgButton _pkInviteBtn;

	public DlgButton _MountInviteBtn;

	public DlgButton _MountRequestBtn;

	private long mPlayerID;

	private string mPlayerName;

	private float mDuelInvitaDist = 20f;

	private UECounter mCounter = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		mCounter.period = 500u;
		mCounter.pause = false;
		mCounter.Reset(true);
		_observeBtn.SetOnClickCallback(OnObserverClick);
		_friendInviteBtn.SetOnClickCallback(OnFriendInviteClick);
		_friendMsgBtn.SetOnClickCallback(OnFriendMsgClick);
		_leagueInviteBtn.SetOnClickCallback(OnLeagueInviteClick);
		_teamInviteBtn.SetOnClickCallback(OnTeamInviteClick);
		_unSelectBtn.SetOnClickCallback(OnUnselectClick);
		_hugBtn.SetOnClickCallback(OnHugClick);
		if (_engagedBtn != null)
		{
			_engagedBtn.SetOnClickCallback(OnEngagedClick);
		}
		if (_mailBtn != null)
		{
			_mailBtn.SetOnClickCallback(MailBtnOnClick);
		}
		if (_pkInviteBtn != null)
		{
			_pkInviteBtn.SetOnClickCallback(PKInviteBtnOnClick);
		}
		if (_MountInviteBtn != null)
		{
			_MountInviteBtn.SetOnClickCallback(OnMountInviteClick);
		}
		if (_MountRequestBtn != null)
		{
			_MountRequestBtn.SetOnClickCallback(OnMountRequestClick);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null || !mCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			return;
		}
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (_engagedBtn != null && hostMerry != null)
		{
			_engagedBtn.Show(hostMerry.CanShowEngaged(mPlayerID));
		}
		if (_MountInviteBtn != null && _MountRequestBtn != null)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostPlayer != null && hostMount != null)
			{
				bool flag = hostPlayer.MountID != 0;
				_MountInviteBtn.Show(flag);
				_MountRequestBtn.Show(!flag);
			}
		}
		mCounter.Reset();
	}

	private void OnMountInviteClick()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.MountMultiInvite(mPlayerID);
			Hide();
		}
	}

	private void OnMountRequestClick()
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			hostMount.MountMultiRequest(mPlayerID);
			Hide();
		}
	}

	private void MailBtnOnClick()
	{
		DlgMailEdit dlgMailEdit = UEGlobal.GetUIMan().OpenDialog<DlgMailEdit>();
		if (dlgMailEdit != null)
		{
			dlgMailEdit.SetReceiver(mPlayerID, mPlayerName);
		}
		Hide();
	}

	public void SetPlayer(long playerID)
	{
		mPlayerID = playerID;
		mPlayerName = UEGlobal.GetPlayerName(playerID, false);
		UEFriendMan.FRIEND fRIEND = ((UEGlobal.GetFriendMan() == null) ? null : UEGlobal.GetFriendMan().GetFriendByID(mPlayerID));
		if (fRIEND != null)
		{
			_friendInviteBtn.Show(false);
			_friendMsgBtn.Show(true);
		}
		else
		{
			_friendInviteBtn.Show(true);
			_friendMsgBtn.Show(false);
		}
	}

	private void OnObserverClick()
	{
		Hide();
		UEObserveMan.Get().Name = mPlayerName;
		UEObserveMan.Get().ObservePlayerId = mPlayerID;
		UEC2SCmd.CmdPlayerEquipDetail(mPlayerID);
	}

	private void OnFriendInviteClick()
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
		UEC2SDlv.AddFriend(mPlayerID);
		Hide();
	}

	private void OnFriendMsgClick()
	{
		DlgChatMain.ChatWithFriend(mPlayerID);
		Hide();
	}

	private void OnLeagueInviteClick()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null || hostLeague.GetId() == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_NO_LEAGUE"));
		}
		else
		{
			if (UEGlobal.GetPlayerInfoCache() == null)
			{
				return;
			}
			UEPlayerInfo playerInfo = UEGlobal.GetPlayerInfoCache().GetPlayerInfo(mPlayerID);
			string playerName = UEGlobal.GetPlayerInfoCache().GetPlayerName(mPlayerID);
			if (playerInfo != null && playerInfo.leagueID > 0)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_ALREADY_IN"), playerName));
				return;
			}
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueInvite(mPlayerID);
			}
			Hide();
		}
	}

	private void OnTeamInviteClick()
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
		UEC2SDlv.TeamInvite(mPlayerID);
		Hide();
	}

	private void OnUnselectClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.UNSelectTarget();
		}
		Hide();
	}

	private void OnHugClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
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
		if (hostPlayer.Level < 28)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_LOWLEVEL"));
			return;
		}
		if (hostPlayer.IsDead())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_DEAD"));
			return;
		}
		if (hostPlayer.IsPathMoving())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_PATHMOVING"));
			return;
		}
		if (hostPlayer.BindMode == BIND_MODE.BIND_HUG || hostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_HUGGING"));
			return;
		}
		if (hostPlayer.PrepareFighting)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_FIGHING"));
			return;
		}
		if (hostPlayer.ChangedShapeConf != null && hostPlayer.ChangedShapeConf.transform_type != 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_CHANGING"));
			return;
		}
		if (hostPlayer.isRidingMultiMountWithOther())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_MULTI_MOUNTING"));
			return;
		}
		if (hostPlayer.furnitureInteract != null && hostPlayer.furnitureInteract.isInFurnitureInteraction())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_SELF_FURNITURE_INTERACTION"));
			return;
		}
		UEPlayer elsePlayer = UEGlobal.GetElsePlayer(mPlayerID);
		if (elsePlayer != null)
		{
			if (elsePlayer.Level < 28)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_LOWLEVEL"));
				return;
			}
			if (elsePlayer.IsDead())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_DEAD"));
				return;
			}
			if (elsePlayer.IsPathMoving())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_PATHMOVING"));
				return;
			}
			if (elsePlayer.BindMode == BIND_MODE.BIND_HUG || elsePlayer.BindMode == BIND_MODE.BIND_HUGGED)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_HUGGING"));
				return;
			}
			if (elsePlayer.Fighting)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_FIGHING"));
				return;
			}
			if (elsePlayer.ChangedShapeConf != null && elsePlayer.ChangedShapeConf.transform_type != 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_CHANGING"));
				return;
			}
			if (elsePlayer.DistToHostH > 5f)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TOO_FAR"));
				return;
			}
			if (elsePlayer.isRidingMultiMountWithOther())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_MULTI_MOUNTING"));
				return;
			}
			if (elsePlayer.furnitureInteract != null && elsePlayer.furnitureInteract.isInFurnitureInteraction())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HUG_CANNOT_TARGET_FURNITURE_INTERACTION"));
				return;
			}
			UEC2SCmd.CmdBindPlayerInvite(mPlayerID);
			string msg = string.Format(UEGlobal.GetString("HUG_REQUEST_SEND"), UEGlobal.GetPlayerName(mPlayerID, true));
			UEGlobal.ShowNotify(msg);
			UEGlobal.AddChatMessage(msg, UENetDef.ChatChannel.SYSTEM, -1L, null, 0, 0, null, -1L);
			Hide();
		}
	}

	private void OnEngagedClick()
	{
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if ((hostMerry == null || hostMerry.CanDoMarryOp()) && hostMerry != null && hostMerry.CanShowEngaged(mPlayerID, true))
		{
			DlgMarryEngaged dlgMarryEngaged = UEGlobal.GetUIMan().OpenDialog<DlgMarryEngaged>();
			if (dlgMarryEngaged != null)
			{
				dlgMarryEngaged.SetInfo(true, mPlayerID);
			}
		}
	}

	private void PKInviteBtnOnClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEPlayer elsePlayer = UEGlobal.GetElsePlayer(mPlayerID);
		if (hostPlayer == null || elsePlayer == null)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && homelandMan.IsInHomeInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANNOT_PK"));
			return;
		}
		if (homelandMan != null && homelandMan.IsInHomeMap(UEGlobal.GetCurWorld().InstanceID))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_LAND_CANNOT_PK"));
			return;
		}
		int player_duel_level_req = specialIDConfig.player_duel_level_req;
		if (hostPlayer.Level < player_duel_level_req)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUEL_HOST_LOW_LEVEL"), player_duel_level_req));
			return;
		}
		if (elsePlayer.Level < player_duel_level_req)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUEL_TARGET_LOW_LEVEL"), player_duel_level_req));
			return;
		}
		if (hostPlayer.DuelInfo.DuelState != UEPlayer.DUEL_INFO.DUEL_STATE.STATE_NONE)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_HOST_IN_DUEL"));
			return;
		}
		if (hostPlayer.Fighting)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_HOST_IN_FIGHTING"));
			return;
		}
		if (elsePlayer.Fighting)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_TARGET_IN_FIGHTING"));
			return;
		}
		if (!hostPlayer.CanDo(UEHostPlayer.CANDO_WORK.DUEL))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_CANNOT_DO_NOW"));
			return;
		}
		if (elsePlayer.DistToHost > mDuelInvitaDist)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_REQUEST_TWO_FAR"));
			return;
		}
		if (elsePlayer.isRidingMultiMountWithOther())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_TARGET_IN_MULTIMOUNT"));
			return;
		}
		if (elsePlayer.furnitureInteract != null && elsePlayer.furnitureInteract.isInFurnitureInteraction())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_TARGET_IN_FURNITURE_INTERACTION"));
			return;
		}
		if (elsePlayer.DuelInfo != null && elsePlayer.DuelInfo.DuelState != UEPlayer.DUEL_INFO.DUEL_STATE.STATE_NONE)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUEL_TARGET_DUELING"));
			return;
		}
		UEC2SCmd.CmdDuelRequest(mPlayerID);
		Hide();
	}
}
