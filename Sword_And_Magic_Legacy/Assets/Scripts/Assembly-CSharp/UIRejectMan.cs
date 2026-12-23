using System.Collections.Generic;
using UEEngine;

public class UIRejectMan
{
	public class UIRejectInfo
	{
		public string rejectedDlgName;

		public bool needRecover;

		public DlgChild rejectedDlg;

		public DlgChild fromDlg;

		public bool toDelete;

		public override bool Equals(object obj)
		{
			UIRejectInfo uIRejectInfo = obj as UIRejectInfo;
			if (uIRejectInfo == null)
			{
				return false;
			}
			if (rejectedDlgName != uIRejectInfo.rejectedDlgName)
			{
				return false;
			}
			return true;
		}

		public override int GetHashCode()
		{
			if (!string.IsNullOrEmpty(rejectedDlgName))
			{
				return rejectedDlgName.Length;
			}
			return 1;
		}
	}

	private class ParseDlgResult
	{
		public string dlgName;

		public bool isPanel;

		public string panelName;

		public string baseDlgName;
	}

	private static bool msDebug = true;

	private const char DLG_SEPARATOR = '/';

	private List<UIRejectInfo> mToRecoverDlgs;

	private UIManager mManager;

	private UIRejectConf mRejectConf;

	public UIRejectMan(UIManager manager)
	{
		mManager = manager;
		mToRecoverDlgs = new List<UIRejectInfo>();
	}

	public void InitData(UIRejectConf rejectConf)
	{
		mRejectConf = rejectConf;
		msDebug = mRejectConf.ShowDebug;
	}

