using System.Collections.Generic;
using UnityEngine;

public class DlgActivityBattle : DlgPanel
{
	public UILabel NameLabel;

	public UITexture BgTexture;

	public UILabel ActivityDes;

	public UILabel ActivityDes1;

	public UILabel StateName;

	public UILabel StateNum;

	public UIProgressBar StateBar;

	public DlgButton RegisterBtn;

	public DlgButton CancelBtn;

	public DlgScrollView TaskScrollView;

	public DlgGridView PrizeGridView;

	public const int PRIZE_COUNT = 5;

	private UEActivity mActivity;

	public const int WIPE_OUT_TASK_ID = 1382;

	public override void OnInit()
	{
		base.OnInit();
		if (RegisterBtn != null)
		{
			RegisterBtn.SetOnClickCallback(RegisterOnClickHandler);
		}
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelOnClickHandler);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		LocalizeHeaders();
	}

	private void LocalizeHeaders()
	{
		DlgLocalizeMan localizeMan = UIManager.Instance.GetLocalizeMan();
		string descTitle = (localizeMan != null) ? localizeMan.GetString("DLG_ACTIVITYBATTLE_TITLE2") : "";
		if (string.IsNullOrEmpty(descTitle) || descTitle == "DLG_ACTIVITYBATTLE_TITLE2")
		{
			descTitle = (localizeMan != null) ? localizeMan.GetString("DLG_PLAYERPROP_DESC") : "";
			if (string.IsNullOrEmpty(descTitle) || descTitle == "DLG_PLAYERPROP_DESC")
			{
				descTitle = "Описание";
			}
		}

		string rulesTitle = (localizeMan != null) ? localizeMan.GetString("DLG_ACTIVITYBATTLE_TITLE3") : "";
		if (string.IsNullOrEmpty(rulesTitle) || rulesTitle == "DLG_ACTIVITYBATTLE_TITLE3")
		{
			rulesTitle = (localizeMan != null) ? localizeMan.GetString("Dlg_Arena3V3Help_Title2") : "";
			if (string.IsNullOrEmpty(rulesTitle) || rulesTitle == "Dlg_Arena3V3Help_Title2")
			{
				rulesTitle = "Правила";
			}
		}

		string prizeTitle = (localizeMan != null) ? localizeMan.GetString("DLG_ACTIVITYBATTLE_PRIZE") : "";
		if (string.IsNullOrEmpty(prizeTitle) || prizeTitle == "DLG_ACTIVITYBATTLE_PRIZE")
		{
			prizeTitle = (localizeMan != null) ? localizeMan.GetString("DLG_ACTIVITYINFO_TITLE3") : "";
			if (string.IsNullOrEmpty(prizeTitle) || prizeTitle == "DLG_ACTIVITYINFO_TITLE3")
			{
				prizeTitle = "Возможная награда";
			}
		}

		Transform contentTr = transform.Find("Anchor_Center/DlgContent");
		if (contentTr != null)
		{
			Transform t2 = contentTr.Find("ActivityDesc/Label1/Title");
			if (t2 != null)
			{
				UILabel lbl = t2.GetComponent<UILabel>();
				if (lbl != null)
				{
					lbl.text = "[b]" + descTitle;
				}
			}
			Transform t3 = contentTr.Find("ActivityDesc/Label2/Title");
			if (t3 != null)
			{
				UILabel lbl2 = t3.GetComponent<UILabel>();
				if (lbl2 != null)
				{
					lbl2.text = "[b]" + rulesTitle;
				}
			}
			Transform tp = contentTr.Find("Prize/StaticLable/Title");
			if (tp != null)
			{
				UILabel lbl3 = tp.GetComponent<UILabel>();
				if (lbl3 != null)
				{
					lbl3.text = "[b]" + prizeTitle;
				}
			}
		}

		string regText = (localizeMan != null) ? localizeMan.GetString("DLG_ACTIVITYBATTLE_REGISTER") : "";
		if (string.IsNullOrEmpty(regText) || regText == "DLG_ACTIVITYBATTLE_REGISTER")
		{
			regText = "Регистрация";
		}

		string cancelText = (localizeMan != null) ? localizeMan.GetString("DLG_ACTIVITYBATTLE_CANCEL") : "";
		if (string.IsNullOrEmpty(cancelText) || cancelText == "DLG_ACTIVITYBATTLE_CANCEL")
		{
			cancelText = "Отмена";
		}

		if (RegisterBtn != null)
		{
			UILabel regLbl = RegisterBtn.GetComponentInChildren<UILabel>();
			if (regLbl != null)
			{
				regLbl.text = regText.StartsWith("[b]") ? regText : ("[b]" + regText);
			}
		}

		if (CancelBtn != null)
		{
			UILabel cancelLbl = CancelBtn.GetComponentInChildren<UILabel>();
			if (cancelLbl != null)
			{
				cancelLbl.text = cancelText.StartsWith("[b]") ? cancelText : ("[b]" + cancelText);
			}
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

	public void SetCurTaskData(UEActivity data)
	{
		mActivity = data;
		RefreshActivity();
	}

	public void RefreshActivity()
	{
		List<uint> relateChildTasks = (mActivity != null) ? mActivity.GetRelateChildTasks() : null;
		int taskCount = (relateChildTasks != null) ? relateChildTasks.Count : 0;
		if (TaskScrollView != null)
		{
			if (taskCount > 0)
			{
				TaskScrollView.gameObject.SetActive(true);
				TaskScrollView.Init(taskCount, OnCreateTaskCell);
				TaskScrollView.UpdateView();
			}
			else
			{
				TaskScrollView.gameObject.SetActive(false);
			}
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
			string actName = mActivity.GetActivityName();
			if (string.IsNullOrEmpty(actName) || actName == "10838")
			{
				actName = UEGlobal.GetString("10838");
				if (string.IsNullOrEmpty(actName) || actName == "10838")
				{
					actName = "Лес хаоса";
				}
			}
			NameLabel.text = actName;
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
		uint nowUseID = (mActivity != null) ? mActivity.GetNowUseID(0) : 0u;
		Transform progTr = transform.Find("Anchor_Center/DlgContent/Panel/ActivityProgress");
		if (progTr != null)
		{
			progTr.gameObject.SetActive(nowUseID != 0u);
		}
		if (nowUseID != 0u)
		{
			if (StateBar != null)
			{
				StateBar.value = hostTaskMan.GetTaskCompleteValue(nowUseID);
			}
			if (StateNum != null)
			{
				StateNum.text = hostTaskMan.GetTaskCompleteDes(nowUseID);
			}
			if (StateName != null)
			{
				DlgLocalizeMan locMan = UIManager.Instance.GetLocalizeMan();
				string statusText = (locMan != null) ? locMan.GetString("DLG_ACTIVITYINFO_TXT1") : "Статус";
				StateName.text = "[b]" + statusText;
			}
		}
		LocalizeHeaders();
		RefreshRegisterState();
	}

	public void RefreshRegisterState()
	{
		if (mActivity == null)
		{
			return;
		}
		UETeamPlatformBaseMan man = GetMan();
		if (man != null)
		{
			UETeamPlatformBaseMan.TeamPlatform_STATE registerState = man.GetRegisterState(mActivity.GetTeamDungeonID());
			if (RegisterBtn != null)
			{
				RegisterBtn.Show(registerState == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
			}
			if (CancelBtn != null)
			{
				CancelBtn.Show(registerState != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister);
			}
		}
	}

	private void RegisterOnClickHandler()
	{
		if (mActivity != null)
		{
			UETeamPlatformBaseMan man = GetMan();
			if (man != null)
			{
				man.DoRegister(mActivity.GetTeamDungeonID());
			}
		}
	}

	private void CancelOnClickHandler()
	{
		if (mActivity != null)
		{
			UETeamPlatformBaseMan man = GetMan();
			if (man != null)
			{
				man.DoRegisterCancel(mActivity.GetTeamDungeonID());
			}
		}
	}

	private UETeamPlatformBaseMan GetMan()
	{
		if (mActivity == null)
		{
			return null;
		}
		switch (mActivity.GetOpenType())
		{
		case ACTIVITY_TYPE.ACTIVITY_BATTLE:
			return UEGlobal.GetBattleMan();
		case ACTIVITY_TYPE.ACTIVITY_CHAOS_BATTLE:
			return UEGlobal.GetChaorsWarMan();
		default:
			return null;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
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
