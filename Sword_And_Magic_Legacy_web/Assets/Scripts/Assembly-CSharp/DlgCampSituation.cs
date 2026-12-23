using UnityEngine;

public class DlgCampSituation : DlgPanel
{
	public UILabel CampAPointLabel;

	public UILabel CampBPointLabel;

	public DlgButton QuitBtn;

	public DlgButton InfoBtn;

	public DlgContainer InfoRoot;

	public UILabel CampABossLabel;

	public UILabel CampBBossLabel;

	public UIProgressBar ScoreProgress;

	public DlgButton HelpBtn;

	public UILabel LeftTimelabel;

	private int mMaxPoint;

	private int mEndTime;

	private UECounter mCounter;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mCounter.pause = true;
		if (QuitBtn != null)
		{
			QuitBtn.SetOnClickCallback(OnQuitBtnClick);
		}
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		if (campBattleConfig != null)
		{
			mMaxPoint = campBattleConfig.winner_need_pvp_point;
		}
		if (InfoBtn != null)
		{
			InfoBtn.SetOnPressDownCallback(OnInfoBtnPressDown);
			InfoBtn.SetOnPressUpCallback(OnInfoBtnPressUp);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(OnHelpBtnClick);
		}
		ShowInfoRoot(false);
		RefreshSceneVarData();
	}

	public void SetEndTime(int endTime)
	{
		mEndTime = endTime;
		if (mCounter != null)
		{
			mCounter.pause = false;
		}
		RefreshTime();
	}

	private void OnInfoBtnPressUp()
	{
		ShowInfoRoot(false);
	}

	private void OnInfoBtnPressDown()
	{
		ShowInfoRoot(true);
	}

	private void ShowInfoRoot(bool isShow)
	{
		if (InfoRoot != null)
		{
			InfoRoot.Show(isShow);
		}
	}

	public void SetPvpPoint(int CampAPoint, int CampBPoint)
	{
		if (CampAPointLabel != null)
		{
			CampAPointLabel.text = CampAPoint + "/" + mMaxPoint;
		}
		if (CampBPointLabel != null)
		{
			CampBPointLabel.text = CampBPoint + "/" + mMaxPoint;
		}
	}

	public void SetCampScore(int CampAScore, int CampBScore)
	{
		float num = CampAScore + CampBScore;
		float num2 = ((num != 0f) ? Mathf.Clamp01((float)CampBScore / num) : 0f);
		if (ScoreProgress != null)
		{
			ScoreProgress.value = ((CampAScore != CampBScore) ? num2 : 0.5f);
		}
	}

	private void OnQuitBtnClick()
	{
		UEC2SCmd.CmdLeaveInstance();
	}

	public void RefreshSceneVarData()
	{
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null && campBattleMan != null)
		{
			int maxBossVaule = campBattleMan.GetMaxBossVaule();
			int value = 0;
			curWorld.sceneVarInfo.TryGetValue(campBattleMan.GetSceneVarDataId(UECampBattleMan.CAMP_ENUM.CAMP_A), out value);
			if (CampABossLabel != null)
			{
				CampABossLabel.text = string.Format(UEGlobal.GetString("CAMPA_BOOS_VALUE"), value, maxBossVaule);
			}
			int value2 = 0;
			curWorld.sceneVarInfo.TryGetValue(campBattleMan.GetSceneVarDataId(UECampBattleMan.CAMP_ENUM.CAMP_B), out value2);
			if (CampBBossLabel != null)
			{
				CampBBossLabel.text = string.Format(UEGlobal.GetString("CAMPB_BOOS_VALUE"), value2, maxBossVaule);
			}
		}
	}

	private void OnHelpBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCampBattleInfo>();
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter != null && mCounter.IncCounter(cnt))
		{
			mCounter.Reset();
			RefreshTime();
		}
	}

	private void RefreshTime()
	{
		if (mEndTime > 0)
		{
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			int num = mEndTime - servGMTTime;
			if (num < 0)
			{
				num = 0;
			}
			if (LeftTimelabel != null)
			{
				LeftTimelabel.text = UIUtility.TimeToString(num);
			}
		}
	}
}
