using GNET;

public class UEBattleMan : UETeamPlatformBaseMan
{
	public enum BATTLE_FACTION
	{
		ATTACK = 0,
		DEFENCE = 1
	}

	public const uint BATTLE_INSTANCEID = 6779u;

	public const uint BATTLE_ID = 6899u;

	public const uint FESTIVAL_BATTLE_ID = 9105u;

	public int MyFaction;

	public int Score;

	public int Mine_num;

	public int Kill_player_num;

	public int Kill_npc_num;

	public int Death_num;

	public int AttackerScore;

	public int AttackerKillPlayerNum;

	public int DefencerScore;

	public int DefencerKillPlayerNum;

	public int selected_batch = -1;

	public UEBattleMan()
		: base(PlatformType.BATTLE_INSTANCE)
	{
	}

	public DYNAMIC_INSTANCE_CONFIG GetBattleInstanceConfig(uint configId)
	{
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData(GetInstanceId(configId), ID_SPACE.ID_SPACE_CONFIG, out dt) as DYNAMIC_INSTANCE_CONFIG;
	}

	public BATTLE_FIELD_CONFIG GetBattleFieldConfig(uint configId)
	{
		DATA_TYPE dt;
		return UEGlobal.GetDataMan().GetData(configId, ID_SPACE.ID_SPACE_CONFIG, out dt) as BATTLE_FIELD_CONFIG;
	}

	public uint GetInstanceId(uint configId)
	{
		BATTLE_FIELD_CONFIG battleFieldConfig = GetBattleFieldConfig(configId);
		if (battleFieldConfig != null)
		{
			return (uint)battleFieldConfig.instance_id;
		}
		return 0u;
	}

	public override void RegisterRe(PlatformRegister_Re p)
	{
		base.RegisterRe(p);
		RegisterInfo registerInfo = GetRegisterInfo((uint)p.tid);
		registerInfo.type = ClientPlatformType.Battle_INSTANCE;
		if (p.tid == GetInstanceId(6899u))
		{
			DlgBattle dialog = UEGlobal.GetUIMan().GetDialog<DlgBattle>();
			if (dialog != null)
			{
				dialog.RefreshRegisterState();
			}
		}
		else if (p.tid == GetInstanceId(9105u))
		{
			DlgActivityFestivalBattle dialog2 = UEGlobal.GetUIMan().GetDialog<DlgActivityFestivalBattle>();
			if (dialog2 != null)
			{
				dialog2.RefreshRegisterState();
			}
		}
	}

	public override void ReceiveError(PlatformRegister_Re p)
	{
		base.ReceiveError(p);
		switch (p.retcode)
		{
		case 130:
		{
			string playerName2 = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("ARENA_MEMBER_FAILED"), playerName2));
			break;
		}
		case 121:
		{
			string playerName = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(playerName + UEGlobal.GetString("ROLE_NOT_IN_LINE"));
			break;
		}
		case 115:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		default:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		}
	}

	public TeamPlatform_STATE GetBattleState(uint instanceId)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i] != null && RegisterInfoList[i].instanceId == instanceId)
			{
				return RegisterInfoList[i].state;
			}
		}
		return TeamPlatform_STATE.UnRegister;
	}

	public override bool CheckCanRegister(uint instanceId)
	{
		if (instanceId == GetInstanceId(6899u) && !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_BATTLE))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_SWITCH_CLOSE"));
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BATTLE_TEAM_REGISTE_ERRO"));
			return false;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon == null || dungeon.CheckRegister(instanceId, true) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		return true;
	}

	public void CallbackVital(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
		}
	}

	protected override void DungeonCancel(uint tid, bool isRegist)
	{
		base.DungeonCancel(tid, isRegist);
		if (tid == GetInstanceId(6899u))
		{
			DlgBattle dialog = UEGlobal.GetUIMan().GetDialog<DlgBattle>();
			if (dialog != null)
			{
				dialog.RefreshRegisterState();
			}
		}
		else if (tid == GetInstanceId(9105u))
		{
			DlgActivityFestivalBattle dialog2 = UEGlobal.GetUIMan().GetDialog<DlgActivityFestivalBattle>();
			if (dialog2 != null)
			{
				dialog2.RefreshRegisterState();
			}
		}
		DlgTeamWaiting dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTeamWaiting>();
		if (dialog3 != null)
		{
			dialog3.UpdateTeamInfo();
		}
	}

	public override void RegisterCancelRe(PlatformCancel_Re re)
	{
		if (re.tid == 0 && RegisterInfoList.Count > 0)
		{
			re.tid = (int)RegisterInfoList[0].instanceId;
		}
		base.RegisterCancelRe(re);
	}

	public override void DoRegisterCancel(uint InstanceInfo)
	{
		switch (GetBattleState(InstanceInfo))
		{
		case TeamPlatform_STATE.MatchOk:
		case TeamPlatform_STATE.Ready:
		case TeamPlatform_STATE.AllReady:
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_CANCEL_ERRO"));
			break;
		case TeamPlatform_STATE.UnRegister:
			break;
		default:
			base.DoRegisterCancel(InstanceInfo);
			break;
		}
	}
}
