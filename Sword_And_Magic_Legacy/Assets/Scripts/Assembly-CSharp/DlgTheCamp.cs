using System;
using GNET.Rpcdata;
using UnityEngine;

public class DlgTheCamp : DlgPanel
{
	public DlgContainer WaitingRoot;

	public DlgContainer ContentRoot;

	public UILabel NameLabel;

	public UIProgressBar PrivateScroeProgress;

	public UIProgressBar CampScroeProgress;

	public DlgGridView LvAwardGrid;

	public UIProgressBar WoodProgress;

	public UIProgressBar MineralProgress;

	public UIProgressBar FruitProgress;

	public UILabel WoodCampALabel;

	public UILabel WoodCampBLabel;

	public UILabel MineralCampALabel;

	public UILabel MineralCampBLabel;

	public UILabel FruitCampALabel;

	public UILabel FruitCampBLabel;

	public DlgButton HelpBtn;

	public DlgButton InfoBtn;

	public DlgButton EnterBtn;

	public DlgButton ExchangeBtn;

	public DlgButton RankBtn;

	public DlgButton LotteryBtn;

	public DlgContainer CampADescRoot;

	public DlgContainer CampBDescRoot;

	public UILabel SynLabel;

	public UILabel CloseLabel;

	public UITexture Texture;

	public string CampAPath;

	public string CampBPath;

	public int DetaleTime = 3;

	private UECampBattleMan mCampBattleMan;

	private UECampBattleMan.CAMP_ENUM mCamp;

	private UECounter mCounter;

	private int mSynInterval;

	private DateTime mLastSynTime;

	private DateTime mSettlementTimes;

	private CampBattleConfig mConfig;

