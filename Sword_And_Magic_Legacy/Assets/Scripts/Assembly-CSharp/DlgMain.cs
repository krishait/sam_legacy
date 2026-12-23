using UEPlayerDef;
using UnityEngine;

public class DlgMain : DlgPanel
{
	public DlgButton _openMainButtons;

	public DlgButton _tabButton;

	public DlgButton _changeViewBtn;

	public DlgButton _robotBtn;

	public DlgButton _mapBtn;

	public UILabel _curViewLabel;

	public UILabel _line;

	public UILabel _map;

	public UISprite _robotSprite;

	public DlgButton ReleaseHug;

	public DlgButton MountBtn;

	public UISprite MountBtnCover;

	public DlgButton TeamMatchBtn;

	public DlgButton SkipStoryBtn;

	public DlgButton FriendBtn;

	public DlgButton MailBtn;

	public GameObject NewMsgFlag;

	public GameObject NewMailFlag;

	public DlgButton BagBtn;

	public DlgLocalInfo LocalInfo;

	public DlgButton ExpCompensationBtn;

	public DlgButton BuyBackBtn;

	public DlgButton OpenServerBtn;

	public UILabel LabPKLeftTime;

	public DlgButton ScreenShotBtn;

	public DlgAutoMoving _IsAutoMovingObj;

	public GameObject _TopRight;

	public GameObject _TopLeft;

	public GameObject _DownRight;

	public GameObject _DynamaicTopLeft;

	public GameObject _NewbieTopLeft;

	public GameObject _BagFullAlarm;

	public GameObject[] HideInFirstObjs;

	public GameObject EngagedNode;

	public GameObject CancelEngagedNode;

	public GameObject DivorceNode;

	public DlgButton ExpSpeedUpBtn;

	public GameObject ExpSpeedUpTip;

	public UILabel TowerExpAdd_Label;

	private bool isFirstPlaybagTween = true;

	private const int bagGroupTweenId = 51;

	private int mPKLeftSecRec = -1;

	private const int mPKLeftSecTweenTime = 30;

	private const int mPKLeftSecTweenID = 80;

	private UECounter mMountCounter;

	private UECounter mSlowTickCounter;

	private const int SLOW_TICK_FRAME_INTERNAL = 5;

	private UECounter mExpSpeedUpCounter;

	private int mTowerExpAdd = -1;

	public override void OnInit()
	{
		base.OnInit();
		mExpSpeedUpCounter = new UECounter();
		mExpSpeedUpCounter.period = 3000u;
		mExpSpeedUpCounter.pause = true;
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = 5u;
		UEGlobal.GetUIMan().CloseDialog<DlgProgressBar>();
		if (_IsAutoMovingObj != null)
		{
			_IsAutoMovingObj.Hide();
		}
		if (_openMainButtons != null)
		{
			_openMainButtons.SetOnClickCallback(MainButtonsOnClick);
		}
		if (_tabButton != null)
		{
			_tabButton.SetOnClickCallback(TabButtonOnClick);
			// Hold the target-switch button: list of all targets around (SamTargetList); a tap still cycles.
			_tabButton.SetOnLongPressCallback(TabButtonOnLongPress);
			_tabButton.LongPressTime = 0.45f;
			_tabButton.AllowClickOnLongPress = false;
		}
		if (_changeViewBtn != null)
		{
			_changeViewBtn.SetOnClickCallback(ChangeViewOnClick);
		}
		if (_robotBtn != null)
		{
			_robotBtn.SetOnClickCallback(ChangeRobotState);
		}
		if (_mapBtn != null)
		{
			_mapBtn.SetOnClickCallback(MapButtonOnClick);
		}
		if (ReleaseHug != null)
		{
			ReleaseHug.SetOnClickCallback(ReleaseHugButtonOnClick);
		}
		if (MountBtn != null)
		{
			MountBtn.SetOnClickCallback(MountBtnOnClick);
		}
		if (TeamMatchBtn != null)
		{
			TeamMatchBtn.SetOnClickCallback(TeamMatchOnClick);
		}
		if (MountBtnCover != null)
		{
			MountBtnCover.gameObject.SetActive(false);
		}
		if (SkipStoryBtn != null)
		{
			SkipStoryBtn.SetOnClickCallback(SkipStoryBtnOnClick);
		}
		if (FriendBtn != null)
		{
			FriendBtn.SetOnClickCallback(FriendBtnOnClick);
		}
		if (MailBtn != null)
		{
			MailBtn.SetOnClickCallback(MailBtnOnClick);
		}
		if (BagBtn != null)
		{
			BagBtn.SetOnClickCallback(BagBtnOnClick);
		}
		if (ExpCompensationBtn != null)
		{
			ExpCompensationBtn.SetOnClickCallback(ExpCompensationBtnClick);
		}
		if (BuyBackBtn != null)
		{
			BuyBackBtn.SetOnClickCallback(BuyBackBtnClick);
		}
		if (OpenServerBtn != null)
		{
			OpenServerBtn.SetOnClickCallback(OpenServerBtnClick);
		}
		if (ExpSpeedUpBtn != null)
		{
			ExpSpeedUpBtn.SetOnClickCallback(ExpSpeedUpClick);
		}
		if (LabPKLeftTime != null)
		{
			LabPKLeftTime.gameObject.SetActive(false);
		}
		if (ScreenShotBtn != null)
		{
			ScreenShotBtn.Show(SDKMan.GetInstance().CanShare());
			ScreenShotBtn.SetOnClickCallback(ScreenShotClick);
		}
		UpdateViewLabel();
		CheckCenterBtns();
		DlgMainTask dialog = GetDialog<DlgMainTask>();
		if (dialog != null)
		{
			dialog.Show();
		}
	}

