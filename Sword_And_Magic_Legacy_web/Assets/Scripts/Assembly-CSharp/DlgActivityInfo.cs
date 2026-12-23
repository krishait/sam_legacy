using UnityEngine;

public class DlgActivityInfo : DlgPanel
{
	public UILabel NameLabel;

	public UITexture BgTexture;

	public UILabel ActivityDes;

	public UILabel ActivityDes1;

	public UILabel StateName;

	public UILabel StateNum;

	public UIProgressBar StateBar;

	public DlgButton GoBtn;

	public DlgButton TeamBtn;

	public DlgButton CancelTeamBtn;

	public DlgButton RefreshBtn;

	public DlgButton WipeOutBtn;

	public UILabel WipeOutLabel;

	public DlgScrollView TaskScrollView;

	public DlgGridView PrizeGridView;

	public const int PRIZE_COUNT = 5;

	private UEActivity mActivity;

	private UIDataDungeon mCurUIDataSingle = new UIDataDungeon();

	private UIDataDungeon mCurUIDataTeam = new UIDataDungeon();

	public const int WIPE_OUT_TASK_ID = 1382;

	public override void OnInit()
	{
		base.OnInit();
		if (GoBtn != null)
		{
			GoBtn.SetOnClickCallback(OnClickBtnGoto);
		}
		if (TeamBtn != null)
		{
			TeamBtn.SetOnClickCallback(OnClickBtnTeam);
		}
		if (CancelTeamBtn != null)
		{
			CancelTeamBtn.SetOnClickCallback(OnClickBtnTeamCancel);
		}
		if (RefreshBtn != null)
		{
		}
		if (WipeOutBtn != null)
		{
			WipeOutBtn.SetOnClickCallback(OnWipeOutClick);
		}
	}

	private void OnCreateTaskCell(DlgGridCell cell, int index)
	{
		uint nowUseID = mActivity.GetNowUseID(index + 1);
		DlgActivityInfoCell dlgActivityInfoCell = cell as DlgActivityInfoCell;
		if (dlgActivityInfoCell != null)
		{
			dlgActivityInfoCell.Init(mActivity, nowUseID);
		}
	}

