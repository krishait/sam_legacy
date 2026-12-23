using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

public class DlgVision3V3Match : DlgPanel
{
	public UILabel LeftTimelabel;

	public DlgButton CancelBtn;

	public DlgButton ReadyBtn;

	public GameObject Readyed;

	public GameObject[] TeamReadyFlags;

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
		UpdataReadyInfo();
	}

	public void UpdataReadyInfo()
	{
		if (TeamReadyFlags == null || UEGlobal.GetBloodArenaMan() == null || UEGlobal.GetBloodArenaMan().MatchOkInfo == null)
		{
			return;
		}
		RpcDataVector<PlatformMemberInfo> acceptlist = UEGlobal.GetBloodArenaMan().MatchOkInfo.Acceptlist;
		RpcDataVector<PlatformMemberInfo> memberlist = UEGlobal.GetBloodArenaMan().MatchOkInfo.Memberlist;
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
				if (num >= 0 && num < TeamReadyFlags.Length && TeamReadyFlags[num] != null && !TeamReadyFlags[num].activeSelf)
				{
					TeamReadyFlags[num].SetActive(true);
					UITweener[] componentsInChildren = TeamReadyFlags[num].GetComponentsInChildren<UITweener>();
					for (int k = 0; k < componentsInChildren.Length; k++)
					{
						componentsInChildren[k].ResetToBeginning();
						componentsInChildren[k].PlayForward();
					}
				}
			}
		}
		if (UEGlobal.GetBloodArenaMan().GetArenaState() != UETeamPlatformBaseMan.TeamPlatform_STATE.Ready && UEGlobal.GetBloodArenaMan().GetArenaState() != UETeamPlatformBaseMan.TeamPlatform_STATE.AllReady)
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
		if (UEGlobal.GetBloodArenaMan() != null && UEGlobal.GetBloodArenaMan().MatchOkInfo != null)
		{
			float num = (float)(UETimeUtil.GetMilliSecond() - UEGlobal.GetBloodArenaMan().MatchOkInfo.MatchBeginTime) / 1000f;
			int num2 = (int)(UEGlobal.GetBloodArenaMan().MatchOkInfo.TimeOut - num);
			if (num2 < 0)
			{
				num2 = 0;
			}
			LeftTimelabel.text = num2.ToString();
		}
	}

	private void CancelHandler()
	{
		if (UEGlobal.GetBloodArenaMan() != null && UEGlobal.GetBloodArenaMan().MatchOkInfo != null)
		{
			uint instanceId = UEGlobal.GetBloodArenaMan().MatchOkInfo.instanceId;
			long teamId = UEGlobal.GetBloodArenaMan().MatchOkInfo.TeamId;
			int poolId = UEGlobal.GetBloodArenaMan().MatchOkInfo.PoolId;
			UEGlobal.GetBloodArenaMan().DoMatchEnter(false, instanceId, teamId, poolId);
		}
	}

	private void ReadyHandler()
	{
		if (UEGlobal.GetBloodArenaMan() != null && UEGlobal.GetBloodArenaMan().MatchOkInfo != null)
		{
			uint instanceId = UEGlobal.GetBloodArenaMan().MatchOkInfo.instanceId;
			long teamId = UEGlobal.GetBloodArenaMan().MatchOkInfo.TeamId;
			int poolId = UEGlobal.GetBloodArenaMan().MatchOkInfo.PoolId;
			UEGlobal.GetBloodArenaMan().DoMatchEnter(true, instanceId, teamId, poolId);
		}
	}
}
