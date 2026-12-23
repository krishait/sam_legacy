using System.Collections.Generic;

public class DlgTeamWaiting : DlgPanel
{
	public DlgScrollView ScrollView;

	private List<UETeamPlatformBaseMan.RegisterInfo> teamInfo = new List<UETeamPlatformBaseMan.RegisterInfo>();

	public override void OnShow()
	{
		base.OnShow();
		UpdateTeamInfo();
	}

	public void UpdateTeamInfo()
	{
		UpdatePlatformRegisterInfo();
		if (ScrollView != null)
		{
			int count = teamInfo.Count;
			if (count != 0)
			{
				ScrollView.Init(count, CreateMatchDungeonCell);
				ScrollView.UpdateView();
			}
			else
			{
				Close();
			}
		}
	}

	private void UpdatePlatformRegisterInfo()
	{
		teamInfo.Clear();
		UETeamPlatformBaseMan uETeamPlatformBaseMan = null;
		int i = 0;
		for (int num = 6; i < num; i++)
		{
			uETeamPlatformBaseMan = UETeamPlatformBaseMan.GetTeamPlatformManByType((UETeamPlatformBaseMan.PlatformType)i);
			if (uETeamPlatformBaseMan != null)
			{
				AddPlatformRegisterInfo(uETeamPlatformBaseMan);
			}
		}
	}

	private void AddPlatformRegisterInfo(UETeamPlatformBaseMan man)
	{
		if (man == null)
		{
			return;
		}
		int num = -1;
		List<UETeamPlatformBaseMan.RegisterInfo> registerInfoList = man.RegisterInfoList;
		UETeamPlatformBaseMan.RegisterInfo registerInfo = null;
		bool flag = true;
		if (registerInfoList == null)
		{
			return;
		}
		for (int i = 0; i < registerInfoList.Count; i++)
		{
			if (registerInfoList[i].type != UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE)
			{
				if (registerInfoList[i].state == UETeamPlatformBaseMan.TeamPlatform_STATE.Registered)
				{
					teamInfo.Add(registerInfoList[i]);
				}
			}
			else if (registerInfoList[i].state == UETeamPlatformBaseMan.TeamPlatform_STATE.Registered)
			{
				if (flag && registerInfo == null)
				{
					registerInfo = new UETeamPlatformBaseMan.RegisterInfo();
					registerInfo.instanceId = registerInfoList[i].instanceId;
					registerInfo.BeginTime = registerInfoList[i].BeginTime;
					registerInfo.type = registerInfoList[i].type;
					registerInfo.state = UETeamPlatformBaseMan.TeamPlatform_STATE.Registered;
				}
			}
			else
			{
				registerInfo = null;
				flag = false;
			}
		}
		if (flag && registerInfo != null)
		{
			teamInfo.Add(registerInfo);
		}
	}

	private void CreateMatchDungeonCell(DlgGridCell cell, int index)
	{
		DlgTeamWaitingCell component = cell.GetComponent<DlgTeamWaitingCell>();
		if (!(component == null))
		{
			component.UpdataInfo(teamInfo[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		teamInfo = null;
	}
}