	private UECampBattleMan.Week_Type_Enum weekCount;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
		if (WaitingRoot != null)
		{
			WaitingRoot.Show();
		}
		if (ContentRoot != null)
		{
			ContentRoot.Hide();
		}
		UEC2SCmd.GetCampInfo();
		mCampBattleMan = UEGlobal.GetCampBattleMan();
		if (mCampBattleMan == null)
		{
			return;
		}
		mConfig = UEDataUtil.GetCampBattleConfig();
		mCamp = UECampBattleMan.GetHostPlayerCamp();
		if (Texture != null)
		{
			if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_A)
			{
				UEGlobal.GetUIAsset(CampAPath, TextureLoaded);
			}
			else if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_B)
			{
				UEGlobal.GetUIAsset(CampBPath, TextureLoaded);
			}
		}
		if (NameLabel != null)
		{
			NameLabel.text = UECampBattleMan.GetCampName(mCamp);
			if (mCamp != UECampBattleMan.CAMP_ENUM.NONE_CAMP)
			{
				NameLabel.color = UECampBattleMan.GetCampColor(mCamp);
			}
		}
		if (CampADescRoot != null)
		{
			CampADescRoot.Show(mCamp == UECampBattleMan.CAMP_ENUM.CAMP_A);
		}
		if (CampBDescRoot != null)
		{
			CampBDescRoot.Show(mCamp == UECampBattleMan.CAMP_ENUM.CAMP_B);
		}
		if (LvAwardGrid != null)
		{
			LvAwardGrid.Init(mCampBattleMan.GetPVEAwardLvCount(), LvAwardCellCreate);
			LvAwardGrid.UpdateView();
		}
		if (InfoBtn != null)
		{
			InfoBtn.SetOnClickCallback(OnInfoBtnClick);
		}
		if (EnterBtn != null)
		{
			EnterBtn.SetOnClickCallback(OnEnterBtnClick);
		}
		if (ExchangeBtn != null)
		{
			ExchangeBtn.SetOnClickCallback(OnExchagneBtnClick);
		}
		if (RankBtn != null)
		{
			RankBtn.SetOnClickCallback(OnRankBtnClick);
		}
		if (LotteryBtn != null)
		{
			LotteryBtn.SetOnClickCallback(OnLotteryBtnClick);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(OnHelpBtnClick);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mCampBattleMan == null)
		{
			return;
		}
		if (EnterBtn != null)
		{
			if (mCampBattleMan.IsInCampBattleMap())
			{
				EnterBtn.SetGray(true);
			}
			else
			{
				EnterBtn.SetGray(false);
			}
		}
		if (PrivateScroeProgress != null)
		{
			int privateScore = mCampBattleMan.GetPrivateScore();
			int maxPrivateScore = mCampBattleMan.GetMaxPrivateScore();
			PrivateScroeProgress.value = ((maxPrivateScore != 0) ? ((float)privateScore / (float)maxPrivateScore) : 0f);
		}
	}

	public void ShowContent()
	{
		if (WaitingRoot != null)
		{
			WaitingRoot.Hide();
		}
		if (ContentRoot != null)
		{
			ContentRoot.Show();
		}
	}

	private void LvAwardCellCreate(DlgGridCell cell, int index)
	{
		DlgCampPVELVAwardCell dlgCampPVELVAwardCell = cell as DlgCampPVELVAwardCell;
		if (dlgCampPVELVAwardCell != null)
		{
			dlgCampPVELVAwardCell.SetInfo(index + 1, mCamp);
		}
	}

	public void SetAwardState(int level, UECampBattleMan.CAMP_PVE_AWARD_STATE state)
	{
		if (!(LvAwardGrid != null))
		{
			return;
		}
		for (int i = 0; i < LvAwardGrid.GetCellCount(); i++)
		{
			DlgCampPVELVAwardCell dlgCampPVELVAwardCell = LvAwardGrid.GetCell(i) as DlgCampPVELVAwardCell;
			if (dlgCampPVELVAwardCell != null && dlgCampPVELVAwardCell.GetAwardLv() == level)
			{
				dlgCampPVELVAwardCell.SetAwardState(state);
			}
		}
	}

	public void SetWood(uint campAValue, uint campBValue)
	{
		if (mCampBattleMan == null)
		{
			return;
		}
		float campARatio = 0f;
		float campBRatio = 0f;
		ValueToRatio(campAValue, campBValue, ref campARatio, ref campBRatio);
		if (WoodProgress != null)
		{
			WoodProgress.value = campBRatio;
		}
		float num = mCampBattleMan.GetWoodAddRatio() * 100f;
		if (WoodCampALabel != null)
		{
			WoodCampALabel.text = string.Format(UEGlobal.GetString("CAMPA_ADD"), Math.Round(campARatio * num, 1));
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				UILabel woodCampALabel = WoodCampALabel;
				woodCampALabel.text = woodCampALabel.text + " " + campAValue;
			}
		}
		if (WoodCampBLabel != null)
		{
			WoodCampBLabel.text = string.Format(UEGlobal.GetString("CAMPB_ADD"), Math.Round(campBRatio * num, 1));
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				UILabel woodCampBLabel = WoodCampBLabel;
				woodCampBLabel.text = woodCampBLabel.text + " " + campBValue;
			}
		}
	}

	public void SetMineral(uint campAValue, uint campBValue)
	{
		if (mCampBattleMan == null)
		{
			return;
		}
		float campARatio = 0f;
		float campBRatio = 0f;
		ValueToRatio(campAValue, campBValue, ref campARatio, ref campBRatio);
		if (MineralProgress != null)
		{
			MineralProgress.value = campBRatio;
		}
		float num = mCampBattleMan.GetMineralAddRatio() * 100f;
		if (MineralCampALabel != null)
		{
			MineralCampALabel.text = string.Format(UEGlobal.GetString("CAMPA_ADD"), Math.Round(campARatio * num, 1));
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				UILabel mineralCampALabel = MineralCampALabel;
				mineralCampALabel.text = mineralCampALabel.text + " " + campAValue;
			}
		}
		if (MineralCampBLabel != null)
		{
			MineralCampBLabel.text = string.Format(UEGlobal.GetString("CAMPB_ADD"), Math.Round(campBRatio * num, 1));
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				UILabel mineralCampBLabel = MineralCampBLabel;
				mineralCampBLabel.text = mineralCampBLabel.text + " " + campBValue;
			}
		}
	}

	public void SetFruit(uint campAValue, uint campBValue)
	{
		if (mCampBattleMan == null)
		{
			return;
		}
		float campARatio = 0f;
		float campBRatio = 0f;
		ValueToRatio(campAValue, campBValue, ref campARatio, ref campBRatio);
		if (FruitProgress != null)
		{
			FruitProgress.value = campBRatio;
		}
		float num = mCampBattleMan.GetFruitAddRatio() * 100f;
		if (FruitCampALabel != null)
		{
			FruitCampALabel.text = string.Format(UEGlobal.GetString("CAMPA_ADD"), Math.Round(campARatio * num, 1));
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				UILabel fruitCampALabel = FruitCampALabel;
				fruitCampALabel.text = fruitCampALabel.text + " " + campAValue;
			}
		}
		if (FruitCampBLabel != null)
		{
			FruitCampBLabel.text = string.Format(UEGlobal.GetString("CAMPB_ADD"), Math.Round(campBRatio * num, 1));
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				UILabel fruitCampBLabel = FruitCampBLabel;
				fruitCampBLabel.text = fruitCampBLabel.text + " " + campBValue;
			}
		}
	}

	public void SetCampScore(uint campAValue, uint campBValue)
	{
		if (mCampBattleMan != null)
		{
			float campARatio = 0f;
			float campBRatio = 0f;
			ValueToRatio(campAValue, campBValue, ref campARatio, ref campBRatio);
			if (CampScroeProgress != null)
			{
				CampScroeProgress.value = campBRatio;
			}
		}
	}

	private void ValueToRatio(uint campAValue, uint campBValue, ref float campARatio, ref float campBRatio)
	{
		if (campAValue == campBValue)
		{
			campARatio = (campBRatio = 0.5f);
			return;
		}
		float num = campAValue + campBValue;
		campARatio = (float)campAValue / num;
		campBRatio = (float)campBValue / num;
	}

	public void SetPVEAwardState(CampRewards campRewards)
	{
		if (mCampBattleMan == null || campRewards == null || !(LvAwardGrid != null))
		{
			return;
		}
		int privateScoreLv = mCampBattleMan.GetPrivateScoreLv();
		for (int i = 0; i < mCampBattleMan.GetPVEAwardLvCount(); i++)
		{
			DlgCampPVELVAwardCell dlgCampPVELVAwardCell = LvAwardGrid.GetCell(i) as DlgCampPVELVAwardCell;
			if (!(dlgCampPVELVAwardCell != null))
			{
				continue;
			}
			UECampBattleMan.CAMP_PVE_AWARD_STATE awardState = UECampBattleMan.CAMP_PVE_AWARD_STATE.NOT_REACH;
			if (i < privateScoreLv && i < campRewards.rewards_state.Count)
			{
				awardState = UECampBattleMan.CAMP_PVE_AWARD_STATE.CAN_GET;
				CampRewardState campRewardState = campRewards.rewards_state[i] as CampRewardState;
				if (campRewardState.reward_state == 1)
				{
					awardState = UECampBattleMan.CAMP_PVE_AWARD_STATE.GETTEN;
				}
			}
			dlgCampPVELVAwardCell.SetAwardState(awardState);
		}
	}

	private void OnInfoBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCampReveal>();
	}

	private void OnEnterBtnClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.Fighting)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAMP_ENTER_ERR_FIGHT"));
			return;
		}
		if (hostPlayer != null && hostPlayer.IsInParade())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAMP_ENTER_ERR_PARADE"));
			return;
		}
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (!campBattleMan.IsInOpenTime())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAMP_ENTER_ERR_TIME"));
		}
		else
		{
			UEC2SCmd.EnterCamp();
		}
	}

	private void OnExchagneBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgExchangeMain>();
		DlgExchange dialog = UEGlobal.GetUIMan().GetDialog<DlgExchange>();
		if (dialog != null)
		{
			if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_A)
			{
				dialog.SelectShop(9541);
			}
			else if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_B)
			{
				dialog.SelectShop(9542);
			}
		}
	}

	private void OnRankBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgRanksMain>();
		DlgRanksList dialog = UEGlobal.GetUIMan().GetDialog<DlgRanksList>();
		if (dialog != null)
		{
			if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_A)
			{
				dialog.SelectRank(DlgRanksList.RankType.CAMP_LEAGUE_RANK);
			}
			else if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_B)
			{
				dialog.SelectRank(DlgRanksList.RankType.CAMP_LEAGUE_RANK, 1);
			}
		}
	}

	private void OnLotteryBtnClick()
	{
		DlgLottery dlgLottery = UEGlobal.GetUIMan().OpenDialog<DlgLottery>();
		if (dlgLottery != null)
		{
			dlgLottery.ShowLotteryType(DlgLottery.SHOW_LOTTERY_TYPE.CAMP);
		}
	}

	private void OnHelpBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCampAwardDesc>();
	}

	private void TextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			Texture.mainTexture = obj as Texture;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (Texture != null)
		{
			Texture.mainTexture = null;
			if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_A)
			{
				UEUITools.ReleaseAsset(CampAPath, TextureLoaded);
			}
			else if (mCamp == UECampBattleMan.CAMP_ENUM.CAMP_B)
			{
				UEUITools.ReleaseAsset(CampBPath, TextureLoaded);
			}
		}
	}

	public void SetGetCampInfoTime(int week)
	{
		CampBattleConfig campBattleConfig = UEDataUtil.GetCampBattleConfig();
		UEGame game = UEGlobal.GetGame();
		if (campBattleConfig == null || game == null)
		{
			return;
		}
		mSynInterval = campBattleConfig.time_syn;
		DateTime servLocalTime = game.GetServLocalTime();
		int num = servLocalTime.Hour * 3600 + servLocalTime.Minute * 60 + servLocalTime.Second;
		int num2 = ((campBattleConfig.time_syn > 0) ? (-((num - campBattleConfig.time_syn_start) % campBattleConfig.time_syn)) : 0);
		mLastSynTime = servLocalTime.AddSeconds(num2);
		int num3 = UETimeUtil.GetWeekdayIntervalSeconds(mConfig.statement_time, servLocalTime);
		if (num3 < 0)
		{
			num3 += 604800;
		}
		int num4 = (1 - mConfig.statement_time.weekday) * 3600 * 24 + (5 - mConfig.statement_time.hour) * 3600 - mConfig.statement_time.minute * 60 - mConfig.statement_time.second;
		if (num4 < 0)
		{
			num4 += 604800;
		}
		weekCount = (UECampBattleMan.Week_Type_Enum)week;
		if (num3 >= num4)
		{
			if (weekCount == UECampBattleMan.Week_Type_Enum.SingleWeek)
			{
				weekCount = UECampBattleMan.Week_Type_Enum.DoubleWeek;
			}
			else if (weekCount == UECampBattleMan.Week_Type_Enum.DoubleWeek)
			{
				weekCount = UECampBattleMan.Week_Type_Enum.SingleWeek;
			}
		}
		if (mConfig.statement_week != (int)weekCount)
		{
			mSettlementTimes = servLocalTime.AddSeconds(num3 + 604800);
		}
		else
		{
			mSettlementTimes = servLocalTime.AddSeconds(num3);
		}
		RefreshTime();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mCounter.IncCounter(cnt))
			{
				mCounter.Reset();
				RefreshTime();
			}
		}
	}

	private void RefreshTime()
	{
		DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
		if (mSynInterval > 0)
		{
			int num = (int)(servLocalTime - mLastSynTime).TotalSeconds;
			if (num > mSynInterval + DetaleTime)
			{
				UEC2SCmd.GetCampInfo();
				if (SynLabel != null)
				{
					SynLabel.text = UIUtility.TimeLengthToString(0);
				}
			}
			else if (mSynInterval < num)
			{
				if (SynLabel != null)
				{
					SynLabel.text = UIUtility.TimeLengthToString(0);
				}
			}
			else if (SynLabel != null)
			{
				SynLabel.text = UIUtility.TimeLengthToString(mSynInterval - num);
			}
		}
		int num2 = (int)(mSettlementTimes - servLocalTime).TotalSeconds;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (CloseLabel != null)
		{
			CloseLabel.text = UIUtility.TimeLengthToString(num2);
		}
	}
}
