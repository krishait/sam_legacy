using UnityEngine;

public class DlgLeagueMain : DlgPanel
{
	public const int TAB_COUNT = 4;

	public DlgTabView _gridViewTab;

	public UILabel KpLabel;

	public DlgButton KpBtn;

	public GameObject ReputaionObj;

	public GameObject KpObj;

	private DlgPanel[] mChildDlgs;

	public override void OnShow()
	{
		base.OnShow();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.GetLeague() == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_NO_LEAGUE"));
			Close();
		}
	}

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (UEGlobal.GetHostPlayer() == null)
		{
			return;
		}
		string[] array = new string[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("LEAGUE_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[4];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
		if (KpLabel != null)
		{
			UELeague hostLeague = UEGlobal.GetHostLeague();
			if (hostLeague != null && hostLeague.GetDetail() != null)
			{
				KpLabel.text = hostLeague.GetDetail().GetReputation(3).ToString();
			}
		}
		if (KpBtn != null)
		{
			KpBtn.SetOnClickCallback(KpBtnOnClick);
		}
	}

	private void KpBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueKPHelp>();
	}

	private void ShowKp(bool isShow)
	{
		if (ReputaionObj != null)
		{
			ReputaionObj.SetActive(!isShow);
		}
		if (KpObj != null)
		{
			KpObj.SetActive(isShow);
		}
	}

	public void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueInfoMain>();
			ShowKp(false);
			break;
		case 1:
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueMemberList(0u);
			}
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueMemberMain>();
			ShowKp(false);
			break;
		case 2:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueBoss>();
			ShowKp(true);
			break;
		case 3:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueSacrifice>();
			ShowKp(false);
			break;
		}
	}

	public override void Close()
	{
		base.Close();
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (!string.IsNullOrEmpty(str) && !(_gridViewTab == null))
		{
			int result = 0;
			int.TryParse(str, out result);
			_gridViewTab.SelectCell(result);
		}
	}

	public DlgButton GetLeagueTab()
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell(0);
		}
		return null;
	}
}
