public class DlgMarriageInfoEngagedMain : DlgPanel
{
	public enum ENGAGED_MAIN_CHILD
	{
		None = -1,
		EngagedWeddingType = 0,
		EngagedDress = 1,
		EngagedSendInvite = 2,
		EngagedOpen = 3
	}

	public DlgSimpleTabView TabView;

	private const int ENGAGED_COUT = 4;

	private DlgPanel[] mChilds = new DlgPanel[4];

	private ENGAGED_MAIN_CHILD mCurSelectIndex;

	public override void OnInit()
	{
		base.OnInit();
		if (TabView != null)
		{
			TabView.Init();
			TabView.UpdateView();
		}
		mCurSelectIndex = ENGAGED_MAIN_CHILD.None;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mCurSelectIndex == ENGAGED_MAIN_CHILD.None)
		{
			TabSelect(ENGAGED_MAIN_CHILD.EngagedWeddingType);
			return;
		}
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (mChilds[i] != null && i == (int)mCurSelectIndex)
			{
				mChilds[i].Show();
			}
		}
	}

	public void TabSelect(ENGAGED_MAIN_CHILD childIndex)
	{
		mCurSelectIndex = childIndex;
		if (TabView != null)
		{
			TabView.SelectCell((int)childIndex);
		}
		CloseOtherChild(childIndex);
		DlgPanel dlgPanel = null;
		switch (childIndex)
		{
		case ENGAGED_MAIN_CHILD.EngagedWeddingType:
			dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfoEngagedWedding>();
			break;
		case ENGAGED_MAIN_CHILD.EngagedDress:
			dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfoEngagedDress>();
			break;
		case ENGAGED_MAIN_CHILD.EngagedSendInvite:
			dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfoEngagedSendInvite>();
			break;
		case ENGAGED_MAIN_CHILD.EngagedOpen:
			dlgPanel = UEGlobal.GetUIMan().OpenDialog<DlgMarriageInfoEngagedWeddingOpen>();
			break;
		}
		if (dlgPanel != null && (int)childIndex < mChilds.Length)
		{
			mChilds[(int)childIndex] = dlgPanel;
		}
	}

	private void CloseOtherChild(ENGAGED_MAIN_CHILD childIndex)
	{
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (mChilds[i] != null && i != (int)childIndex)
			{
				mChilds[i].Close();
				mChilds[i] = null;
			}
		}
	}

	public override void Hide()
	{
		base.Hide();
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (mChilds[i] != null)
			{
				mChilds[i].Hide();
			}
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (mChilds[i] != null)
			{
				mChilds[i].Close();
				mChilds[i] = null;
			}
		}
	}
}
