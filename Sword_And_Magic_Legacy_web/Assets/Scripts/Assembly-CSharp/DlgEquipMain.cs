using System.Collections.Generic;

public class DlgEquipMain : DlgPanel
{
	public enum ChildPanelEnum
	{
		equip = 0,
		reinfore = 1,
		forge = 2,
		gem = 3,
		equipSoul = 4,
		count = 5
	}

	public DlgTabView _gridViewTab;

	public UILabel LabelMoney;

	public DlgButton ButtonMoneyAdd;

	public DlgButton HelpBtn;

	private DlgPanel[] _childDlgs;

	private int _curTabIndex { get; set; }

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (ButtonMoneyAdd != null)
		{
			ButtonMoneyAdd.SetOnClickCallback(MoneyAddOnClick);
		}
		string[] array = new string[5];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UEGlobal.GetString("EQUIP_TAB" + (i + 1));
		}
		_childDlgs = new DlgPanel[5];
		_gridViewTab.Init(array, OnSelectTab);
		_gridViewTab.UpdateView(0);
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		CheckEquipReCast(IVTR_TYPE.IVTR_EQUIP_PACK);
		CheckEquipReCast(IVTR_TYPE.IVTR_EQUIPMENT);
	}

	private void CheckEquipReCast(IVTR_TYPE ivtrType)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(ivtrType);
		if (hostPack == null)
		{
			return;
		}
		List<UEIvtrItem> allSlotItems = hostPack.GetAllSlotItems();
		for (int i = 0; i < allSlotItems.Count; i++)
		{
			if (allSlotItems[i] == null || allSlotItems[i].ClassID != IVTR_ITEMCLASS.ICID_EQUIP)
			{
				continue;
			}
			UEIvtrEquip uEIvtrEquip = allSlotItems[i] as UEIvtrEquip;
			if (!uEIvtrEquip.IsReCastComplete())
			{
				DlgEquipRecastConfirm dlgEquipRecastConfirm = UEGlobal.GetUIMan().OpenDialog<DlgEquipRecastConfirm>();
				if (dlgEquipRecastConfirm != null)
				{
					dlgEquipRecastConfirm.SetRecastItem(ivtrType, i);
				}
				break;
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		DisplayMoney();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int num = int.Parse(str);
		if (num >= 0 && num < 5 && _gridViewTab != null)
		{
			_gridViewTab.SelectCell(num);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		DisplayMoney();
		if (_gridViewTab != null)
		{
			if (ButtonMoneyAdd != null)
			{
				ButtonMoneyAdd.Show(_gridViewTab.CurSelectlIndex != 0);
			}
			if (HelpBtn != null)
			{
				HelpBtn.Show(_gridViewTab.CurSelectlIndex == 0);
			}
		}
	}

	public void DisplayMoney()
	{
		if (LabelMoney != null && UEGlobal.GetHostTreasure() != null)
		{
			LabelMoney.text = UEGlobal.GetHostTreasure().GetMoneyStr();
		}
	}

	private void MoneyAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		if (_childDlgs == null)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if (i != index && _childDlgs[i] != null)
			{
				_childDlgs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquip>();
			break;
		case 1:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquipStrengthen>();
			break;
		case 3:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgGemMain>();
			break;
		case 2:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquipForge>();
			break;
		case 4:
			_childDlgs[index] = UEGlobal.GetUIMan().OpenDialog<DlgEquipSoul>();
			break;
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
		for (int i = 0; i < 5; i++)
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
		UEGlobal.GetUIMan().OpenDialog<DlgEquipHelp>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_childDlgs = null;
	}
}
