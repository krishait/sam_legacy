using UnityEngine;

public class DlgShoppingCartMain : DlgPanel
{
	public enum ChildPanelEnum
	{
		SHOPPINGCART = 0,
		COUNT = 1
	}

	public DlgTabView _gridViewTab;

	public UILabel LabelMoney;

	public DlgButton ButtonMoneyAdd;

	public DlgButton HelpBtn;

	public DlgButton BackBtn;

	public UILabel homeCash_Label;

	public DlgButton homeCash_Button;

	public int linkId = 187;

	private DlgPanel[] _childDlgs;

	private UECounter mCounter;

	private const int FRESH_PERIOD = 1000;

	private int _curTabIndex { get; set; }

	public override void OnPostInit()
	{
		base.OnPostInit();
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mCounter.Reset();
		if (ButtonMoneyAdd != null)
		{
			ButtonMoneyAdd.SetOnClickCallback(MoneyAddOnClick);
		}
		if (homeCash_Button != null)
		{
			homeCash_Button.SetOnClickCallback(OnHomeCashButtionClick);
		}
		string[] array = new string[1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("SHOPPINGCART_MAIN_TAB_" + i);
		}
		_childDlgs = new DlgPanel[1];
		if (_gridViewTab != null)
		{
			_gridViewTab.Init(array, OnSelectTab);
			_gridViewTab.UpdateView(0);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		if (BackBtn != null)
		{
			BackBtn.SetOnClickCallback(BackBtnOnClick);
		}
		UpdateHomeCashInfo();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 1 && _gridViewTab != null)
		{
			_gridViewTab.SelectCell(num);
		}
	}

	private void BackBtnOnClick()
	{
		Close();
	}

	private void MoneyAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	private void OnHomeCashButtionClick()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(linkId, string.Empty);
		}
	}

	private void UpdateHomeCashInfo()
	{
		if (LabelMoney != null && UEGlobal.GetHostTreasure() != null)
		{
			LabelMoney.text = UEGlobal.GetHostTreasure().Cash.ToString();
		}
		if (homeCash_Label != null && UEGlobal.GetHostPackSet() != null)
		{
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
			homeCash_Label.text = itemNum.ToString();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (mCounter.IncCounter((uint)cnt))
			{
				UpdateHomeCashInfo();
				mCounter.Reset();
			}
		}
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (_childDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 1; i++)
		{
			if (i != index && _childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		if (index == 0)
		{
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgHomeShoppingCart>();
		}
	}

	public void ShowChild(ChildPanelEnum childType)
	{
		if (_gridViewTab != null)
		{
			_gridViewTab.SelectCell((int)childType);
		}
	}

	public DlgPanel OpenChild(ChildPanelEnum childType)
	{
		_gridViewTab.SelectCell((int)childType);
		return _childDlgs[(int)childType];
	}

	public override void Close()
	{
		base.Close();
		for (int i = 0; i < 1; i++)
		{
			if (_childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
	}

	public DlgGridCell GetTabCell(ChildPanelEnum type)
	{
		if (_gridViewTab != null)
		{
			return _gridViewTab.GetCell((int)type);
		}
		return null;
	}

	private void HelpBtnHandler()
	{
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_childDlgs = null;
	}
}
