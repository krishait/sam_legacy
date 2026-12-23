using System.Collections.Generic;
using GNET;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;

public class UETeamPlatformBaseMan
{
	public enum TeamPlatform_STATE
	{
		UnRegister = 0,
		Registered = 1,
		MatchOk = 2,
		Ready = 3,
		AllReady = 4
	}

	public enum PlatformType
	{
		TEAM_INSTANCE = 0,
		ARENA_INSTANCE = 1,
		BATTLE_INSTANCE = 2,
		CHAORS_WAR_INSTANCE = 3,
		BLOOD_INSTANCE = 4,
		TRANSFORM_INSTANCE = 5,
		COUNT = 6
	}

	public enum ClientPlatformType
	{
		TEAM_INSTANCE = 0,
		ACTIVITY_INSTANCE = 1,
		RANDOM_INSTANCE = 2,
		ARENA_INSTANCE = 3,
		Battle_INSTANCE = 4,
		CHAORS_WAR_INSTANCE = 5,
		BLOOD_INSTANCE = 6,
		TRANSFORM_INSTANCE = 7
	}

	public class RegisterInfo
	{
		public uint instanceId;

		public int BeginTime;

		public ClientPlatformType type;

		public TeamPlatform_STATE state;

		public uint MatchBeginTime;

		public float TimeOut;

		public long TeamId;

		public int PoolId;

		public sbyte RandomType;

		public RpcDataVector<PlatformMemberInfo> Memberlist = new RpcDataVector<PlatformMemberInfo>();

		public RpcDataVector<PlatformMemberInfo> Acceptlist = new RpcDataVector<PlatformMemberInfo>();

		public RpcDataVector<PlatformMemberInfo> Waitlist = new RpcDataVector<PlatformMemberInfo>();

		public void ClearMatchInfo()
		{
			if (Memberlist != null)
			{
				Memberlist.Clear();
			}
			if (Acceptlist != null)
			{
				Acceptlist.Clear();
			}
			if (Waitlist != null)
			{
				Waitlist.Clear();
			}
		}
	}

	public List<RegisterInfo> RegisterInfoList = new List<RegisterInfo>();

	public RegisterInfo MatchOkInfo;

	private PlatformType mPlatformType;

	public const int durationTime = 3000;

	protected Queue<UEGSCmd> mCellQueue = new Queue<UEGSCmd>();

	protected UECounter mKillShowCounter = new UECounter();

	public UETeamPlatformBaseMan(PlatformType type)
	{
		mPlatformType = type;
		mKillShowCounter.period = 3000u;
	}

	public virtual void ClearAllInfo()
	{
		mCellQueue.Clear();
		RegisterInfoList.Clear();
	}

	public virtual bool CheckCanRegister(uint instanceId)
	{
		return true;
	}

	public virtual void DoRegister(uint instanceId, int randomRegiste = 0)
	{
		UEC2SDlv.TeamPlatformRegister(instanceId, mPlatformType, randomRegiste);
	}

	public virtual void RegisterRe(PlatformRegister_Re p)
	{
		RegisterInfo registerInfo = GetRegisterInfo((uint)p.tid);
		if (registerInfo == null)
		{
			registerInfo = new RegisterInfo();
		}
		RegisterInfoList.Add(registerInfo);
		registerInfo.instanceId = (uint)p.tid;
		registerInfo.BeginTime = UETimeUtil.GetTime();
		registerInfo.state = TeamPlatform_STATE.Registered;
		registerInfo.PoolId = p.pool_id;
		registerInfo.RandomType = p.random_register;
	}

	public virtual void DoRegisterCancel(uint InstanceInfo)
	{
		UEC2SDlv.TeamPlatformCancel(InstanceInfo, mPlatformType);
	}

