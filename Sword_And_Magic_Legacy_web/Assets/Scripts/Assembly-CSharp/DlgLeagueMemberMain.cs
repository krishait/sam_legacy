public class DlgLeagueMemberMain : DlgPanel
{
	public const int TAB_COUNT = 4;

	public DlgTabView _gridViewTab;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		string[] array = new string[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("LEAGUE_MEMBER_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[4];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
	}

	public void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			if (UEGlobal.GetLeagueMan() != null)
			{
				UEGlobal.GetLeagueMan().RequestLeagueMemberList(0u);
			}
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueMember>();
			if (mChildDlgs[index] != null)
			{
				DlgLeagueMember dlgLeagueMember = mChildDlgs[index] as DlgLeagueMember;
				dlgLeagueMember.SetData();
			}
			break;
		case 1:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueApplyList>();
			if (mChildDlgs[index] != null)
			{
				DlgLeagueApplyList dlgLeagueApplyList = mChildDlgs[index] as DlgLeagueApplyList;
				dlgLeagueApplyList.SetData();
			}
			if (UEGlobal.GetRedPointMan() != null && UEGlobal.GetHostLeague() != null)
			{
				UEGlobal.GetHostLeague().RedPointLeagueApply = true;
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.LeagueApply, false);
			}
			break;
		case 2:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeaguePower>();
			if (mChildDlgs[index] != null)
			{
				DlgLeaguePower dlgLeaguePower = mChildDlgs[index] as DlgLeaguePower;
			}
			break;
		case 3:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgLeagueRecord>();
			if (mChildDlgs[index] != null)
			{
				DlgLeagueRecord dlgLeagueRecord = mChildDlgs[index] as DlgLeagueRecord;
			}
			break;
		}
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 4; i++)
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
}
