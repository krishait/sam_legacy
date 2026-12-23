public class DlgRedPacketMain : DlgPanel
{
	public enum TaskTab
	{
		Tab_World = 0,
		Tab_League = 1,
		Tab_Send = 2,
		Tab_Count = 3
	}

	public DlgTabView _gridViewTab;

	private DlgPanel[] mChildDlgs;

	private int mShowTabIndex;

	public override void OnPostInit()
	{
		base.OnPostInit();
		string[] array = new string[3];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("RedPacket_Tab" + (i + 1));
		}
		mChildDlgs = new DlgPanel[3];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		mShowTabIndex = index;
		for (int i = 0; i < 3; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgRedPacketWorld>();
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgRedPacketLeague>();
			break;
		case 2:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgRedPacketSend>();
			break;
		}
	}

	public void ClickTab(TaskTab tabIndex)
	{
		if (_gridViewTab != null)
		{
			_gridViewTab.SelectCell((int)tabIndex);
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 3; i++)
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
		int tabIndex = int.Parse(str);
		ClickTab((TaskTab)tabIndex);
	}

	protected override void Tick()
	{
		base.Tick();
		UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
		if (redPacketMan != null && _gridViewTab != null)
		{
			_gridViewTab.GetCell(0).ShowRedPoint(redPacketMan.HasUnReceivedWorldPacket());
			_gridViewTab.GetCell(1).ShowRedPoint(redPacketMan.HasUnReceivedLeaguePacket());
		}
	}
}
