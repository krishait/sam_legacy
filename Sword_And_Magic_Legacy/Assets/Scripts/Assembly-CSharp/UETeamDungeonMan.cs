using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;

public class UETeamDungeonMan : UETeamPlatformBaseMan
{
	public PlatformRegister_Re pR;

	public UETeamDungeonMan()
		: base(PlatformType.TEAM_INSTANCE)
	{
	}

	public void TeamMatch(bool b, object obj)
	{
		if (UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().MatchOkInfo != null)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgTeamMatch>();
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_FAIL"));
		}
	}

	public override void RegisterRe(PlatformRegister_Re p)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].RandomType != p.random_register)
			{
				DungeonCancel(RegisterInfoList[i].instanceId, false);
			}
		}
		base.RegisterRe(p);
		RegisterInfo registerInfo = GetRegisterInfo((uint)p.tid);
		bool flag = false;
		Dictionary<int, UIDataBase> dataDic = UEGlobal.GetUIDataMan().GetDataDic(UIDataType.ActivityInfo);
		if (dataDic != null)
		{
			Dictionary<int, UIDataBase>.Enumerator enumerator = dataDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UIDataActivityInfo uIDataActivityInfo = enumerator.Current.Value as UIDataActivityInfo;
				if (uIDataActivityInfo != null && uIDataActivityInfo.dungeonTeamID == p.tid)
				{
					registerInfo.type = ClientPlatformType.ACTIVITY_INSTANCE;
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			if (registerInfo.RandomType == 1)
			{
				registerInfo.type = ClientPlatformType.RANDOM_INSTANCE;
			}
			else
			{
				registerInfo.type = ClientPlatformType.TEAM_INSTANCE;
			}
		}
		DlgDungeon dialog = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
		if (dialog != null && dialog.IsShow())
		{
			DlgDungeonCell dungeonCell = dialog.GetDungeonCell((uint)p.tid);
			if (dungeonCell != null)
			{
				dungeonCell.RefreshTeamRegisterInfo();
			}
			dialog.CheckRegisterFlag();
		}
		DlgActivityInfo dialog2 = UEGlobal.GetUIMan().GetDialog<DlgActivityInfo>();
		if (dialog2 != null)
		{
			dialog2.CheckTeamRegiser();
		}
		DlgDungeonRandom dialog3 = UEGlobal.GetUIMan().GetDialog<DlgDungeonRandom>();
		if (dialog3 != null && dialog3.IsShow())
		{
			dialog3.RefreshRegisterState();
		}
	}

	public override void DoRegisterCancel(uint dungeonId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("TEAM_MATCH_ONLY_LEADER"));
		}
		else
		{
			base.DoRegisterCancel(dungeonId);
		}
	}

	public override void RegisterCancelRe(PlatformCancel_Re re)
	{
		base.RegisterCancelRe(re);
		DlgDungeon dialog = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
		if (dialog != null && dialog.IsShow())
		{
			DlgDungeonCell dungeonCell = dialog.GetDungeonCell((uint)re.tid);
			if (dungeonCell != null)
			{
				dungeonCell.RefreshTeamRegisterInfo();
			}
			dialog.CheckRegisterFlag();
		}
		DlgActivityInfo dialog2 = UEGlobal.GetUIMan().GetDialog<DlgActivityInfo>();
		if (dialog2 != null)
		{
			dialog2.CheckTeamRegiser();
		}
		DlgTeamMatch dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTeamMatch>();
		if (dialog3 != null)
		{
			dialog3.Close();
		}
		DlgDungeonRandom dialog4 = UEGlobal.GetUIMan().GetDialog<DlgDungeonRandom>();
		if (dialog4 != null && dialog4.IsShow())
		{
			dialog4.RefreshRegisterState();
		}
	}

	public override void MatchOKRe(PlatformTeamInvite teamInvite)
	{
		base.MatchOKRe(teamInvite);
	}

	protected override void DungeonCancel(uint tid, bool isRegist)
	{
		base.DungeonCancel(tid, isRegist);
		DlgDungeon dialog = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
		if (dialog != null && dialog.IsShow())
		{
			DlgDungeonCell dungeonCell = dialog.GetDungeonCell(tid);
			if (dungeonCell != null)
			{
				dungeonCell.RefreshTeamRegisterInfo();
			}
			dialog.CheckRegisterFlag();
		}
		DlgActivityInfo dialog2 = UEGlobal.GetUIMan().GetDialog<DlgActivityInfo>();
		if (dialog2 != null)
		{
			dialog2.CheckTeamRegiser();
		}
		DlgTeamWaiting dialog3 = UEGlobal.GetUIMan().GetDialog<DlgTeamWaiting>();
		if (dialog3 != null)
		{
			dialog3.UpdateTeamInfo();
		}
		if (UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().MatchOkInfo != null)
		{
			DlgTeamMatch dlgTeamMatch = UEGlobal.GetUIMan().OpenDialog<DlgTeamMatch>();
			if (dlgTeamMatch != null)
			{
				dlgTeamMatch.RefreshDungeonInfo();
			}
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog<DlgTeamMatch>();
		}
		DlgDungeonRandom dialog4 = UEGlobal.GetUIMan().GetDialog<DlgDungeonRandom>();
		if (dialog4 != null && dialog4.IsShow())
		{
			dialog4.RefreshRegisterState();
		}
	}

	public override void MemberStatusRe(PlatformTeamInviteStatusNotify notify)
	{
		base.MemberStatusRe(notify);
		DlgTeamMatch dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMatch>();
		if (dialog != null)
		{
			dialog.RefreshMemberState();
			dialog.RefreshBtnState();
		}
	}

	public override void ClearAllInfo()
	{
		base.ClearAllInfo();
		UEGlobal.GetUIMan().CloseDialog<DlgTeamMatch>();
	}

	public override void ReceiveError(PlatformRegister_Re p)
	{
		base.ReceiveError(p);
		pR = p;
		bool flag = pR.random_register == 1;
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)pR.tid);
		UEDungeon dungeon = UEGlobal.GetDungeon();
		string empty = string.Empty;
		if (flag)
		{
			empty = UEGlobal.GetString("DUNGEON_RANDOM");
		}
		else
		{
			if (dungeonConfig == null || dungeon == null)
			{
				return;
			}
			empty = dungeon.GetNameWithDiffculty(dungeonConfig);
		}
		string empty2 = string.Empty;
		switch (p.retcode)
		{
		case 394:
			if (p.err_role == p.roleid)
			{
				empty2 = UEGlobal.GetHostPlayerName();
				if (!flag)
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("MESSAGEBOX_FAIL_DETAIL_VITAL"), empty), UEGlobal.GetString("TEAM_MATCH_FAIL"), CallbackVital);
				}
			}
			else
			{
				empty2 = UEGlobal.GetPlayerName(p.err_role, false);
				if (string.IsNullOrEmpty(empty2))
				{
					if (UEGlobal.GetTeamMan() == null)
					{
						return;
					}
					UETeam team2 = UEGlobal.GetTeamMan().GetTeam(p.team_id, false);
					if (team2 != null)
					{
						TeamMember memberById2 = team2.GetMemberById(p.err_role);
						if (memberById2 != null)
						{
							empty2 = memberById2.name.getString("UNICODE");
						}
					}
				}
			}
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("BROADCST_FAIL_DETAIL_MATCH"), empty2, UEGlobal.GetNetErrorMsg((NET_ERROR)p.retcode), empty), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("BROADCST_FAIL_DETAIL_MATCH"), empty2, UEGlobal.GetNetErrorMsg((NET_ERROR)p.retcode), empty));
			return;
		case 377:
			empty2 = string.Empty;
			if (p.err_role == p.roleid)
			{
				empty2 = UEGlobal.GetHostPlayerName();
				if (!flag)
				{
					if (dungeonConfig != null)
					{
						if (dungeonConfig.difficulty == 0)
						{
							UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MESSAGEBOX_FAIL_DETAIL_MATCH_NORESET"), empty));
						}
						else
						{
							UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("MESSAGEBOX_FAIL_DETAIL_MATCH"), empty), UEGlobal.GetString("TEAM_MATCH_FAIL"), CallbackReset, (uint)pR.tid);
						}
					}
				}
				else
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MESSAGEBOX_FAIL_DETAIL_MATCH_NORESET"), empty));
				}
			}
			else
			{
				empty2 = UEGlobal.GetPlayerName(p.err_role, false);
				if (string.IsNullOrEmpty(empty2))
				{
					if (UEGlobal.GetTeamMan() == null)
					{
						return;
					}
					UETeam team = UEGlobal.GetTeamMan().GetTeam(p.team_id, false);
					if (team != null)
					{
						TeamMember memberById = team.GetMemberById(p.err_role);
						if (memberById != null)
						{
							empty2 = memberById.name.getString("UNICODE");
						}
					}
				}
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("BROADCST_FAIL_DETAIL_MATCH"), empty2, UEGlobal.GetNetErrorMsg((NET_ERROR)p.retcode), empty));
			}
			UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("BROADCST_FAIL_DETAIL_MATCH"), empty2, UEGlobal.GetNetErrorMsg((NET_ERROR)p.retcode), empty), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
			return;
		case 379:
			PremiseNotEnough((uint)p.tid, p.err_role);
			return;
		case 121:
			empty2 = UEGlobal.GetPlayerName(p.err_role, false);
			UEGlobal.ShowNotify(empty2 + UEGlobal.GetString("ROLE_NOT_IN_LINE"));
			return;
		case 115:
			UEGlobal.NotifyNetError((NET_ERROR)p.retcode);
			return;
		case 95:
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_POWER_ERRO"), p.err_role));
			return;
		}
		empty2 = string.Empty;
		if (p.err_role == p.roleid)
		{
			empty2 = UEGlobal.GetHostPlayerName();
		}
		else
		{
			empty2 = UEGlobal.GetPlayerName(p.err_role, false);
			if (string.IsNullOrEmpty(empty2))
			{
				if (UEGlobal.GetTeamMan() == null)
				{
					return;
				}
				UETeam team3 = UEGlobal.GetTeamMan().GetTeam(p.team_id, false);
				if (team3 != null)
				{
					TeamMember memberById3 = team3.GetMemberById(p.err_role);
					if (memberById3 != null)
					{
						empty2 = memberById3.name.getString("UNICODE");
					}
				}
			}
		}
		UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("BROADCST_FAIL_DETAIL_MATCH"), empty2, UEGlobal.GetNetErrorMsg((NET_ERROR)p.retcode), empty));
		UEGlobal.AddChatMessage(string.Format(UEGlobal.GetString("BROADCST_FAIL_DETAIL_MATCH"), empty2, UEGlobal.GetNetErrorMsg((NET_ERROR)p.retcode), empty), UENetDef.ChatChannel.TEAM, -1L, null, 0, 0, null, -1L);
	}

	public void CallbackVital(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
		}
	}

	public void CallbackReset(DlgMsgBox.MB_BUTTON btn, object tid = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		uint num = (uint)tid;
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(num);
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon == null || dungeonConfig == null || !dungeon.CheckDungeonReset(num, true))
		{
			return;
		}
		long num2 = dungeon.GetResetPrice((UEDungeon.DUNGEON_GRADE)dungeonConfig.difficulty, dungeon.GetDifficultyResetTime(dungeonConfig.difficulty) + 1);
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_DUNGEONRESET"), num2);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object param1, object param2, object param3) =>
			{
				if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.CmdResetInstanceTimes((uint)param1);
				}
			}, num);
		}
		else
		{
			UEC2SCmd.CmdResetInstanceTimes(num);
		}
	}

	public void PremiseNotEnough(uint tid, long who)
	{
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(tid);
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeonConfig != null && dungeonConfig.premise_item != null && dungeonConfig.premise_item.id > 0 && dungeon != null)
		{
			string itemName = UEDataUtil.GetItemName((uint)dungeonConfig.premise_item.id);
			if (who == UEGlobal.GetHostPlayerID())
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("NOT_ENOUGH_PREMISE"), itemName, dungeonConfig.premise_item.count, dungeon.GetNameWithDiffculty(dungeonConfig)));
				return;
			}
			string playerName = UEGlobal.GetPlayerName(who, false);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_MEMBER_NOTENOUGH_PREMISE"), playerName, itemName, dungeonConfig.premise_item.count, dungeon.GetNameWithDiffculty(dungeonConfig)));
		}
	}

	public bool IsHaveRegistType(ClientPlatformType clientType)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].type == clientType)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRegisteDungeon(int tid, ClientPlatformType type)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].type == type && RegisterInfoList[i].instanceId == tid && RegisterInfoList[i].state != TeamPlatform_STATE.UnRegister)
			{
				return true;
			}
		}
		return false;
	}

	public override void DoRegister(uint instanceId, int randomRegiste = 0)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (randomRegiste > 0 && hostPlayer.Team != null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("DUNGEON_RANDOM_ERR_TEAM"));
		}
		else if (hostPlayer.Team != null && hostPlayer.Team.GetLeaderId() != hostPlayer.CID)
		{
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(instanceId);
			if (dungeonConfig != null && UEGlobal.GetDungeon() != null)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DUNGEON_ERRO_LEADER_CAN"), UEGlobal.GetDungeon().GetNameWithDiffculty(dungeonConfig)));
			}
		}
		else
		{
			base.DoRegister(instanceId, randomRegiste);
		}
	}
}