	public bool CanShow(bool isRecover, DlgChild dlgBase, out UIRejectInfo rejectInfo)
	{
		rejectInfo = null;
		if (mRejectConf == null)
		{
			return true;
		}
		if (dlgBase == null)
		{
			return false;
		}
		if (dlgBase is DlgExtraSetting)
		{
			// Code-built settings tab: always allowed inside the settings dialog
			return true;
		}
		string rejectDlgName = GetRejectDlgName(dlgBase);
		if (string.IsNullOrEmpty(rejectDlgName))
		{
			return true;
		}
		List<string> value;
		if (!isRecover && dlgBase.ParentPanel != null && dlgBase.ParentPanel.IsPanel() && mRejectConf.ExceptRejectDic.TryGetValue(dlgBase.ParentPanel.ObjName, out value))
		{
			UIRejectInfo uIRejectInfo = RemoveFromToRecoverDlgs(rejectDlgName);
			if (uIRejectInfo != null && uIRejectInfo.fromDlg != null && msDebug)
			{
				UELogMan.LogError(string.Format(mRejectConf.DebugRemoveRecoverMsg, uIRejectInfo.rejectedDlgName, uIRejectInfo.fromDlg.ObjName));
			}
			rejectInfo = null;
			return true;
		}
		bool flag = false;
		List<DlgPanel> allShownPanels = mManager.GetAllShownPanels();
		for (int i = 0; i < allShownPanels.Count; i++)
		{
			DlgPanel dlgPanel = allShownPanels[i];
			string rejectDlgName2 = GetRejectDlgName(dlgPanel);
			List<string> value2;
			if (string.IsNullOrEmpty(rejectDlgName2) || rejectDlgName2.Equals(rejectDlgName) || dlgBase.ParentPanel == dlgPanel || !mRejectConf.ExceptRejectDic.TryGetValue(rejectDlgName2, out value2))
			{
				continue;
			}
			for (int j = 0; j < value2.Count; j++)
			{
				if (dlgBase.IsPanel())
				{
					if (value2[j].Equals(dlgBase.ObjName))
					{
						rejectInfo = null;
						return true;
					}
				}
				else if (dlgBase.ParentPanel != null && value2[j].Equals(dlgBase.ParentPanel.ObjName))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
			rejectInfo = GetExceptRejectInfo(dlgPanel, dlgBase);
			return false;
		}
		List<string> value3;
		if (mRejectConf.RejectReverseDic.TryGetValue(rejectDlgName, out value3) && value3 != null)
		{
			for (int k = 0; k < value3.Count; k++)
			{
				if (IsShow(value3[k]))
				{
					rejectInfo = GetRejectInfo(value3[k], dlgBase);
					return false;
				}
			}
		}
		return true;
	}

	private UIRejectInfo RemoveFromToRecoverDlgs(string dlgName)
	{
		UIRejectInfo result = null;
		List<UIRejectInfo> list = new List<UIRejectInfo>();
		for (int i = 0; i < mToRecoverDlgs.Count; i++)
		{
			if (mToRecoverDlgs[i].rejectedDlgName == dlgName)
			{
				list.Add(mToRecoverDlgs[i]);
			}
		}
		if (list != null && list.Count > 0)
		{
			if (list.Count > 1)
			{
				UELogMan.LogError("Find two same rejectInfo, dlgName == " + dlgName);
			}
			for (int j = 0; j < list.Count; j++)
			{
				mToRecoverDlgs.Remove(list[j]);
			}
			result = list[0];
		}
		return result;
	}

	private UIRejectInfo GetRejectInfo(string mainDlgName, DlgChild rejectedDlg)
	{
		List<UIRejectInfo> value;
		if (mRejectConf.RejectDic.TryGetValue(mainDlgName, out value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].rejectedDlgName.Contains(rejectedDlg.ObjName))
				{
					value[i].rejectedDlg = rejectedDlg;
					value[i].fromDlg = GetShowDlg(mainDlgName);
					return value[i];
				}
			}
		}
		return null;
	}

	private bool CanRecover(DlgChild fromDlg, ref UIRejectInfo rejectInfo)
	{
		if (mRejectConf == null || fromDlg == null || rejectInfo == null)
		{
			return true;
		}
		if (rejectInfo.rejectedDlg == null || rejectInfo.rejectedDlg.IsClosed())
		{
			if (msDebug)
			{
				UELogMan.LogError(string.Format(mRejectConf.DebugMsgForceRecover, fromDlg.ObjName, rejectInfo.rejectedDlgName));
			}
			return true;
		}
		if (fromDlg == rejectInfo.rejectedDlg)
		{
			return false;
		}
		UIRejectInfo rejectInfo2;
		if (CanShow(true, rejectInfo.rejectedDlg, out rejectInfo2))
		{
			if (msDebug)
			{
				UELogMan.LogError(string.Format(mRejectConf.DebugMsgSucceedToRecover, fromDlg.ObjName, rejectInfo.rejectedDlgName));
			}
			return true;
		}
		rejectInfo.fromDlg = rejectInfo2.fromDlg;
		if (rejectInfo.rejectedDlg.ParentPanel != null && mRejectConf.MustRecoverDlgs.Contains(rejectInfo.rejectedDlg.ParentPanel.ObjName))
		{
			rejectInfo.needRecover = true;
		}
		else
		{
			rejectInfo.needRecover = rejectInfo2.needRecover;
		}
		if (msDebug)
		{
			UELogMan.LogError(string.Format(mRejectConf.DebugMsgCannotRecover, fromDlg.ObjName, rejectInfo.rejectedDlgName, rejectInfo2.fromDlg.ObjName, rejectInfo.needRecover));
		}
		return false;
	}

	private string GetRejectDlgName(DlgChild dlgBase)
	{
		string result = null;
		if (dlgBase != null)
		{
			if (dlgBase.IsPanel())
			{
				result = dlgBase.ObjName;
			}
			else if (dlgBase.ParentPanel != null)
			{
				result = dlgBase.ParentPanel.ObjName + '/' + dlgBase.ObjName;
			}
		}
		return result;
	}

	public void Reject(DlgChild dlgBase)
	{
		if (mRejectConf == null || dlgBase == null)
		{
			return;
		}
		string rejectDlgName = GetRejectDlgName(dlgBase);
		if (string.IsNullOrEmpty(rejectDlgName))
		{
			return;
		}
		if (msDebug)
		{
			UELogMan.LogWarning(string.Format(mRejectConf.DebugRejectBeginMsg, rejectDlgName));
		}
		List<string> value;
		if (mRejectConf.ExceptRejectDic.TryGetValue(rejectDlgName, out value))
		{
			List<DlgPanel> list = new List<DlgPanel>();
			Dictionary<DlgPanel, List<DlgChild>> dictionary = new Dictionary<DlgPanel, List<DlgChild>>();
			List<DlgPanel> allShownPanels = mManager.GetAllShownPanels();
			for (int i = 0; i < allShownPanels.Count; i++)
			{
				DlgPanel dlgPanel = allShownPanels[i];
				if (dlgPanel == dlgBase || value.Contains(dlgPanel.ObjName))
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < value.Count; j++)
				{
					ParseDlgResult parseDlgResult = ParseDlgName(value[j]);
					if (parseDlgResult != null && !parseDlgResult.isPanel && parseDlgResult.panelName == dlgPanel.ObjName)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(dlgPanel);
					continue;
				}
				for (int k = 0; k < value.Count; k++)
				{
					ParseDlgResult parseDlgResult2 = ParseDlgName(value[k]);
					if (parseDlgResult2 == null || parseDlgResult2.isPanel || !(parseDlgResult2.panelName == dlgPanel.ObjName))
					{
						continue;
					}
					DlgChild showDlg = GetShowDlg(value[k]);
					if (!(showDlg == null))
					{
						List<DlgChild> value2;
						if (!dictionary.TryGetValue(showDlg.ParentPanel, out value2))
						{
							value2 = new List<DlgChild>();
							dictionary.Add(showDlg.ParentPanel, value2);
						}
						if (value2 != null)
						{
							value2.Add(showDlg);
						}
					}
				}
			}
			for (int l = 0; l < list.Count; l++)
			{
				DlgPanel dlgPanel2 = list[l];
				if (dlgPanel2 != null && !dictionary.ContainsKey(dlgPanel2))
				{
					UIRejectInfo exceptRejectInfo = GetExceptRejectInfo(dlgBase, list[l]);
					if (exceptRejectInfo != null)
					{
						exceptRejectInfo.fromDlg = dlgBase;
						AddRejectInfo(exceptRejectInfo);
					}
					dlgPanel2.Hide();
				}
			}
			Dictionary<DlgPanel, List<DlgChild>>.Enumerator enumerator = dictionary.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!(enumerator.Current.Key != null))
				{
					continue;
				}
				List<DlgChild> shownDialogs = enumerator.Current.Key.GetShownDialogs();
				if (shownDialogs == null)
				{
					continue;
				}
				for (int m = 0; m < shownDialogs.Count; m++)
				{
					DlgChild dlgChild = shownDialogs[m];
					if (dlgChild != null && !enumerator.Current.Value.Contains(dlgChild))
					{
						UIRejectInfo exceptRejectInfo2 = GetExceptRejectInfo(dlgBase, dlgChild);
						if (exceptRejectInfo2 != null)
						{
							exceptRejectInfo2.fromDlg = dlgBase;
							AddRejectInfo(exceptRejectInfo2);
						}
						dlgChild.Hide();
					}
				}
			}
		}
		List<UIRejectInfo> value3;
		if (mRejectConf.RejectDic == null || !mRejectConf.RejectDic.TryGetValue(rejectDlgName, out value3))
		{
			return;
		}
		for (int n = 0; n < value3.Count; n++)
		{
			if (value3[n] != null)
			{
				DlgChild showDlg2 = GetShowDlg(value3[n].rejectedDlgName);
				if (showDlg2 != null)
				{
					showDlg2.Hide();
					value3[n].rejectedDlg = showDlg2;
					value3[n].fromDlg = dlgBase;
					AddRejectInfo(value3[n]);
				}
			}
		}
	}

	private UIRejectInfo GetExceptRejectInfo(DlgChild fromDlg, DlgChild rejectedDlg)
	{
		if (fromDlg == null || rejectedDlg == null)
		{
			return null;
		}
		UIRejectInfo uIRejectInfo = new UIRejectInfo();
		uIRejectInfo.rejectedDlgName = GetRejectDlgName(rejectedDlg);
		uIRejectInfo.rejectedDlg = rejectedDlg;
		uIRejectInfo.fromDlg = fromDlg;
		uIRejectInfo.needRecover = true;
		bool value;
		if (mRejectConf.ExceptRecoverDic.TryGetValue(fromDlg.ObjName, out value))
		{
			if (mRejectConf.MustRecoverDlgs.Contains(uIRejectInfo.rejectedDlgName))
			{
				uIRejectInfo.needRecover = true;
			}
			else
			{
				uIRejectInfo.needRecover = value;
			}
		}
		return uIRejectInfo;
	}

	public void AddRejectInfo(UIRejectInfo rejectInfo)
	{
		if (rejectInfo == null || rejectInfo.rejectedDlg == null)
		{
			return;
		}
		if (msDebug)
		{
			UELogMan.LogError(string.Format(mRejectConf.DebugMsgAddReject, rejectInfo.fromDlg.ObjName, rejectInfo.rejectedDlgName, rejectInfo.needRecover));
		}
		UIRejectInfo uIRejectInfo = null;
		for (int i = 0; i < mToRecoverDlgs.Count; i++)
		{
			if (!mToRecoverDlgs[i].toDelete && mToRecoverDlgs[i].rejectedDlgName == rejectInfo.rejectedDlgName)
			{
				uIRejectInfo = mToRecoverDlgs[i];
				break;
			}
		}
		if (uIRejectInfo != null)
		{
			uIRejectInfo.needRecover = rejectInfo.needRecover;
			uIRejectInfo.rejectedDlg = rejectInfo.rejectedDlg;
			uIRejectInfo.toDelete = false;
		}
		else
		{
			rejectInfo.toDelete = false;
			mToRecoverDlgs.Insert(0, rejectInfo);
		}
	}

	public void Recover(DlgChild dlgBase)
	{
		if (mRejectConf == null || mToRecoverDlgs == null || dlgBase == null)
		{
			return;
		}
		string rejectDlgName = GetRejectDlgName(dlgBase);
		if (string.IsNullOrEmpty(rejectDlgName))
		{
			return;
		}
		if (msDebug)
		{
			UELogMan.LogWarning(string.Format(mRejectConf.DebugRecoverBeginMsg, rejectDlgName));
		}
		List<UIRejectInfo> list = new List<UIRejectInfo>();
		List<UIRejectInfo> list2 = new List<UIRejectInfo>(mToRecoverDlgs);
		if (dlgBase.IsPanel())
		{
			DlgPanel dlgPanel = dlgBase as DlgPanel;
			if (dlgPanel != null)
			{
				List<DlgChild> dialogs = dlgPanel.GetDialogs();
				if (dialogs != null)
				{
					for (int i = 0; i < dialogs.Count; i++)
					{
						if (dialogs[i] != null && dialogs[i] != dlgBase)
						{
							Recover(dialogs[i]);
						}
					}
				}
			}
			if (mRejectConf.ExceptRejectDic.ContainsKey(rejectDlgName))
			{
				for (int j = 0; j < list2.Count; j++)
				{
					UIRejectInfo rejectInfo = list2[j];
					if (rejectInfo.needRecover)
					{
						if (CanRecover(dlgBase, ref rejectInfo))
						{
							rejectInfo.toDelete = true;
							list.Add(rejectInfo);
							RecoverDlg(dlgBase, rejectInfo);
						}
					}
					else
					{
						if (rejectInfo.rejectedDlg != null)
						{
							rejectInfo.rejectedDlg.Close();
						}
						list.Add(rejectInfo);
					}
				}
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			UIRejectInfo rejectInfo2 = list2[k];
			if (rejectInfo2 == null)
			{
				UELogMan.LogError("rejectInfo == null continue...");
			}
			else
			{
				List<UIRejectInfo> value;
				if (!mRejectConf.RejectDic.TryGetValue(rejectDlgName, out value) || !value.Contains(rejectInfo2))
				{
					continue;
				}
				if (rejectInfo2.needRecover)
				{
					if (CanRecover(dlgBase, ref rejectInfo2))
					{
						rejectInfo2.toDelete = true;
						list.Add(rejectInfo2);
						RecoverDlg(dlgBase, rejectInfo2);
					}
				}
				else
				{
					if (rejectInfo2.rejectedDlg != null)
					{
						rejectInfo2.rejectedDlg.Close();
					}
					list.Add(rejectInfo2);
				}
			}
		}
		if (list != null && list.Count > 0)
		{
			for (int l = 0; l < list.Count; l++)
			{
				mToRecoverDlgs.Remove(list[l]);
			}
		}
	}

	private bool IsShow(string dlgName)
	{
		return GetShowDlg(dlgName) != null;
	}

	private bool IsToRecover(string dlgName)
	{
		for (int i = 0; i < mToRecoverDlgs.Count; i++)
		{
			if (mToRecoverDlgs[i] != null)
			{
				mToRecoverDlgs[i].rejectedDlgName.Equals(dlgName);
				return true;
			}
		}
		return false;
	}

	private ParseDlgResult ParseDlgName(string dlgName)
	{
		string[] array = dlgName.Split('/');
		if (array == null || array.Length == 0)
		{
			UELogMan.LogError("objectNames == null || objectNames.Length == 0");
			return null;
		}
		ParseDlgResult parseDlgResult = new ParseDlgResult();
		parseDlgResult.dlgName = dlgName;
		parseDlgResult.isPanel = array.Length == 1;
		parseDlgResult.panelName = array[0];
		if (array.Length > 1)
		{
			parseDlgResult.baseDlgName = array[array.Length - 1];
		}
		return parseDlgResult;
	}

	private DlgChild GetShowDlg(string dlgName)
	{
		ParseDlgResult parseDlgResult = ParseDlgName(dlgName);
		if (parseDlgResult == null)
		{
			return null;
		}
		DlgPanel dialog = mManager.GetDialog(parseDlgResult.panelName);
		if (dialog == null)
		{
			return null;
		}
		if (parseDlgResult.isPanel)
		{
			if (dialog.IsShow())
			{
				return dialog;
			}
			return null;
		}
		List<DlgChild> dialogs = dialog.GetDialogs();
		if (dialogs != null && parseDlgResult.baseDlgName != null)
		{
			for (int i = 0; i < dialogs.Count; i++)
			{
				if (dialogs[i].IsShow() && parseDlgResult.baseDlgName.Equals(dialogs[i].ObjName))
				{
					return dialogs[i];
				}
			}
		}
		return null;
	}

	private void RecoverDlg(DlgChild fromDlg, UIRejectInfo rejectInfo)
	{
		if (rejectInfo != null && !(rejectInfo.rejectedDlg == null) && !rejectInfo.rejectedDlg.IsClosed())
		{
			if (rejectInfo.needRecover)
			{
				rejectInfo.rejectedDlg.Recover();
				return;
			}
			rejectInfo.rejectedDlg.Close();
			UELogMan.LogError("RecoverDlg error ! fromDlg == " + fromDlg.ObjName + ", toRecoverDlg == " + rejectInfo.rejectedDlgName + ", needRecover == " + rejectInfo.needRecover);
		}
	}
}
