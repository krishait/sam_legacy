public class DlgRanksMain : DlgPanel
{
	public DlgTabView TabView;

	private DlgChild mChild;

	private int mCurIndex = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (TabView != null)
		{
			TabView.Init(2, TabCellCreate, TabCellSelect);
			TabView.UpdateView(0);
		}
	}

	private void TabCellCreate(DlgGridCell cell, int index)
	{
		if (!(cell != null))
		{
			return;
		}
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			switch (index)
			{
			case 0:
				cellComponent.text = UEGlobal.GetString("RANK_TAB1");
				break;
			case 1:
				cellComponent.text = UEGlobal.GetString("RANK_TAB2");
				break;
			}
		}
	}

	private void TabCellSelect(DlgGridCell cell, int index)
	{
		if (index == mCurIndex)
		{
			return;
		}
		if (mChild != null)
		{
			mChild.Close();
		}
		switch (index)
		{
		case 0:
			mChild = UEGlobal.GetUIMan().OpenDialog<DlgRanksList>();
			break;
		case 1:
			mChild = UEGlobal.GetUIMan().OpenDialog<DlgServerLevel>();
			if (UEGlobal.GetRedPointMan() != null)
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.ServerLevel, false);
			}
			break;
		}
	}

	public override void Close()
	{
		base.Close();
		if (mChild != null)
		{
			mChild.Close();
		}
	}
}
