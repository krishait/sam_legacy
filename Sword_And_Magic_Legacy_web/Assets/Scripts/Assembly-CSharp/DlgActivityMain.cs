using UnityEngine;

public class DlgActivityMain : DlgPanel
{
	public enum ActivityTab
	{
		ACTIVITY_NORMAL = 0
	}

	public DlgButton BuyBackHelp_Btn;

	public DlgButton PvPNumHelp_Btn;

	public UILabel EffortNum;

	public UILabel PvpNum;

	public const int TAB_COUNT = 1;

	public DlgTabView _gridViewTab;

	private DlgPanel[] mChildDlgs;

	private UECounter refreshCounter = new UECounter();

	private uint peroid = 1000u;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (BuyBackHelp_Btn != null)
		{
			BuyBackHelp_Btn.SetOnClickCallback(OnBuyBackHelpBtnClick);
		}
		if (PvPNumHelp_Btn != null)
		{
			PvPNumHelp_Btn.SetOnClickCallback(OnPvPNumHelpBtnClick);
		}
		string[] array = new string[1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("ACTIVITY_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[1];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
		refreshCounter.pause = false;
		refreshCounter.period = peroid;
		refreshCounter.Reset();
		if (EffortNum != null)
		{
			EffortNum.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL).ToString();
		}
		if (PvpNum != null)
		{
			PvpNum.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_CAMP_PRIVATE_ALL).ToString();
		}
	}

	private void ShowTab(ActivityTab tab, bool isShow)
	{
		if (_gridViewTab != null)
		{
			DlgGridCell cell = _gridViewTab.GetCell((int)tab);
			if (cell != null)
			{
				cell.Show(isShow);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (refreshCounter == null)
		{
			return;
		}
		int cnt = (int)(Time.deltaTime * 1000f);
		if (refreshCounter.IncCounter((uint)cnt))
		{
			if (EffortNum != null)
			{
				EffortNum.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL).ToString();
			}
			if (PvpNum != null)
			{
				PvpNum.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_CAMP_PRIVATE_ALL).ToString();
			}
			refreshCounter.Reset();
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 1; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		if (index == 0)
		{
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgActivity>();
		}
	}

	public void ClickTab(ActivityTab tabIndex)
	{
		if (_gridViewTab != null)
		{
			_gridViewTab.SelectCell((int)tabIndex);
		}
	}

	public DlgGridCell GetCell(ActivityTab tabIndex)
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell((int)tabIndex);
		}
		return null;
	}

	public override void Close()
	{
		base.Close();
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 1; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 1 && _gridViewTab != null)
		{
			_gridViewTab.SelectCell(num);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}

	private void OnPvPNumHelpBtnClick()
	{
		UIManager.Instance.OpenDialog<DlgPVPNumHelp>();
	}

	private void OnBuyBackHelpBtnClick()
	{
		UIManager.Instance.OpenDialog<DlgBuyBackHelp>();
	}
}
