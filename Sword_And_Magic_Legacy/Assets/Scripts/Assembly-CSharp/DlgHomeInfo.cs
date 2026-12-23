using GNET;
using UEEngine;
using UnityEngine;

public class DlgHomeInfo : DlgPanel
{
	private enum VisitAndHomeBoard
	{
		visit = 0,
		homeboard = 1,
		count = 2
	}

	public GameObject beforeGotHome_Node;

	public GameObject afterGotHome_Node;

	public GameObject beforeActive_Node;

	public UILabel homeName_Label;

	public UILabel homeLvl_label;

	public UISprite home_Icon;

	public DlgButton auction_Button;

	public DlgButton auctionInDoor_Button;

	public DlgButton navHome_Button;

	public DlgButton activeHome_Button;

	public DlgButton cancelHome_Button;

	public DlgButton goHome_Button;

	public UILabel beforeGotHome_Label;

	public DlgButton msgBtn;

	public UILabel releaseHome_Label;

	public UILabel releaseLeftTime_Label;

	private UEHomeLandMan.HostHouseInfo homeinfo;

	private UEHostHomeMainTainState maintainstate;

	private int levelLimit = 100;

	public GameObject beforeHaveHome_Node;

	public UILabel beforeHaveHome_Label;

	public GameObject afterHaveHome_Node;

	public DlgButton homeRank_Button;

	public UILabel livability_Label;

	public GameObject livability_Node;

	public UIProgressBar[] livability_Bars;

	public UILabel[] livabilityValue_Labels;

	public UILabel[] livabilityName_Labels;

	private int livabilityDisplayLevelLimit = 4;

	public GameObject visitSetting_Node;

	public GameObject homeBoardSetting_Node;

	public DlgButton visitSetting_Btn;

	public DlgButton homeBoardSetting_Btn;

	public DlgSimpleTabView visitAndHomeBoard_TabView;

	private int curselect;

	private const int INPUTCHARACTERLIMIT = 100;

	public UIInput homeBoard_Input;

	public UILabel homeBoard_Label;

	public DlgButton homeBoardSure_Btn;

	private string homeBoard_Str;

	private string homeBoard_Temp_Str;

	public DlgButton isFriendVisit_Btn;

	public DlgButton isLeagueVisit_Btn;

	public DlgButton isTeamMemberVisit_Btn;

	public DlgButton isOtherVisit_Btn;

	private const int animGroup = 4;

	private const int animGroup2 = 3;

	private bool isFriendVisit;

	private bool isLeagueVisit;

	private bool isTeamMemberVisit;

	private bool isOtherVisit;

	public UILabel mainTainLeftTime_Label;

	public UILabel curFund_Label;

	public UILabel needFund_Label;

	public UIProgressBar playerFund_Bar;

	public UIProgressBar needFund_bar;

	public DlgButton saveMoney_Btn;

	public DlgButton mainTainHelp_Btn;

	public GameObject warning_Node;

	public GameObject curFund_Node;

	public GameObject nextFund_Node;

	public GameObject bar_Node;

	public GameObject normal_Node;

	public GameObject lowConsume_Node;

	public GameObject freeze_Node;

	private const int TAKE_BACK_DISPLAY_DAYS = 7;

	private bool isMainTainNeed;

	private int curMainTainMoney;

	private int needMainTainMoney;

	private int mainTainState;

	private int maintainTimeStamp;

	private int maintainlastDay;

	private int maintainlastHour;

	private int maintainlastMinute;

	private int maintainTakeBackTimeStamp;

	private int maintainTakeBacklastDay;

	private int maintainTakeBacklastHour;

	private int maintainTakeBacklastMinute;

	public UILabel mainTainTakeBack_Label;

	private const int SPECIALVALUE = -1;

	public override void OnShow()
	{
		base.OnShow();
		GeneralInit();
		UpdateHostHomeInfo();
	}

	protected override void Tick()
	{
		base.Tick();
		UpdateMainTainTime();
		UpdateMainTainTakeBackTime();
	}

