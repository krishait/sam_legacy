using System.Collections.Generic;

public class UIStage
{
	public enum UIStageType : uint
	{
		None = 1u,
		Update = 2u,
		Login = 4u,
		Game = 8u,
		Count = 9u
	}

	private static Dictionary<UIStageType, UIStage> msUIStageDic;

	private List<string> mDialogs;

	private List<string> mDlgNames;

	public UIStageType StageType { get; private set; }

	public UIStage(UIStageType stageType, List<string> dialogs)
	{
		StageType = stageType;
		mDialogs = dialogs;
	}

	public UIStage(UIStageType stageType)
	{
		StageType = stageType;
		mDialogs = new List<string>();
	}

	public void AddDialog(string dlg)
	{
		if (mDialogs != null)
		{
			mDialogs.Add(dlg);
		}
	}

	public List<string> GetDialogNames()
	{
		if (mDlgNames == null)
		{
			mDlgNames = new List<string>();
			if (mDialogs != null)
			{
				for (int i = 0; i < mDialogs.Count; i++)
				{
					mDlgNames.Add(mDialogs[i]);
				}
			}
		}
		return mDlgNames;
	}

	public void CloseBut(UIStage uiStage)
	{
		if (mDialogs == null)
		{
			return;
		}
		for (int i = 0; i < mDialogs.Count; i++)
		{
			string dlgName = mDialogs[i];
			if (UIManager.Instance.GetDialog(dlgName) != null && uiStage == null)
			{
				UIManager.Instance.CloseDialog(dlgName, true);
			}
		}
	}

	public static void CloseAllBut(UIStage uiStage)
	{
		if (uiStage == null)
		{
			UIManager.Instance.CloseAllDialog();
		}
		else
		{
			UIManager.Instance.CloseAllDialogBut(uiStage.GetDialogNames());
		}
	}

	public void OpenBut(UIStage uiStage)
	{
		if (mDialogs == null)
		{
			return;
		}
		for (int i = 0; i < mDialogs.Count; i++)
		{
			string dlgName = mDialogs[i];
			if (UIManager.Instance.GetDialog(dlgName) == null || uiStage == null)
			{
				UIManager.Instance.OpenDialog(dlgName);
			}
		}
	}

	public bool Contains(string dialog)
	{
		if (GetDialogNames() != null)
		{
			return GetDialogNames().Contains(dialog);
		}
		return false;
	}

	public static void InitUIStage()
	{
		msUIStageDic = new Dictionary<UIStageType, UIStage>();
		for (UIStageType uIStageType = UIStageType.None; uIStageType < UIStageType.Count; uIStageType++)
		{
			if (uIStageType != UIStageType.None)
			{
				UIStage value = new UIStage(uIStageType);
				msUIStageDic.Add(uIStageType, value);
			}
		}
	}

	public static UIStage GetUIStage(UIStageType stage)
	{
		if (msUIStageDic == null)
		{
			return null;
		}
		UIStage value;
		msUIStageDic.TryGetValue(stage, out value);
		return value;
	}

	public static void Register(UIStageType stageType, string dlgName)
	{
		for (UIStageType uIStageType = UIStageType.None; uIStageType < UIStageType.Count; uIStageType++)
		{
			if (uIStageType != UIStageType.None && (stageType & uIStageType) != 0)
			{
				RegisterSingle(uIStageType, dlgName);
			}
		}
	}

	private static void RegisterSingle(UIStageType stageType, string dlgName)
	{
		UIStage value;
		if (msUIStageDic != null && msUIStageDic.TryGetValue(stageType, out value))
		{
			value.AddDialog(dlgName);
		}
	}
}
