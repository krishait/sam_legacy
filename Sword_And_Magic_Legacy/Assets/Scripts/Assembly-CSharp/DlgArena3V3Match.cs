using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

public class DlgArena3V3Match : DlgPanel
{
	public UILabel LeftTimelabel;

	public DlgButton CancelBtn;

	public DlgButton ReadyBtn;

	public GameObject Readyed;

	public GameObject[] TeamReadyFlags;

	public GameObject[] EnemyReadyFlags;

	public override void OnInit()
	{
		base.OnInit();
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelHandler);
		}
		if (ReadyBtn != null)
		{
			ReadyBtn.SetOnClickCallback(ReadyHandler);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (TeamReadyFlags != null)
		{
			for (int i = 0; i < TeamReadyFlags.Length; i++)
			{
				TeamReadyFlags[i].SetActive(false);
			}
		}
		if (EnemyReadyFlags != null)
		{
			for (int j = 0; j < EnemyReadyFlags.Length; j++)
			{
				EnemyReadyFlags[j].SetActive(false);
			}
		}
		UpdataReadyInfo();
	}

	public void UpdataReadyInfo()
	{
		if (TeamReadyFlags == null || EnemyReadyFlags == null || UEGlobal.GetArenaMan() == null || UEGlobal.GetArenaMan().MatchOkInfo == null)
		{
			return;
		}
		RpcDataVector<PlatformMemberInfo> acceptlist = UEGlobal.GetArenaMan().MatchOkInfo.Acceptlist;
		RpcDataVector<PlatformMemberInfo> memberlist = UEGlobal.GetArenaMan().MatchOkInfo.Memberlist;
		if (acceptlist != null)
		{
			for (int i = 0; i < acceptlist.Count; i++)
			{
				PlatformMemberInfo platformMemberInfo = acceptlist[i] as PlatformMemberInfo;
				int num = -1;
				for (int j = 0; j < memberlist.Count; j++)
				{
					if (platformMemberInfo.roleid == (memberlist[j] as PlatformMemberInfo).roleid)
					{
						num = j;
						break;
					}
				}
				if (num >= 0 && num < TeamReadyFlags.Length && !TeamReadyFlags[num].activeSelf)
				{
					TeamReadyFlags[num].SetActive(true);
					UITweener[] componentsInChildren = TeamReadyFlags[num].GetComponentsInChildren<UITweener>();
					for (int k = 0; k < componentsInChildren.Length; k++)
					{
						componentsInChildren[k].ResetToBeginning();
						componentsInChildren[k].PlayForward();
					}
				}
				if (num < TeamReadyFlags.Length || num >= TeamReadyFlags.Length + EnemyReadyFlags.Length)
				{
					continue;
				}
				num -= TeamReadyFlags.Length;
				if (!EnemyReadyFlags[num].activeSelf)
				{
					EnemyReadyFlags[num].SetActive(true);
					UITweener[] componentsInChildren2 = EnemyReadyFlags[num].GetComponentsInChildren<UITweener>();
					for (int l = 0; l < componentsInChildren2.Length; l++)
					{
						componentsInChildren2[l].ResetToBeginning();
						componentsInChildren2[l].PlayForward();
					}
				}
			}
		}
		if (UEGlobal.GetArenaMan().GetArenaState() != UETeamPlatformBaseMan.TeamPlatform_STATE.Ready && UEGlobal.GetArenaMan().GetArenaState() != UETeamPlatformBaseMan.TeamPlatform_STATE.AllReady)
		{
			CancelBtn.Show(true);
			ReadyBtn.Show(true);
			Readyed.SetActive(false);
		}
		else
		{
			CancelBtn.Show(false);
			ReadyBtn.Show(false);
			Readyed.SetActive(true);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().MatchOkInfo != null)
		{
			float num = (float)(UETimeUtil.GetMilliSecond() - UEGlobal.GetArenaMan().MatchOkInfo.MatchBeginTime) / 1000f;
			int num2 = (int)(UEGlobal.GetArenaMan().MatchOkInfo.TimeOut - num);
			if (num2 < 0)
			{
				num2 = 0;
			}
			LeftTimelabel.text = num2.ToString();
		}
	}

	private void CancelHandler()
	{
		if (UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().MatchOkInfo != null)
		{
			uint instanceId = UEGlobal.GetArenaMan().MatchOkInfo.instanceId;
			long teamId = UEGlobal.GetArenaMan().MatchOkInfo.TeamId;
			int poolId = UEGlobal.GetArenaMan().MatchOkInfo.PoolId;
			UEGlobal.GetArenaMan().DoMatchEnter(false, instanceId, teamId, poolId);
		}
	}

	private void ReadyHandler()
	{
		if (UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().MatchOkInfo != null)
		{
			uint instanceId = UEGlobal.GetArenaMan().MatchOkInfo.instanceId;
			long teamId = UEGlobal.GetArenaMan().MatchOkInfo.TeamId;
			int poolId = UEGlobal.GetArenaMan().MatchOkInfo.PoolId;
			UEGlobal.GetArenaMan().DoMatchEnter(true, instanceId, teamId, poolId);
		}
	}
}
