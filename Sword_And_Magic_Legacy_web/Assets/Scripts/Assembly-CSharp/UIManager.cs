using System;
using System.Collections.Generic;
using UEEngine;
using UEPlatform;
using UnityEngine;

public class UIManager
{
	public enum UIGestureType
	{
		Click = 0,
		JoystickMove = 1,
		CameraRotaion = 2,
		PressDown = 3,
		PressUp = 4,
		LongPress = 5,
		KeepPressTick = 6,
		Count = 7
	}

	public delegate void UIGestureAction(UIGestureType type, GameObject go);

	private static UIManager msInstance;

	private UIStage.UIStageType mCurrentStage;

	private UIStage.UIStageType mNewStage;

	private UIEffectManager mUIEffectManager;

	private Dictionary<string, DlgPanel> mDialogs;

	private Dictionary<string, DlgPanel> mClosedDialogs;

	private UIRejectMan mRejectMan;

	private UIEventStorage mStorage;

	private UISoundMan mSoundMan;

	private DlgLocalizeMan mLocalizeMan;

	public UIGestureAction UIGesture;

	public static UIManager Instance
	{
		get
		{
			if (msInstance == null)
			{
				msInstance = new UIManager();
			}
			return msInstance;
		}
	}

	private UIManager()
	{
		mDialogs = new Dictionary<string, DlgPanel>();
		mClosedDialogs = new Dictionary<string, DlgPanel>();
		mUIEffectManager = new UIEffectManager();
		mCurrentStage = UIStage.UIStageType.None;
		mRejectMan = new UIRejectMan(this);
		mStorage = new UIEventStorage();
		mSoundMan = new UISoundMan();
		mLocalizeMan = new DlgLocalizeMan();
	}

	public static void ReleaseInstance()
	{
		if (msInstance != null)
		{
			msInstance.Release();
			msInstance = null;
		}
	}