	private void GeneralInit()
	{
		homeinfo = null;
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		if (msgBtn != null)
		{
			msgBtn.SetOnClickCallback(MsgBtnOnClick);
		}
		if (cancelHome_Button != null)
		{
			cancelHome_Button.SetOnClickCallback(OnCancelHomeButtonClick);
			cancelHome_Button.gameObject.SetActive(false);
		}
		if (goHome_Button != null)
		{
			goHome_Button.SetOnClickCallback(OnGoHomeButtonClick);
			goHome_Button.gameObject.SetActive(false);
		}
		if (navHome_Button != null)
		{
			navHome_Button.SetOnClickCallback(OnNavHomeButtonClick);
			if (homelandMan.IsInHomeInstance())
			{
				navHome_Button.gameObject.SetActive(false);
			}
			else
			{
				navHome_Button.gameObject.SetActive(true);
			}
		}
		if (activeHome_Button != null)
		{
			activeHome_Button.SetOnClickCallback(OnActiveButtonClick);
			activeHome_Button.gameObject.SetActive(false);
		}
		if (auction_Button != null)
		{
			auction_Button.SetOnClickCallback(OnAuctionButtonClick);
			auction_Button.gameObject.SetActive(false);
		}
		if (auctionInDoor_Button != null)
		{
			auctionInDoor_Button.SetOnClickCallback(OnAcutionInDoorButtonClick);
			auctionInDoor_Button.gameObject.SetActive(false);
		}
		if (homeRank_Button != null)
		{
			homeRank_Button.SetOnClickCallback(OnHomeRankButtonClick);
		}
		if (beforeGotHome_Node != null)
		{
			beforeGotHome_Node.gameObject.SetActive(false);
		}
		if (afterGotHome_Node != null)
		{
			afterGotHome_Node.gameObject.SetActive(false);
		}
		if (beforeActive_Node != null)
		{
			beforeActive_Node.gameObject.SetActive(false);
		}
		if (releaseLeftTime_Label != null)
		{
			releaseHome_Label.gameObject.SetActive(false);
			releaseLeftTime_Label.text = null;
		}
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf == null)
		{
			return;
		}
		int[] homeLandInstanceIds = UEGlobal.GetClientSpecialConf().homeLandInstanceIds;
		if (homeLandInstanceIds == null || homeLandInstanceIds.Length < 1)
		{
			return;
		}
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (insanceConf != null)
		{
			InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(homeLandInstanceIds[0]);
			if (instanceInfo != null)
			{
				levelLimit = instanceInfo.needLv;
			}
		}
	}

	public void UpdateHostHomeInfo()
	{
		if (UEGlobal.IsServerCentral() || UEPlayerUtil.IsHostInChaosMazeMap())
		{
			SetInCentral();
			return;
		}
		UpdateHomeInfo();
		UpdateLivability();
		MainTainInfoInit();
		HomeBoardAndVisitSettingInit();
	}

	private void SetInCentral()
	{
		if (afterGotHome_Node != null)
		{
			afterGotHome_Node.SetActive(false);
		}
		if (beforeGotHome_Node != null)
		{
			beforeGotHome_Node.SetActive(true);
		}
		if (beforeActive_Node != null)
		{
			beforeActive_Node.SetActive(false);
		}
		if (navHome_Button != null)
		{
			navHome_Button.gameObject.SetActive(false);
		}
		if (activeHome_Button != null)
		{
			activeHome_Button.gameObject.SetActive(false);
		}
		if (auction_Button != null)
		{
			auction_Button.gameObject.SetActive(false);
		}
		if (auctionInDoor_Button != null)
		{
			auctionInDoor_Button.gameObject.SetActive(false);
		}
		SetIsActiveHome(false);
		if (beforeGotHome_Label != null)
		{
			beforeGotHome_Label.gameObject.SetActive(false);
		}
		if (beforeHaveHome_Label != null)
		{
			if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				beforeHaveHome_Label.text = UEGlobal.GetString("GENERAL_HOME_FORBID");
			}
			else
			{
				beforeHaveHome_Label.text = UEGlobal.GetString("HOME_CENTRAL_NO");
			}
		}
	}

	private void UpdateHomeInfo()
	{
		homeinfo = null;
		maintainstate = UEHostHomeMainTainState.HOME_MAINTAIN_NORMAL;
		if (beforeHaveHome_Label != null)
		{
			beforeHaveHome_Label.text = UEGlobal.GetString("HOME_NORMAL_OP");
		}
		if (beforeGotHome_Label != null)
		{
			beforeGotHome_Label.gameObject.SetActive(true);
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		if (homelandMan.IsHostHaveHome())
		{
			UEHomeLandMan.HostHouseInfo hostHomeInfo = homelandMan.GetHostHomeInfo();
			if (hostHomeInfo == null)
			{
				return;
			}
			homeinfo = hostHomeInfo;
			maintainstate = (UEHostHomeMainTainState)hostHomeInfo.maintainstate;
			DATA_TYPE dt;
			HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)homeinfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
			INDOOR_CONFIG iNDOOR_CONFIG = UEGlobal.GetDataMan().GetData((uint)homeinfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
			if (hOME_CONFIG != null && iNDOOR_CONFIG != null)
			{
				if (homeName_Label != null)
				{
					homeName_Label.gameObject.SetActive(true);
					homeName_Label.text = UEGlobal.GetDataMan().GetTextByID((uint)hOME_CONFIG.house_id_name);
				}
				if (homeLvl_label != null)
				{
					homeLvl_label.gameObject.SetActive(true);
					homeLvl_label.text = UEGlobal.GetString("HOME_TYPE_" + iNDOOR_CONFIG.home_type);
				}
				if (home_Icon != null)
				{
					home_Icon.gameObject.SetActive(true);
					UEUITools.SetSpriteName(home_Icon, UIUtility.GetIconName((uint)hOME_CONFIG.house_id_icon));
				}
			}
			else
			{
				if (homeName_Label != null)
				{
					homeName_Label.gameObject.SetActive(false);
				}
				if (homeLvl_label != null)
				{
					homeLvl_label.gameObject.SetActive(false);
				}
				if (home_Icon != null)
				{
					home_Icon.gameObject.SetActive(false);
				}
			}
			if (maintainstate == UEHostHomeMainTainState.HOME_MAINTAIN_FREEZE)
			{
				homeinfo = homelandMan.GetHostHomeInfo();
				if (homeinfo == null)
				{
					UELogMan.LogError("Cannot Get HostHomeInfo Currectly");
					return;
				}
				SetFreezeState();
				SetIsActiveHome(true);
			}
			else if (maintainstate == UEHostHomeMainTainState.HOME_MAINTAIN_NORMAL)
			{
				homeinfo = homelandMan.GetHostHomeInfo();
				if (homeinfo == null)
				{
					UELogMan.LogError("Cannot Get HostHomeInfo Currectly");
					return;
				}
				SetNormalState(homelandMan.IsInHomeInstance());
				SetIsActiveHome(true);
			}
			else
			{
				if (maintainstate != UEHostHomeMainTainState.HOME_MAINTAIN_NOTACTIVE)
				{
					return;
				}
				homeinfo = homelandMan.GetHostHomeInfo();
				if (homeinfo == null)
				{
					UELogMan.LogError("Cannot Get HostHomeInfo Currectly");
					return;
				}
				if (homeName_Label != null)
				{
					homeName_Label.gameObject.SetActive(false);
				}
				if (homeLvl_label != null)
				{
					homeLvl_label.gameObject.SetActive(false);
				}
				if (home_Icon != null)
				{
					home_Icon.gameObject.SetActive(false);
				}
				SetInActiveState();
				SetIsActiveHome(false);
			}
		}
		else
		{
			homeinfo = null;
			maintainstate = UEHostHomeMainTainState.HOME_MAINTAIN_NORMAL;
			SetNoIndoorState();
			SetIsActiveHome(false);
		}
	}

	private void SetIsActiveHome(bool isActive)
	{
		if (beforeHaveHome_Node != null)
		{
			beforeHaveHome_Node.gameObject.SetActive(!isActive);
		}
		if (afterHaveHome_Node != null)
		{
			afterHaveHome_Node.gameObject.SetActive(isActive);
		}
	}

	private void SetNoIndoorState()
	{
		if (afterGotHome_Node != null)
		{
			afterGotHome_Node.SetActive(false);
		}
		if (beforeGotHome_Node != null)
		{
			beforeGotHome_Node.SetActive(true);
		}
		if (beforeActive_Node != null)
		{
			beforeActive_Node.SetActive(false);
		}
		if (navHome_Button != null)
		{
			navHome_Button.gameObject.SetActive(false);
		}
		if (activeHome_Button != null)
		{
			activeHome_Button.gameObject.SetActive(false);
		}
		if (auction_Button != null)
		{
			auction_Button.gameObject.SetActive(false);
		}
		if (auctionInDoor_Button != null)
		{
			auctionInDoor_Button.gameObject.SetActive(true);
		}
	}

	private void SetInActiveState()
	{
		if (beforeGotHome_Node != null)
		{
			beforeGotHome_Node.gameObject.SetActive(false);
		}
		if (afterGotHome_Node != null)
		{
			afterGotHome_Node.gameObject.SetActive(false);
		}
		if (beforeActive_Node != null)
		{
			beforeActive_Node.gameObject.SetActive(true);
		}
		if (navHome_Button != null)
		{
			navHome_Button.gameObject.SetActive(false);
		}
		if (activeHome_Button != null)
		{
			activeHome_Button.gameObject.SetActive(true);
		}
		if (auction_Button != null)
		{
			auction_Button.gameObject.SetActive(false);
		}
		if (auctionInDoor_Button != null)
		{
			auctionInDoor_Button.gameObject.SetActive(false);
		}
	}

	private void SetFreezeState()
	{
		if (beforeGotHome_Node != null)
		{
			beforeGotHome_Node.gameObject.SetActive(false);
		}
		if (afterGotHome_Node != null)
		{
			afterGotHome_Node.gameObject.SetActive(true);
		}
		if (beforeActive_Node != null)
		{
			beforeActive_Node.gameObject.SetActive(false);
		}
		if (navHome_Button != null)
		{
			navHome_Button.gameObject.SetActive(false);
		}
		if (activeHome_Button != null)
		{
			activeHome_Button.gameObject.SetActive(false);
		}
		if (auction_Button != null)
		{
			auction_Button.gameObject.SetActive(false);
		}
		if (auctionInDoor_Button != null)
		{
			auctionInDoor_Button.gameObject.SetActive(false);
		}
	}

	private void SetNormalState(bool isInHomeInstance)
	{
		if (beforeGotHome_Node != null)
		{
			beforeGotHome_Node.gameObject.SetActive(false);
		}
		if (afterGotHome_Node != null)
		{
			afterGotHome_Node.gameObject.SetActive(true);
		}
		if (beforeActive_Node != null)
		{
			beforeActive_Node.gameObject.SetActive(false);
		}
		if (navHome_Button != null)
		{
			if (isInHomeInstance)
			{
				navHome_Button.gameObject.SetActive(false);
			}
			else
			{
				navHome_Button.gameObject.SetActive(true);
			}
		}
		if (activeHome_Button != null)
		{
			activeHome_Button.gameObject.SetActive(false);
		}
		if (auction_Button != null)
		{
			auction_Button.gameObject.SetActive(true);
		}
		if (auctionInDoor_Button != null)
		{
			auctionInDoor_Button.gameObject.SetActive(true);
		}
	}

	private void OnCancelHomeButtonClick()
	{
	}

	private void OnNavHomeButtonClick()
	{
		if (UEGlobal.GetHostPlayerLevel() < levelLimit)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_ACTION_LEVEL_LIMIT"), levelLimit));
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		if (!homelandMan.IsHostHaveHome())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_HOUSE"));
		}
		if (homelandMan.IsHostHaveLandMark())
		{
			UEHomeLandMan.HostHouseInfo hostHomeInfo = homelandMan.GetHostHomeInfo();
			if (hostHomeInfo != null)
			{
				homelandMan.NavToHome((uint)hostHomeInfo.tid, hostHomeInfo.world_id);
				DlgPanel.CloseAll();
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_LANDMARK"));
		}
	}

	private void OnGoHomeButtonClick()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			if (homelandMan.IsHostHaveHome())
			{
				UEC2SCmd.EnterHome(UEGlobal.GetHostPlayerID());
				DlgPanel.CloseAll();
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_HOUSE"));
			}
		}
	}

	private void OnAuctionButtonClick()
	{
		if (UEGlobal.GetHostPlayerLevel() < levelLimit)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_ACTION_LEVEL_LIMIT"), levelLimit));
			return;
		}
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CENTRAL_NO"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && homelandMan.CanHostBidHouse())
		{
			UIManager.Instance.OpenDialog<DlgHomeAuctionFilter>();
		}
	}

	private void OnHomeRankButtonClick()
	{
		DlgRanksMain dlgRanksMain = UIManager.Instance.OpenDialog<DlgRanksMain>();
		DlgRanksList dialog = UIManager.Instance.GetDialog<DlgRanksList>();
		if (dialog != null)
		{
			dialog.SelectRank(DlgRanksList.RankType.HOME_SUIT_RANK);
		}
	}

	private void OnAcutionInDoorButtonClick()
	{
		if (UEGlobal.GetHostPlayerLevel() < levelLimit)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_ACTION_LEVEL_LIMIT"), levelLimit));
		}
		else if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CENTRAL_NO"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UIManager.Instance.OpenDialog<DlgHomeAuctionFilterBuy>();
		}
	}

	private void UpdateLivability()
	{
		if (livability_Node == null || livability_Label == null || livability_Bars == null || livabilityValue_Labels == null || livabilityName_Labels == null)
		{
			return;
		}
		if (homeinfo != null && maintainstate != UEHostHomeMainTainState.HOME_MAINTAIN_NOTACTIVE)
		{
			livability_Node.gameObject.SetActive(true);
			DATA_TYPE dt;
			HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)homeinfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
			HOME_LIVABLE_LEVEL_CONFIG hOME_LIVABLE_LEVEL_CONFIG = null;
			float livability = homeinfo.livability;
			if (livability < 0f)
			{
				return;
			}
			livability_Label.text = livability.ToString("0");
			if (hOME_CONFIG != null)
			{
				hOME_LIVABLE_LEVEL_CONFIG = UEGlobal.GetDataMan().GetData(hOME_CONFIG.livable_level_config, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_LIVABLE_LEVEL_CONFIG;
				if (hOME_LIVABLE_LEVEL_CONFIG == null)
				{
					return;
				}
				int num = 1000;
				int num2 = 0;
				int num3 = 1;
				int num4 = hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length - 1;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				for (int i = 0; i < hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length; i++)
				{
					if (hOME_LIVABLE_LEVEL_CONFIG.need_charge[i].livable_point == -1)
					{
						num4 = i;
						flag = true;
					}
				}
				if (flag && num4 < 1)
				{
					UELogMan.LogError("The max livability level is found wrong in the HOME_LIVABLE_LEVEL_CONFIG and the max level is  " + num4);
					return;
				}
				for (int j = 1; j < hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length; j++)
				{
					if (livability < (float)hOME_LIVABLE_LEVEL_CONFIG.need_charge[j].livable_point)
					{
						num3 = hOME_LIVABLE_LEVEL_CONFIG.need_charge[j].livable_point;
						num2 = ((j != 1) ? hOME_LIVABLE_LEVEL_CONFIG.need_charge[j - 1].livable_point : 0);
						num = j - 1;
						break;
					}
				}
				if (flag && num >= num4 - 1)
				{
					num = num4 - 1;
					flag2 = true;
				}
				else if (num == 1000)
				{
					num = hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length - 1;
					flag3 = true;
					int num5 = livability_Bars.Length;
					if (num5 <= hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length && hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length >= 2)
					{
						num3 = hOME_LIVABLE_LEVEL_CONFIG.need_charge[num5 - 1].livable_point;
						num2 = hOME_LIVABLE_LEVEL_CONFIG.need_charge[num5 - 2].livable_point;
					}
				}
				int num6 = (num + 1) % livability_Bars.Length;
				int num7 = 100;
				num7 = ((num6 <= 0) ? (livability_Bars.Length - 1) : (num6 - 1));
				for (int k = 0; k < livability_Bars.Length; k++)
				{
					if (!(livability_Bars[k] != null))
					{
						continue;
					}
					if (flag2)
					{
						if (k <= num7)
						{
							livability_Bars[k].gameObject.SetActive(true);
							livability_Bars[k].value = 1f;
						}
						else
						{
							livability_Bars[k].gameObject.SetActive(false);
						}
					}
					else if (flag3)
					{
						if (k <= num7)
						{
							livability_Bars[k].gameObject.SetActive(true);
							livability_Bars[k].value = 1f;
						}
						else
						{
							livability_Bars[k].gameObject.SetActive(false);
						}
					}
					else if (k < num7)
					{
						livability_Bars[k].gameObject.SetActive(true);
						livability_Bars[k].value = 1f;
					}
					else if (k == num7)
					{
						livability_Bars[k].gameObject.SetActive(true);
						livability_Bars[k].value = (livability - (float)num2) / (float)num3;
					}
					else
					{
						livability_Bars[k].gameObject.SetActive(false);
					}
				}
				for (int l = 0; l < livabilityValue_Labels.Length; l++)
				{
					if (!(livabilityValue_Labels[l] != null))
					{
						continue;
					}
					if (flag2)
					{
						if (l == num7)
						{
							livabilityValue_Labels[l].gameObject.SetActive(false);
							livabilityValue_Labels[l].text = null;
						}
						else
						{
							livabilityValue_Labels[l].gameObject.SetActive(false);
						}
					}
					else if (flag3)
					{
						if (l == num7)
						{
							livabilityValue_Labels[l].gameObject.SetActive(true);
							livabilityValue_Labels[l].text = UEGlobal.GetString("HOME_REACHLIMIT");
						}
						else
						{
							livabilityValue_Labels[l].gameObject.SetActive(false);
						}
					}
					else if (l == num7)
					{
						livabilityValue_Labels[l].gameObject.SetActive(true);
						livabilityValue_Labels[l].text = string.Format(UEGlobal.GetString("HOME_UPDATELIVE"), ((float)num3 - livability).ToString("0"));
					}
					else
					{
						livabilityValue_Labels[l].gameObject.SetActive(false);
					}
				}
				for (int m = 0; m < livabilityName_Labels.Length; m++)
				{
					if (!(livabilityName_Labels[m] != null))
					{
						continue;
					}
					if (flag2)
					{
						if (m == num7 && num + 1 < hOME_LIVABLE_LEVEL_CONFIG.need_charge.Length)
						{
							livabilityName_Labels[m].gameObject.SetActive(true);
							livabilityName_Labels[m].text = UEGlobal.GetDataMan().GetTextByID((uint)hOME_LIVABLE_LEVEL_CONFIG.need_charge[num].nameId);
						}
						else
						{
							livabilityName_Labels[m].gameObject.SetActive(false);
						}
					}
					else if (m == num7)
					{
						livabilityName_Labels[m].gameObject.SetActive(true);
						livabilityName_Labels[m].text = UEGlobal.GetDataMan().GetTextByID((uint)hOME_LIVABLE_LEVEL_CONFIG.need_charge[num].nameId);
					}
					else
					{
						livabilityName_Labels[m].gameObject.SetActive(false);
					}
				}
			}
			else
			{
				livability_Node.gameObject.SetActive(false);
			}
		}
		else
		{
			livability_Node.gameObject.SetActive(false);
			livability_Label.text = null;
		}
	}

	private void MainTainInfoInit()
	{
		mainTainState = 0;
		if (playerFund_Bar != null)
		{
			playerFund_Bar.value = 0f;
		}
		if (needFund_bar != null)
		{
			needFund_bar.value = 0f;
		}
		if (mainTainTakeBack_Label != null)
		{
			mainTainTakeBack_Label.text = null;
		}
		if (mainTainLeftTime_Label != null)
		{
			mainTainLeftTime_Label.text = null;
		}
		if (curFund_Label != null)
		{
			curFund_Label.text = null;
		}
		if (needFund_Label != null)
		{
			needFund_Label.text = null;
		}
		if (mainTainHelp_Btn != null)
		{
			mainTainHelp_Btn.SetOnClickCallback(OnMainTainHelpBtnClick);
		}
		if (saveMoney_Btn != null)
		{
			saveMoney_Btn.SetOnClickCallback(OnSaveMoneyBtnClick);
			saveMoney_Btn.gameObject.SetActive(false);
		}
		if (warning_Node != null)
		{
			warning_Node.gameObject.SetActive(false);
		}
		if (curFund_Node != null)
		{
			curFund_Node.gameObject.SetActive(false);
		}
		if (nextFund_Node != null)
		{
			nextFund_Node.gameObject.SetActive(false);
		}
		if (bar_Node != null)
		{
			bar_Node.gameObject.SetActive(false);
		}
		maintainlastDay = -1;
		maintainlastHour = -1;
		maintainlastMinute = -1;
		maintainTakeBacklastDay = -1;
		maintainTakeBacklastHour = -1;
		maintainTakeBacklastMinute = -1;
		curMainTainMoney = 0;
		isMainTainNeed = false;
		if (maintainstate != UEHostHomeMainTainState.HOME_MAINTAIN_NOTACTIVE && homeinfo != null)
		{
			UEC2SDlv.RequestMainTainInfo();
		}
	}

	public void OnMainTainInfoUpdate(HomeMaintainQuery_Re cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (cmd.retcode != 0)
		{
			isMainTainNeed = false;
			return;
		}
		isMainTainNeed = true;
		curMainTainMoney = cmd.money;
		needMainTainMoney = cmd.next_maintain_money;
		maintainTimeStamp = cmd.time;
		maintainTakeBackTimeStamp = cmd.takeback_time;
		mainTainState = cmd.statu;
		UpdateMainTainInfo();
		if (saveMoney_Btn != null)
		{
			saveMoney_Btn.gameObject.SetActive(true);
		}
	}

	public void OnMainTainChangeMoneyRe(UEGSS2CHomeMainTainChangeMoneyRe cmd)
	{
		if (cmd != null)
		{
			if (cmd.result)
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.HomeMainTain, false);
			}
			curMainTainMoney = cmd.money;
			UpdateMainTainInfo();
		}
	}

	private void UpdateMainTainInfo()
	{
		if (homeinfo == null)
		{
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		if (!homelandMan.IsHostHaveHome())
		{
			isMainTainNeed = false;
		}
		else if (homelandMan.IsHostHaveLandMark())
		{
			DATA_TYPE dt;
			INDOOR_CONFIG iNDOOR_CONFIG = UEGlobal.GetDataMan().GetData((uint)homeinfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
			if (iNDOOR_CONFIG == null)
			{
				return;
			}
			int investment_upperlimit = iNDOOR_CONFIG.investment_upperlimit;
			switch ((UEHostHomeMainTainState)mainTainState)
			{
			case UEHostHomeMainTainState.HOME_MAINTAIN_NORMAL:
				if (normal_Node != null)
				{
					normal_Node.gameObject.SetActive(true);
				}
				if (freeze_Node != null)
				{
					freeze_Node.gameObject.SetActive(false);
				}
				if (lowConsume_Node != null)
				{
					lowConsume_Node.gameObject.SetActive(false);
				}
				break;
			case UEHostHomeMainTainState.HOME_MAINTAIN_FREEZE:
				if (normal_Node != null)
				{
					normal_Node.gameObject.SetActive(false);
				}
				if (freeze_Node != null)
				{
					freeze_Node.gameObject.SetActive(true);
				}
				if (lowConsume_Node != null)
				{
					lowConsume_Node.gameObject.SetActive(false);
				}
				break;
			case UEHostHomeMainTainState.HOME_MAINTAIN_NOTACTIVE:
				if (normal_Node != null)
				{
					normal_Node.gameObject.SetActive(false);
				}
				if (freeze_Node != null)
				{
					freeze_Node.gameObject.SetActive(false);
				}
				if (lowConsume_Node != null)
				{
					lowConsume_Node.gameObject.SetActive(false);
				}
				isMainTainNeed = false;
				return;
			}
			if (curFund_Node != null)
			{
				curFund_Node.gameObject.SetActive(true);
			}
			if (nextFund_Node != null)
			{
				nextFund_Node.gameObject.SetActive(true);
			}
			if (bar_Node != null)
			{
				bar_Node.gameObject.SetActive(true);
			}
			if (curFund_Label != null)
			{
				string text = UEGlobal.GetString("HOME_MAINTAIN_CURFUND") + curMainTainMoney.ToString() + "/" + investment_upperlimit;
				curFund_Label.text = text;
			}
			if (needFund_Label != null)
			{
				if (curMainTainMoney < needMainTainMoney)
				{
					needFund_Label.text = string.Format(UEGlobal.GetString("HOME_MAINTAIN_NEXTFUND_WARNING"), needMainTainMoney);
				}
				else
				{
					needFund_Label.text = string.Format(UEGlobal.GetString("HOME_MAINTAIN_NEXTFUND"), needMainTainMoney);
				}
			}
			if (investment_upperlimit != 0)
			{
				float value = (float)needMainTainMoney / (float)investment_upperlimit;
				float value2 = (float)curMainTainMoney / (float)investment_upperlimit;
				if (needFund_bar != null && playerFund_Bar != null)
				{
					needFund_bar.value = value;
					playerFund_Bar.value = value2;
				}
			}
		}
		else if (mainTainState == 2)
		{
			isMainTainNeed = false;
		}
	}

	private void OnSaveMoneyBtnClick()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		UEHomeLandMan.HostHouseInfo hostHomeInfo = homelandMan.GetHostHomeInfo();
		if (hostHomeInfo == null || !homelandMan.IsHostHaveLandMark())
		{
			return;
		}
		DATA_TYPE dt;
		INDOOR_CONFIG iNDOOR_CONFIG = UEGlobal.GetDataMan().GetData((uint)hostHomeInfo.house_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
		if (iNDOOR_CONFIG == null)
		{
			return;
		}
		int investment_upperlimit = iNDOOR_CONFIG.investment_upperlimit;
		int num = investment_upperlimit - curMainTainMoney;
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		int num2 = ((needMainTainMoney - curMainTainMoney > 0) ? (needMainTainMoney - curMainTainMoney) : 0);
		int num3 = num;
		num3 = ((itemNum < num) ? itemNum : num);
		if (num == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_SAVEMONEY_ZERO"));
			return;
		}
		if (num2 == 0)
		{
			num2++;
		}
		if (itemNum < num2)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_PRICE_LOWWERLIMIT2"), string.Empty, UEHomeLandMan.GoToHomeCashWelfarePage);
		}
		else if (num3 >= num2)
		{
			DlgHomeMainTenanceDeposit dlgHomeMainTenanceDeposit = UIManager.Instance.OpenDialog<DlgHomeMainTenanceDeposit>();
			if (dlgHomeMainTenanceDeposit != null)
			{
				dlgHomeMainTenanceDeposit.SetInfo(num2, num3);
			}
		}
	}

	private void OnMainTainHelpBtnClick()
	{
		UIManager.Instance.OpenDialog<DlgHomeMainTenanceHelp>();
	}

	private void OnConfirmClick(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int amount = (int)info1;
			UEC2SCmd.HomeMainTainSaveMoney(amount);
		}
	}

	private void UpdateMainTainTime()
	{
		if (!isMainTainNeed)
		{
			return;
		}
		int num = maintainTimeStamp - UEGlobal.GetGame().GetCurServStampTime();
		if (num > 0)
		{
			int num2 = num / 86400;
			int num3 = (num - num2 * 86400) / 3600;
			int num4 = (num - num3 * 3600) / 60;
			if (num2 <= 0 && num3 < 24 && curMainTainMoney < needMainTainMoney)
			{
				if (warning_Node != null && !warning_Node.gameObject.activeSelf)
				{
					warning_Node.gameObject.SetActive(true);
					UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.HomeMainTain, true);
				}
			}
			else if (warning_Node != null && warning_Node.gameObject.activeSelf)
			{
				warning_Node.gameObject.SetActive(false);
			}
			if (num2 > 0)
			{
				if (num2 != maintainlastDay || num3 != maintainlastHour)
				{
					maintainlastDay = num2;
					maintainlastHour = num3;
					string text = ((num2 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_DAY1"), num2) : string.Format(UEGlobal.GetString("HOME_LEFT_DAY2"), num2));
					string text2 = ((num3 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_HOUR1"), num3) : string.Format(UEGlobal.GetString("HOME_LEFT_HOUR2"), num3));
					if (mainTainLeftTime_Label != null)
					{
						mainTainLeftTime_Label.text = UEGlobal.GetString("HOME_MAINTAIN_LEFT") + text + text2;
					}
				}
			}
			else if (num2 == 0 && num3 > 0)
			{
				if (num3 != maintainlastHour)
				{
					maintainlastHour = num3;
					string text3 = ((num3 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_HOUR1"), num3) : string.Format(UEGlobal.GetString("HOME_LEFT_HOUR2"), num3));
					if (mainTainLeftTime_Label != null)
					{
						mainTainLeftTime_Label.text = UEGlobal.GetString("HOME_MAINTAIN_LEFT") + text3;
					}
				}
			}
			else if (num2 == 0 && num3 == 0 && num4 != maintainlastMinute)
			{
				maintainlastMinute = num4;
				string text4 = ((num4 <= 0) ? UEGlobal.GetString("HOME_LESS_MINUTE") : ((num3 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE1"), num4) : string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE2"), num4)));
				if (mainTainLeftTime_Label != null)
				{
					mainTainLeftTime_Label.text = UEGlobal.GetString("HOME_MAINTAIN_LEFT") + text4;
				}
			}
		}
		else if (mainTainLeftTime_Label != null)
		{
			mainTainLeftTime_Label.text = UEGlobal.GetString("HOME_MAINTAIN_LEFT") + UEGlobal.GetString("HOME_LESS_MINUTE");
		}
	}

	private void UpdateMainTainTakeBackTime()
	{
		if (!isMainTainNeed || maintainstate != UEHostHomeMainTainState.HOME_MAINTAIN_FREEZE)
		{
			return;
		}
		string text = null;
		int num = maintainTakeBackTimeStamp - UEGlobal.GetGame().GetCurServStampTime();
		if (num > 0)
		{
			int num2 = num / 86400;
			int num3 = (num - num2 * 86400) / 3600;
			int num4 = (num - num3 * 3600) / 60;
			if (num2 > 7)
			{
				if (mainTainTakeBack_Label != null && mainTainTakeBack_Label.text != null)
				{
					mainTainTakeBack_Label.text = null;
				}
				return;
			}
			if (num2 > 0)
			{
				if (num2 == maintainTakeBacklastDay && num3 == maintainTakeBacklastHour)
				{
					return;
				}
				maintainTakeBacklastDay = num2;
				maintainTakeBacklastHour = num3;
				string text2 = ((num2 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_DAY1"), num2) : string.Format(UEGlobal.GetString("HOME_LEFT_DAY2"), num2));
				string text3 = ((num3 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_HOUR1"), num3) : string.Format(UEGlobal.GetString("HOME_LEFT_HOUR2"), num3));
				text = text2 + text3;
			}
			else if (num2 == 0 && num3 > 0)
			{
				if (num3 == maintainTakeBacklastHour)
				{
					return;
				}
				maintainTakeBacklastHour = num3;
				string text4 = ((num3 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_HOUR1"), num3) : string.Format(UEGlobal.GetString("HOME_LEFT_HOUR2"), num3));
				text = text4;
			}
			else if (num2 == 0 && num3 == 0)
			{
				if (num4 == maintainTakeBacklastMinute)
				{
					return;
				}
				maintainTakeBacklastMinute = num4;
				string text5 = ((num4 <= 0) ? UEGlobal.GetString("HOME_LESS_MINUTE2") : ((num3 < 10) ? string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE1"), num4) : string.Format(UEGlobal.GetString("HOME_LEFT_MINUTE2"), num4)));
				text = text5;
			}
		}
		else
		{
			text = UEGlobal.GetString("HOME_LESS_MINUTE2");
		}
		if (mainTainTakeBack_Label != null && text != null && homeinfo != null)
		{
			DATA_TYPE dt;
			HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)homeinfo.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
			mainTainTakeBack_Label.text = string.Format(UEGlobal.GetString("HOME_FREEZE_LIMIT"), UEGlobal.GetDataMan().GetTextByID((uint)hOME_CONFIG.house_id_name), text);
		}
	}

	public void HomeBoardAndVisitSettingInit()
	{
		if (visitAndHomeBoard_TabView != null)
		{
			visitAndHomeBoard_TabView.gameObject.SetActive(false);
		}
		if (visitSetting_Node != null)
		{
			visitSetting_Node.gameObject.SetActive(true);
		}
		if (homeBoardSetting_Node != null)
		{
			homeBoardSetting_Node.gameObject.SetActive(true);
		}
		UEUITools.ResetTween(visitSetting_Node.gameObject, 3, false);
		UEUITools.ResetTween(homeBoardSetting_Node.gameObject, 3, true);
		if (homeinfo == null || maintainstate == UEHostHomeMainTainState.HOME_MAINTAIN_FREEZE || maintainstate == UEHostHomeMainTainState.HOME_MAINTAIN_NOTACTIVE)
		{
			InitNoHome();
			return;
		}
		HomeBoardInit();
		VisitSettingInit();
	}

	private void InitNoHome()
	{
		if (visitAndHomeBoard_TabView != null)
		{
			visitAndHomeBoard_TabView.gameObject.SetActive(false);
		}
		if (homeBoardSure_Btn != null)
		{
			homeBoardSure_Btn.gameObject.SetActive(false);
			homeBoardSure_Btn.SetOnClickCallback(OnHomeBoardBtnClick);
		}
		if (homeBoard_Input != null)
		{
			homeBoard_Input.value = null;
			homeBoard_Input.enabled = false;
		}
		if (homeBoard_Label != null)
		{
			homeBoard_Label.text = null;
		}
		homeBoard_Str = null;
	}

	private void SelectCellBack(DlgGridCell cell, int index)
	{
		if (index < 0 || index >= 2 || index == curselect)
		{
			return;
		}
		curselect = index;
		if (curselect == 0)
		{
			UEUITools.ResetTween(homeBoardSetting_Node.gameObject, 3, true);
			UEUITools.ResetTween(visitSetting_Node.gameObject, 3, true);
			UEUITools.PlayTween(visitSetting_Node.gameObject, 3);
		}
		else if (curselect == 1)
		{
			UEUITools.ResetTween(visitSetting_Node.gameObject, 3, true);
			UEUITools.ResetTween(homeBoardSetting_Node.gameObject, 3, true);
			UEUITools.PlayTween(homeBoardSetting_Node.gameObject, 3);
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.IsHostHaveLandMark())
			{
				UEC2SDlv.UpdateHomeAccessControl(isFriendVisit, isTeamMemberVisit, isLeagueVisit, isOtherVisit);
			}
		}
	}

	private void OnVisitSettingBtnClick()
	{
		if (visitSetting_Node != null)
		{
			visitSetting_Node.gameObject.SetActive(true);
		}
		if (homeBoardSetting_Node != null)
		{
			homeBoardSetting_Node.gameObject.SetActive(false);
		}
	}

	private void OnHomeBoardSettingBtnClick()
	{
		if (visitSetting_Node != null)
		{
			visitSetting_Node.gameObject.SetActive(false);
		}
		if (homeBoardSetting_Node != null)
		{
			homeBoardSetting_Node.gameObject.SetActive(true);
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && homelandMan.IsHostHaveLandMark())
		{
			UEC2SDlv.UpdateHomeAccessControl(isFriendVisit, isTeamMemberVisit, isLeagueVisit, isOtherVisit);
		}
	}

	private void HomeBoardInit()
	{
		if (homeinfo != null && homeinfo.tid == 9701)
		{
			if (homeBoard_Input != null)
			{
				homeBoard_Input.enabled = false;
				homeBoard_Input.GetComponent<Collider>().enabled = false;
			}
			if (homeBoardSure_Btn != null)
			{
				homeBoardSure_Btn.gameObject.SetActive(false);
			}
			if (homeBoard_Label != null)
			{
				homeBoard_Label.text = UEGlobal.GetString("HOME_BOARD_NOT_AVAILABLE");
			}
			homeBoard_Str = UEGlobal.GetString("HOME_BOARD_NOT_AVAILABLE");
			return;
		}
		if (homeBoard_Input != null)
		{
			homeBoard_Input.enabled = true;
			homeBoard_Input.GetComponent<Collider>().enabled = true;
			homeBoard_Input.onChange.Add(new EventDelegate(OnHomeBoardEdit));
		}
		if (homeBoardSure_Btn != null)
		{
			homeBoardSure_Btn.gameObject.SetActive(false);
			homeBoardSure_Btn.SetOnClickCallback(OnHomeBoardBtnClick);
		}
		if (homeBoard_Label != null)
		{
			homeBoard_Label.text = null;
		}
		homeBoard_Str = null;
		UEC2SDlv.QueryHomeBoard(UEGlobal.GetHostPlayerID(), UEGlobal.GetHostPlayerID());
	}

	public void OnQueryMsgReceive(HomeAnnouncementQuery_Re cmd)
	{
		if (cmd != null)
		{
			homeBoard_Str = UEDataUtil.UnmarshalString(cmd.data);
			if (homeBoard_Input != null && homeBoardSure_Btn != null)
			{
				homeBoard_Input.value = homeBoard_Str;
				homeBoardSure_Btn.gameObject.SetActive(false);
			}
		}
	}

	public void OnUpdateMsgReceive(HomeAnnouncementUpdate_Re cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (cmd.retcode != 0)
		{
			if (homeBoard_Input != null)
			{
				homeBoard_Input.value = homeBoard_Temp_Str;
				homeBoard_Str = homeBoard_Temp_Str;
				if (homeBoardSure_Btn != null)
				{
					homeBoardSure_Btn.gameObject.SetActive(false);
				}
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_BOARD_UPDATE_SUCCESS"));
			}
		}
		else
		{
			if (homeBoard_Input != null)
			{
				homeBoard_Input.value = homeBoard_Str;
			}
			if (homeBoardSure_Btn != null)
			{
				homeBoardSure_Btn.gameObject.SetActive(false);
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_BOARD_UPDATE_FAIL"));
		}
	}

	private void OnHomeBoardEdit()
	{
		if (homeBoardSure_Btn != null && !homeBoardSure_Btn.gameObject.activeSelf)
		{
			homeBoardSure_Btn.gameObject.SetActive(true);
		}
		if (homeBoard_Input != null && homeBoard_Input.value.Length > 100)
		{
			string value = homeBoard_Input.value.Substring(0, 100);
			homeBoard_Input.value = value;
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_BOARD_LIMIT"), 100));
		}
	}

	private void OnHomeBoardBtnClick()
	{
		if (homeBoard_Input != null && homeBoard_Input.value != homeBoard_Str)
		{
			homeBoard_Temp_Str = UEGlobal.FilterBadWords(homeBoard_Input.value);
			homeBoard_Input.value = homeBoard_Temp_Str;
			UEC2SDlv.UpdateHomeBoard(UEGlobal.GetHostPlayerID(), homeBoard_Input.value);
		}
	}

	private void VisitSettingInit()
	{
		isFriendVisit = true;
		isLeagueVisit = true;
		isOtherVisit = true;
		isTeamMemberVisit = true;
		if (visitAndHomeBoard_TabView != null)
		{
			curselect = -1;
			visitAndHomeBoard_TabView.gameObject.SetActive(true);
			visitAndHomeBoard_TabView.Init(SelectCellBack);
			visitAndHomeBoard_TabView.UpdateView(0);
		}
		if (isFriendVisit_Btn != null)
		{
			UEUITools.ResetTween(isFriendVisit_Btn.gameObject, 4, false);
		}
		if (isLeagueVisit_Btn != null)
		{
			UEUITools.ResetTween(isLeagueVisit_Btn.gameObject, 4, false);
		}
		if (isOtherVisit_Btn != null)
		{
			UEUITools.ResetTween(isOtherVisit_Btn.gameObject, 4, false);
		}
		if (isTeamMemberVisit_Btn != null)
		{
			UEUITools.ResetTween(isTeamMemberVisit_Btn.gameObject, 4, false);
		}
		if (isTeamMemberVisit_Btn != null)
		{
			isTeamMemberVisit_Btn.SetOnClickCallback(OnTeamMemberVisitBtnClick);
		}
		if (isFriendVisit_Btn != null)
		{
			isFriendVisit_Btn.SetOnClickCallback(OnFriendVisitBtnClick);
		}
		if (isOtherVisit_Btn != null)
		{
			isOtherVisit_Btn.SetOnClickCallback(OnOtherVisitBtnClick);
		}
		if (isLeagueVisit_Btn != null)
		{
			isLeagueVisit_Btn.SetOnClickCallback(OnLeagueVisitBtnClick);
		}
		UEC2SDlv.QueryHomeAccessControl();
	}

	public void OnVisitSettingMsgReceive(HomeAccessUpdate_Re cmd)
	{
		if (cmd != null)
		{
			if (cmd.is_friend != 0)
			{
				isFriendVisit = true;
			}
			else
			{
				isFriendVisit = false;
			}
			if (cmd.is_strange != 0)
			{
				isOtherVisit = true;
			}
			else
			{
				isOtherVisit = false;
			}
			if (cmd.is_league != 0)
			{
				isLeagueVisit = true;
			}
			else
			{
				isLeagueVisit = false;
			}
			if (cmd.is_team != 0)
			{
				isTeamMemberVisit = true;
			}
			else
			{
				isTeamMemberVisit = false;
			}
			if (isFriendVisit_Btn != null)
			{
				UEUITools.ResetTween(isFriendVisit_Btn.gameObject, 4, !isFriendVisit);
			}
			if (isOtherVisit_Btn != null)
			{
				UEUITools.ResetTween(isOtherVisit_Btn.gameObject, 4, !isOtherVisit);
			}
			if (isLeagueVisit_Btn != null)
			{
				UEUITools.ResetTween(isLeagueVisit_Btn.gameObject, 4, !isLeagueVisit);
			}
			if (isTeamMemberVisit_Btn != null)
			{
				UEUITools.ResetTween(isTeamMemberVisit_Btn.gameObject, 4, !isTeamMemberVisit);
			}
		}
	}

	private void OnFriendVisitBtnClick()
	{
		if (!(isFriendVisit_Btn == null))
		{
			if (isFriendVisit)
			{
				UEUITools.ResetTween(isFriendVisit_Btn.gameObject, 4, true);
				UEUITools.PlayTween(isFriendVisit_Btn.gameObject, 4, false);
				isFriendVisit = false;
			}
			else
			{
				UEUITools.ResetTween(isFriendVisit_Btn.gameObject, 4, false);
				UEUITools.PlayTween(isFriendVisit_Btn.gameObject, 4);
				isFriendVisit = true;
			}
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.IsHostHaveLandMark())
			{
				UEC2SDlv.UpdateHomeAccessControl(isFriendVisit, isTeamMemberVisit, isLeagueVisit, isOtherVisit);
			}
		}
	}

	private void OnTeamMemberVisitBtnClick()
	{
		if (!(isTeamMemberVisit_Btn == null))
		{
			if (isTeamMemberVisit)
			{
				UEUITools.ResetTween(isTeamMemberVisit_Btn.gameObject, 4, true);
				UEUITools.PlayTween(isTeamMemberVisit_Btn.gameObject, 4, false);
				isTeamMemberVisit = false;
			}
			else
			{
				UEUITools.ResetTween(isTeamMemberVisit_Btn.gameObject, 4, false);
				UEUITools.PlayTween(isTeamMemberVisit_Btn.gameObject, 4);
				isTeamMemberVisit = true;
			}
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.IsHostHaveLandMark())
			{
				UEC2SDlv.UpdateHomeAccessControl(isFriendVisit, isTeamMemberVisit, isLeagueVisit, isOtherVisit);
			}
		}
	}

	private void OnLeagueVisitBtnClick()
	{
		if (!(isLeagueVisit_Btn == null))
		{
			if (isLeagueVisit)
			{
				UEUITools.ResetTween(isLeagueVisit_Btn.gameObject, 4, true);
				UEUITools.PlayTween(isLeagueVisit_Btn.gameObject, 4, false);
				isLeagueVisit = false;
			}
			else
			{
				UEUITools.ResetTween(isLeagueVisit_Btn.gameObject, 4, false);
				UEUITools.PlayTween(isLeagueVisit_Btn.gameObject, 4);
				isLeagueVisit = true;
			}
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.IsHostHaveLandMark())
			{
				UEC2SDlv.UpdateHomeAccessControl(isFriendVisit, isTeamMemberVisit, isLeagueVisit, isOtherVisit);
			}
		}
	}

	private void OnOtherVisitBtnClick()
	{
		if (!(isOtherVisit_Btn == null))
		{
			if (isOtherVisit)
			{
				UEUITools.ResetTween(isOtherVisit_Btn.gameObject, 4, true);
				UEUITools.PlayTween(isOtherVisit_Btn.gameObject, 4, false);
				isOtherVisit = false;
			}
			else
			{
				UEUITools.ResetTween(isOtherVisit_Btn.gameObject, 4, false);
				UEUITools.PlayTween(isOtherVisit_Btn.gameObject, 4);
				isOtherVisit = true;
			}
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.IsHostHaveLandMark())
			{
				UEC2SDlv.UpdateHomeAccessControl(isFriendVisit, isTeamMemberVisit, isLeagueVisit, isOtherVisit);
			}
		}
	}

	private void OnActiveButtonClick()
	{
		UEC2SCmd.HomeLandMarkActive();
	}

	private void MsgBtnOnClick()
	{
		UEC2SDlv.GetHomeVisitorMessage(UEGlobal.GetHostPlayerID(), UEGlobal.GetHostPlayerID());
		DlgHomeBoard dlgHomeBoard = UEGlobal.GetUIMan().OpenDialog<DlgHomeBoard>();
		if (dlgHomeBoard != null)
		{
			dlgHomeBoard.Init(DlgHomeBoard.OpenType.ByHomeInfoBtn);
		}
	}
}
