using System;
using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

public class DlgTeamMatch : DlgPanel
{
	public enum ItemType
	{
		Player = 0,
		Robot = 1,
		NullPlayer = 2
	}

	[Serializable]
	public class ReadItem
	{
		public GameObject RobotRoot;

		public GameObject NullRoot;

		public GameObject PlayerRoot;

		public GameObject PlayerReady;

		private int mTweenGroupId = 3;

		public void SetItemType(ItemType iType)
		{
			if (RobotRoot != null)
			{
				RobotRoot.SetActive(iType == ItemType.Robot);
			}
			if (NullRoot != null)
			{
				NullRoot.SetActive(iType == ItemType.NullPlayer);
			}
			if (PlayerRoot != null)
			{
				PlayerRoot.SetActive(iType == ItemType.Player);
			}
		}

		public void Ready(bool isReady)
		{
			if (PlayerReady != null)
			{
				if (!PlayerReady.activeSelf && isReady)
				{
					PlayerReady.SetActive(true);
					UEUITools.PlayTween(PlayerReady, mTweenGroupId);
				}
				else
				{
					PlayerReady.SetActive(isReady);
				}
			}
		}
	}

	public DlgButton _okBtn;

	public DlgButton _cancelBtn;

	public UILabel _label;

	public List<ReadItem> _readyList;

	public UILabel _dungeonName;

	public GameObject _isReady;

	public GameObject NormalTip;

	public GameObject RobotTip;

	public GameObject NullTip;

	private UECounter Counter;

	private bool autoClickOk;

	private bool mIsSelfReady;

