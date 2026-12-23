using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UIUnlockMan
{
	private static UIUnlockMan mInstance;

	private Dictionary<string, List<UIDataUnLock>> mDataDic;

	private UIUnlockMan()
	{
	}

	public static UIUnlockMan GetInstance()
	{
		if (mInstance == null)
		{
			mInstance = new UIUnlockMan();
			DlgChild.CallOnShow = (DlgChild.ChildCall)Delegate.Remove(DlgChild.CallOnShow, new DlgChild.ChildCall(StaticUnlock));
			DlgChild.CallOnShow = (DlgChild.ChildCall)Delegate.Combine(DlgChild.CallOnShow, new DlgChild.ChildCall(StaticUnlock));
		}
		return mInstance;
	}

	private static void StaticUnlock(DlgChild child)
	{
		if (child != null && child.IsPanel())
		{
			mInstance.CheckLock(child as DlgPanel);
		}
	}

	public void InitData()
	{
		mDataDic = new Dictionary<string, List<UIDataUnLock>>();
		List<UIDataUnLock> lstUnLock = UIDataUtil.GetLstUnLock();
		for (int i = 0; i < lstUnLock.Count; i++)
		{
			List<UIDataUnLock> value;
			if (mDataDic.ContainsKey(lstUnLock[i].dlgName))
			{
				mDataDic.TryGetValue(lstUnLock[i].dlgName, out value);
				value.Add(lstUnLock[i]);
			}
			else
			{
				value = new List<UIDataUnLock>();
				value.Add(lstUnLock[i]);
				mDataDic.Add(lstUnLock[i].dlgName, value);
			}
		}
	}

	public List<UIDataUnLock> GetUnLockInfo(string dlgName)
	{
		List<UIDataUnLock> value;
		mDataDic.TryGetValue(dlgName, out value);
		return value;
	}

	public void CheckLock()
	{
		List<DlgPanel> allShownPanels = UEGlobal.GetUIMan().GetAllShownPanels();
		for (int i = 0; i < allShownPanels.Count; i++)
		{
			CheckLock(allShownPanels[i]);
		}
	}

	public void CheckLock(DlgPanel dlgPanel)
	{
		if (dlgPanel == null)
		{
			return;
		}
		List<UIDataUnLock> unlockData = GetUnlockData(dlgPanel);
		if (unlockData == null)
		{
			return;
		}
		UIDataUnLock uIDataUnLock = null;
		for (int i = 0; i < unlockData.Count; i++)
		{
			uIDataUnLock = unlockData[i];
			if (uIDataUnLock == null)
			{
				UELogMan.LogError("UnLock.xml Error, eachData == null");
				continue;
			}
			if (string.IsNullOrEmpty(uIDataUnLock.btnPath))
			{
				UELogMan.LogWarning("UnLock.xml Error, eachData.btnPath == null");
				continue;
			}
			Transform transform = dlgPanel.transform.Find(uIDataUnLock.btnPath);
			if (transform == null)
			{
				UELogMan.LogError("UnLock.xml Error, cannot find path : " + uIDataUnLock.GetFullName());
				continue;
			}
			DlgButton component = transform.GetComponent<DlgButton>();
			if (component == null)
			{
				UELogMan.LogError("UnLock.xml Error,the object is not a button, path : " + uIDataUnLock.GetFullName());
			}
			else if (UEGlobal.IsLimited(uIDataUnLock.limitId))
			{
				component.LockClick(true, (DlgButton.LockType)uIDataUnLock.lockType);
				component.SetOnClickLockCallback(OnClickLockHandler, uIDataUnLock);
			}
			else
			{
				component.UnlockClick(false);
			}
		}
	}

	private List<UIDataUnLock> GetUnlockData(DlgChild child)
	{
		if (mDataDic == null)
		{
			return null;
		}
		if (child == null || child.ObjName == null)
		{
			return null;
		}
		List<UIDataUnLock> value;
		mDataDic.TryGetValue(child.ObjName, out value);
		if (value == null)
		{
			return null;
		}
		return value;
	}

	private static void OnClickLockHandler(object data)
	{
		UIDataUnLock uIDataUnLock = data as UIDataUnLock;
		if (uIDataUnLock != null)
		{
			UEGlobal.ShowNotify(uIDataUnLock.errorTip);
		}
	}
}
