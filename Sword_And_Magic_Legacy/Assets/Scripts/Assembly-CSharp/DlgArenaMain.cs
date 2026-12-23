using UnityEngine;

public class DlgArenaMain : DlgPanel
{
	public enum TabType
	{
		COMPETITIVE = 0,
		COUNT = 1
	}

	public DlgTabView _tabView;

	public DlgButton BuyBackHelp_Btn;

	public DlgButton PvPNumHelp_Btn;

	public UILabel EffortNum;

	public UILabel PvpNum;

	private UECounter refreshCounter = new UECounter();

	private uint peroid = 1000u;

	private UEHostPlayer mHostPlayer;

	private DlgPanel[] _childDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		mHostPlayer = UEGlobal.GetHostPlayer();
		if (BuyBackHelp_Btn != null)
		{
			BuyBackHelp_Btn.SetOnClickCallback(OnBuyBackHelpBtnClick);
		}
		if (PvPNumHelp_Btn != null)
		{
			PvPNumHelp_Btn.SetOnClickCallback(OnPvPNumHelpBtnClick);
		}
		_childDlgs = new DlgPanel[1];
		string[] array = new string[1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("ARENA_TAB" + (i + 1));
		}
		_tabView.Init(array, SelectCellBack);
		_tabView.UpdateView(0);
		refreshCounter.pause = false;
		refreshCounter.period = peroid;
		refreshCounter.Reset();
		if (EffortNum != null && mHostPlayer != null)
		{
			EffortNum.text = mHostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL).ToString();
		}
		if (PvpNum != null && mHostPlayer != null)
		{
			PvpNum.text = mHostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_CAMP_PRIVATE_ALL).ToString();
		}
	}

	private void SelectCellBack(DlgGridCell cell, int index)
	{
		for (int i = 0; i < 1; i++)
		{
			if (_childDlgs[i] != null && i != index)
			{
				_childDlgs[i].Hide();
			}
		}
		if (index == 0)
		{
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgArenaChoice>();
		}
	}

	public override void OnClose()
	{
		for (int i = 0; i < 1; i++)
		{
			if (_childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		base.OnClose();
	}

	public void OpenSubPanel(TabType tabType)
	{
		_tabView.UpdateView((int)tabType);
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result))
		{
			OpenSubPanel((TabType)result);
		}
	}

	public DlgGridCell GetTab(TabType tab)
	{
		if (_tabView != null)
		{
			return _tabView.GetCell((int)tab);
		}
		return null;
	}

	protected override void Tick()
	{
		base.Tick();
		if (refreshCounter == null)
		{
			return;
		}
		int cnt = (int)(Time.deltaTime * 1000f);
		if (refreshCounter.IncCounter((uint)cnt) && mHostPlayer != null)
		{
			if (EffortNum != null)
			{
				EffortNum.text = mHostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_EFFORT_ALL).ToString();
			}
			if (PvpNum != null)
			{
				PvpNum.text = mHostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_CAMP_PRIVATE_ALL).ToString();
			}
			refreshCounter.Reset();
		}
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