	private void OnCreatePrizeItem(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			component.SetItem(mActivity.GetTaskPrize(index));
		}
	}

	public void OnSelectPrizeItem(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			UIUtility.ShowIvtrItemHover(component.IvtrItem);
		}
	}

	public void OnClickBtnGoto()
	{
		if (mActivity.GetSingleDungeonID() != 0)
		{
			SingleEnter();
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			hostTaskMan.SetTraceBountyTask(mActivity.GetActiveTaskID(0));
			UETaskUtil.HandleTaskHelpOperation(mActivity.GetActiveTaskID(0));
			DlgPanel.CloseAll();
		}
	}

	public void OnClickBtnTeam()
	{
		if (mActivity.GetTeamDungeonID() != 0)
		{
			TeamEnter();
		}
	}

	public void OnClickBtnTeamCancel()
	{
		if (mActivity.GetTeamDungeonID() != 0)
		{
			CancelTeamEnter(mCurUIDataTeam);
		}
		Close();
	}

	public void SetCurTaskData(UEActivity data)
	{
		mActivity = data;
		RefreshActivity();
	}

	public void RefreshActivity()
	{
		for (int i = 0; i < 3; i++)
		{
			TaskScrollView.Init(3, OnCreateTaskCell);
			TaskScrollView.UpdateView();
		}
		if (PrizeGridView != null)
		{
			PrizeGridView.Init(5, OnCreatePrizeItem, OnSelectPrizeItem);
			PrizeGridView.UpdateView();
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser == null)
		{
			return;
		}
		if (NameLabel != null)
		{
			NameLabel.text = mActivity.GetActivityName();
		}
		if (BgTexture != null)
		{
			UEGlobal.GetUIAsset(mActivity.GetBgSpriteName(), TextureLoaded);
		}
		if (ActivityDes1 != null)
		{
			ActivityDes1.text = mActivity.GetMainTaskDes1();
		}
		if (ActivityDes != null)
		{
			ActivityDes.text = mActivity.GetMainTaskDes();
		}
		uint nowUseID = mActivity.GetNowUseID(0);
		if (nowUseID != 0)
		{
			if (StateBar != null)
			{
				StateBar.value = hostTaskMan.GetTaskCompleteValue(nowUseID);
			}
			if (StateNum != null)
			{
				StateNum.text = hostTaskMan.GetTaskCompleteDes(nowUseID);
			}
			if (GoBtn != null && WipeOutBtn != null)
			{
				if (hostTaskMan.GetActiveTaskByID(nowUseID) != null)
				{
					bool flag = hostTaskMan.IsTaskComplete(nowUseID);
					GoBtn.Show(!flag);
					VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
					if (vipConfig == null)
					{
						return;
					}
					int num = 0;
					for (int j = 0; j < vipConfig.level_conf.Length; j++)
					{
						if (vipConfig.level_conf[j].treasure_task_wipeout > 0)
						{
							num = j;
							break;
						}
					}
					if (WipeOutBtn != null)
					{
						if (mActivity.ActivityID != 3 || hostTaskMan.IsTaskComplete(nowUseID))
						{
							WipeOutBtn.gameObject.SetActive(false);
						}
						else if (hostUser.VipInfo.VipLevel < mActivity.GetWipeOutVipLevel())
						{
							WipeOutBtn.gameObject.SetActive(false);
							if (WipeOutLabel != null)
							{
								string vipStr = string.Format(UEGlobal.GetString("VIP_TREASURE_WIPE_OUT_LEVEL"), num);
								WipeOutLabel.text = UIUtility.FormatVipText(vipStr);
							}
						}
						else
						{
							WipeOutBtn.gameObject.SetActive(true);
						}
					}
				}
				else if (hostTaskMan.GetActiveTaskByID(nowUseID) == null && !hostTaskMan.CheckCanReceiveTaskMannually(nowUseID))
				{
					GoBtn.Show(false);
					WipeOutBtn.gameObject.SetActive(false);
				}
			}
		}
		else if (GoBtn != null && WipeOutBtn != null)
		{
			GoBtn.gameObject.SetActive(false);
			WipeOutBtn.gameObject.SetActive(false);
		}
		CheckTeamRegiser();
	}

	public void CheckTeamRegiser()
	{
		uint nowUseID = mActivity.GetNowUseID(0);
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (mActivity.GetTeamDungeonID() != 0 && UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().IsRegisteDungeon((int)mActivity.GetTeamDungeonID(), UETeamPlatformBaseMan.ClientPlatformType.ACTIVITY_INSTANCE))
		{
			TeamBtn.Show(false);
			CancelTeamBtn.Show(true);
			return;
		}
		if (mActivity.GetTeamDungeonID() != 0)
		{
			TeamBtn.Show(true);
			CancelTeamBtn.Show(false);
		}
		else
		{
			TeamBtn.Show(false);
			CancelTeamBtn.Show(false);
		}
		UEDungeon.DungeonCounter dailyCounter = UEGlobal.GetDungeon().GetDailyCounter(mActivity.GetTeamDungeonID());
		if (dailyCounter != null && dailyCounter.dailyCounter >= dailyCounter.dailyMaxCounter)
		{
			TeamBtn.Show(false);
		}
	}

	public void SingleEnter()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_ENTER_NEW_DUNGEON"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_CURRENT_PLACE_REGISTER_FORBID"));
			return;
		}
		if (mActivity.GetDungeonSingleLevel() > hostPlayer.Level)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_LEVEL"));
			return;
		}
		UEDungeon.DungeonCounter dailyCounter = UEGlobal.GetDungeon().GetDailyCounter(mActivity.GetSingleDungeonID());
		if (dailyCounter != null && dailyCounter.dailyCounter < dailyCounter.dailyMaxCounter)
		{
			UEC2SCmd.CmdCreateInstance(mActivity.GetSingleDungeonID(), 0L, 0L);
		}
	}

	public void TeamEnter()
	{
		if (CheckRegister())
		{
			if (UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().IsHaveRegistType(UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("DUNGEON_CANCEL_RANDOM_TIP"), UEGlobal.GetString("DUNGEON_REGISTER"), RejectCallback, (int)mActivity.GetTeamDungeonID());
				return;
			}
			UEC2SDlv.TeamPlatformRegister(mActivity.GetTeamDungeonID(), UETeamPlatformBaseMan.PlatformType.TEAM_INSTANCE);
			DlgPanel.CloseAll();
		}
	}

	private void RejectCallback(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (CheckRegister() && btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SDlv.TeamPlatformRegister(mActivity.GetTeamDungeonID(), UETeamPlatformBaseMan.PlatformType.TEAM_INSTANCE);
			DlgPanel.CloseAll();
		}
	}

	private bool CheckRegister()
	{
		uint num = mActivity.GetSingleDungeonID();
		if (num == 0)
		{
			num = mActivity.GetTeamDungeonID();
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon == null || dungeon.CheckRegister(num, true) != UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK)
		{
			return false;
		}
		return true;
	}

	public void CancelTeamEnter(UIDataDungeon data)
	{
		UETeamDungeonMan teamDungeonMan = UEGlobal.GetTeamDungeonMan();
		if (teamDungeonMan != null)
		{
			teamDungeonMan.DoRegisterCancel((uint)data.mp_id);
		}
	}

	public void OnWipeOutClick()
	{
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			if (hostUser.VipInfo.VipLevel < mActivity.GetWipeOutVipLevel())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("VIP_LEVEL_CAN_NOT"));
			}
			else
			{
				UEC2SCmd.UEGSC2STaskNotify(4, 1382u);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCurUIDataTeam = null;
		mCurUIDataSingle = null;
		if (BgTexture != null)
		{
			BgTexture.mainTexture = null;
		}
		if (mActivity != null)
		{
			UEUITools.ReleaseAsset(mActivity.GetBgSpriteName(), TextureLoaded);
		}
	}

	private void TextureLoaded(string str, object obj)
	{
		if (obj != null && BgTexture != null)
		{
			BgTexture.mainTexture = obj as Texture;
		}
	}
}
