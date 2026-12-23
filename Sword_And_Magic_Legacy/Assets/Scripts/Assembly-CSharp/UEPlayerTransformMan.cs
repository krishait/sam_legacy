using System.Collections.Generic;
using GNET;

public class UEPlayerTransformMan : UETeamPlatformBaseMan
{
	public class PlayerScoreInfo
	{
		public long roleId;

		public string name;

		public byte level;

		public byte prof;

		public byte gender;

		public int src_cluster_id;

		public int score;

		public byte kill_player_num;

		public byte death_num;

		public int rank;

		public PlayerScoreInfo()
		{
			roleId = -2147483648L;
			name = string.Empty;
			level = byte.MaxValue;
			prof = byte.MaxValue;
			gender = byte.MaxValue;
			src_cluster_id = int.MinValue;
			score = 0;
			kill_player_num = 0;
			death_num = 0;
			rank = -1;
		}

		public bool IsPlayerInfoValid()
		{
			if (roleId < 0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			if (level == byte.MaxValue)
			{
				return false;
			}
			if (prof == byte.MaxValue)
			{
				return false;
			}
			if (gender == byte.MaxValue)
			{
				return false;
			}
			if (src_cluster_id < 0)
			{
				return false;
			}
			return true;
		}

		public void SyncPlayerInfo(UEGSS2CPlayerTransformInstStart.Player_Transform_Start_Player_Info info)
		{
			if (info != null)
			{
				roleId = info.roleId;
				name = info.name;
				level = info.level;
				prof = info.prof;
				gender = info.gender;
				src_cluster_id = info.src_cluster_id;
			}
		}

		public void SyncPlayerInfo(UEGSS2CPlayerTransformKillInfo.Player_Transform_Kill_Info info, bool isSyncScore = false, bool isKiller = false)
		{
			if (info == null)
			{
				return;
			}
			roleId = info.roleId;
			name = info.name;
			level = info.level;
			prof = info.prof;
			gender = info.gender;
			src_cluster_id = info.src_cluster_id;
			if (!isSyncScore)
			{
				return;
			}
			if (isKiller)
			{
				if (UEGlobal.GetPlayerTransformMan() != null)
				{
					score += UEGlobal.GetPlayerTransformMan().GetScoreBykill();
					kill_player_num++;
				}
				else
				{
					score++;
					kill_player_num++;
				}
			}
			else
			{
				death_num++;
			}
		}

		public void SyncPlayerInfo(UEGSS2CPlayerTransformInstInfo.Player_Transform_Player_Info info)
		{
			if (info != null)
			{
				roleId = info.roleId;
				name = info.name;
				level = info.level;
				prof = info.prof;
				gender = info.gender;
				src_cluster_id = info.src_cluster_id;
				score = info.score;
				kill_player_num = info.kill_player_num;
				death_num = info.death_num;
			}
		}

		public void SyncPlayerInfo(UEGSS2CPlayerTransformInstResult.Player_Transform_Result_Player_Info info)
		{
			if (info != null)
			{
				roleId = info.roleId;
				name = info.name;
				level = info.level;
				prof = info.prof;
				gender = info.gender;
				src_cluster_id = info.src_cluster_id;
				score = info.score;
				kill_player_num = info.kill_player_num;
				death_num = info.death_num;
				rank = info.rank;
			}
		}
	}

	public const int PLAYER_TRANSFORM_INST_ID = 13807;

	public const int PLAYER_TRANSFORM_CONFIG_ID = 13810;

	private PLAYER_TRANSFORM_CONFIG config;

	private Dictionary<long, PlayerScoreInfo> scoreInfos = new Dictionary<long, PlayerScoreInfo>();

	public UEPlayerTransformMan()
		: base(PlatformType.TRANSFORM_INSTANCE)
	{
		DATA_TYPE dt;
		config = UEGlobal.GetDataMan().GetData(13810u, ID_SPACE.ID_SPACE_CONFIG, out dt) as PLAYER_TRANSFORM_CONFIG;
		scoreInfos.Clear();
	}

