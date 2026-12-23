using UEEngine;

public class DlgAuctionMain : DlgPanel
{
	public DlgSimpleTabView TabView;

	private DlgChild mCurChild;

	private int mCurIndex = -1;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (TabView != null)
		{
			TabView.Init(TabViewSelect);
			TabView.UpdateView(0);
		}
	}

	public void SelectTabView(bool showSell)
	{
		int index = 0;
		if (showSell)
		{
			index = 1;
		}
		if (TabView != null)
		{
			TabView.SelectCell(index);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mCurChild != null)
		{
			mCurChild.Show();
		}
	}

	private void TabViewSelect(DlgGridCell cell, int index)
	{
		if (mCurIndex != index)
		{
			mCurIndex = index;
			if (mCurChild != null)
			{
				mCurChild.Close();
			}
			switch (index)
			{
			case 0:
				mCurChild = UEGlobal.GetUIMan().OpenDialog<DlgAuctionFilter>();
				break;
			case 1:
				mCurChild = UEGlobal.GetUIMan().OpenDialog<DlgAuctionSell>();
				break;
			}
		}
	}

	private void AddCashHandler()
	{
		UELogMan.LogMsg("cash add");
	}

	public override void Hide()
	{
		base.Hide();
		if (mCurChild != null)
		{
			mCurChild.Hide();
		}
	}

	public override void Close()
	{
		base.Close();
		if (mCurChild != null)
		{
			mCurChild.Close();
		}
	}
}