	private DYNAMIC_INSTANCE_CONFIG mConfig;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetUEHangUpTick() != null)
		{
			UEGlobal.GetUEHangUpTick().SetBoolAutoIn(false);
		}
		_okBtn.SetOnClickCallback(OnOkClickHandler);
		_cancelBtn.SetOnClickCallback(OnCancelClickHandler);
		Counter = new UECounter();
		Counter.period = 1000u;
		Counter.pause = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshDungeonInfo();
	}

	public void RefreshDungeonInfo()
	{
		if (UEGlobal.GetTeamDungeonMan() == null || UEGlobal.GetTeamDungeonMan().MatchOkInfo == null)
		{
			Close();
			return;
		}
		uint instanceId = UEGlobal.GetTeamDungeonMan().MatchOkInfo.instanceId;
		mConfig = UEDataUtil.GetDungeonConfig(instanceId);
		if (_dungeonName != null && mConfig != null)
		{
			if (mConfig.id_instance > 0)
			{
				InstanceInfo instanceInfo = UEGlobal.GetInstanceInfo(mConfig.id_instance);
				if (instanceInfo != null && Counter != null)
				{
					Counter.period = instanceInfo.autoClickReadyTick * 1000;
					autoClickOk = instanceInfo.hangUpTickEnable;
				}
			}
			if (UEGlobal.GetTeamDungeonMan().MatchOkInfo.type == UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE)
			{
				_dungeonName.text = UEGlobal.GetString("DUNGEON_RANDOM_MATCH_TITLE");
			}
			else
			{
				_dungeonName.text = ((UEGlobal.GetDungeon() == null) ? string.Empty : UEGlobal.GetDungeon().GetNameWithDiffculty(mConfig));
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (UEGlobal.GetTeamDungeonMan().MatchOkInfo.Memberlist.Count < mConfig.max_team_members)
			{
				flag3 = false;
				if (mConfig.not_full_enter != 0 && mConfig.robot_replacement != 0)
				{
					flag = true;
					flag2 = false;
				}
				else
				{
					flag = false;
					flag2 = true;
				}
			}
			else
			{
				flag = false;
				flag2 = false;
				flag3 = true;
			}
			if (NormalTip != null)
			{
				NormalTip.SetActive(flag3);
			}
			if (RobotTip != null)
			{
				RobotTip.SetActive(flag);
			}
			if (NullTip != null)
			{
				NullTip.SetActive(flag2);
			}
		}
		RefreshMemberState();
		RefreshBtnState();
	}

	public void RefreshMemberState()
	{
		if (UEGlobal.GetTeamDungeonMan() == null || UEGlobal.GetTeamDungeonMan().MatchOkInfo == null || mConfig == null)
		{
			return;
		}
		RpcDataVector<PlatformMemberInfo> acceptlist = UEGlobal.GetTeamDungeonMan().MatchOkInfo.Acceptlist;
		int num = 0;
		if (acceptlist != null)
		{
			num = acceptlist.Count;
		}
		for (int i = 0; i < _readyList.Count; i++)
		{
			if (_readyList[i] != null)
			{
				if (i < num)
				{
					_readyList[i].SetItemType(ItemType.Player);
					_readyList[i].Ready(true);
				}
				else if (i < UEGlobal.GetTeamDungeonMan().MatchOkInfo.Memberlist.Count)
				{
					_readyList[i].SetItemType(ItemType.Player);
					_readyList[i].Ready(false);
				}
				else if (mConfig.not_full_enter != 0 && mConfig.robot_replacement != 0)
				{
					_readyList[i].SetItemType(ItemType.Robot);
				}
				else
				{
					_readyList[i].SetItemType(ItemType.NullPlayer);
				}
			}
		}
	}

	public void RefreshBtnState()
	{
		if (UEGlobal.GetTeamDungeonMan() == null || UEGlobal.GetTeamDungeonMan().MatchOkInfo == null)
		{
			return;
		}
		mIsSelfReady = false;
		RpcDataVector<PlatformMemberInfo> acceptlist = UEGlobal.GetTeamDungeonMan().MatchOkInfo.Acceptlist;
		if (acceptlist != null)
		{
			for (int i = 0; i < acceptlist.Count; i++)
			{
				PlatformMemberInfo platformMemberInfo = acceptlist[i] as PlatformMemberInfo;
				if (platformMemberInfo.roleid == UEGlobal.GetHostPlayerID())
				{
					mIsSelfReady = true;
					break;
				}
			}
		}
		if (mIsSelfReady)
		{
			_okBtn.Show(false);
			_isReady.SetActive(true);
			_cancelBtn.Show(false);
		}
		else
		{
			_okBtn.Show(true);
			_isReady.SetActive(false);
			_cancelBtn.Show(true);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (UEGlobal.GetTeamDungeonMan() == null || UEGlobal.GetTeamDungeonMan().MatchOkInfo == null)
		{
			return;
		}
		float num = (float)(UETimeUtil.GetMilliSecond() - UEGlobal.GetTeamDungeonMan().MatchOkInfo.MatchBeginTime) / 1000f;
		if (num > UEGlobal.GetTeamDungeonMan().MatchOkInfo.TimeOut)
		{
			Close();
			return;
		}
		int num2 = (int)(UEGlobal.GetTeamDungeonMan().MatchOkInfo.TimeOut - num);
		if (num2 < 0)
		{
			num2 = 0;
		}
		_label.text = num2.ToString();
		if (autoClickOk && UEGlobal.GetConfig().GameSet.autoMatchOk && Counter != null && Counter.IncCounter((uint)(Time.deltaTime * 1000f)) && Counter.IsFull())
		{
			if (UEGlobal.GetUEHangUpTick() != null)
			{
				UEGlobal.GetUEHangUpTick().SetBoolAutoIn(true);
			}
			if (_okBtn != null)
			{
				_okBtn.SimulateClick();
			}
			Counter.Reset();
		}
	}

	private void OnOkClickHandler()
	{
		enter();
	}

	private void OnCancelClickHandler()
	{
		cancel();
	}

	private void cancel()
	{
		if (UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().MatchOkInfo != null)
		{
			uint instanceId = UEGlobal.GetTeamDungeonMan().MatchOkInfo.instanceId;
			long teamId = UEGlobal.GetTeamDungeonMan().MatchOkInfo.TeamId;
			int poolId = UEGlobal.GetTeamDungeonMan().MatchOkInfo.PoolId;
			UEGlobal.GetTeamDungeonMan().DoMatchEnter(false, instanceId, teamId, poolId);
		}
		Close();
	}

	private void enter()
	{
		if (UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().MatchOkInfo != null)
		{
			uint instanceId = UEGlobal.GetTeamDungeonMan().MatchOkInfo.instanceId;
			long teamId = UEGlobal.GetTeamDungeonMan().MatchOkInfo.TeamId;
			int poolId = UEGlobal.GetTeamDungeonMan().MatchOkInfo.PoolId;
			UEGlobal.GetTeamDungeonMan().DoMatchEnter(true, instanceId, teamId, poolId);
		}
	}
}
