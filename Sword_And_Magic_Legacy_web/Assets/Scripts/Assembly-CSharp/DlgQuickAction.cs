using System;
using UnityEngine;

public class DlgQuickAction : DlgPanel
{
	[Serializable]
	public class ActionObj
	{
		public UEQuickActionMan.ActionType type;

		public GameObject obj;
	}

	public ActionObj[] ActionObjs = new ActionObj[9];

	public DlgButton PutOnBtn;

	public UILabel TitleLabel;

	public UILabel BtnLabel;

	public override void OnInit()
	{
		base.OnInit();
		if (PutOnBtn != null)
		{
			PutOnBtn.SetOnClickCallback(PutOnBtnOnClick);
		}
	}

	public void Init(UEQuickActionBase curAction)
	{
		if (BackButton != null)
		{
			BackButton.Show(UEGlobal.GetHostPlayerLevel() >= 30);
		}
		if (ActionObjs == null)
		{
			return;
		}
		for (int i = 0; i < ActionObjs.Length; i++)
		{
			if (ActionObjs[i] != null && ActionObjs[i].obj != null)
			{
				ActionObjs[i].obj.SetActive(false);
			}
		}
		int num = (int)curAction.type;
		for (int j = 0; j < ActionObjs.Length; j++)
		{
			if (ActionObjs[j] != null && curAction.type == ActionObjs[j].type)
			{
				num = j;
				break;
			}
		}
		if (num < 0 || num >= ActionObjs.Length)
		{
			return;
		}
		ActionObj actionObj = ActionObjs[num];
		if (actionObj != null)
		{
			if (TitleLabel != null)
			{
				TitleLabel.text = UEGlobal.GetString("QUICK_ACTION_TITLE_" + curAction.type);
			}
			if (BtnLabel != null)
			{
				BtnLabel.text = UEGlobal.GetString("QUICK_ACTION_BTN_" + curAction.type);
			}
			if (actionObj.obj != null)
			{
				actionObj.obj.SetActive(true);
				curAction.SetContent(actionObj.obj);
			}
		}
	}

	private void PutOnBtnOnClick()
	{
		if (UEGlobal.GetQuickActionMan() != null)
		{
			UEGlobal.GetQuickActionMan().FinishCurAction(true);
		}
	}

	protected override void BackButtonOnClick()
	{
		if (UEGlobal.GetQuickActionMan() != null)
		{
			UEGlobal.GetQuickActionMan().FinishCurAction(false);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (UEGlobal.GetQuickActionMan() != null)
		{
			UEGlobal.GetQuickActionMan().PauseCounter(false);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (UEGlobal.GetQuickActionMan() != null)
		{
			UEGlobal.GetQuickActionMan().PauseCounter(true);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ActionObjs = null;
	}
}
