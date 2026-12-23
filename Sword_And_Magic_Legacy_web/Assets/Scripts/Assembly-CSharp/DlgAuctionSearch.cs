public class DlgAuctionSearch : DlgPanel
{
	public DlgSimpleTabView TabView;

	public DlgAuctionInquiry Inquiry;

	public DlgAuctionKeySearch KeySearch;

	public override void OnInit()
	{
		base.OnInit();
		if (TabView != null)
		{
			TabView.Init(TabViewSelect);
			TabView.UpdateView(0);
		}
	}

	private void TabViewSelect(DlgGridCell cell, int index)
	{
		switch (index)
		{
		case 0:
			if (Inquiry != null)
			{
				Inquiry.Show();
			}
			if (KeySearch != null)
			{
				KeySearch.Hide();
			}
			break;
		case 1:
			if (Inquiry != null)
			{
				Inquiry.Hide();
			}
			if (KeySearch != null)
			{
				KeySearch.Show();
			}
			break;
		}
	}
}
