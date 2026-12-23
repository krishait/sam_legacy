using UEPlayerDef;
using UnityEngine;

public class DlgChaosMaze : DlgPanel
{
	public UITexture BgTexture;

	public DlgButton register_Btn;

	public DlgButton cancel_Btn;

	public string BgPath = "Interface&Atlas&Textures&Texture_Map&12";

	public DlgGridView award_view;

	private CHAOSMAZE_CONFIG config;

	public override void OnInit()
	{
		base.OnInit();
		InitUIConfig();
	}

	private void InitUIConfig()
	{
		config = UEDataUtil.GetChaosMazeConfig();
		if (register_Btn != null)
		{
			register_Btn.SetOnClickCallback(OnRegisterBtnClickCallBack);
		}
		if (cancel_Btn != null)
		{
			cancel_Btn.SetOnClickCallback(OnCancelBtnClickCallBack);
		}
		if (null != BgTexture)
		{
			UEGlobal.GetUIAsset(BgPath, BgTextureLoaded, true);
		}
		SetBtnState(false);
		if (!(award_view != null))
		{
			return;
		}
		if (config != null && config.Awards != null && config.Awards.Length > 0)
		{
			int num = 0;
			for (int i = 0; i < config.Awards.Length && config.Awards[i] != null && config.Awards[i].tid > 0; i++)
			{
				num++;
			}
			award_view.Init(num, OnCreatePrizeItem, OnSelectPrizeItem);
			award_view.UpdateView();
		}
		else
		{
			award_view.Init(0, null);
			award_view.UpdateView();
		}
	}

	private void BgTextureLoaded(string str, object obj)
	{
		if (obj != null && BgTexture != null)
		{
			BgTexture.mainTexture = obj as Texture;
		}
	}

	private void OnRegisterBtnClickCallBack()
	{
		if (IsCanRegister(true))
		{
			if (UEGlobal.isAnyTeamDungeonRegistered())
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("GENERAL_IN_TEAM_PLAY_SINGGLE_HINT"), string.Empty, CallbackRegister);
			}
			else
			{
				UEC2SCmd.ChaosMazeRegister();
			}
		}
	}

	private void OnCancelBtnClickCallBack()
	{
	}

	private void SetBtnState(bool isCancel)
	{
		if (isCancel)
		{
			if (register_Btn != null)
			{
				register_Btn.Show(false);
			}
			if (cancel_Btn != null)
			{
				cancel_Btn.Show(true);
			}
		}
		else
		{
			if (register_Btn != null)
			{
				register_Btn.Show(true);
			}
			if (cancel_Btn != null)
			{
				cancel_Btn.Show(false);
			}
		}
	}

	private void CallbackRegister(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.ChaosMazeRegister();
		}
	}

	private bool IsCanRegister(bool isShowNotify = false)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		UEHostInteratorMan hostInteratorMan = UEGlobal.GetHostInteratorMan();
		if (hostInteratorMan == null)
		{
			return false;
		}
		if (hostPlayer.Team != null)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_TEAM_REGISTER_FORBID"));
			}
			return false;
		}
		if (UEPlayerUtil.IsHostInInstance())
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_INDUNGEON_REGISTER_FORBID"));
			}
			return false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_INCHAOSMAZE_REGISTER_FORBID"));
			}
			return false;
		}
		if (hostPlayer.Fighting)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_FIGHTING_REGISTER_FORBID"));
			}
			return false;
		}
		if (hostInteratorMan.IsInPVPInteraction())
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_PVP_REGISTER_FORBID"));
			}
			return false;
		}
		if (hostPlayer.IsInParade())
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_PARADE_FORBID"));
			}
			return false;
		}
		if (hostPlayer.BindMode != BIND_MODE.BIND_NONE)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_BIND_MODE_FORBID"));
			}
			return false;
		}
		if (hostPlayer.FSM == null || hostPlayer.FSM.curState == null)
		{
			return false;
		}
		UEHostState uEHostState = hostPlayer.FSM.curState as UEHostState;
		if (uEHostState.idState == STATE_ID.STATE_PATHMOVE)
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_PATH_MOVE_FORBID"));
			}
			return false;
		}
		if (config != null && config.level_min > 0 && config.level_min > UEGlobal.GetHostPlayerLevel())
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("CHAOSMAZE_LEVEL_LIMIT"), config.level_min));
			}
			return false;
		}
		UEActivity activityByType = UEGlobal.GetActivityMan().GetActivityByType(ACTIVITY_TYPE.ACTIVITY_CHAOSMAZE);
		if (activityByType != null && activityByType.GetActivityOpenState(isShowNotify) == ACTIVITY_OPEN_STATE.LOCK)
		{
			return false;
		}
		return true;
	}

	private void OnCreatePrizeItem(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null && config != null && config.Awards != null && index >= 0 && index < config.Awards.Length && config.Awards[index].tid > 0)
		{
			component.SetItem((uint)config.Awards[index].tid);
		}
	}

	private void OnSelectPrizeItem(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			UIUtility.ShowIvtrItemHover(component.IvtrItem);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (BgTexture != null)
		{
			BgTexture.mainTexture = null;
			UEUITools.ReleaseAsset(BgPath, BgTextureLoaded);
		}
	}
}
