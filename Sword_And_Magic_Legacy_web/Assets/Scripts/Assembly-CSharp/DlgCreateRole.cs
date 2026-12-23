using GNET.Rpcdata;

public class DlgCreateRole : DlgPanel
{
	public DlgButton _createRoleBtn;

	public DlgGridView _gridView;

	public DlgSimpleTabView _tabView;

	public UILabel _roleDesc;

	public UILabel _roleName;

	public override void OnInit()
	{
		base.OnInit();
		_createRoleBtn.SetOnClickCallback(OnCreateBtnClick);
		_gridView.Init(6, OnCreateCellCallback, OnSelectScrollCell);
		_gridView.NotSelectIfIndexSame = true;
		_gridView.UpdateView(0);
		_tabView.Init(OnSelectTabCell);
		_tabView.UpdateView(0);
	}

	public void OnCreateCellCallback(DlgGridCell cell, int index)
	{
		DlgCreateRoleCell dlgCreateRoleCell = cell as DlgCreateRoleCell;
		if (dlgCreateRoleCell != null)
		{
			int prof = index + 1;
			int num = -1;
			if (UEPlayerUtil.GetProfGenderOpenState(prof, 0) == 2)
			{
				num = 0;
			}
			else if (UEPlayerUtil.GetProfGenderOpenState(prof, 1) == 2)
			{
				num = 1;
			}
			dlgCreateRoleCell.SetEnable(num >= 0);
			if (num < 0 && !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_DISP_COMMING_PROF))
			{
				dlgCreateRoleCell.Hide();
			}
			dlgCreateRoleCell.SetProf(prof, num);
		}
	}

	public void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		DlgCreateRoleCell dlgCreateRoleCell = cell as DlgCreateRoleCell;
		if (!(dlgCreateRoleCell != null))
		{
			return;
		}
		if (UEPlayerUtil.GetProfGenderOpenState(dlgCreateRoleCell.Prof, _tabView.CurSelectlIndex) != 2)
		{
			_tabView.SelectCell((_tabView.CurSelectlIndex == 0) ? 1 : 0);
		}
		else
		{
			dlgCreateRoleCell.SetProf(dlgCreateRoleCell.Prof, _tabView.CurSelectlIndex);
			UELogin.Get().WatchCreateDemo(dlgCreateRoleCell.Prof, _tabView.CurSelectlIndex);
		}
		if (_roleName != null)
		{
			_roleName.text = dlgCreateRoleCell._profName.text;
		}
		if (_roleDesc != null)
		{
			_roleDesc.text = UEGlobal.GetString(UEPlayerUtil.GetProfChar(dlgCreateRoleCell.Prof) + "_DESC");
		}
		for (int i = 0; i < _tabView.GetCellCount(); i++)
		{
			if (_tabView.GetCell(i) != null)
			{
				if (UEPlayerUtil.GetProfGenderOpenState(dlgCreateRoleCell.Prof, i) != 2)
				{
					_tabView.GetCell(i).Hide();
				}
				else
				{
					_tabView.GetCell(i).Show();
				}
			}
		}
	}

	public void OnSelectTabCell(DlgGridCell cell, int index)
	{
		DlgCreateRoleCell dlgCreateRoleCell = _gridView.GetSelectedCell() as DlgCreateRoleCell;
		if (dlgCreateRoleCell != null)
		{
			dlgCreateRoleCell.SetProf(dlgCreateRoleCell.Prof, index);
			UELogin.Get().WatchCreateDemo(dlgCreateRoleCell.Prof, index);
		}
	}

	public void OnCreateBtnClick()
	{
		CreateRoleInfo createRoleInfo = new CreateRoleInfo();
		createRoleInfo.gender = (byte)_tabView.CurSelectlIndex;
		createRoleInfo.prof = (byte)(_gridView.CurSelectlIndex + 1);
		if (UEDistrictConf.IsJapanBreakPoint())
		{
			UEJapanUtil.ReportRoleEvent(createRoleInfo.prof, createRoleInfo.gender, true);
		}
		UEC2SDlv.CreateRole(createRoleInfo);
	}

	protected override void BackButtonOnClick()
	{
		Close();
		UELogin.Get().SetLoginState(5);
	}
}