	private void Release()
	{
		if (mDialogs != null)
		{
			Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != null)
				{
					enumerator.Current.Value.Destroy();
				}
			}
		}
		if (mClosedDialogs != null)
		{
			Dictionary<string, DlgPanel>.Enumerator enumerator2 = mClosedDialogs.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				if (enumerator2.Current.Value != null)
				{
					enumerator2.Current.Value.Destroy();
				}
			}
		}
		if (mUIEffectManager != null)
		{
			mUIEffectManager.Release();
		}
	}

	public bool Init()
	{
		if (mRejectMan != null)
		{
			UIRejectConf config = UEXmlConfigMan.GetInstance().GetConfig<UIRejectConf>(UEXmlConfigMan.ConfigType.UIRejectConf);
			if (config == null)
			{
				UELogMan.LogError("rejectConf == null");
				return false;
			}
			mRejectMan.InitData(config);
		}
		if (mLocalizeMan != null)
		{
			mLocalizeMan.Init();
		}
		UEPlatformUtil.SetOnDeviceOrientationChangedCallback(OnDeviceOrientationChanged);
		return true;
	}

	public static void Register<T>(UIStage.UIStageType stageType) where T : DlgPanel
	{
		Type typeFromHandle = typeof(T);
		string name = typeFromHandle.Name;
		DlgPanelMapping.Register<T>(name);
		UIStage.Register(stageType, name);
	}

	public void ChangeStage(UIStage.UIStageType nextStage)
	{
		mNewStage = nextStage;
	}

	public void Tick()
	{
		if (mCurrentStage != mNewStage)
		{
			UIStage uIStage = UIStage.GetUIStage(mNewStage);
			UIStage.CloseAllBut(uIStage);
			mCurrentStage = mNewStage;
		}
	}

	public void CloseDialog<T>() where T : DlgPanel
	{
		string nameByType = DlgPanelMapping.GetNameByType<T>();
		CloseDialog(nameByType);
	}

	public void CloseDialog(string dlgName, bool closeImmediately = false)
	{
		DlgPanel dialog = GetDialog(dlgName);
		if (dialog != null)
		{
			if (closeImmediately)
			{
				dialog.CloseImmediately();
			}
			else
			{
				dialog.Close();
			}
		}
	}

	public T OpenDialog<T>(bool allowMulti = false) where T : DlgPanel
	{
		string nameByType = DlgPanelMapping.GetNameByType<T>();
		return OpenDialog(nameByType, allowMulti) as T;
	}

	public void ShowDialog<T>() where T : DlgPanel
	{
		T dialog = GetDialog<T>();
		if (dialog != null)
		{
			dialog.Show();
		}
	}

	public void HideDialog<T>() where T : DlgPanel
	{
		T dialog = GetDialog<T>();
		if (dialog != null)
		{
			dialog.Hide();
		}
	}

	public void HideDialog(string dlgName)
	{
		DlgPanel dialog = GetDialog(dlgName);
		if (dialog != null)
		{
			dialog.Hide();
		}
	}

	public DlgPanel OpenDialog(string dlgName, bool allowMulti = false)
	{
		if (string.IsNullOrEmpty(dlgName) || string.IsNullOrEmpty(dlgName.Trim()))
		{
			UELogMan.LogError("OpenDialog Error, dlgName.Trim() is null or empty !");
			return null;
		}
		if (mNewStage != UIStage.UIStageType.None)
		{
			UIStage uIStage = UIStage.GetUIStage(mNewStage);
			if (uIStage != null && !uIStage.Contains(dlgName))
			{
				return null;
			}
		}
		DlgPanel dlgPanel = GetDialog(dlgName);
		bool flag = dlgPanel == null || dlgPanel.IsClosed();
		bool flag2 = false;
		if (flag)
		{
			dlgPanel = GetClosedDialog(dlgName);
			flag2 = dlgPanel != null;
			if (dlgPanel != null)
			{
				flag = false;
			}
		}
		if (flag)
		{
			dlgPanel = DlgPanel.CreateInstance(dlgName);
			AddDialogData(dlgName, dlgPanel);
			if (dlgPanel != null && dlgPanel.Show())
			{
				UEHelpHintMan helpHintMan = UEGlobal.GetHelpHintMan();
				if (helpHintMan != null)
				{
					helpHintMan.OnHelpEvent(10, -1, -1, dlgName);
				}
			}
		}
		else if (allowMulti)
		{
			dlgPanel = DlgPanel.CreateInstance(dlgName);
			dlgPanel.Show();
		}
		else
		{
			if (flag2)
			{
				DlgRoot.Instance.SetDlgDestory(dlgPanel, false);
				dlgPanel.Create();
				AddDialogData(dlgName, dlgPanel);
			}
			if (!dlgPanel.IsShow())
			{
				dlgPanel.Show();
			}
		}
		return dlgPanel;
	}

	public T GetDialog<T>() where T : DlgChild
	{
		T val = (T)null;
		if (typeof(T).IsSubclassOf(typeof(DlgPanel)))
		{
			string nameByType = DlgPanelMapping.GetNameByType<T>();
			if (nameByType != null)
			{
				T val2 = GetDialog(nameByType) as T;
				if (val2 != null && !val2.IsClosed())
				{
					val = val2;
				}
			}
		}
		else
		{
			Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != null)
				{
					val = enumerator.Current.Value.GetDialog<T>();
					if (val != null)
					{
						break;
					}
				}
			}
		}
		return val;
	}

	public void RemoveDialogData(string dlgName, DlgPanel dlgPanel)
	{
		if (!(dlgPanel != null))
		{
			return;
		}
		if (mDialogs != null && mDialogs.ContainsKey(dlgName))
		{
			mDialogs.Remove(dlgName);
		}
		if (!dlgPanel.IsRealClose && mClosedDialogs != null)
		{
			if (mClosedDialogs.ContainsKey(dlgName))
			{
				mClosedDialogs.Remove(dlgName);
			}
			mClosedDialogs.Add(dlgName, dlgPanel);
		}
	}

	public DlgPanel GetDialog(string dlgName)
	{
		DlgPanel value = null;
		if (!string.IsNullOrEmpty(dlgName))
		{
			mDialogs.TryGetValue(dlgName, out value);
		}
		return value;
	}

	private void AddDialogData(string dlgName, DlgPanel dlgPanel)
	{
		if (mDialogs != null)
		{
			if (mDialogs.ContainsKey(dlgName))
			{
				mDialogs.Remove(dlgName);
			}
			mDialogs.Add(dlgName, dlgPanel);
		}
		if (mClosedDialogs != null && mClosedDialogs.ContainsKey(dlgName))
		{
			mClosedDialogs.Remove(dlgName);
		}
	}

	public DlgPanel GetClosedDialog(string dlgName)
	{
		DlgPanel value = null;
		if (!string.IsNullOrEmpty(dlgName))
		{
			mClosedDialogs.TryGetValue(dlgName, out value);
		}
		return value;
	}

	public string[] GetAllExistDialogNames(bool includeClosed)
	{
		if (includeClosed)
		{
			if (mDialogs != null && mDialogs.Keys != null && mClosedDialogs != null && mClosedDialogs.Keys != null)
			{
				string[] array = new string[mDialogs.Keys.Count + mClosedDialogs.Keys.Count];
				mDialogs.Keys.CopyTo(array, 0);
				mClosedDialogs.Keys.CopyTo(array, mDialogs.Keys.Count);
				return array;
			}
		}
		else if (mDialogs != null && mDialogs.Keys != null)
		{
			string[] array2 = new string[mDialogs.Keys.Count];
			mDialogs.Keys.CopyTo(array2, 0);
			return array2;
		}
		return null;
	}

	public List<DlgPanel> GetAllShownPanels()
	{
		List<DlgPanel> list = new List<DlgPanel>();
		string[] allExistDialogNames = GetAllExistDialogNames(false);
		if (allExistDialogNames != null)
		{
			foreach (string dlgName in allExistDialogNames)
			{
				DlgPanel dialog = GetDialog(dlgName);
				if (dialog != null && dialog.IsShow())
				{
					list.Add(dialog);
				}
			}
		}
		return list;
	}

	public void CloseAllDialogBut(List<string> butDialogs)
	{
		string[] allExistDialogNames = GetAllExistDialogNames(true);
		if (allExistDialogNames == null)
		{
			return;
		}
		foreach (string text in allExistDialogNames)
		{
			if (butDialogs == null || !butDialogs.Contains(text))
			{
				CloseDialog(text, true);
			}
		}
	}

	public void CloseAllDialog()
	{
		string[] allExistDialogNames = GetAllExistDialogNames(true);
		if (allExistDialogNames != null)
		{
			foreach (string dlgName in allExistDialogNames)
			{
				CloseDialog(dlgName, true);
			}
		}
	}

	public void AddEffect(string name, Transform parent, DelegateAddEffect callback = null, object param = null, int depth = -1)
	{
		if (string.IsNullOrEmpty(name) || parent == null)
		{
			if (callback != null)
			{
				callback(null);
			}
		}
		else if (mUIEffectManager != null)
		{
			mUIEffectManager.AddEffect(name, parent, callback, param, depth);
		}
	}

	public void ReleaseEffect(string name)
	{
		if (mUIEffectManager != null)
		{
			mUIEffectManager.OnEffectDestory(name);
		}
	}

	public bool ContainsLayerBut(DlgCamLayer layer, DlgPanel dlgBut = null)
	{
		Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DlgPanel value = enumerator.Current.Value;
			if (!(value != null) || value.IsClosed() || !value.IsShow())
			{
				continue;
			}
			DlgChild dialogByLayer = value.GetDialogByLayer(layer);
			if (dialogByLayer != null)
			{
				if (dlgBut == null)
				{
					return true;
				}
				if (value != dlgBut)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool Exist3DDialog(DlgPanel butPanel = null)
	{
		bool flag = Instance.ContainsLayerBut(DlgCamLayer.UI_3D, butPanel);
		if (!flag)
		{
			flag = Instance.ContainsLayerBut(DlgCamLayer.UI_3D_Top, butPanel);
		}
		return flag;
	}

	public bool ExistTopDialog(DlgPanel butPanel = null)
	{
		bool flag = Instance.ContainsLayerBut(DlgCamLayer.UI_2D_Top, butPanel);
		if (!flag)
		{
			flag = Instance.ContainsLayerBut(DlgCamLayer.UI_3D_Top, butPanel);
		}
		return flag;
	}

	public void ResetAllLayer()
	{
		Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DlgPanel value = enumerator.Current.Value;
			if (value != null)
			{
				value.ResetLayer();
			}
		}
	}

	public List<DlgPanel> GetHigherShowPanelsByDepth(UIDepthType depth)
	{
		List<DlgPanel> list = new List<DlgPanel>();
		Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DlgPanel value = enumerator.Current.Value;
			if (value != null && value.PanelDepth >= depth && !value.IsClosed() && value.IsShow())
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<DlgPanel> GetShowPanelsByDepth(UIDepthType depth)
	{
		List<DlgPanel> list = new List<DlgPanel>();
		Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DlgPanel value = enumerator.Current.Value;
			if (value != null && value.PanelDepth == depth && !value.IsClosed() && value.IsShow())
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void FocusPanel(DlgPanel panel)
	{
		if (panel.IgnoreFucus)
		{
			return;
		}
		int num = -1;
		DlgPanel dlgPanel = null;
		if (mDialogs != null)
		{
			Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
			DlgPanel dlgPanel2 = null;
			while (enumerator.MoveNext())
			{
				dlgPanel2 = enumerator.Current.Value;
				if (dlgPanel2 != null && !dlgPanel2.IsClosed() && dlgPanel2.IsShow() && dlgPanel2.Panel != null && !dlgPanel2.IgnoreFucus && dlgPanel2.Panel.depth > num)
				{
					num = dlgPanel2.Panel.depth;
					dlgPanel = dlgPanel2;
				}
			}
			enumerator = mDialogs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dlgPanel2 = enumerator.Current.Value;
				if (dlgPanel2 != null && dlgPanel2 != dlgPanel && !dlgPanel2.IgnoreFucus && dlgPanel2.IsOnFocus)
				{
					dlgPanel2.Focus(false);
				}
			}
		}
		if (dlgPanel != null)
		{
			dlgPanel.Focus(true);
		}
	}

	public bool ExistDlgBackground()
	{
		string[] allExistDialogNames = GetAllExistDialogNames(false);
		for (int i = 0; i < allExistDialogNames.Length; i++)
		{
			DlgPanel dialog = Instance.GetDialog(allExistDialogNames[i]);
			if (dialog != null && dialog.IsShow() && dialog._withBackground)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanShow(DlgChild dlgBase, bool isRecover)
	{
		if (dlgBase == null)
		{
			return false;
		}
		if (dlgBase.ParentPanel == null)
		{
			UELogMan.LogError("CanShow Error, dlgBase.ParentPanel == null, dlgBase == " + dlgBase.ObjName);
			return false;
		}
		if (!dlgBase.IsPanel() && !dlgBase.ParentPanel.IsShow())
		{
			return true;
		}
		UIRejectMan.UIRejectInfo rejectInfo;
		if (mRejectMan != null && !mRejectMan.CanShow(isRecover, dlgBase, out rejectInfo))
		{
			mRejectMan.AddRejectInfo(rejectInfo);
			return false;
		}
		return true;
	}

	public void RecoverReject(DlgChild dlgBase)
	{
		if (mRejectMan != null)
		{
			mRejectMan.Recover(dlgBase);
		}
	}

	public void Reject(DlgChild dlgBase)
	{
		if (mRejectMan != null)
		{
			mRejectMan.Reject(dlgBase);
		}
	}

	public DlgButton GetLastHitButton()
	{
		if (mStorage != null)
		{
			return mStorage.LastHitButton;
		}
		return null;
	}

	public void SetLastHitButton(DlgButton btn)
	{
		if (mStorage != null)
		{
			mStorage.LastHitButton = btn;
		}
	}

	public void SendButtonEvent(UIGestureType type, DlgButton btn)
	{
		Instance.SetLastHitButton(btn);
		if (btn != null)
		{
			SendGestureEvent(type, btn.gameObject);
		}
	}

	public void SendGestureEvent(UIGestureType type, GameObject go)
	{
		if (UIGesture != null)
		{
			UIGesture(type, go);
		}
	}

	public void PlaySound(string soundPath)
	{
		if (mSoundMan != null)
		{
			mSoundMan.PlaySound(soundPath);
		}
	}

	public DlgLocalizeMan GetLocalizeMan()
	{
		return mLocalizeMan;
	}

	public bool IsPhone()
	{
		return UIAdapter.IsPhone();
	}

	private void OnDeviceOrientationChanged()
	{
		Dictionary<string, DlgPanel>.Enumerator enumerator = mDialogs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DlgPanel value = enumerator.Current.Value;
			if (value != null && value.IsShow())
			{
				value.SetRefresh(true);
			}
		}
	}
}
