using UEWelfare;
using UnityEngine;

public class DlgChargeMain : DlgPanel
{
	public enum ChargeTab
	{
		WELFARE = 0,
		WELFARE_RECHARE = 1,
		VIP = 2,
		CHARGE = 3,
		GENERALIZE = 4,
		COUNT = 5
	}

	public DlgTabView _gridViewTab;

	public GameObject TreasureNode;

	private DlgPanel[] mChildDlgs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			Close();
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			Close();
			return;
		}
		string[] array = new string[5];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("CHARGE_TAB" + (i + 1));
		}
		mChildDlgs = new DlgPanel[5];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
		ShowTab(ChargeTab.VIP, UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_VIP));
		ShowTab(ChargeTab.CHARGE, UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE));
		ShowTab(ChargeTab.GENERALIZE, UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_SPREAD));
		UeHostSpread spreadInfo = UEGlobal.GetSpreadInfo();
		if (spreadInfo != null)
		{
			spreadInfo.RequestInfo();
		}
	}

	private void ShowTab(ChargeTab tab, bool isShow)
	{
		if (_gridViewTab != null)
		{
			DlgGridCell cell = _gridViewTab.GetCell((int)tab);
			if (cell != null)
			{
				cell.Show(isShow);
			}
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if (i != index && mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
		{
			DlgWelfare dlgWelfare2 = UEGlobal.GetUIMan().OpenDialog<DlgWelfare>();
			mChildDlgs[index] = dlgWelfare2;
			if (dlgWelfare2 != null)
			{
				dlgWelfare2.InitData(WelfareShowType.WELFARE_NORMAL);
			}
			break;
		}
		case 1:
		{
			DlgWelfare dlgWelfare = UEGlobal.GetUIMan().OpenDialog<DlgWelfare>();
			mChildDlgs[index] = dlgWelfare;
			if (dlgWelfare != null)
			{
				dlgWelfare.InitData(WelfareShowType.WELFARE_RECHARGE);
			}
			break;
		}
		case 2:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgChargeVIP>();
			break;
		case 3:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgCharge>();
			break;
		case 4:
			mChildDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgGeneralizeMain>();
			break;
		}
		if (TreasureNode != null)
		{
			TreasureNode.SetActive(index != 4);
		}
	}

	public void ClickTab(ChargeTab tabIndex, UEWelfareBase welfare = null)
	{
		if ((tabIndex == ChargeTab.VIP && !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_VIP)) || (tabIndex == ChargeTab.CHARGE && !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE)) || (tabIndex == ChargeTab.GENERALIZE && !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_SPREAD)))
		{
			return;
		}
		if ((tabIndex == ChargeTab.WELFARE || tabIndex == ChargeTab.WELFARE_RECHARE) && welfare != null)
		{
			switch (welfare.GetWelfareShowType())
			{
			case WelfareShowType.WELFARE_NORMAL:
				tabIndex = ChargeTab.WELFARE;
				break;
			case WelfareShowType.WELFARE_RECHARGE:
				tabIndex = ChargeTab.WELFARE_RECHARE;
				break;
			}
		}
		if (_gridViewTab != null)
		{
			_gridViewTab.SelectCell((int)tabIndex);
		}
	}

	public DlgGridCell GetCell(ChargeTab tabIndex)
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell((int)tabIndex);
		}
		return null;
	}

	public override void Close()
	{
		base.Close();
		if (mChildDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if (mChildDlgs[i] != null)
			{
				mChildDlgs[i].Close();
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result = 0;
		if (int.TryParse(str, out result) && _gridViewTab != null && result >= 0 && result < _gridViewTab.GetCellCount())
		{
			_gridViewTab.SelectCell(result);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mChildDlgs = null;
	}
}
