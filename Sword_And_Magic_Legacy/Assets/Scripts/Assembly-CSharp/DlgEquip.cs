using System.Collections.Generic;
using UnityEngine;

public class DlgEquip : DlgPanel
{
	public DlgButton _playerPropBtn;

	public DlgSimpleTabView _tabView;

	public GameObject _propStatic;

	public GameObject _equipBag;

	public DlgScrollView _equipBagScrollView;

	public DlgSimpleGridView _simpleGridView;

	private DlgInventoryItem[] mItemCells;

	public UILabel _powerLabel;

	public UILabel _hpLabel;

	public UILabel _dmgLabel;

	public UILabel _defLabel;

	public UILabel _fightPowerLabel;

	public DlgButton _fightPowerUpBtn;

	public List<UILabel> AttrLabel = new List<UILabel>();

	public override void OnInit()
	{
		base.OnInit();
		if (_playerPropBtn != null)
		{
			_playerPropBtn.SetOnClickCallback(PlayerPropBtnOnClick);
		}
		if (_tabView != null)
		{
			_tabView.Init(SelectCellBack);
			_tabView.UpdateView(1);
		}
		if (_fightPowerUpBtn != null)
		{
			_fightPowerUpBtn.SetOnClickCallback(FightPowerUpBtnClick);
		}
		UpdateShow();
	}

	private void SelectCellBack(DlgGridCell cell, int index)
	{
		if (_equipBag != null && _propStatic != null)
		{
			switch (index)
			{
			case 0:
				_equipBag.SetActive(false);
				_propStatic.SetActive(true);
				break;
			case 1:
				_equipBag.SetActive(true);
				_propStatic.SetActive(false);
				break;
			}
			UpdateShow();
		}
	}

	private void OnCellCreate(DlgGridCell cell, int index)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack == null)
		{
			return;
		}
		List<KeyValuePair<int, UEIvtrItem>> allItemAndIndex = hostPack.GetAllItemAndIndex();
		if (cell != null && allItemAndIndex != null)
		{
			DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
			if (index < mItemCells.LongLength && component != null)
			{
				mItemCells[index] = component;
				mItemCells[index].SetItem(allItemAndIndex[index].Value);
			}
		}
	}

	private void OnCellSelect(DlgGridCell cell, int index)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack == null)
		{
			return;
		}
		List<KeyValuePair<int, UEIvtrItem>> allItemAndIndex = hostPack.GetAllItemAndIndex();
		if (cell != null && allItemAndIndex != null && index < mItemCells.LongLength && mItemCells[index] != null && mItemCells[index].IvtrItem != null)
		{
			mItemCells[index].IvtrItem.ShowNewTag = false;
			mItemCells[index].ReFreshFlag();
			if (allItemAndIndex.Count > index && allItemAndIndex[index].Value == mItemCells[index].IvtrItem)
			{
				UIUtility.ShowIvtrItemHover(mItemCells[index].IvtrItem, DlgEquipHover.From.EquipPack, EQUIPMENT_SLOT.INVALID, allItemAndIndex[index].Key);
			}
			else
			{
				UpdateShow();
			}
		}
	}

	private void FightPowerUpBtnClick()
	{
		DlgFightPointTip dlgFightPointTip = UEGlobal.GetUIMan().OpenDialog<DlgFightPointTip>();
	}

	private void PlayerPropBtnOnClick()
	{
		DlgPlayerProp dlgPlayerProp = UEGlobal.GetUIMan().OpenDialog<DlgPlayerProp>();
		if (dlgPlayerProp != null)
		{
			dlgPlayerProp.SetDisplayMode(DlgPlayerProp.PropDisplayMode.Host);
		}
	}

	public void UpdateShow(bool forceUpdate = false)
	{
		if (_simpleGridView != null)
		{
			_simpleGridView.Init(OnInitGridCell, OnSelectGridCell);
			_simpleGridView.UpdateView();
		}
		if (_propStatic != null && _propStatic.activeInHierarchy)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && hostPlayer.ExtProp != null && AttrLabel != null)
			{
				if (AttrLabel.Count < 10)
				{
					return;
				}
				AttrLabel[0].text = hostPlayer.MaxHP.ToString();
				AttrLabel[1].text = hostPlayer.ExtProp.dmgHigh.ToString();
				AttrLabel[2].text = hostPlayer.ExtProp.def.ToString();
				AttrLabel[3].text = hostPlayer.ExtProp.attack.ToString();
				AttrLabel[4].text = hostPlayer.ExtProp.armor.ToString();
				AttrLabel[5].text = hostPlayer.ExtProp.luckDmgRate.ToString();
				AttrLabel[6].text = hostPlayer.ExtProp.critRate.ToString();
				AttrLabel[7].text = hostPlayer.ExtProp.impairCritRate.ToString();
				AttrLabel[8].text = hostPlayer.ExtProp.critDmgRatio * 100f + "%";
				AttrLabel[9].text = hostPlayer.ExtProp.impairCritDmgRatio * 100f + "%";
			}
			if (_fightPowerLabel != null)
			{
				_fightPowerLabel.text = hostPlayer.FightPower.ToString();
			}
		}
		else
		{
			if (!(_equipBag != null) || (!_equipBag.activeInHierarchy && !forceUpdate))
			{
				return;
			}
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
			if (hostPack == null)
			{
				return;
			}
			List<KeyValuePair<int, UEIvtrItem>> allItemAndIndex = hostPack.GetAllItemAndIndex();
			if (allItemAndIndex != null)
			{
				mItemCells = new DlgInventoryItem[allItemAndIndex.Count];
				if (_equipBagScrollView != null)
				{
					_equipBagScrollView.Init(allItemAndIndex.Count, OnCellCreate, OnCellSelect);
					_equipBagScrollView.UpdateView();
				}
			}
		}
	}

	private void OnInitGridCell(DlgGridCell cell, int index)
	{
		if (cell == null)
		{
			return;
		}
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (!(component != null))
		{
			return;
		}
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			UEIvtrItem item = hostEquipment.GetItem(index);
			if (item != null)
			{
				component.SetItem(index, DlgInventoryItem.State.Occupied, item);
			}
			else
			{
				component.SetItem(index, DlgInventoryItem.State.Empty);
			}
		}
	}

	private void OnSelectGridCell(DlgGridCell cell, int index)
	{
		if (!(cell == null))
		{
			DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
			if (component != null)
			{
				UIUtility.ShowIvtrItemHover(component.IvtrItem, DlgEquipHover.From.Equipment, (EQUIPMENT_SLOT)index);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mItemCells = null;
	}
}
