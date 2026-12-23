public class DlgSkillPerfusionTab : DlgPanel
{
	public DlgTabView tabView;

	public const int TAB_COUNT = 2;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnInit();
		string[] array = new string[2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("BLOOD_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[2];
		if (tabView != null)
		{
			tabView.Init(array, OnSelectTab);
			tabView.UpdateView(0);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Show();
			}
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgSkillBlood>();
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgSkillPerfusion>();
			break;
		}
	}

	public override void Close()
	{
		base.Close();
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		UEGlobal.GetUIMan().CloseDialog<DlgSkillBlood>();
		UEGlobal.GetUIMan().CloseDialog<DlgSkillPerfusion>();
	}

	public override void Hide()
	{
		base.Hide();
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Hide();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}

	public DlgGridCell GetBloodSkillTab()
	{
		if (tabView != null)
		{
			return tabView.GetCell(0);
		}
		return null;
	}

	public DlgGridCell GetSkillPerfusionTab()
	{
		if (tabView != null)
		{
			return tabView.GetCell(1);
		}
		return null;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 2 && tabView != null)
		{
			tabView.UpdateView(num);
		}
	}
}
