using System.Collections.Generic;
using UEWelfare;

public class DlgWelfareWonderful : DlgWelfareBase
{
	public DlgScrollView scrollView;

	private List<UIDataWonderfulActivity> lstUidata;

	public override void OnInit()
	{
		base.OnInit();
		if (scrollView != null)
		{
			scrollView.Init(0, null);
			scrollView.UpdateView();
		}
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (lstUidata == null)
		{
			lstUidata = UIDataUtil.GetLstWelfareWonderfulActivity();
		}
		if (lstUidata != null && lstUidata.Count > 0 && scrollView != null)
		{
			scrollView.Init(lstUidata.Count, OnWonderfulCellCreate, OnWonderfulCellSelect);
			scrollView.UpdateView();
		}
	}

	private void OnWonderfulCellCreate(DlgGridCell cell, int Index)
	{
		DlgWelfareWonderfulCell dlgWelfareWonderfulCell = cell as DlgWelfareWonderfulCell;
		if (dlgWelfareWonderfulCell != null && lstUidata != null && Index >= 0 && Index < lstUidata.Count && lstUidata[Index] != null)
		{
			dlgWelfareWonderfulCell.InitCell(lstUidata[Index]);
		}
	}

	private void OnWonderfulCellSelect(DlgGridCell cell, int Index)
	{
		DlgWelfareWonderfulCell dlgWelfareWonderfulCell = cell as DlgWelfareWonderfulCell;
		if (!(dlgWelfareWonderfulCell != null) || lstUidata == null || Index < 0 || Index >= lstUidata.Count || lstUidata[Index] == null)
		{
			return;
		}
		if (lstUidata[Index].linkId > 0)
		{
			UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
			if (linkOperateMan != null)
			{
				linkOperateMan.LinkOperate(lstUidata[Index].linkId, string.Empty);
			}
		}
		else
		{
			if (lstUidata[Index].activityId <= 0)
			{
				return;
			}
			UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
			UEWelfareActivity uEWelfareActivity = null;
			if (welfareMan != null)
			{
				uEWelfareActivity = welfareMan.GetActivityByID(lstUidata[Index].activityId) as UEWelfareActivity;
			}
			if (uEWelfareActivity == null)
			{
				return;
			}
			if (uEWelfareActivity.GetState() == UEWelfareBase.ActivityState.OutofDate)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ACTIVITY_DUE"));
			}
			else if (uEWelfareActivity.GetWelfareShowType() == WelfareShowType.WELFARE_NORMAL || uEWelfareActivity.GetWelfareShowType() == WelfareShowType.WELFARE_RECHARGE)
			{
				DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
				if (dlgChargeMain != null)
				{
					dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE, uEWelfareActivity);
					DlgWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
					if (dialog != null && UEGlobal.GetWelfareMan() != null && uEWelfareActivity != null)
					{
						dialog.SelectActivity(uEWelfareActivity.GetID());
					}
				}
			}
			else if (uEWelfareActivity.GetWelfareShowType() == WelfareShowType.WELFARE_WONDERFUL)
			{
				DlgWelfare dialog2 = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
				if (dialog2 != null && UEGlobal.GetWelfareMan() != null && uEWelfareActivity != null)
				{
					dialog2.SelectActivity(uEWelfareActivity.GetID());
				}
			}
		}
	}
}