	private void ExpCompensationBtnClick()
	{
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		UEExpCompensationMan expCompensation = UEGlobal.GetExpCompensation();
		if (expCompensation != null && expCompensation.CanShowSmalExpBtn && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())
		{
			DlgExpCompensation dlgExpCompensation = UEGlobal.GetUIMan().OpenDialog<DlgExpCompensation>();
			if (dlgExpCompensation != null)
			{
				dlgExpCompensation.UpdateView();
			}
		}
	}

	private void OpenServerBtnClick()
	{
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		if (UEGlobal.GetConfig() != null)
		{
			UEGlobal.GetConfig().GameSet.hasClickOpenServerBtn = true;
			UEGlobal.GetConfig().SaveGameConfigs(true);
		}
		DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
		if (dlgChargeMain != null)
		{
			dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE, UEGlobal.GetWelfareMan().GetOpenServerActivity());
			DlgWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
			if (dialog != null && UEGlobal.GetWelfareMan() != null && UEGlobal.GetWelfareMan().GetOpenServerActivity() != null)
			{
				dialog.SelectActivity(UEGlobal.GetWelfareMan().GetOpenServerActivity().GetID());
			}
		}
	}

	private void BuyBackBtnClick()
	{
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
		if (dlgChargeMain != null)
		{
			UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
			UEWelfareBase welfare = null;
			if (welfareMan != null)
			{
				welfare = welfareMan.GetActivityByID(-2);
			}
			dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE, welfare);
			DlgWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
			if (dialog != null)
			{
				dialog.SelectActivity(-2);
			}
		}
	}

	private void ExpSpeedUpClick()
	{
		if (mExpSpeedUpCounter != null)
		{
			mExpSpeedUpCounter.Reset();
			mExpSpeedUpCounter.pause = false;
		}
	}

	public void BagBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			if (UEGlobal.GetHostPackSet() == null)
			{
				return;
			}
			DlgInventory dlgInventory = UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
			if (!(dlgInventory != null))
			{
				return;
			}
			if (!UEGlobal.GetHostPackSet().CheckPackRoom(0, 1))
			{
				dlgInventory._tabView.SelectCell(0);
				return;
			}
			if (!UEGlobal.GetHostPackSet().CheckPackRoom(0, 0, 1))
			{
				dlgInventory._tabView.SelectCell(1);
				return;
			}
			if (!UEGlobal.GetHostPackSet().CheckPackRoom(1))
			{
				dlgInventory._tabView.SelectCell(2);
				return;
			}
			if (!UEGlobal.GetHostPackSet().CheckPackRoom(0, 5))
			{
				dlgInventory._tabView.SelectCell(0);
				return;
			}
			if (!UEGlobal.GetHostPackSet().CheckPackRoom(0, 0, 5))
			{
				dlgInventory._tabView.SelectCell(1);
				return;
			}
			if (!UEGlobal.GetHostPackSet().CheckPackRoom(5))
			{
				dlgInventory._tabView.SelectCell(2);
				return;
			}
			int index = 0;
			if (UEGlobal.GetConfig() != null)
			{
				index = UEGlobal.GetConfig().GetDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGINVENTORY);
			}
			dlgInventory._tabView.SelectCell(index);
		}
	}

	private void CheckCenterBtns()
	{
		UEExpCompensationMan expCompensation = UEGlobal.GetExpCompensation();
		if (expCompensation != null && ExpCompensationBtn != null)
		{
			if (UEGlobal.IsServerCentral() || UEPlayerUtil.IsHostInChaosMazeMap())
			{
				ExpCompensationBtn.Show(false);
			}
			else
			{
				ExpCompensationBtn.Show(expCompensation.CanShowSmalExpBtn);
			}
		}
		if (BuyBackBtn != null)
		{
			BuyBackBtn.Show(!ExpCompensationBtn.IsShow() && UEGlobal.GetWelfareMan() != null && UEGlobal.GetWelfareMan().GetBuyBackActivity() != null && UEGlobal.GetWelfareMan().GetBuyBackActivity().HasCanShowAward() && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap());
		}
		if (OpenServerBtn != null)
		{
			OpenServerBtn.Show(!ExpCompensationBtn.IsShow() && !BuyBackBtn.IsShow() && !UEGlobal.GetConfig().GameSet.hasClickOpenServerBtn && UEGlobal.GetWelfareMan() != null && UEGlobal.GetWelfareMan().GetOpenServerActivity() != null && UEGlobal.GetWelfareMan().GetOpenServerActivity().HasCanShowAward() && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap());
		}
	}

	private void CheckBagBtn()
	{
		if (UEGlobal.GetHostPackSet() == null || !(BagBtn != null) || !(_BagFullAlarm != null))
		{
			return;
		}
		if (!UEGlobal.GetHostPackSet().CheckPackRoom(1, 1, 1))
		{
			if (isFirstPlaybagTween)
			{
				UEUITools.PlayTween(BagBtn.gameObject, 51);
				isFirstPlaybagTween = false;
			}
			_BagFullAlarm.SetActive(true);
		}
		else if (!UEGlobal.GetHostPackSet().CheckPackRoom(5, 5, 5))
		{
			if (!isFirstPlaybagTween)
			{
				UEUITools.PlayTween(BagBtn.gameObject, 51);
				isFirstPlaybagTween = true;
			}
			_BagFullAlarm.SetActive(false);
		}
		else
		{
			if (!isFirstPlaybagTween)
			{
				isFirstPlaybagTween = true;
				UEUITools.ResetTween(BagBtn.gameObject, 51, true, true);
			}
			_BagFullAlarm.SetActive(false);
		}
	}

	private void FriendBtnOnClick()
	{
		if (UEGlobal.GetChatMan() == null || !UEGlobal.GetChatMan().CanOperateFriend())
		{
			return;
		}
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.SelectFriendTab();
		}
	}

	private void MailBtnOnClick()
	{
		if (UEGlobal.GetChatMan() == null)
		{
			return;
		}
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.ShowMailList();
		}
	}

	public void MainButtonsOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (dungeon != null && curWorld != null && (dungeon.CurTemplID == 9681 || curWorld.InstanceID == 177))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgMainMenu>();
		}
	}

	private void TabButtonOnLongPress()
	{
		// The long-press callback repeats while the button is held: open once.
		if (!SamTargetList.IsOpen)
		{
			SamTargetList.Open();
		}
	}

	public void TabButtonOnClick()
	{
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null)
		{
			gameRun.PostMessage(204, 0);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		NormalTick();
		if (mSlowTickCounter != null)
		{
			mSlowTickCounter.IncCounter(1u);
			if (mSlowTickCounter.IsFull())
			{
				mSlowTickCounter.Reset();
				SlowTick();
			}
		}
	}

	private void SlowTick()
	{
		if (null != LocalInfo)
		{
			LocalInfo.UpdateInfo();
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(curWorld.InstanceID));
			if (_map != null && instanceInfo != null)
			{
				if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
				{
					if (UEGlobal.GetHostPlayerID() == UEGlobal.GetHomelandMan().CurrentHouseOwnerId)
					{
						_map.text = UEGlobal.GetString("HOME_MAP_OWNER");
					}
					else
					{
						_map.text = string.Format(UEGlobal.GetString("HOME_MAP_OTHER"), UEGlobal.GetHomelandMan().CurrentHouseOwnerName);
					}
				}
				else if (!_map.text.Equals(instanceInfo.Name))
				{
					_map.text = instanceInfo.Name;
				}
				if (UEGlobal.GetConfig().DebugSet.showID)
				{
					UILabel map = _map;
					map.text = map.text + "mapId:" + instanceInfo.InstID;
				}
			}
		}
		CheckCenterBtns();
		CheckBagBtn();
		CheckInstanceTime();
		CheckTeamMatch();
		CheckBattleRecord();
		CheckPlayerTransformRecord();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (ReleaseHug != null)
		{
			bool flag = false;
			if (hostPlayer != null && hostPlayer.BindMode != BIND_MODE.BIND_NONE)
			{
				flag = true;
			}
			if (ReleaseHug.IsShow() != flag)
			{
				ReleaseHug.Show(flag);
			}
		}
		if (_IsAutoMovingObj != null)
		{
			if (hostPlayer != null && hostPlayer.IsAutoMoving())
			{
				_IsAutoMovingObj.Show();
			}
			else
			{
				_IsAutoMovingObj.Hide();
			}
		}
		CheckMonunt();
		CheckNewMsgFlag();
		if (hostPlayer != null && EngagedNode != null)
		{
			EngagedNode.SetActive(hostPlayer.MarriageState == MARRIAGE_STATE.ENGAGEMENT);
		}
		if (hostPlayer != null && CancelEngagedNode != null)
		{
			CancelEngagedNode.SetActive(hostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED);
		}
		if (hostPlayer != null && DivorceNode != null)
		{
			DivorceNode.SetActive(hostPlayer.MarriageState == MARRIAGE_STATE.INDIVORCE);
		}
		UpdateTowerExpAddDisPlay();
	}

	private void CheckFriendAndMail()
	{
		if (UEGlobal.GetMailMan() != null && UEGlobal.GetMailMan().GetNewMailNum() > 0)
		{
			ShowMailBtn(true);
		}
		else
		{
			ShowMailBtn(false);
		}
	}

	private void ShowMailBtn(bool isShow)
	{
		if (MailBtn != null)
		{
			MailBtn.Show(isShow);
		}
		if (FriendBtn != null)
		{
			FriendBtn.Show(!isShow);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (UEGlobal.GetDungeon() == null)
		{
			return;
		}
		DlgWelfareBtn dialog = GetDialog<DlgWelfareBtn>();
		if (dialog != null)
		{
			if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				dialog.Hide();
			}
			else
			{
				if (!dialog.IsShow())
				{
					dialog.ActiveShow(false);
				}
				dialog.CheckPushWelfare();
			}
		}
		SlowTick();
		UpdateRobotSprite();
		CheckInstanceTime();
		CheckTeamMatch();
		CheckMonunt();
		CheckBattleRecord();
		CheckPlayerTransformRecord();
		CheckExpSpeedUp();
		DlgSkillSequence dialog2 = UEGlobal.GetUIMan().GetDialog<DlgSkillSequence>();
		if (dialog2 != null)
		{
			dialog2.Hide();
		}
		DlgMainSkill dialog3 = GetDialog<DlgMainSkill>();
		if (dialog3 != null)
		{
			dialog3.UpdateSkillBtnState(true);
		}
		DlgMainTask dialog4 = GetDialog<DlgMainTask>();
		if (dialog4 != null)
		{
			dialog4.ResetPos();
		}
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun != null && gameRun.GameWorld != null)
		{
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(gameRun.GameWorld.InstanceID));
			if (_map != null && instanceInfo != null)
			{
				_map.text = instanceInfo.Name;
			}
			if (_line != null && instanceInfo != null)
			{
				if (UEPlayerUtil.IsDungeonInstanceId(gameRun.GameWorld.InstanceID) && UEGlobal.GetDungeon() != null && (UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.SINGLE || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.TEAM))
				{
					DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(UEGlobal.GetDungeon().CurTemplID);
					if (dungeonConfig != null)
					{
						if (dungeonConfig.difficulty == 1)
						{
							_line.text = UEGlobal.GetString("NORMAL");
						}
						else if (dungeonConfig.difficulty == 2)
						{
							_line.text = UEGlobal.GetString("HARD");
						}
						else if (dungeonConfig.difficulty == 3)
						{
							_line.text = UEGlobal.GetString("HELL");
						}
						else if (dungeonConfig.difficulty == 4)
						{
							_line.text = UEGlobal.GetString("INFERNO");
						}
						else if (dungeonConfig.difficulty == 0)
						{
							_line.text = string.Empty;
						}
					}
				}
				else if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
				{
					_line.text = string.Empty;
				}
				else if (UEGlobal.GetServerListMan() != null)
				{
					_line.text = UEGlobal.GetServerListMan().CurLineID.ToString();
				}
			}
		}
		if (UEPlayerUtil.IsHostInNewbieInstance())
		{
			if (_TopRight != null)
			{
				_TopRight.SetActive(false);
			}
			if (_TopLeft != null)
			{
				_TopLeft.SetActive(false);
			}
			if (_DynamaicTopLeft != null)
			{
				_DynamaicTopLeft.SetActive(false);
			}
			if (_NewbieTopLeft != null)
			{
				_NewbieTopLeft.SetActive(true);
			}
			DlgExpProgress dialog5 = UEGlobal.GetUIMan().GetDialog<DlgExpProgress>();
			if (dialog5 != null)
			{
				dialog5.Close();
			}
			if (UEGlobal.GetGameRun().InputHandler.NeverMove)
			{
				ShowSkillBtns(false);
			}
			DlgHostPlayerBuff dialog6 = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();
			if (dialog6 != null)
			{
				dialog6.Hide();
			}
			DlgElsePlayerBuff dialog7 = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();
			if (dialog7 != null)
			{
				dialog7.Hide();
			}
			DlgChatOutputMini dialog8 = UEGlobal.GetUIMan().GetDialog<DlgChatOutputMini>();
			if (dialog8 != null)
			{
				dialog8.Hide();
			}
			DlgMainSendVoice dialog9 = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
			if (dialog9 != null)
			{
				dialog9.Hide();
			}
			if (FriendBtn != null)
			{
				FriendBtn.Hide();
			}
			if (BagBtn != null)
			{
				BagBtn.Hide();
			}
			if (MailBtn != null)
			{
				MailBtn.Hide();
			}
			DlgLocalInfo dialog10 = UEGlobal.GetUIMan().GetDialog<DlgLocalInfo>();
			if (dialog10 != null)
			{
				dialog10.Hide();
			}
			ShowObjsInFirst(false);
		}
		else
		{
			if (_TopRight != null)
			{
				_TopRight.SetActive(true);
			}
			if (_TopLeft != null)
			{
				_TopLeft.SetActive(true);
			}
			if (_DynamaicTopLeft != null)
			{
				_DynamaicTopLeft.SetActive(true);
			}
			if (_NewbieTopLeft != null)
			{
				_NewbieTopLeft.SetActive(false);
			}
			ShowSkillBtns(true);
			DlgHostPlayerBuff dialog11 = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();
			if (dialog11 != null)
			{
				dialog11.Show();
			}
			DlgElsePlayerBuff dialog12 = UEGlobal.GetUIMan().GetDialog<DlgElsePlayerBuff>();
			if (dialog12 != null)
			{
				dialog12.Show();
			}
			DlgChatOutputMini dialog13 = UEGlobal.GetUIMan().GetDialog<DlgChatOutputMini>();
			if (dialog13 != null)
			{
				dialog13.Show();
			}
			DlgMainSendVoice dialog14 = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
			if (dialog14 != null)
			{
				dialog14.Show(UEDistrictConf.IsOpenYunvaVoice());
			}
			if (FriendBtn != null)
			{
				FriendBtn.Show();
			}
			if (MailBtn != null)
			{
				MailBtn.Show();
			}
			if (BagBtn != null)
			{
				BagBtn.Show();
			}
			DlgLocalInfo dialog15 = UEGlobal.GetUIMan().GetDialog<DlgLocalInfo>();
			if (dialog15 != null)
			{
				dialog15.Show();
			}
			DlgExpProgress dlgExpProgress = UEGlobal.GetUIMan().OpenDialog<DlgExpProgress>();
			if (dlgExpProgress != null)
			{
				dlgExpProgress.Once = false;
				dlgExpProgress.ShowLabelInMain(true);
			}
			ShowObjsInFirst(true);
		}
		DlgChatTip.HideTip();
		DlgMainSendVoice dialog16 = GetDialog<DlgMainSendVoice>();
		if (dialog16 != null)
		{
			dialog16.InitChanelUI();
		}
	}

	private void ShowObjsInFirst(bool isShow)
	{
		if (HideInFirstObjs == null)
		{
			return;
		}
		for (int i = 0; i < HideInFirstObjs.Length; i++)
		{
			if (HideInFirstObjs[i] != null)
			{
				HideInFirstObjs[i].SetActive(isShow);
			}
		}
	}

	public void ShowSkillBtns(bool isShow)
	{
		if (isShow)
		{
		}
		if (_DownRight != null)
		{
			_DownRight.SetActive(isShow);
		}
	}

	public void CheckInstanceTime()
	{
		DlgInstanceTime dialog = GetDialog<DlgInstanceTime>();
		if (dialog == null)
		{
			return;
		}
		bool flag = false;
		if (UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() != UEDungeon.DUNGEON_TYPE.NEWBIE && UEGlobal.GetDungeon().GetDungeonType() != UEDungeon.DUNGEON_TYPE.TASK)
		{
			if (UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.PVP || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3 || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.TOWER || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.APOCALYPSE_MAZE)
			{
				if (UEGlobal.GetDungeon().CountDownTime != 0)
				{
					flag = true;
				}
			}
			else if (UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.SINGLE || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.TEAM || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.HOME_HOUSE)
			{
				flag = true;
			}
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			flag = true;
		}
		if (dialog.IsShow() != flag)
		{
			dialog.Show(flag);
		}
	}

	private void ChangeViewOnClick()
	{
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetGameCamCtrl());
		if (uEGameCamCtrl != null)
		{
			uEGameCamCtrl.Set2DMode(!UEGlobal.GetGame().Config.GameSet.isGameCam2DMode);
		}
	}

	private void CheckBattleRecord()
	{
		DlgBattleRecord dialog = GetDialog<DlgBattleRecord>();
		if (!(dialog == null))
		{
			bool flag = false;
			if (UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetBattleMan() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE && UEGlobal.GetDungeon().CurTemplID != UEGlobal.GetBattleMan().GetInstanceId(9105u))
			{
				flag = true;
			}
			if (dialog.IsShow() != flag)
			{
				dialog.Show(flag);
			}
		}
	}

	private void CheckPlayerTransformRecord()
	{
		DlgPlayerTransformRecord dialog = GetDialog<DlgPlayerTransformRecord>();
		if (!(dialog == null))
		{
			bool flag = false;
			if (UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetPlayerTransformMan() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM)
			{
				flag = true;
			}
			if (dialog.IsShow() != flag)
			{
				dialog.Show(flag);
			}
		}
	}

	public void UpdateViewLabel()
	{
		UEGameCamCtrl uEGameCamCtrl = ((UEGlobal.GetCamCtrlMan() == null) ? null : UEGlobal.GetCamCtrlMan().GetGameCamCtrl());
		if (uEGameCamCtrl != null && _curViewLabel != null)
		{
			_curViewLabel.text = ((!UEGlobal.GetGame().Config.GameSet.isGameCam2DMode) ? "3D" : "2.5D");
		}
	}

	public void ChangeRobotState()
	{
		UERobot robot = UEGlobal.GetRobot();
		if (robot == null)
		{
			return;
		}
		bool flag = !robot.IsRunning();
		if (flag)
		{
			if (!robot.CanOpenRobot(true))
			{
				return;
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostPlayer != null && hostMount != null && hostPlayer.MountID != 0)
			{
				hostMount.RequestMount(0, (int)hostPlayer.MountID);
			}
		}
		robot.SetRun(flag);
	}

	public void MapButtonOnClick()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (curWorld != null && insanceConf != null)
		{
			InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(curWorld.InstanceID));
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.IsInHomeInstance())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_MAP_HOME"));
			}
			else if (instanceInfo == null || string.IsNullOrEmpty(instanceInfo.mapPath))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_MAP"));
			}
			else
			{
				UEGlobal.GetUIMan().OpenDialog<DlgMap>();
			}
		}
	}

	private void ReleaseHugButtonOnClick()
	{
		UEHostPlayer host = UEGlobal.GetHostPlayer();
		if (host == null || host.BindMode == BIND_MODE.BIND_NONE)
		{
			return;
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("HUG_CANCEL_NOTIFY"), string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK && host != null && host.BindMode != BIND_MODE.BIND_NONE)
			{
				UEC2SCmd.CmdBindPlayerCancel();
			}
		});
	}

	public void MountBtnOnClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null || hostPlayer == null)
		{
			return;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		InstanceInfo instanceInfo = ((curWorld == null) ? null : curWorld.InstInfo);
		if (instanceInfo == null || curWorld.InstInfo.ForbidRide)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ERR_DO_MOUNT_NOT_AVAILABLE"));
			return;
		}
		if (hostPlayer.FSM.curState != null && hostPlayer.FSM.curState.idState == STATE_ID.STATE_WEDDINGPARADE)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_ERRO_PARADE"));
			return;
		}
		if (hostPlayer.MountID == 0 && hostMount.ActiveMount != 0)
		{
			hostMount.RequestMount(1, (int)hostMount.ActiveMount);
		}
		else if (hostPlayer.MountID != 0)
		{
			hostMount.RequestMount(0, (int)hostPlayer.MountID);
		}
		mMountCounter = new UECounter();
		mMountCounter.period = 1000u;
		mMountCounter.Reset();
		if (MountBtnCover != null)
		{
			MountBtnCover.fillAmount = 1f;
			MountBtnCover.gameObject.SetActive(true);
		}
	}

	public void SkipStoryBtnOnClick()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("SKIP_NEWBIE_DUNGEON"), string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
		{
			if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
			{
				UEGlobal.GetGameRun().InputHandler.NeverMove = false;
				DlgInstanceResult.LeaveBtnOnClick();
			}
		});
	}

	public void UpdateRobotSprite()
	{
		if (!(_robotSprite == null))
		{
			if (UEGlobal.IsRobotRunning())
			{
				_robotSprite.spriteName = "main_hangup_btn_down";
			}
			else
			{
				_robotSprite.spriteName = "main_hangup_btn_up";
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		DlgSkillSequence dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillSequence>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.Hide();
		}
		UEGlobal.GetUIMan().HideDialog<DlgExpProgress>();
	}

	private void NormalTick()
	{
		if (MountBtnCover != null && mMountCounter != null)
		{
			if (!mMountCounter.IsFull())
			{
				mMountCounter.IncCounter(UEGlobal.GetTickTime());
				float num = (float)(mMountCounter.period - mMountCounter.counter) / (float)mMountCounter.period;
				if (MountBtnCover.fillAmount != num && num < 1f)
				{
					MountBtnCover.fillAmount = num;
				}
			}
			else
			{
				MountBtnCover.fillAmount = 0f;
				mMountCounter = null;
				MountBtnCover.gameObject.SetActive(false);
			}
		}
		if (ExpSpeedUpTip != null && mExpSpeedUpCounter != null)
		{
			if (mExpSpeedUpCounter.pause || mExpSpeedUpCounter.IncCounter(UEGlobal.GetTickTime()))
			{
				ExpSpeedUpTip.SetActive(false);
			}
			else
			{
				ExpSpeedUpTip.SetActive(true);
			}
		}
	}

	private void CheckMonunt()
	{
		if (MountBtn != null && UEGlobal.GetHostUser() != null && UEGlobal.GetHostUser().HostMount != null && UEGlobal.GetHostPlayer() != null)
		{
			int num = UEGlobal.GetHostUser().HostMount.GetCanMountNum() + UEGlobal.GetHostUser().HostMount.GetTimeActiveNum();
			if (num > 0 && !UEGlobal.GetHostPlayer().PrepareFighting && !UEGlobal.GetHostPlayer().Fighting && UEGlobal.GetCurWorld() != null && !UEGlobal.GetCurWorld().InstInfo.ForbidRide)
			{
				MountBtn.Show(true);
			}
			else if (UEGlobal.GetHostPlayer().isRidingMultiMountWithOther())
			{
				MountBtn.Show(true);
			}
			else
			{
				MountBtn.Show(false);
			}
		}
	}

	private void CheckTeamMatch()
	{
		if (TeamMatchBtn == null)
		{
			return;
		}
		if (UEGlobal.isAnyTeamDungeonRegistered())
		{
			if (!TeamMatchBtn.IsShow())
			{
				TeamMatchBtn.Show(true);
			}
		}
		else if (TeamMatchBtn.IsShow())
		{
			TeamMatchBtn.Show(false);
		}
	}

	private void CheckNewMsgFlag()
	{
		if (NewMsgFlag == null)
		{
			return;
		}
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan != null && (chatMan.GetSavedFriendNewMsgNum() > 0 || chatMan.GetTempNewMsgNum() > 0))
		{
			NewMsgFlag.SetActive(true);
		}
		else
		{
			NewMsgFlag.SetActive(false);
		}
		if (!(NewMailFlag == null))
		{
			if (UEGlobal.GetMailMan() != null && UEGlobal.GetMailMan().GetNewMailNum() > 0)
			{
				NewMailFlag.SetActive(true);
			}
			else
			{
				NewMailFlag.SetActive(false);
			}
		}
	}

	private void TeamMatchOnClick()
	{
		if (UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().MatchOkInfo != null)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgTeamMatch>();
		}
		else if (UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().MatchOkInfo != null)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgArena3V3Match>();
		}
		else if (UEGlobal.GetBloodArenaMan() != null && UEGlobal.GetBloodArenaMan().MatchOkInfo != null)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgVision3V3Match>();
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgTeamWaiting>();
		}
	}

	public void ShowChangeViewBtn(bool isShow)
	{
		if (_changeViewBtn != null)
		{
			_changeViewBtn.Show(isShow);
		}
	}

	public void CheckExpSpeedUp()
	{
		if (ExpSpeedUpBtn != null)
		{
			bool isShow = UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().IsInExpSpeedUp();
			ExpSpeedUpBtn.Show(isShow);
		}
	}

	public void SetDuelLeftSec(int leftsec)
	{
		if (leftsec < 0)
		{
			leftsec = -1;
			if (LabPKLeftTime != null && LabPKLeftTime.gameObject.activeSelf)
			{
				LabPKLeftTime.gameObject.SetActive(false);
			}
		}
		else
		{
			if (mPKLeftSecRec == leftsec)
			{
				return;
			}
			mPKLeftSecRec = leftsec;
			if (leftsec <= 30)
			{
				if (LabPKLeftTime != null)
				{
					LabPKLeftTime.gameObject.SetActive(true);
					LabPKLeftTime.text = UIUtility.TimeToString(leftsec);
				}
				if (leftsec == 30)
				{
					UEUITools.PlayTween(this, 80);
				}
			}
		}
	}

	private void ScreenShotClick()
	{
		DlgSharePictures dlgSharePictures = UEGlobal.GetUIMan().OpenDialog<DlgSharePictures>();
		if (dlgSharePictures != null)
		{
			dlgSharePictures.CaptureMainCamera();
		}
	}

	public void UpdateTowerExpAddDisPlay(bool isForce = false)
	{
		if (TowerExpAdd_Label == null)
		{
			return;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			int hundredTowerExpAdd = dungeon.GetHundredTowerExpAdd();
			if (hundredTowerExpAdd > 0)
			{
				if (isForce)
				{
					TowerExpAdd_Label.text = string.Format(UEGlobal.GetString("TOWER_EXP_ADD"), hundredTowerExpAdd);
					if (TowerExpAdd_Label.gameObject != null && !TowerExpAdd_Label.gameObject.activeSelf)
					{
						TowerExpAdd_Label.gameObject.SetActive(true);
					}
					mTowerExpAdd = hundredTowerExpAdd;
				}
				else if (mTowerExpAdd != hundredTowerExpAdd)
				{
					TowerExpAdd_Label.text = string.Format(UEGlobal.GetString("TOWER_EXP_ADD"), hundredTowerExpAdd);
					if (TowerExpAdd_Label.gameObject != null && !TowerExpAdd_Label.gameObject.activeSelf)
					{
						TowerExpAdd_Label.gameObject.SetActive(true);
					}
					mTowerExpAdd = hundredTowerExpAdd;
				}
			}
			else
			{
				TowerExpAdd_Label.text = null;
				if (TowerExpAdd_Label.gameObject != null && TowerExpAdd_Label.gameObject.activeSelf)
				{
					TowerExpAdd_Label.gameObject.SetActive(false);
				}
				mTowerExpAdd = -1;
			}
		}
		else
		{
			TowerExpAdd_Label.text = null;
			if (TowerExpAdd_Label.gameObject != null && TowerExpAdd_Label.gameObject.activeSelf)
			{
				TowerExpAdd_Label.gameObject.SetActive(false);
			}
			mTowerExpAdd = -1;
		}
	}
}
