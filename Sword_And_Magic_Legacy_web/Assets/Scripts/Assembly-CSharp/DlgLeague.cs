using GNET;

public class DlgLeague : DlgPanel
{
	public UILabel LvLabel;

	public UILabel CampLabel;

	public UILabel NameLabel;

	public UILabel AnnoucementLabel;

	public UILabel LevelProgressLabel;

	public UIProgressBar LevelProgress;

	public DlgButton LevelBtn;

	public UILabel MoneyProgressLabel;

	public UIProgressBar MoneyProgress;

	public DlgButton DonationBtn;

	public DlgButton ChangeNameBtn;

	public UILabel PlayerNumLabel;

	public UILabel PreparatoryNumLabel;

	public UILabel LeagueIDLabel;

	public UILabel LeagueUpgradeNeedMoneyLabel;

	public UILabel LeagueDonationCounterLabel;

	public UIInput AnnounceInput;

	public DlgButton SureBtn;

	public UILabel ReserveMaxLabel;

	public DlgButton AccuseBtn;

	public UILabel AccuseTime_Label;

	private int AccuseDeadline;

	private const int AccuseTime = 86400;

	private int LastHour;

	private int LastMin;

	private UELeague mLeague;

	public override void OnInit()
	{
		base.OnInit();
		if (LevelBtn != null)
		{
			LevelBtn.SetOnClickCallback(UpgradeBtnOnClick);
		}
		if (DonationBtn != null)
		{
			DonationBtn.SetOnClickCallback(OnClickDonationBtn);
		}
		if (SureBtn != null)
		{
			SureBtn.gameObject.SetActive(false);
			SureBtn.SetOnClickCallback(OnAnnouceChangeClicked);
		}
		if (ChangeNameBtn != null)
		{
			ChangeNameBtn.SetOnClickCallback(OnNameChangeClicked);
		}
		if (AnnounceInput != null)
		{
			AnnounceInput.onChange.Add(new EventDelegate(AnnounceEdit));
		}
		if (AccuseBtn != null)
		{
			AccuseBtn.SetOnClickCallback(OnAccuseBtnClick);
			AccuseBtn.Show(false);
		}
		if (AccuseTime_Label != null)
		{
			AccuseTime_Label.gameObject.SetActive(false);
		}
		SetData();
	}

	public void OnAccuseDataRe(LeagueImpeachApply_Re data)
	{
		if (data == null)
		{
			return;
		}
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return;
		}
		LEAGUE_CASTES caste = detail.GetCaste(UEGlobal.GetHostPlayerID());
		if (data.can_impeach == 0)
		{
			if (AccuseBtn != null)
			{
				AccuseBtn.Show(false);
			}
			if (AccuseTime_Label != null)
			{
				AccuseTime_Label.gameObject.SetActive(false);
			}
			AccuseDeadline = -1;
		}
		else
		{
			if (data.can_impeach != 1)
			{
				return;
			}
			if (data.start_time <= 0)
			{
				if (AccuseTime_Label != null)
				{
					AccuseTime_Label.gameObject.SetActive(false);
				}
				AccuseDeadline = -1;
			}
			else
			{
				if (AccuseTime_Label != null)
				{
					AccuseTime_Label.gameObject.SetActive(true);
				}
				AccuseDeadline = data.start_time + 86400;
				LastHour = -1;
				LastMin = -1;
			}
			if (AccuseBtn != null)
			{
				AccuseBtn.Show(true);
				if (data.impeached == 0 && UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_ACCUSE))
				{
					AccuseBtn.SetEnable(true);
				}
				else
				{
					AccuseBtn.SetEnable(false);
				}
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UpdateTime();
	}

