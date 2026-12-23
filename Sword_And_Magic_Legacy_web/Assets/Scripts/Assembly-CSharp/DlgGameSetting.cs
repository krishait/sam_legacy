using UEPlayerDef;
using UnityEngine;

public class DlgGameSetting : DlgPanel
{
	public DlgSimpleTabView TabQuality;

	public DlgSimpleTabView TabTargetStrategy;

	public DlgButton BtnPower;

	public DlgButton BtnMusic;

	public DlgButton BtnSoundEffect;

	public DlgButton BtnBackTown;

	public DlgButton BtnChangeRole;

	public DlgButton BtnGM;

	public DlgButton BtnMessageSetting;

	public DlgButton BtnKeepSkillCam;

	public DlgButton BtnJoystickCam;

	public DlgButton Btn2DViewCamModify;

	public UILabel LabWaitingTime;

	public GameObject WaitingSprite;

	public DlgButton BtnLogout;

	public DlgButton BtnOfflineRobot;

	public DlgSimpleTabView TabCamLockType;

	public DlgButton BtnChangeAccount;

	public DlgAutoContainer BottomContainer;

	public int animGroup = 4;

	private UECounter mCntUpdate = new UECounter();

	private bool mChangeGameSetting;

	public override void OnInit()
	{
		base.OnInit();
		mCntUpdate.period = 1000u;
		mCntUpdate.Reset(true);
		if (TabQuality != null)
		{
			TabQuality.Init(OnQualityTabCallback);
		}
		if (TabTargetStrategy != null)
		{
			TabTargetStrategy.Init(OnTargetStrategyTabCallback);
		}
		if (BtnPower != null)
		{
			BtnPower.SetOnClickCallback(OnClickPower);
		}
		if (BtnMusic != null)
		{
			BtnMusic.SetOnClickCallback(OnClickMusicCheck);
		}
		if (BtnSoundEffect != null)
		{
			BtnSoundEffect.SetOnClickCallback(OnClickSoundCheck);
		}
		if (BtnBackTown != null)
		{
			BtnBackTown.SetOnPressUpCallback(OnBackToTownPressUp);
		}
		if (BtnChangeRole != null)
		{
			BtnChangeRole.SetOnPressUpCallback(OnChangeRolePressUp);
		}
		if (BtnGM != null)
		{
			BtnGM.SetOnPressUpCallback(OnClickGM);
		}
		if (BtnMessageSetting != null)
		{
			BtnMessageSetting.SetOnPressUpCallback(OnClickMessage);
		}
		if (BtnKeepSkillCam != null)
		{
			BtnKeepSkillCam.SetOnPressUpCallback(OnClickKeepSkillCam);
		}
		if (BtnJoystickCam != null)
		{
			BtnJoystickCam.SetOnPressUpCallback(OnClickJoystickCam);
		}
		if (Btn2DViewCamModify != null)
		{
			Btn2DViewCamModify.SetOnPressUpCallback(OnClick2DViewCamModify);
		}
		if (BtnOfflineRobot != null)
		{
			BtnOfflineRobot.SetOnPressUpCallback(OnOfflineRobotPressUp);
		}
		if (TabCamLockType != null)
		{
			TabCamLockType.Init(CamLockTabSelect);
		}
		if (BtnChangeAccount != null)
		{
			BtnChangeAccount.SetOnClickCallback(OnChangeAccountClick);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateSettingShow();
	}

	public void UpdateSoundSetting()
	{
		if (BtnMusic != null)
		{
			UEUITools.ResetTween(BtnMusic.gameObject, animGroup, !UEGlobal.GetConfig().SysSet.MusicOpen, true);
		}
		if (BtnSoundEffect != null)
		{
			UEUITools.ResetTween(BtnSoundEffect.gameObject, animGroup, !UEGlobal.GetConfig().SysSet.SoundOpen, true);
		}
	}

	private void UpdateSettingShow()
	{
		if (BtnPower != null)
		{
			UEUITools.ResetTween(BtnPower.gameObject, animGroup, !UEGlobal.GetConfig().SysSet.FastMode);
		}
		UpdateSoundSetting();
		if (TabQuality != null)
		{
			TabQuality.UpdateView();
			TabQuality.SelectCell(UEGlobal.GetConfig().SysSet.GeneralLevel, false);
		}
		if (TabTargetStrategy != null)
		{
			TabTargetStrategy.UpdateView();
			TabTargetStrategy.SelectCell((int)UEGlobal.GetConfig().SysSet.targetStrategy, false);
		}
		if (TabCamLockType != null)
		{
			TabCamLockType.UpdateView();
			TabCamLockType.SelectCell((int)UEGlobal.GetConfig().GameSet.FightCamType, false);
		}
		if (BtnKeepSkillCam != null)
		{
			UEUITools.ResetTween(BtnKeepSkillCam.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.modifyCamWhenCastSkill, true);
		}
		if (BtnLogout != null)
		{
			BtnLogout.SetOnClickCallback(OnClickLogout);
		}
		if (BtnJoystickCam != null)
		{
			UEUITools.ResetTween(BtnJoystickCam.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.modifyJoystickCam, true);
		}
		if (Btn2DViewCamModify != null)
		{
			UEUITools.ResetTween(Btn2DViewCamModify.gameObject, animGroup, !UEGlobal.GetConfig().GameSet.modify2dViewCam, true);
		}
		if (BtnChangeAccount != null)
		{
			BtnChangeAccount.Show(false);
		}
		if (BottomContainer != null)
		{
			BottomContainer.ResetPostion();
		}
	}

	private void OnClickPower()
	{
		if (UEGlobal.GetConfig().SysSet.FastMode)
		{
			UEUITools.ResetTween(BtnPower.gameObject, animGroup, true);
			UEUITools.PlayTween(BtnPower.gameObject, animGroup, false);
			UEGlobal.GetConfig().SysSet.FastMode = false;
		}
		else
		{
			UEUITools.ResetTween(BtnPower.gameObject, animGroup, false);
			UEUITools.PlayTween(BtnPower.gameObject, animGroup);
			UEGlobal.GetConfig().SysSet.FastMode = true;
		}
		UEGlobal.GetConfig().ApplySystemSetting();
		UEGlobal.GetConfig().ApplyLevelSoundSetting();
	}

	private void OnClickMusicCheck()
	{
		if (UEGlobal.GetConfig().SysSet.MusicOpen)
		{
			UEUITools.ResetTween(BtnMusic.gameObject, animGroup, true);
			UEUITools.PlayTween(BtnMusic.gameObject, animGroup, false);
			UEGlobal.GetConfig().SysSet.MusicOpen = false;
		}
		else
		{
			UEUITools.ResetTween(BtnMusic.gameObject, animGroup, false);
			UEUITools.PlayTween(BtnMusic.gameObject, animGroup);
			UEGlobal.GetConfig().SysSet.MusicOpen = true;
		}
		UEGlobal.GetConfig().ApplySystemSetting();
	}

	private void OnClickSoundCheck()
	{
		if (UEGlobal.GetConfig().SysSet.SoundOpen)
		{
			UEUITools.ResetTween(BtnSoundEffect.gameObject, animGroup, true);
			UEUITools.PlayTween(BtnSoundEffect.gameObject, animGroup, false);
			UEGlobal.GetConfig().SysSet.SoundOpen = false;
		}
		else
		{
			UEUITools.ResetTween(BtnSoundEffect.gameObject, animGroup, false);
			UEUITools.PlayTween(BtnSoundEffect.gameObject, animGroup);
			UEGlobal.GetConfig().SysSet.SoundOpen = true;
		}
		UEGlobal.GetConfig().ApplySystemSetting();
	}

	private void OnClickKeepSkillCam()
	{
		if (UEGlobal.GetConfig().GameSet.modifyCamWhenCastSkill)
		{
			UEUITools.ResetTween(BtnKeepSkillCam.gameObject, animGroup, true);
			UEUITools.PlayTween(BtnKeepSkillCam.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.modifyCamWhenCastSkill = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(BtnKeepSkillCam.gameObject, animGroup, false);
			UEUITools.PlayTween(BtnKeepSkillCam.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.modifyCamWhenCastSkill = true;
			mChangeGameSetting = true;
		}
	}

	private void OnClickJoystickCam()
	{
		if (UEGlobal.GetConfig().GameSet.modifyJoystickCam)
		{
			UEUITools.ResetTween(BtnJoystickCam.gameObject, animGroup, true);
			UEUITools.PlayTween(BtnJoystickCam.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.modifyJoystickCam = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(BtnJoystickCam.gameObject, animGroup, false);
			UEUITools.PlayTween(BtnJoystickCam.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.modifyJoystickCam = true;
			mChangeGameSetting = true;
		}
	}

	private void OnClick2DViewCamModify()
	{
		if (UEGlobal.GetConfig().GameSet.modify2dViewCam)
		{
			UEUITools.ResetTween(Btn2DViewCamModify.gameObject, animGroup, true);
			UEUITools.PlayTween(Btn2DViewCamModify.gameObject, animGroup, false);
			UEGlobal.GetConfig().GameSet.modify2dViewCam = false;
			mChangeGameSetting = true;
		}
		else
		{
			UEUITools.ResetTween(Btn2DViewCamModify.gameObject, animGroup, false);
			UEUITools.PlayTween(Btn2DViewCamModify.gameObject, animGroup);
			UEGlobal.GetConfig().GameSet.modify2dViewCam = true;
			mChangeGameSetting = true;
		}
	}

	private void CamLockTabSelect(DlgGridCell cell, int index)
	{
		if (UEGlobal.GetConfig().GameSet.FightCamType != (UEConfig.CameraCtrlTypeForFight)index)
		{
			UEGlobal.GetConfig().GameSet.FightCamType = (UEConfig.CameraCtrlTypeForFight)index;
			mChangeGameSetting = true;
		}
	}

	private void OnBackToTownPressUp()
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
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(15);
			if (coolTime == null || coolTime.CurTime > 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BACK_TOWN_COOLING"));
			}
			else
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("BACK_TOWN_ASK"), string.Empty, OnBackTownCallBack);
			}
		}
	}

	public void OnBackTownCallBack(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		DlgPanel.CloseAll();
		UEProgressMan progerssMan = UEGlobal.GetProgerssMan();
		if (progerssMan != null)
		{
			progerssMan.Show(UEProgressMan.DlgProgressType.BackTown, 0f, 5f, true, true, () =>
			{
				UEC2SCmd.CmdBackTown();
			});
		}
	}

	private void OnChangeRolePressUp()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_CHANG_CROSS_SERVER"));
		}
		else if (hostPlayer != null && hostPlayer.Fighting)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_CHANG_IN_FIGHTING"));
		}
		else
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("CHANGE_ROLE_ASK"), string.Empty, OnChangeRoleCallBack);
		}
	}

	private void OnOfflineRobotPressUp()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_CHANGE_CROSS_SERVER"));
			return;
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_CHANG_INSTANCE"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CANNOT_CHANG_INSTANCE"));
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			UEHostState uEHostState = hostPlayer.FSM.curState as UEHostState;
			if (uEHostState != null && uEHostState.idState == STATE_ID.STATE_PATHMOVE)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_CHANGE_PATH_MOVE"));
				return;
			}
		}
		if (hostPlayer.isRidingMultiMountWithOther() || hostPlayer.BindMode != BIND_MODE.BIND_NONE || (hostPlayer.furnitureInteract != null && hostPlayer.furnitureInteract.isInFurnitureInteraction()))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_CHANGE_IN_BIND"));
			return;
		}
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null && dialog._robotBtn != null && !dialog._robotBtn.gameObject.activeSelf)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CANNOT_CHANGE_ROBOT_OPEN"));
			return;
		}
		int offlineRobotMinute = hostPlayer.GetOfflineRobotMinute();
		string arg = UIUtility.TimeLengthToString(offlineRobotMinute * 60);
		if (offlineRobotMinute < 1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEFT_OFFLINE_ROBOT_TIME_NOT_ENOUGH"));
		}
		else
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("SERVER_ROBOT_ASK"), arg), string.Empty, OnOfflineRobotCallBack);
		}
	}

	private void OnChangeRoleCallBack(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.GetConfig().SaveGameConfigs(true);
			mChangeGameSetting = false;
			UEC2SCmd.CmdLogout(1);
		}
	}

	private void OnOfflineRobotCallBack(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.CmdOfflineRobot();
		}
	}

	private void OnQualityTabCallback(DlgGridCell cell, int index)
	{
		UEGlobal.GetConfig().SetGeneralSettingLvl(index);
		UEGlobal.GetConfig().ApplyLevelSoundSetting();
		UEGlobal.GetConfig().SaveSystemSetting();
	}

	private void OnTargetStrategyTabCallback(DlgGridCell cell, int index)
	{
		UEGlobal.GetConfig().SysSet.targetStrategy = (UEConfig.TargetSelectStrategy)index;
		UEGlobal.GetConfig().SaveSystemSetting();
	}

	private void OnClickGM()
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("IN_DEVELOPING"));
	}

	private void OnClickMessage()
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("IN_DEVELOPING"));
	}

	private void OnClickLogout()
	{
		if (UEGlobal.IsUseChannelSDK())
		{
			SDKMan.GetInstance().Logout();
		}
	}

	private void OnClick()
	{
	}

	public override bool Show()
	{
		if (!base.Show())
		{
			return false;
		}
		return true;
	}

	protected override void Tick()
	{
		base.Tick();
		if (BtnBackTown != null)
		{
			mCntUpdate.IncCounter(UEGlobal.GetGame().RealTickTime);
			if (mCntUpdate.IsFull())
			{
				mCntUpdate.Reset();
				UEHostCoolTime.CoolTime coolTime = ((UEGlobal.GetCoolTimeMan() == null) ? null : UEGlobal.GetCoolTimeMan().GetCoolTime(15));
				int num = ((coolTime != null) ? (coolTime.CurTime / 1000) : 0);
				if (LabWaitingTime != null)
				{
					LabWaitingTime.gameObject.SetActive(num > 0);
					LabWaitingTime.text = UIUtility.TimeToString(num);
				}
				if (WaitingSprite != null)
				{
					WaitingSprite.gameObject.SetActive(num > 0);
				}
			}
		}
		if (mChangeGameSetting && UEGlobal.GetConfig() != null)
		{
			mChangeGameSetting = false;
			UEGlobal.GetConfig().SaveGameConfigs(true);
		}
	}

	private void OnChangeAccountClick()
	{
		SDKMan instance = SDKMan.GetInstance();
		if (instance != null)
		{
			instance.Logout();
		}
	}
}
