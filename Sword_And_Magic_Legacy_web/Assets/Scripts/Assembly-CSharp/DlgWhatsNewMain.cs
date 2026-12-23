public class DlgWhatsNewMain : DlgPanel
{
	public enum TabType
	{
		NEWS_ONE = 0,
		NEWS_TWO = 1,
		NEWS_THREE = 2,
		NEWS_FOUR = 3,
		COUNT = 4
	}

	public DlgTabView TabView;

	private DlgNewsBase[] ChildNews;

	private UELatestGame mLatestGame;

	public override void OnPostInit()
	{
		base.OnPostInit();
		mLatestGame = UEGlobal.GetLatestGame();
		if (mLatestGame != null)
		{
			mLatestGame.NewsReAssignment();
			string[] titleNames = mLatestGame.GetTitleNames();
			if (titleNames == null || titleNames.Length == 0)
			{
				Close();
				return;
			}
			int num = ((titleNames.Length < 4) ? titleNames.Length : 4);
			ChildNews = new DlgNewsBase[num];
			TabView.Init(titleNames, SelectCellBack);
			TabView.UpdateView(0);
		}
	}

	private void SelectCellBack(DlgGridCell cell, int index)
	{
		if (ChildNews == null || index >= ChildNews.Length)
		{
			return;
		}
		for (int i = 0; i < ChildNews.Length; i++)
		{
			if (ChildNews[i] != null && i != index)
			{
				ChildNews[i].Hide();
			}
		}
		switch (index)
		{
		case 0:
			ChildNews[index] = UEGlobal.GetUIMan().OpenDialog<DlgWhatsNew1>();
			break;
		case 1:
			ChildNews[index] = UEGlobal.GetUIMan().OpenDialog<DlgWhatsNew2>();
			break;
		case 2:
			ChildNews[index] = UEGlobal.GetUIMan().OpenDialog<DlgWhatsNew3>();
			break;
		case 3:
			ChildNews[index] = UEGlobal.GetUIMan().OpenDialog<DlgWhatsNew4>();
			break;
		}
		if (ChildNews[index] != null)
		{
			ChildNews[index].InitActivity(mLatestGame.GetWhatsNewDataByIndex(index));
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (ChildNews == null)
		{
			return;
		}
		for (int i = 0; i < ChildNews.Length; i++)
		{
			if (ChildNews[i] != null)
			{
				ChildNews[i].Close();
			}
		}
	}

	public void OpenSubPanel(TabType tabType)
	{
		if (tabType >= TabType.NEWS_ONE && (int)tabType < TabView.GetCellCount())
		{
			TabView.UpdateView((int)tabType);
		}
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
		if (TabView != null)
		{
			return TabView.GetCell((int)tab);
		}
		return null;
	}
}