	public virtual void RegisterCancelRe(PlatformCancel_Re re)
	{
		DungeonCancel((uint)re.tid, false);
		DlgTeamWaiting dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamWaiting>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.UpdateTeamInfo();
		}
	}

	public virtual void MatchOKRe(PlatformTeamInvite teamInvite)
	{
		RegisterInfo registerInfo = GetRegisterInfo((uint)teamInvite.tid);
		if (registerInfo == null)
		{
			UELogMan.LogError("ERRO team match ok,but can not find the regist info which match ok");
			return;
		}
		registerInfo.instanceId = (uint)teamInvite.tid;
		registerInfo.Memberlist = teamInvite.member_list;
		registerInfo.MatchBeginTime = UETimeUtil.GetMilliSecond();
		registerInfo.TimeOut = teamInvite.timeout;
		registerInfo.TeamId = teamInvite.wait_team_id;
		registerInfo.state = TeamPlatform_STATE.MatchOk;
		registerInfo.PoolId = teamInvite.pool_id;
		DlgTeamWaiting dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamWaiting>();
		if (dialog != null)
		{
			dialog.UpdateTeamInfo();
		}
		if (MatchOkInfo == null)
		{
			MatchOkInfo = registerInfo;
			if (mPlatformType == PlatformType.TEAM_INSTANCE)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgTeamMatch>();
			}
		}
	}

	public virtual void DoMatchEnter(bool isAgree, uint tid, long teamId, int poolId)
	{
		UEC2SDlv.TeamPlatformEnter(isAgree, tid, teamId, mPlatformType, poolId);
		if (!isAgree)
		{
			DungeonCancel(tid, false);
		}
	}

	public virtual void MemberStatusRe(PlatformTeamInviteStatusNotify notify)
	{
		RegisterInfo registerInfo = GetRegisterInfo((uint)notify.tid);
		if (registerInfo == null)
		{
			UELogMan.LogError("MemberStatusRe: can not find registerinfo");
			return;
		}
		registerInfo.Acceptlist = notify.accept_list;
		registerInfo.Waitlist = notify.wait_list;
		registerInfo.PoolId = notify.pool_id;
		int num = registerInfo.Acceptlist.Count + registerInfo.Waitlist.Count;
		if (registerInfo.Memberlist == null || num == 0 || num != registerInfo.Memberlist.Count)
		{
			if (registerInfo.state == TeamPlatform_STATE.MatchOk || registerInfo.state == TeamPlatform_STATE.Ready)
			{
				registerInfo.state = TeamPlatform_STATE.Registered;
				DungeonCancel(registerInfo.instanceId, true);
			}
			registerInfo.ClearMatchInfo();
		}
		else
		{
			if (registerInfo.Acceptlist == null)
			{
				return;
			}
			for (int i = 0; i < registerInfo.Acceptlist.Count; i++)
			{
				PlatformMemberInfo platformMemberInfo = registerInfo.Acceptlist[i] as PlatformMemberInfo;
				if (platformMemberInfo != null && platformMemberInfo.roleid == UEGlobal.GetHostPlayerID())
				{
					if (registerInfo.Acceptlist.Count == num)
					{
						registerInfo.state = TeamPlatform_STATE.AllReady;
					}
					else
					{
						registerInfo.state = TeamPlatform_STATE.Ready;
					}
				}
			}
		}
	}

	public virtual void MemberRejectRe(PlatformTeamInviteRejectNotify notify)
	{
		RegisterInfo registerInfo = GetRegisterInfo((uint)notify.tid);
		if (registerInfo == null)
		{
			UELogMan.LogError("MemberRejectRe: can not find registerinfo");
			return;
		}
		registerInfo.PoolId = notify.pool_id;
		DungeonCancel((uint)notify.tid, false);
	}

	public virtual void AddInfo(UEGSCmd warInfo, bool canAddIn)
	{
		if (mCellQueue != null && mKillShowCounter != null && canAddIn)
		{
			mCellQueue.Enqueue(warInfo);
		}
	}

	public virtual void Tick(uint delTime)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].state == TeamPlatform_STATE.MatchOk)
			{
				float num = (float)(UETimeUtil.GetMilliSecond() - RegisterInfoList[i].MatchBeginTime) / 1000f;
				if (num > RegisterInfoList[i].TimeOut)
				{
					RegisterInfoList[i].state = TeamPlatform_STATE.UnRegister;
					DungeonCancel(RegisterInfoList[i].instanceId, false);
				}
			}
		}
		if (mCellQueue != null && mCellQueue.Count > 0 && mKillShowCounter != null && mKillShowCounter.IncCounter(delTime))
		{
			mKillShowCounter.Reset();
			DlgChaosBattleKill dlgChaosBattleKill = UEGlobal.GetUIMan().OpenDialog<DlgChaosBattleKill>();
			if (dlgChaosBattleKill != null)
			{
				dlgChaosBattleKill.Refresh(mCellQueue.Dequeue());
			}
		}
	}

	protected virtual void RemoveRegisterInstace(uint tid)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].instanceId == tid)
			{
				RegisterInfoList.RemoveAt(i);
				break;
			}
		}
	}

	public virtual bool RegisterContain(uint tid)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].instanceId == tid && RegisterInfoList[i].state != TeamPlatform_STATE.UnRegister)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void ReceiveError(PlatformRegister_Re p)
	{
	}

	protected virtual RegisterInfo GetRegisterInfo(uint tid)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].instanceId == tid)
			{
				return RegisterInfoList[i];
			}
		}
		return null;
	}

	public TeamPlatform_STATE GetRegisterState(uint tid)
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].instanceId == tid)
			{
				return RegisterInfoList[i].state;
			}
		}
		return TeamPlatform_STATE.UnRegister;
	}

	protected virtual void DungeonCancel(uint tid, bool isRegist)
	{
		RegisterInfo registerInfo = GetRegisterInfo(tid);
		if (registerInfo == null)
		{
			return;
		}
		if (isRegist)
		{
			registerInfo.state = TeamPlatform_STATE.Registered;
		}
		else
		{
			registerInfo.state = TeamPlatform_STATE.UnRegister;
			RemoveRegisterInstace(tid);
		}
		if (MatchOkInfo == null || (MatchOkInfo.state != TeamPlatform_STATE.Registered && MatchOkInfo.state != TeamPlatform_STATE.UnRegister))
		{
			return;
		}
		MatchOkInfo = null;
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].state == TeamPlatform_STATE.MatchOk)
			{
				MatchOkInfo = RegisterInfoList[i];
				break;
			}
		}
	}

	public static UETeamPlatformBaseMan GetTeamPlatformManByType(PlatformType type)
	{
		switch (type)
		{
		case PlatformType.ARENA_INSTANCE:
			return UEGlobal.GetArenaMan();
		case PlatformType.TEAM_INSTANCE:
			return UEGlobal.GetTeamDungeonMan();
		case PlatformType.BATTLE_INSTANCE:
			return UEGlobal.GetBattleMan();
		case PlatformType.CHAORS_WAR_INSTANCE:
			return UEGlobal.GetChaorsWarMan();
		case PlatformType.BLOOD_INSTANCE:
			return UEGlobal.GetBloodArenaMan();
		case PlatformType.TRANSFORM_INSTANCE:
			return UEGlobal.GetPlayerTransformMan();
		default:
			return null;
		}
	}

	public static UETeamPlatformBaseMan GetTeamPlatformManByDungeon(UEDungeon.DUNGEON_TYPE type)
	{
		switch (type)
		{
		case UEDungeon.DUNGEON_TYPE.ARENA3V3:
			return UEGlobal.GetArenaMan();
		case UEDungeon.DUNGEON_TYPE.TEAM:
			return UEGlobal.GetTeamDungeonMan();
		case UEDungeon.DUNGEON_TYPE.BATTLE:
			return UEGlobal.GetBattleMan();
		case UEDungeon.DUNGEON_TYPE.CHAOS_WAR:
			return UEGlobal.GetChaorsWarMan();
		case UEDungeon.DUNGEON_TYPE.BLOODARENA:
			return UEGlobal.GetBloodArenaMan();
		case UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM:
			return UEGlobal.GetPlayerTransformMan();
		default:
			return null;
		}
	}

	public static bool IsHaveAnyTeamDungeonMatchRegistered()
	{
		int i = 0;
		for (int num = 6; i < num; i++)
		{
			UETeamPlatformBaseMan teamPlatformManByType = GetTeamPlatformManByType((PlatformType)i);
			if (teamPlatformManByType != null && !teamPlatformManByType.IsAllUnRegister())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllUnRegister()
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].state != TeamPlatform_STATE.UnRegister)
			{
				return false;
			}
		}
		return true;
	}

	public bool HaveRegisteredStateInstance()
	{
		for (int i = 0; i < RegisterInfoList.Count; i++)
		{
			if (RegisterInfoList[i].state == TeamPlatform_STATE.Registered)
			{
				return true;
			}
		}
		return false;
	}
}
