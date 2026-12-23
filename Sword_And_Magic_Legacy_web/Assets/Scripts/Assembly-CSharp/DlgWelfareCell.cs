using UEEngine;
using UEWelfare;

public class DlgWelfareCell : DlgScrollCell
{
	public UILabel Name;

	public UILabel Title1;

	public UILabel Title2;

	public UISprite Icon;

	public UISprite Icon2;

	private UEWelfareBase mWelfare;

	public void Init(UEWelfareBase welfare)
	{
		if (welfare != null)
		{
			mWelfare = welfare;
			mWelfare.SetOnInfoChangeCallback(OnActivityInfoChanged, false);
			if (Name != null)
			{
				Name.text = mWelfare.GetName();
			}
			if (Title1 != null)
			{
				Title1.text = mWelfare.GetTitle1();
			}
			if (Title2 != null)
			{
				Title2.text = mWelfare.GetTitle2();
			}
			if (Icon != null)
			{
				UEUITools.SetSpriteName(Icon, mWelfare.GetIcon());
				Icon.gameObject.SetActive(!string.IsNullOrEmpty(mWelfare.GetIcon()));
			}
			if (Icon2 != null)
			{
				UEUITools.SetSpriteName(Icon2, mWelfare.GetIcon2());
				Icon2.gameObject.SetActive(!string.IsNullOrEmpty(mWelfare.GetIcon2()));
			}
			HandleRedPoint();
		}
	}

	private void OnActivityInfoChanged()
	{
		if (base.Selected && IsShowInHierarchy())
		{
			OpenRefPanel();
			HandleRedPoint();
		}
	}

	private void HandleRedPoint()
	{
		HandleWelfareRedPoint(mWelfare, this);
	}

	public static void HandleWelfareRedPoint(UEWelfareBase welfare, DlgButton btn)
	{
		if (welfare == null || btn == null)
		{
			btn.ShowRedPoint(false);
			return;
		}
		RedPointType redPointType = RedPointType.Red;
		bool isShow = welfare.CanShowRed(ref redPointType);
		btn.ShowRedPoint(isShow, redPointType);
	}

	public override void OnSelected(bool isSelected)
	{
		base.OnSelected(isSelected);
		if (mWelfare == null)
		{
			return;
		}
		if (isSelected)
		{
			OpenRefPanel();
			if (mWelfare.IsNew())
			{
				if (mWelfare.GetWelfareShowType() == WelfareShowType.WELFARE_NORMAL)
				{
					UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Welfare, false);
				}
				else if (mWelfare.GetWelfareShowType() == WelfareShowType.WELFARE_RECHARGE)
				{
					UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.WelfareRecharge, false);
				}
				mWelfare.ClearNewMark();
			}
		}
		else
		{
			CloseAllRefPanel();
		}
	}

	private void OpenRefPanel()
	{
		DlgWelfareBase dlgWelfareBase = null;
		if (mWelfare.HasQualification())
		{
			if (mWelfare.GetRefBuyPanelName() != mWelfare.GetRefAwardPanelName())
			{
				UEGlobal.GetUIMan().CloseDialog(mWelfare.GetRefBuyPanelName());
			}
			dlgWelfareBase = OpenRefPanel(mWelfare.GetRefAwardPanelName());
		}
		else
		{
			if (mWelfare.GetRefBuyPanelName() != mWelfare.GetRefAwardPanelName())
			{
				UEGlobal.GetUIMan().CloseDialog(mWelfare.GetRefAwardPanelName());
			}
			dlgWelfareBase = OpenRefPanel(mWelfare.GetRefBuyPanelName());
		}
		if (dlgWelfareBase != null)
		{
			dlgWelfareBase.InitActivity(mWelfare);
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

	public void CloseAllRefPanel()
	{
		if (mWelfare != null)
		{
			CloseRefPanel(mWelfare.GetRefAwardPanelName());
			CloseRefPanel(mWelfare.GetRefBuyPanelName());
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (mWelfare != null)
		{
			mWelfare.SetOnInfoChangeCallback(null, false);
		}
	}
}