	public void CancelRegister()
	{
		switch (GetPlayerTransformState())
		{
		case TeamPlatform_STATE.MatchOk:
		case TeamPlatform_STATE.Ready:
		case TeamPlatform_STATE.AllReady:
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_CANCEL_ERRO"));
			break;
		case TeamPlatform_STATE.UnRegister:
			break;
		default:
			DoRegisterCancel(13807u);
			break;
		}
	}

	public bool PlayerTransformRegister()
	{
		if (UEGlobal.GetGame() != null)
		{
			UELocalInfo localInfo = UEGlobal.GetGame().LocalInfo;
			PING_STATE pING_STATE = PING_STATE.GOOD;
			if (localInfo != null)
			{
				float ping = 0f;
				pING_STATE = localInfo.GetPingPercent(ref ping);
			}
			if (CheckCanRegister(13807u))
			{
				if (pING_STATE >= PING_STATE.MIDDLE_LOWER)
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("PLAYER_TRANSFORM_LOW_NET"), string.Empty, RegisterConfirm);
					return false;
				}
				DoRegister(13807u);
				return true;
			}
		}
		return false;
	}

	private void RegisterConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			DoRegister(13807u);
		}
	}

	public PLAYER_TRANSFORM_CONFIG.Player_Transform_AwardInfo GetPlayerTransformAwardInfoByRank(int rank)
	{
		if (rank < 0)
		{
			return null;
		}
		if (config == null || config.award_infos == null)
		{
			return null;
		}
		PLAYER_TRANSFORM_CONFIG.Player_Transform_AwardInfo player_Transform_AwardInfo = null;
		for (int i = 0; i < config.award_infos.Length; i++)
		{
			player_Transform_AwardInfo = config.award_infos[i];
			if (player_Transform_AwardInfo != null && rank <= player_Transform_AwardInfo.threshold)
			{
				return player_Transform_AwardInfo;
			}
		}
		return null;
	}

	public int GetScoreBykill()
	{
		if (config != null)
		{
			return config.killer_score;
		}
		return 1;
	}

	public PlayerScoreInfo GetHostScoreInfo()
	{
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		PlayerScoreInfo value;
		if (scoreInfos != null && scoreInfos.TryGetValue(hostPlayerID, out value) && value.IsPlayerInfoValid())
		{
			return value;
		}
		return null;
	}

	public List<PlayerScoreInfo> GetAllCurrentPlayerInfos()
	{
		if (scoreInfos != null)
		{
			List<PlayerScoreInfo> list = new List<PlayerScoreInfo>();
			Dictionary<long, PlayerScoreInfo>.Enumerator enumerator = scoreInfos.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.IsPlayerInfoValid())
				{
					list.Add(enumerator.Current.Value);
				}
			}
			return list;
		}
		return null;
	}

	public override void RegisterRe(PlatformRegister_Re p)
	{
		base.RegisterRe(p);
		RegisterInfo registerInfo = GetRegisterInfo((uint)p.tid);
		registerInfo.type = ClientPlatformType.TRANSFORM_INSTANCE;
		DlgPlayerTransform dialog = UIManager.Instance.GetDialog<DlgPlayerTransform>();
		if (dialog != null)
		{
			dialog.ReFreshRegisterState();
		}
	}

	public override void RegisterCancelRe(PlatformCancel_Re re)
	{
		if (re.tid == 0 && RegisterInfoList.Count > 0)
		{
			re.tid = (int)RegisterInfoList[0].instanceId;
		}
		base.RegisterCancelRe(re);
		DlgPlayerTransform dialog = UIManager.Instance.GetDialog<DlgPlayerTransform>();
		if (dialog != null)
		{
			dialog.ReFreshRegisterState();
		}
	}

	public override void ReceiveError(PlatformRegister_Re p)
	{
		base.ReceiveError(p);
	}

	public override void ClearAllInfo()
	{
		base.ClearAllInfo();
		UEGlobal.GetUIMan().CloseDialog<DlgPlayerTransform>();
	}

	public TeamPlatform_STATE GetPlayerTransformState()
	{
		if (RegisterInfoList.Count == 0)
		{
			return TeamPlatform_STATE.UnRegister;
		}
		return RegisterInfoList[0].state;
	}

	public override bool CheckCanRegister(uint instanceId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_TEAM_REGISTER_FORBID"));
			return false;
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_INDUNGEON_REGISTER_FORBID"));
			return false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CURRENT_PLACE_REGISTER_FORBID"));
			return false;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.CheckRegister(13807u, true) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		if (GetPlayerTransformState() != TeamPlatform_STATE.UnRegister)
		{
			return false;
		}
		return true;
	}

	public void OnInstStartCmd(UEGSS2CPlayerTransformInstStart cmd)
	{
		if (cmd == null || cmd.playerInfos == null)
		{
			return;
		}
		scoreInfos.Clear();
		if (cmd.playerInfos == null || cmd.playerInfos.Length <= 0)
		{
			return;
		}
		UEGSS2CPlayerTransformInstStart.Player_Transform_Start_Player_Info player_Transform_Start_Player_Info = null;
		PlayerScoreInfo playerScoreInfo = null;
		int i = 0;
		for (int num = cmd.playerInfos.Length; i < num; i++)
		{
			player_Transform_Start_Player_Info = cmd.playerInfos[i];
			if (player_Transform_Start_Player_Info == null)
			{
				continue;
			}
			if (scoreInfos.ContainsKey(player_Transform_Start_Player_Info.roleId))
			{
				playerScoreInfo = scoreInfos[player_Transform_Start_Player_Info.roleId];
				if (playerScoreInfo != null)
				{
					playerScoreInfo.SyncPlayerInfo(player_Transform_Start_Player_Info);
					continue;
				}
				playerScoreInfo = new PlayerScoreInfo();
				playerScoreInfo.SyncPlayerInfo(player_Transform_Start_Player_Info);
				scoreInfos[player_Transform_Start_Player_Info.roleId] = playerScoreInfo;
			}
			else
			{
				playerScoreInfo = new PlayerScoreInfo();
				playerScoreInfo.SyncPlayerInfo(player_Transform_Start_Player_Info);
				scoreInfos[player_Transform_Start_Player_Info.roleId] = playerScoreInfo;
			}
		}
	}

	public void OnKillInfoCmd(UEGSS2CPlayerTransformKillInfo cmd)
	{
		if (cmd == null || config == null)
		{
			return;
		}
		if (cmd.killer != null)
		{
			if (scoreInfos.ContainsKey(cmd.killer.roleId))
			{
				PlayerScoreInfo playerScoreInfo = scoreInfos[cmd.killer.roleId];
				if (playerScoreInfo != null)
				{
					playerScoreInfo.SyncPlayerInfo(cmd.killer, true, true);
				}
				else
				{
					playerScoreInfo = new PlayerScoreInfo();
					playerScoreInfo.SyncPlayerInfo(cmd.killer, true, true);
					scoreInfos[playerScoreInfo.roleId] = playerScoreInfo;
				}
			}
			else
			{
				PlayerScoreInfo playerScoreInfo2 = new PlayerScoreInfo();
				playerScoreInfo2.SyncPlayerInfo(cmd.killer, true, true);
				scoreInfos[playerScoreInfo2.roleId] = playerScoreInfo2;
			}
		}
		if (cmd.victim == null)
		{
			return;
		}
		if (scoreInfos.ContainsKey(cmd.victim.roleId))
		{
			PlayerScoreInfo playerScoreInfo3 = scoreInfos[cmd.victim.roleId];
			if (playerScoreInfo3 != null)
			{
				playerScoreInfo3.SyncPlayerInfo(cmd.victim, true);
				return;
			}
			playerScoreInfo3 = new PlayerScoreInfo();
			playerScoreInfo3.SyncPlayerInfo(cmd.victim, true);
			scoreInfos[playerScoreInfo3.roleId] = playerScoreInfo3;
		}
		else
		{
			PlayerScoreInfo playerScoreInfo4 = new PlayerScoreInfo();
			playerScoreInfo4.SyncPlayerInfo(cmd.victim, true);
			scoreInfos[playerScoreInfo4.roleId] = playerScoreInfo4;
		}
	}

	public void OnSyncScoreCmd(UEGSS2CPlayerTransformInstInfo cmd)
	{
		if (cmd == null || cmd.playerInfos == null)
		{
			return;
		}
		scoreInfos.Clear();
		if (cmd.playerInfos == null || cmd.playerInfos.Length <= 0)
		{
			return;
		}
		UEGSS2CPlayerTransformInstInfo.Player_Transform_Player_Info player_Transform_Player_Info = null;
		PlayerScoreInfo playerScoreInfo = null;
		int i = 0;
		for (int num = cmd.playerInfos.Length; i < num; i++)
		{
			player_Transform_Player_Info = cmd.playerInfos[i];
			if (player_Transform_Player_Info == null)
			{
				continue;
			}
			if (scoreInfos.ContainsKey(player_Transform_Player_Info.roleId))
			{
				playerScoreInfo = scoreInfos[player_Transform_Player_Info.roleId];
				if (playerScoreInfo != null)
				{
					playerScoreInfo.SyncPlayerInfo(player_Transform_Player_Info);
					continue;
				}
				playerScoreInfo = new PlayerScoreInfo();
				playerScoreInfo.SyncPlayerInfo(player_Transform_Player_Info);
				scoreInfos[player_Transform_Player_Info.roleId] = playerScoreInfo;
			}
			else
			{
				playerScoreInfo = new PlayerScoreInfo();
				playerScoreInfo.SyncPlayerInfo(player_Transform_Player_Info);
				scoreInfos[player_Transform_Player_Info.roleId] = playerScoreInfo;
			}
		}
	}

	public void OnResultCmd(UEGSS2CPlayerTransformInstResult cmd)
	{
		if (cmd == null || cmd.playerInfos == null)
		{
			return;
		}
		scoreInfos.Clear();
		if (cmd.playerInfos == null || cmd.playerInfos.Length <= 0)
		{
			return;
		}
		UEGSS2CPlayerTransformInstResult.Player_Transform_Result_Player_Info player_Transform_Result_Player_Info = null;
		PlayerScoreInfo playerScoreInfo = null;
		int i = 0;
		for (int num = cmd.playerInfos.Length; i < num; i++)
		{
			player_Transform_Result_Player_Info = cmd.playerInfos[i];
			if (player_Transform_Result_Player_Info == null)
			{
				continue;
			}
			if (scoreInfos.ContainsKey(player_Transform_Result_Player_Info.roleId))
			{
				playerScoreInfo = scoreInfos[player_Transform_Result_Player_Info.roleId];
				if (playerScoreInfo != null)
				{
					playerScoreInfo.SyncPlayerInfo(player_Transform_Result_Player_Info);
					continue;
				}
				playerScoreInfo = new PlayerScoreInfo();
				playerScoreInfo.SyncPlayerInfo(player_Transform_Result_Player_Info);
				scoreInfos[player_Transform_Result_Player_Info.roleId] = playerScoreInfo;
			}
			else
			{
				playerScoreInfo = new PlayerScoreInfo();
				playerScoreInfo.SyncPlayerInfo(player_Transform_Result_Player_Info);
				scoreInfos[player_Transform_Result_Player_Info.roleId] = playerScoreInfo;
			}
		}
	}
}
