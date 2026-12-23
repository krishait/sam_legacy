using System.Collections.Generic;
using UEEngine;
using UEWelfare;

public class DlgWelfareMultiWelfare : DlgWelfareBase
{
	private UEWelfareMultiWelfare mWelfareMultiWelfare;

	private List<UEWelfareBase> mWelfareLst;

	public override void OnInit()
	{
		base.OnInit();
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (mWelfareMultiWelfare != null)
		{
			mWelfareLst = mWelfareMultiWelfare.GetWelfareLst();
			OpenRefPanel();
		}
	}

	protected override void ChangeWelfareType()
	{
		if (mWelfare != null && mWelfare.GetWelfareType() == WelfareType.WELFARE_MULTI_WELFARE)
		{
			mWelfareMultiWelfare = mWelfare as UEWelfareMultiWelfare;
		}
	}

	private void OpenRefPanel()
	{
		if (mWelfareLst == null)
		{
			return;
		}
		for (int i = 0; i < mWelfareLst.Count; i++)
		{
			if (mWelfareLst[i] == null)
			{
				continue;
			}
			DlgWelfareBase dlgWelfareBase = null;
			if (mWelfareLst[i].HasQualification())
			{
				if (mWelfareLst[i].GetRefBuyPanelName() != mWelfareLst[i].GetRefAwardPanelName())
				{
					UEGlobal.GetUIMan().CloseDialog(mWelfareLst[i].GetRefBuyPanelName());
				}
				dlgWelfareBase = OpenRefPanel(mWelfareLst[i].GetRefAwardPanelName());
			}
			else
			{
				if (mWelfareLst[i].GetRefBuyPanelName() != mWelfareLst[i].GetRefAwardPanelName())
				{
					UEGlobal.GetUIMan().CloseDialog(mWelfareLst[i].GetRefAwardPanelName());
				}
				dlgWelfareBase = OpenRefPanel(mWelfareLst[i].GetRefBuyPanelName());
			}
			if (dlgWelfareBase != null)
			{
				dlgWelfareBase.InitActivity(mWelfareLst[i]);
			}
		}
	}

	public static DlgWelfareBase OpenRefPanel(string panelName)
	{
		DlgWelfareBase result = null;
		if (!string.IsNullOrEmpty(panelName))
		{
			DlgPanel dlgPanel = UEGlobal.GetUIMan().GetDialog(panelName);
			if (dlgPanel == null || !dlgPanel.IsShow())
			{
				dlgPanel = UEGlobal.GetUIMan().OpenDialog(panelName);
			}
			if (dlgPanel != null)
			{
				result = dlgPanel as DlgWelfareBase;
			}
			else
			{
				UELogMan.LogError("panel == null : " + panelName);
			}
		}
		else
		{
			UELogMan.LogError("OpenRefPanel Error: string.IsNullOrEmpty(panelName)");
		}
		return result;
	}

	private void CloseRefPanel(string panelName)
	{
		if (!string.IsNullOrEmpty(panelName))
		{
			UEGlobal.GetUIMan().CloseDialog(panelName);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		CloseAllRefPanel();
	}

	public void CloseAllRefPanel()
	{
		if (mWelfare == null)
		{
			return;
		}
		CloseRefPanel(mWelfare.GetRefAwardPanelName());
		CloseRefPanel(mWelfare.GetRefBuyPanelName());
		if (mWelfareLst != null)
		{
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				CloseRefPanel(mWelfareLst[i].GetRefAwardPanelName());
				CloseRefPanel(mWelfareLst[i].GetRefBuyPanelName());
			}
		}
	}
}
