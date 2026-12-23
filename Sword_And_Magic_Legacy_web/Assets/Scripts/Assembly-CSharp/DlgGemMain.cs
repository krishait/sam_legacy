public class DlgGemMain : DlgPanel
{
	public enum GEM_CHILD
	{
		GEM_INLAY = 0,
		GEM_COMPOSE = 1,
		GEM_SLOT_REFINE = 2,
		GEM_TRANSFORM = 3,
		NUM = 4
	}

	public DlgSimpleTabView TabView;

	private DlgChild[] mChilds;

	public override void OnInit()
	{
		base.OnInit();
		mChilds = new DlgChild[4];
		if (TabView != null)
		{
			TabView.Init(TabViewSelectHandler);
			TabView.UpdateView(0);
		}
	}

	private void TabViewSelectHandler(DlgGridCell cell, int index)
	{
		for (int i = 0; i < mChilds.Length; i++)
		{
			if (i != index && mChilds[i] != null)
			{
				mChilds[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgGemInlay>();
			break;
		case 1:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgGemCompose>();
			break;
		case 2:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgGemSlotRefine>();
			break;
		case 3:
			mChilds[index] = UEGlobal.GetUIMan().OpenDialog<DlgGemChange>();
			break;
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
			}
		}
	}

	public void ShowChild(GEM_CHILD type)
	{
		if (TabView != null)
		{
			TabView.SelectCell((int)type);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChilds = null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && TabView != null)
		{
			TabView.SelectCell(result);
		}
	}
}
