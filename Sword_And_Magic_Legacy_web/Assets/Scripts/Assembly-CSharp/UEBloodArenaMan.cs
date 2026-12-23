using System;
using GNET;

public class UEBloodArenaMan : UETeamPlatformBaseMan
{
	public const uint BLOOD_INSTANCE_ID = 9681u;

	public const uint BLOOD_CONFIG_ID = 9672u;

	public const int BLOOD_MAP_ID = 177;

	private static BLOOD_ARENA_CONFIG blood_config;

	private int section_count = 8;

	private BLOOD_ARENA_SECTION_CONFIG[] section_configs;

	private static long passdata;

	private static long passdata_today;

	public const int MaxTeamMember = 3;

	public static int Cash_Per_Token = 1;

	private long[] npc_sorted_ids;

	private string[] npc_sorted_names;

	public UEBloodArenaMan()
		: base(PlatformType.BLOOD_INSTANCE)
	{
		passdata = 0L;
		passdata_today = 0L;
		BLOOD_ARENA_CONFIG bloodArenaConfig = GetBloodArenaConfig();
		if (bloodArenaConfig != null)
		{
			Cash_Per_Token = bloodArenaConfig.bind_cash_per_token;
			section_count = bloodArenaConfig.section_num;
			section_configs = new BLOOD_ARENA_SECTION_CONFIG[section_count];
		}
		else
		{
			Cash_Per_Token = 1;
		}
		if (section_configs == null)
		{
			section_configs = new BLOOD_ARENA_SECTION_CONFIG[section_count];
		}
	}