	private void UpdateTime()
	{
		if (AccuseTime_Label == null || AccuseDeadline == -1)
		{
			return;
		}
		int num = AccuseDeadline - UEGlobal.GetGame().GetCurServStampTime();
		if (num > 0)
		{
			int num2 = num / 3600;
			int num3 = (num - num2 * 3600) / 60;
			if (num2 == LastHour && num3 == LastMin)
			{
				return;
			}
			LastHour = num2;
			LastMin = num3;
			if (num2 > 0)
			{
				AccuseTime_Label.text = ((num2 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_HOUR1"), num2) : string.Format(UEGlobal.GetString("HOME_LEFT_HOUR2"), num2));
			}
			else
			{
				if (num2 != 0)
				{
					return;
				}
				if (num3 > 0)
				{
					if (num3 >= 10)
					{
						AccuseTime_Label.text = string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE2"), num3);
					}
					else
					{
						AccuseTime_Label.text = string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE1"), num3);
					}
				}
				else
				{
					AccuseTime_Label.text = string.Format(UEGlobal.GetString("HOME_LESS_MINUTE"));
				}
			}
		}
		else
		{
			AccuseTime_Label.text = string.Format(UEGlobal.GetString("HOME_LESS_MINUTE"));
			AccuseDeadline = -1;
			UEC2SDlv.GetLeagueAccuseInfo();
		}
	}

	public void SetData()
	{
		mLeague = UEGlobal.GetHostLeague();
		if (mLeague == null)
		{
			return;
		}
		UELeagueDetail detail = mLeague.GetDetail();
		if (detail == null)
		{
			return;
		}
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig == null)
		{
			return;
		}
		if (!UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_ANNOUNCE))
		{
			AnnounceInput.enabled = false;
		}
		if (LvLabel != null)
		{
			LvLabel.text = mLeague.GetLevel().ToString();
		}
		if (CampLabel != null)
		{
			CampLabel.text = UECampBattleMan.GetCampName(mLeague.GetCamp());
			if (mLeague.GetCamp() != UECampBattleMan.CAMP_ENUM.NONE_CAMP)
			{
				CampLabel.color = UECampBattleMan.GetCampColor(mLeague.GetCamp());
			}
		}
		if (NameLabel != null)
		{
			NameLabel.text = mLeague.GetName();
		}
		if (AnnoucementLabel != null)
		{
			AnnoucementLabel.text = mLeague.GetAnnounce_Inner();
		}
		if (string.IsNullOrEmpty(mLeague.GetAnnounce_Inner()))
		{
			AnnoucementLabel.text = UEGlobal.GetString("LEAGUE_ANNOUNCE_DEFAULT");
		}
		if (LeagueIDLabel != null)
		{
			LeagueIDLabel.text = mLeague.mID.ToString();
		}
		if (LevelProgressLabel != null)
		{
			LevelProgressLabel.text = UIUtility.GetProgressText(mLeague.GetDetail().GetReputation(1), leagueConfig.league_level_ups[mLeague.GetLevel() - 1].require_repus[0].value);
		}
		if (LevelProgress != null)
		{
			LevelProgress.value = (float)mLeague.GetDetail().GetReputation(1) / (float)leagueConfig.league_level_ups[mLeague.GetLevel() - 1].require_repus[0].value;
		}
		if (LeagueUpgradeNeedMoneyLabel != null)
		{
			LeagueUpgradeNeedMoneyLabel.text = leagueConfig.league_level_ups[mLeague.GetLevel() - 1].require_repus[1].value.ToString();
		}
		if (PlayerNumLabel != null && mLeague.GetDetail().GetLeagueMemberList() != null && UEGlobal.GetLeagueMan() != null)
		{
			PlayerNumLabel.text = string.Format("{0}/{1}", mLeague.GetDetail().GetLeagueInfo().full_members_num, UEGlobal.GetLeagueMan().GetMaxMemberNum((uint)mLeague.GetLevel()));
		}
		if (PreparatoryNumLabel != null && mLeague.GetDetail().GetLeagueMemberList() != null && UEGlobal.GetLeagueMan() != null)
		{
			PreparatoryNumLabel.text = string.Format("{0}/{1}", mLeague.GetDetail().GetLeagueInfo().reserve_members_num, UEGlobal.GetLeagueMan().GetMaxReserveNum((uint)mLeague.GetLevel()));
			if (mLeague.GetDetail().GetLeagueInfo().reserve_members_num >= UEGlobal.GetLeagueMan().GetMaxReserveNum((uint)mLeague.GetLevel()))
			{
				ReserveMaxLabel.gameObject.SetActive(true);
			}
		}
		if (MoneyProgressLabel != null)
		{
			MoneyProgressLabel.text = mLeague.GetDetail().GetReputation(2).ToString();
		}
		if (ChangeNameBtn != null)
		{
			if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_CHANGE_NAME))
			{
				ChangeNameBtn.gameObject.SetActive(true);
			}
			else
			{
				ChangeNameBtn.gameObject.SetActive(false);
			}
		}
		if (LevelBtn != null)
		{
			if (mLeague.GetLevel() == UELeagueUtils.GetLeagueMaxLevel())
			{
				LevelBtn.gameObject.SetActive(true);
				LevelBtn.SetEnable(true);
				LevelBtn.SetGray(true);
			}
			else if (UELeagueUtils.DoHostHaveRight(LEAGUE_RIGHTS.LEAGUE_PR_LVLUP))
			{
				LevelBtn.gameObject.SetActive(true);
				LevelBtn.SetEnable(true);
			}
			else
			{
				LevelBtn.SetEnable(false);
			}
		}
		UEC2SDlv.GetLeagueAccuseInfo();
	}

	public override void OnShow()
	{
		base.OnShow();
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			if (hostTaskMan.IsTaskComplete(736u) || hostTaskMan.IsTaskComplete(884u) || hostTaskMan.IsTaskComplete(885u))
			{
				LeagueDonationCounterLabel.text = "1/1";
			}
			else
			{
				LeagueDonationCounterLabel.text = "0/1";
			}
		}
	}

	private void UpgradeBtnOnClick()
	{
		mLeague = UEGlobal.GetHostLeague();
		if (mLeague == null)
		{
			return;
		}
		LEAGUE_CONFIG leagueConfig = UEDataUtil.GetLeagueConfig();
		if (leagueConfig == null)
		{
			return;
		}
		if (mLeague.GetLevel() == UELeagueUtils.GetLeagueMaxLevel())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_LEVEL_UP_MAX"));
			return;
		}
		int num = leagueConfig.league_level_ups[mLeague.GetLevel() - 1].require_repus[0].value - mLeague.GetDetail().GetReputation(1);
		int num2 = leagueConfig.league_level_ups[mLeague.GetLevel() - 1].require_repus[1].value - mLeague.GetDetail().GetReputation(2);
		if (num > 0 && num2 > 0)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_LEVEL_UP_NEED_ALL"), num, num2));
			return;
		}
		if (num > 0 && num2 <= 0)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_LEVEL_UP_NEED_EXP"), num));
			return;
		}
		if (num <= 0 && num2 > 0)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("LEAGUE_LEVEL_UP_NEED_MONEY"), num2));
			return;
		}
		string text = string.Format(UEGlobal.GetString("LEAGUE_UPGRADE_CONFIRM"), leagueConfig.league_level_ups[mLeague.GetLevel() - 1].require_repus[1].value);
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
		{
			if (witchbth == DlgMsgBox.MB_BUTTON.OK && UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueLevelUp();
			}
		});
	}

	private void OnClickDonationBtn()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueDonation>();
		Close();
		UEGlobal.GetUIMan().CloseDialog<DlgLeagueMain>();
	}

	public void SetName(string newName)
	{
		if (NameLabel != null)
		{
			NameLabel.text = newName;
		}
	}

	public void SetAnnounce(string content)
	{
		if (AnnounceInput != null && SureBtn != null)
		{
			AnnounceInput.value = content;
			SureBtn.gameObject.SetActive(false);
		}
	}

	public void OnAnnouceChangeClicked()
	{
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null && hostLeague.GetAnnounce_Inner() != AnnounceInput.value && UEGlobal.GetLeagueMan() != null)
		{
			UEGlobal.GetLeagueMan().RequestLeagueAnnouce(AnnounceInput.value);
		}
	}

	public void OnNameChangeClicked()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		UELeagueActivityMan leagueActivityMan = UEGlobal.GetLeagueActivityMan();
		if (leagueActivityMan != null)
		{
			if (hostPlayer.Fighting)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_OP_RENAME_IN_FIGHTING"));
				return;
			}
			if (leagueActivityMan.IsInActivityTime(UELeagueActivityMan.LeagueActivityType.War))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_OP_RENAME_IN_WAR"));
				return;
			}
			UEGlobal.GetUIMan().OpenDialog<DlgLeagueChangeName>();
			Hide();
		}
	}

	public void AnnounceEdit()
	{
		SureBtn.gameObject.SetActive(true);
	}

	public void OnAccuseBtnClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("LEAGUE_ACCUSE_SURE")), string.Empty, AccuseSureCallBack);
	}

	private void AccuseSureCallBack(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.ApplyLeagueAccuse();
		}
	}
}
