using System.Collections.Generic;
using UEWelfare;
using UnityEngine;

public class DlgCharge : DlgPanel
{
	public DlgSimpleGridView _gridView;

	public DlgButton _helpBtn;

	public DlgButton JapanlinkBtn;

	private UECounter _counter = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		UEC2SCmd.ReportClientInfo(ClinetRepoprtType.Charge);
		if (_gridView != null)
		{
			_gridView.Init(OnCreateCell, OnSelectCell);
			_gridView.UpdateView();
		}
		if (_helpBtn != null)
		{
			_helpBtn.SetOnClickCallback(OnClickHelpBtn);
		}
		_counter.period = 1000u;
		_counter.Reset();
		if (DlgRoot.Instance.Camera2D != null)
		{
			UICamera component = DlgRoot.Instance.Camera2D.GetComponent<UICamera>();
			if (component != null)
			{
				component.allowMultiTouch = false;
			}
		}
		if (JapanlinkBtn != null)
		{
			JapanlinkBtn.Show(false);
		}
	}

	private void OnClickHelpBtn()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgChargeHelp>();
	}

	public void OnCreateCell(DlgGridCell item, int index)
	{
		DlgChargeCell dlgChargeCell = item as DlgChargeCell;
		if (dlgChargeCell != null)
		{
			dlgChargeCell.ChargeInit();
		}
	}

	public void OnSelectCell(DlgGridCell item, int index)
	{
		if (item == null)
		{
			return;
		}
		DlgChargeCell dlgChargeCell = item as DlgChargeCell;
		if (dlgChargeCell == null || dlgChargeCell._itemData == null)
		{
			return;
		}
		UEWelfareActivity activity = dlgChargeCell.GetActivity();
		if (activity != null && activity.GetCardType() == WelfareCardType.LifeTimeCard && UEGlobal.GetWelfareMan() != null && UEGlobal.GetWelfareMan().HasWelfareCard(WelfareCardType.LifeTimeCard))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LIFTTIMECARD_BUY_ERR"));
			return;
		}
		if (UEDistrictConf.IsJapanBreakPoint())
		{
			UEJapanUtil.ReportOpenChargeDlg();
		}
		UEGlobal.BuyItem(dlgChargeCell._itemData.itemID);
	}

	public override void OnShow()
	{
		base.OnShow();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Shop", "open shop");
		SDKMan.GetInstance().AnalyticsTask("Shop", dictionary);
	}

	public override void OnClose()
	{
		base.OnClose();
		if (DlgRoot.Instance.Camera2D != null)
		{
			UICamera component = DlgRoot.Instance.Camera2D.GetComponent<UICamera>();
			if (component != null)
			{
				component.allowMultiTouch = true;
			}
		}
		if (!(_gridView != null))
		{
			return;
		}
		for (int i = 0; i < _gridView.GetCellCount(); i++)
		{
			DlgChargeCell dlgChargeCell = _gridView.GetCell(i) as DlgChargeCell;
			if (dlgChargeCell != null)
			{
				dlgChargeCell.Release();
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (_gridView == null || !_counter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			return;
		}
		_counter.Reset();
		int cellCount = _gridView.GetCellCount();
		for (int i = 0; i < cellCount; i++)
		{
			DlgChargeCell dlgChargeCell = _gridView.GetCell(i) as DlgChargeCell;
			if (dlgChargeCell != null)
			{
				dlgChargeCell.Refresh();
			}
		}
	}

	private void OnJapanLinkBtnClick()
	{
	}
}
