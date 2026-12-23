using UnityEngine;

public class DlgLeagueBossCell : DlgGridCell
{
	private UELeagueBoss mLeagueBoss;

	public UILabel BossName;

	public UILabel CostKp;

	public UILabel CostLeagueRepuMoney;

	public UILabel AwardDesc;

	public DlgButton CallBtn;

	public UITexture BackTexture;

	public GameObject[] StateObjs;

	public override void OnInit()
	{
		base.OnInit();
		if (CallBtn != null)
		{
			CallBtn.SetOnClickCallback(OnClickCallBtn);
		}
	}

	private bool IsKpEnough(bool showNotify = false)
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null && hostLeague.GetDetail() != null)
		{
			int reputation = hostLeague.GetDetail().GetReputation(3);
			if (reputation < mLeagueBoss.GetCostKp())
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_BOSS_LESS_KP"));
				}
				return false;
			}
		}
		return true;
	}

	private bool IsLeagueRepuMoneyEnough(bool showNotify = false)
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null && hostLeague.GetDetail() != null)
		{
			int reputation = hostLeague.GetDetail().GetReputation(2);
			if (reputation < mLeagueBoss.GetCostLeagueRepuMoney())
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_BOSS_LESS_LEAUGE_REPU_MONEY"));
				}
				return false;
			}
		}
		return true;
	}

	private void OnClickCallBtn()
	{
		if (UEGlobal.GetLeagueActivityMan() == null || mLeagueBoss == null || !IsKpEnough(true) || !IsLeagueRepuMoneyEnough(true))
		{
			return;
		}
		if (UEGlobal.GetLeagueActivityMan().IsInCallBossTime(mLeagueBoss.GetBossWarTime()))
		{
			if (UELeagueActivityMan.HasAuthority())
			{
				if (mLeagueBoss != null)
				{
					UEHostTask.TrackTask(mLeagueBoss.GetGuideTaskID());
					UELeague hostLeague = UEGlobal.GetHostLeague();
					if (hostLeague != null)
					{
						UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.CALL_BOSS, hostLeague.GetId(), hostLeague.GetLevel());
					}
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_BOSS_NO_AUTHORITY"));
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_BOSS_TIME_ERROR"));
		}
	}

	public void SetData(UELeagueBoss leagueBoss)
	{
		mLeagueBoss = leagueBoss;
		Refresh();
	}

	private void Refresh()
	{
		if (mLeagueBoss != null)
		{
			if (BossName != null)
			{
				BossName.text = mLeagueBoss.GetBossName();
			}
			if (AwardDesc != null)
			{
				AwardDesc.text = mLeagueBoss.GetAwardDesc();
			}
			if (CostKp != null)
			{
				CostKp.text = mLeagueBoss.GetCostKp().ToString();
				UIUtility.SetLabelRed(CostKp, !IsKpEnough());
			}
			if (CostLeagueRepuMoney != null)
			{
				CostLeagueRepuMoney.text = mLeagueBoss.GetCostLeagueRepuMoney().ToString();
				UIUtility.SetLabelRed(CostLeagueRepuMoney, !IsLeagueRepuMoneyEnough());
			}
			if (CallBtn != null)
			{
				CallBtn.SetGray(!UELeagueActivityMan.HasAuthority());
			}
			if (BackTexture != null)
			{
				UEGlobal.GetUIAsset(mLeagueBoss.GetBossIconPath(), OnTextureLoaded);
			}
			ShowState(mLeagueBoss.GetState());
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && BackTexture != null)
		{
			BackTexture.mainTexture = obj as Texture;
			if (mLeagueBoss != null)
			{
				BackTexture.SetGray(mLeagueBoss.GetState() == UELeagueBoss.BossState.Finish);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (mLeagueBoss != null && BackTexture != null)
		{
			BackTexture.mainTexture = null;
			UEUITools.ReleaseAsset(mLeagueBoss.GetBossIconPath(), OnTextureLoaded);
		}
	}

	private void ShowState(UELeagueBoss.BossState state)
	{
		if (StateObjs == null)
		{
			return;
		}
		for (int i = 0; i < StateObjs.Length; i++)
		{
			if (StateObjs[i] != null)
			{
				StateObjs[i].SetActive(i == (int)state);
			}
		}
	}
}