	public void BloodArenaCancel()
	{
		if (UEGlobal.GetBloodArenaMan().GetArenaState() == TeamPlatform_STATE.MatchOk || UEGlobal.GetBloodArenaMan().GetArenaState() == TeamPlatform_STATE.Ready || UEGlobal.GetBloodArenaMan().GetArenaState() == TeamPlatform_STATE.AllReady)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_CANCEL_ERRO"));
		}
		else if (UEGlobal.GetBloodArenaMan().GetArenaState() != TeamPlatform_STATE.UnRegister)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_ONLY_LEADER"));
			}
			else
			{
				DoRegisterCancel(9681u);
			}
		}
	}

	public bool BloodArenaRegister()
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
			if (pING_STATE >= PING_STATE.MIDDLE_LOWER)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("BLOOD_LOW_NET"), UEGlobal.GetString("BLOOD_WAR"), RegisterConfirm);
				return false;
			}
			DoRegister(9681u);
			return true;
		}
		return false;
	}

	private void RegisterConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			DoRegister(9681u);
		}
	}

	public override bool CheckCanRegister(uint instanceId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Team != null)
		{
			if (hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_ONLY_LEADER_REGISTER"));
				return false;
			}
			if (hostPlayer.Team.memberList.Count > 3)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("BLOOD_TOOMUCH_MEMBER"), 3));
				return false;
			}
			string text = string.Empty;
			int num = 0;
			for (int i = 0; i < hostPlayer.Team.memberList.Count; i++)
			{
				if (hostPlayer.Team.memberList[i].line_id == 0)
				{
					num++;
					if (num == 1)
					{
						text += hostPlayer.Team.memberList[i].name.getString("UNICODE");
						continue;
					}
					text += "，";
					text += hostPlayer.Team.memberList[i].name.getString("UNICODE");
				}
			}
			if (num != 0)
			{
				text += UEGlobal.GetString("BLOOD_TEAMMATE_NOTONLINE");
				UEGlobal.ShowNotify(text);
				return false;
			}
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_REGIST_ERRO_INDUNGEON"));
			return false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CURRENT_PLACE_REGISTER_FORBID"));
			return false;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.CheckRegister(9681u, true) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		if (GetArenaState() != TeamPlatform_STATE.UnRegister)
		{
			return false;
		}
		return true;
	}

	public override void RegisterRe(PlatformRegister_Re p)
	{
		RegisterInfoList.Clear();
		RegisterInfo registerInfo = new RegisterInfo();
		registerInfo.instanceId = 9681u;
		registerInfo.state = TeamPlatform_STATE.Registered;
		registerInfo.type = ClientPlatformType.BLOOD_INSTANCE;
		registerInfo.BeginTime = UETimeUtil.GetTime();
		registerInfo.PoolId = p.pool_id;
		RegisterInfoList.Add(registerInfo);
		DlgVision3V3 dialog = UIManager.Instance.GetDialog<DlgVision3V3>();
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
		DlgVision3V3Match dialog = UEGlobal.GetUIMan().GetDialog<DlgVision3V3Match>();
		if (dialog != null)
		{
			dialog.Close();
		}
		DlgVision3V3 dialog2 = UEGlobal.GetUIMan().GetDialog<DlgVision3V3>();
		if (dialog2 != null)
		{
			dialog2.OnShow();
		}
	}

	public override void ReceiveError(PlatformRegister_Re p)
	{
		base.ReceiveError(p);
		DlgVision3V3 dialog = UIManager.Instance.GetDialog<DlgVision3V3>();
		if (dialog != null)
		{
			dialog.OnShow();
		}
		switch (p.retcode)
		{
		case 123:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		case 390:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		case 124:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		case 121:
		{
			string playerName = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(playerName + UEGlobal.GetString("ROLE_NOT_IN_LINE"));
			break;
		}
		case 117:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		case 115:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		default:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			break;
		}
	}

	protected override void DungeonCancel(uint tid, bool isRegist)
	{
		base.DungeonCancel(tid, isRegist);
		DlgTeamWaiting dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamWaiting>();
		if (dialog != null)
		{
			dialog.UpdateTeamInfo();
		}
		DlgVision3V3Match dialog2 = UEGlobal.GetUIMan().GetDialog<DlgVision3V3Match>();
		if (dialog2 != null)
		{
			dialog2.Close();
		}
	}

	public override void MatchOKRe(PlatformTeamInvite teamInvite)
	{
		base.MatchOKRe(teamInvite);
		DlgVision3V3Match dialog = UEGlobal.GetUIMan().GetDialog<DlgVision3V3Match>();
		if (dialog == null)
		{
			dialog = UEGlobal.GetUIMan().OpenDialog<DlgVision3V3Match>();
			return;
		}
		if (MatchOkInfo != null)
		{
			MatchOkInfo.Acceptlist = null;
			MatchOkInfo.Waitlist = teamInvite.member_list;
		}
		dialog.OnShow();
	}

	public override void MemberStatusRe(PlatformTeamInviteStatusNotify notify)
	{
		base.MemberStatusRe(notify);
		DlgVision3V3Match dialog = UEGlobal.GetUIMan().GetDialog<DlgVision3V3Match>();
		if (dialog != null)
		{
			dialog.UpdataReadyInfo();
		}
	}

	public override void MemberRejectRe(PlatformTeamInviteRejectNotify notify)
	{
		base.MemberRejectRe(notify);
		UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_MEMBER_CANCEL"));
	}

	protected override void RemoveRegisterInstace(uint tid)
	{
		RegisterInfoList.Clear();
	}

	protected override RegisterInfo GetRegisterInfo(uint tid)
	{
		if (RegisterInfoList.Count > 0)
		{
			return RegisterInfoList[0];
		}
		return null;
	}

	public override bool RegisterContain(uint tid)
	{
		if (RegisterInfoList.Count > 0)
		{
			return true;
		}
		return false;
	}

	public override void ClearAllInfo()
	{
		base.ClearAllInfo();
		DlgChaosBattleKill dialog = UIManager.Instance.GetDialog<DlgChaosBattleKill>();
		if (dialog != null)
		{
			dialog.Close();
		}
		UEGlobal.GetUIMan().CloseDialog<DlgVision3V3Match>();
		UEGlobal.GetUIMan().CloseDialog<DlgVision3V3>();
		UEGlobal.GetUIMan().CloseDialog<DlgVision3V3Explain>();
	}

	public TeamPlatform_STATE GetArenaState()
	{
		if (RegisterInfoList.Count == 0)
		{
			return TeamPlatform_STATE.UnRegister;
		}
		return RegisterInfoList[0].state;
	}

	public bool IsRegisteDungeon()
	{
		if (RegisterInfoList.Count > 0 && RegisterInfoList[0].instanceId == 9681)
		{
			return true;
		}
		return false;
	}

	public static BLOOD_ARENA_CONFIG GetBloodArenaConfig()
	{
		if (blood_config == null && UEGlobal.GetDataMan() != null)
		{
			DATA_TYPE dt;
			blood_config = UEGlobal.GetDataMan().GetData(9672u, ID_SPACE.ID_SPACE_CONFIG, out dt) as BLOOD_ARENA_CONFIG;
			return blood_config;
		}
		return blood_config;
	}

	public BLOOD_ARENA_SECTION_CONFIG GetBloodArenaSectionConfig(int index)
	{
		if (index >= 0 && index < section_count)
		{
			if (section_configs[index] != null)
			{
				return section_configs[index];
			}
			if (UEGlobal.GetDataMan() != null)
			{
				BLOOD_ARENA_CONFIG bloodArenaConfig = GetBloodArenaConfig();
				if (bloodArenaConfig != null && index < bloodArenaConfig.section_num)
				{
					DATA_TYPE dt;
					section_configs[index] = UEGlobal.GetDataMan().GetData(bloodArenaConfig.section_infos[index].id, ID_SPACE.ID_SPACE_CONFIG, out dt) as BLOOD_ARENA_SECTION_CONFIG;
					return section_configs[index];
				}
				return null;
			}
		}
		return null;
	}

	public static int GetBuffSpecailIconId(int buffid)
	{
		int result = 0;
		BLOOD_ARENA_CONFIG bloodArenaConfig = GetBloodArenaConfig();
		if (bloodArenaConfig != null && bloodArenaConfig.bufficons != null)
		{
			for (int i = 0; i < bloodArenaConfig.bufficons.Length; i++)
			{
				if (bloodArenaConfig.bufficons[i] != null && bloodArenaConfig.bufficons[i].buff_id == buffid)
				{
					return bloodArenaConfig.bufficons[i].icon_id;
				}
			}
		}
		return result;
	}

	public static void UpdatePassData(UEGSS2CBloodArenaPASSDATA data)
	{
		if (data != null)
		{
			passdata = data.pass;
			passdata_today = data.pass_today;
		}
	}

	public static long GetPassData()
	{
		return passdata;
	}

	public static long GetPassDataToday()
	{
		return passdata_today;
	}

	public static bool IsBloodArenaFinish()
	{
		int num = 0;
		BLOOD_ARENA_CONFIG bloodArenaConfig = GetBloodArenaConfig();
		long passDataToday = GetPassDataToday();
		if (bloodArenaConfig == null || passDataToday == 0)
		{
			return false;
		}
		for (int i = 0; i < bloodArenaConfig.section_num; i++)
		{
			long num2 = 1 << i;
			if ((num2 & passDataToday) != 0)
			{
				num++;
			}
		}
		if (num == bloodArenaConfig.section_num)
		{
			return true;
		}
		return false;
	}

	public static string GetBloodArenaFinishState()
	{
		int num = 0;
		BLOOD_ARENA_CONFIG bloodArenaConfig = GetBloodArenaConfig();
		long passDataToday = GetPassDataToday();
		if (bloodArenaConfig == null)
		{
			return string.Empty;
		}
		for (int i = 0; i < bloodArenaConfig.section_num; i++)
		{
			long num2 = 1 << i;
			if ((num2 & passDataToday) != 0)
			{
				num++;
			}
		}
		return num + "/" + bloodArenaConfig.section_num;
	}

	public bool BloodArenaTimeOpen(bool showNotify = true)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(9681u);
		if (dungeonConfig == null)
		{
			return false;
		}
		if (UEGlobal.GetGame() == null)
		{
			return false;
		}
		ARENA_CONFIG arenaConfig = UEDataUtil.GetArenaConfig();
		if (arenaConfig == null)
		{
			return false;
		}
		if (UEGlobal.GetGame() == null)
		{
			return false;
		}
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		for (int i = 0; i < arenaConfig.openTimes.Length; i++)
		{
			WEEKDAY_TIME start = arenaConfig.openTimes[i].start;
			WEEKDAY_TIME end = arenaConfig.openTimes[i].end;
			if (start.TimeIsOver(servLocalTime) && !end.TimeIsOver(servLocalTime))
			{
				return true;
			}
		}
		if (showNotify)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_TIME_OUT"));
		}
		return false;
	}

	public bool IsInBloodArenaInstance()
	{
		return UEGlobal.GetCurWorld().InstanceID == 177;
	}
}
