using UnityEngine;

public class DlgTitleMain : DlgPanel
{
	public enum ChildPanelEnum
	{
		ADVENTURE_TITLE = 0,
		MILITARY_TITLE = 1,
		COUNT = 2
	}

	public DlgTabView TabView;

	public UILabel Exploit;

	public UILabel Meritorious;

	public DlgButton ExploitHelpBtn;

	public DlgButton MeritoriousHelpBtn;

	public const uint FRESH_DELTA_TIME = 1000u;

	private DlgPanel[] _childDlgs;

	private ChildPanelEnum _curTab;

	private UECounter mCntFreshInfo;

	private UEMilitaryTitleMan mMilitaryTitleMan;

	public override void OnPostInit()
	{
		base.OnPostInit();
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("ADVENTURE_TITLE" + (i + 1));
		}
		_childDlgs = new DlgPanel[2];
		if (TabView != null)
		{
			TabView.Init(array, OnSelectTab);
			TabView.UpdateView(0);
		}
		mMilitaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 1000u;
		mCntFreshInfo.Reset();
		if (ExploitHelpBtn != null)
		{
			ExploitHelpBtn.SetOnClickCallback(OnClickExploitBtn);
		}
		if (MeritoriousHelpBtn != null)
		{
			MeritoriousHelpBtn.SetOnClickCallback(OnClickMeritoriousBtn);
		}
		Refresh();
	}

	public override void OnShow()
	{
		base.OnShow();
		Refresh();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 2 && TabView != null)
		{
			TabView.SelectCell(num);
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (_childDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (i != index && _childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		_curTab = (ChildPanelEnum)index;
		switch (index)
		{
		case 0:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgAdventureNameSecondPage>();
			break;
		case 1:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgTitleSecondPage>();
			break;
		}
		ShowMilitaryNode();
	}

	public void ShowChild(ChildPanelEnum childType)
	{
		if (TabView != null)
		{
			TabView.SelectCell((int)childType);
		}
	}

	public DlgPanel OpenChild(ChildPanelEnum childType)
	{
		TabView.SelectCell((int)childType);
		return _childDlgs[(int)childType];
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.IsFull())
			{
				Refresh();
				mCntFreshInfo.Reset();
			}
		}
	}

	private void Refresh()
	{
		if (_curTab == ChildPanelEnum.MILITARY_TITLE)
		{
			RefreshExploit();
			RefreshMeritorious();
		}
	}

	private void ShowMilitaryNode()
	{
		bool flag = _curTab == ChildPanelEnum.MILITARY_TITLE;
		if (ExploitHelpBtn != null)
		{
			ExploitHelpBtn.Show(flag);
		}
		if (MeritoriousHelpBtn != null)
		{
			MeritoriousHelpBtn.Show(flag);
		}
		if (flag)
		{
			Refresh();
		}
	}

	private void RefreshExploit()
	{
		if (Exploit != null)
		{
			Exploit.text = UEGlobal.GetHostExploit().ToString();
		}
	}

	public void RefreshMeritorious()
	{
		if (Meritorious != null)
		{
			Meritorious.text = UEGlobal.GetHostMeritorious().ToString();
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 2; i++)
		{
			if (_childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
	}

	public DlgGridCell GetTabCell(ChildPanelEnum type)
	{
		if (TabView != null)
		{
			return TabView.GetCell((int)type);
		}
		return null;
	}

	public void OnClickExploitBtn()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgExploitHelp>();
	}

	public void OnClickMeritoriousBtn()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMeritouriousHelp>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_childDlgs = null;
	}
}
