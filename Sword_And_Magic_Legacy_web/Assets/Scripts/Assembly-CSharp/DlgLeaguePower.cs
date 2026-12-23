using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;

public class DlgLeaguePower : DlgPanel
{
	public DlgScrollView ScrollView;

	public DlgButton RecoverBtn;

	private List<LeagueRight> mRights;

	public override void OnInit()
	{
		base.OnInit();
		if (RecoverBtn != null)
		{
			RecoverBtn.SetOnClickCallback(OnRecoverClick);
		}
		SetData();
	}

	public void SetData()
	{
		mRights = new List<LeagueRight>();
		List<LeagueRight> rightSetting = UELeagueUtils.GetRightSetting();
		if (rightSetting != null)
		{
			for (int i = 0; i < rightSetting.Count; i++)
			{
				rightSetting[i].ClearModify();
				if (!rightSetting[i].IsHideInDialog())
				{
					mRights.Add(rightSetting[i]);
				}
			}
		}
		if (mRights != null)
		{
			ScrollView.Init(mRights.Count, OnCreateScrollCell);
			ScrollView.UpdateView();
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgLeaguePowerCell component = item.GetComponent<DlgLeaguePowerCell>();
		if (component != null)
		{
			component.Init(mRights[index]);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (UELeagueUtils.IsRightModified())
		{
			RpcDataVector<LeagueRightsInfo> rpcDataVector = new RpcDataVector<LeagueRightsInfo>();
			for (int i = 1; i < 6; i++)
			{
				LeagueRightsInfo leagueRightsInfo = new LeagueRightsInfo();
				leagueRightsInfo.caste = (byte)i;
				leagueRightsInfo.rights = UELeagueUtils.GetAllRightMask(LeagueRightType.Modified, (LEAGUE_CASTES)i);
				rpcDataVector.Add(leagueRightsInfo);
			}
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestPrivilege(rpcDataVector);
			}
		}
	}

	private void OnRecoverClick()
	{
		RpcDataVector<LeagueRightsInfo> rpcDataVector = new RpcDataVector<LeagueRightsInfo>();
		for (int i = 1; i < 6; i++)
		{
			LeagueRightsInfo leagueRightsInfo = new LeagueRightsInfo();
			leagueRightsInfo.caste = (byte)i;
			leagueRightsInfo.rights = UELeagueUtils.GetAllRightMask(LeagueRightType.Default, (LEAGUE_CASTES)i);
			rpcDataVector.Add(leagueRightsInfo);
		}
		if (UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestPrivilege(rpcDataVector);
		}
	}
}
