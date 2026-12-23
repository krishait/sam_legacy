using System.Collections.Generic;
using UnityEngine;

public class DlgEquipCompose : DlgPanel
{
	public struct BAG_EQUIP_ITEM
	{
		public int packIndex;

		public UEIvtrItem ivtrEquip;
	}

	public DlgScrollView _typeView;

	public DlgScrollView _equipView;

	public UILabel _equipName;

	public DlgScrollView _bagView;

	public DlgSimpleGridView _materialView;

	public DlgButton _composeEquipBtn;

	public DlgButton _composeBtn;

	public DlgCheckBox _typeCheck;

	public UILabel _moneyLabel;

	public GameObject _effectNode;

	public string _effectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public UIPlayTween _playTween;

	public DlgCheckBox MaterialCheckbox;

	private UEEqiupForgeMan.EQUIP_LEVEL_ID mCurrentData;

	private List<UEEqiupForgeMan.EQUIP_LEVEL_ID> mEquipTypeList;

	private List<EQUIPMENT_ESSENCE> tempEssenceList;

	private UEHostPlayer hostplayer;

	private DlgGridCell mSelectCell;

	private EQUIPMENT_ESSENCE mSelectEssence;

	private List<UEEqiupForgeMan.COMPOSE_MATERIAL> mMatrialList = new List<UEEqiupForgeMan.COMPOSE_MATERIAL>();

	private bool isEnoughMatrial = true;

	private UEInventory mBagInventory;

	private DlgInventoryItem mDlgItem;

	private UECounter counter;

	private bool mCheckMaterial;

	private List<BAG_EQUIP_ITEM> PackEquipList = new List<BAG_EQUIP_ITEM>();

	public override void OnInit()
	{
		base.OnInit();
		mEquipTypeList = UEEqiupForgeMan.GetInstance().GetMatchEquip();
		hostplayer = UEGlobal.GetHostPlayer();
		_composeBtn.SetOnClickCallback(ComposeHandler);
		_composeEquipBtn.SetOnClickCallback(ComposeEquipClick);
		_materialView.Init(null, OnSelectCell);
		_materialView.UpdateView();
		_typeCheck.SetOnCheckCallback(OnCheck);
		mDlgItem = _composeEquipBtn.GetComponent<DlgInventoryItem>();
		MaterialCheckbox.SetOnCheckCallback(OnMaterialCheck);
		mCurrentData = UEEqiupForgeMan.GetInstance().GetComposeDefaultType();
		RefreshData();
		counter = new UECounter();
		counter.period = 500u;
	}

	public void RefreshData()
	{
		mBagInventory = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		_typeView.Init(mEquipTypeList.Count, OnCreateTypeCell, OnSelectTypeCell);
		_typeView.UpdateView();
		RefreshEquip();
		RefreshMaterial();
		RefreshBagEquip();
		_typeView.Show(false);
		_equipView.Show(true);
		_typeCheck.SetChecked(false, false);
	}

	private void OnCheck(bool b)
	{
		_typeView.Show(b);
		_equipView.Show(!b);
	}

	private void OnMaterialCheck(bool b)
	{
		mCheckMaterial = true;
		RefreshMaterial();
	}

	private void OnCreateTypeCell(DlgGridCell item, int index)
	{
		UILabel cellComponent = item.GetCellComponent<UILabel>(0);
		cellComponent.text = mEquipTypeList[index].name;
	}

	private void OnSelectTypeCell(DlgGridCell item, int index)
	{
		mCurrentData = mEquipTypeList[index];
		RefreshEquip();
		_typeCheck.SetChecked(false);
	}

	private void RefreshEquip()
	{
		tempEssenceList = UEEqiupForgeMan.GetInstance().GetProfessionEquip(mCurrentData);
		if (tempEssenceList != null)
		{
			_equipView.Init(tempEssenceList.Count, OnCreateEquipCell, OnSelectEquipCell);
			_equipView.UpdateView(0);
		}
	}

	private void OnCreateEquipCell(DlgGridCell item, int index)
	{
		if (tempEssenceList != null && tempEssenceList.Count != 0 && tempEssenceList.Count > index)
		{
			DlgEquipComposeItem component = item.gameObject.GetComponent<DlgEquipComposeItem>();
			if (!(component == null))
			{
				component._nameLabel.text = tempEssenceList[index].name;
				component._nameLabel.color = UEUtility.GetQualityColor32(tempEssenceList[index].item_prop.item_quality);
				component.Essence = tempEssenceList[index];
				UEUITools.SetSpriteName(component.EquipMaskSprite, UIUtility.GetEquipDefaultIcon(tempEssenceList[index].equip_mask));
			}
		}
	}

	private void OnSelectEquipCell(DlgGridCell item, int index)
	{
		if (mSelectCell != null && mSelectCell != item)
		{
			mSelectCell.Selected = false;
			mSelectCell = item;
		}
		DlgEquipComposeItem component = item.gameObject.GetComponent<DlgEquipComposeItem>();
		mSelectEssence = component.Essence;
		RefreshMaterial();
		RefreshBagEquip();
	}

	public void RefreshMaterial()
	{
		List<DlgGridCell> cellList = _materialView.GetCellList();
		if (mSelectEssence == null)
		{
			_equipName.gameObject.SetActive(false);
			_composeEquipBtn.Show(false);
			for (int i = 0; i < cellList.Count; i++)
			{
				UISprite cellComponent = cellList[i].GetCellComponent<UISprite>(0);
				if (cellComponent != null)
				{
					cellComponent.gameObject.SetActive(false);
				}
				UISprite cellComponent2 = cellList[i].GetCellComponent<UISprite>(2);
				if (cellComponent2 != null)
				{
					cellComponent2.gameObject.SetActive(false);
				}
				UILabel cellComponent3 = cellList[i].GetCellComponent<UILabel>(1);
				if (cellComponent3 != null)
				{
					cellComponent3.text = string.Empty;
				}
				UISprite cellComponent4 = cellList[i].GetCellComponent<UISprite>(3);
				if (cellComponent4 != null)
				{
					cellComponent4.gameObject.SetActive(false);
				}
			}
			_moneyLabel.text = "0";
			return;
		}
		_moneyLabel.text = mSelectEssence.money_compose.ToString();
		_equipName.gameObject.SetActive(true);
		_composeEquipBtn.Show(true);
		_equipName.text = mSelectEssence.name;
		_equipName.color = UEUtility.GetQualityColor32(mSelectEssence.item_prop.item_quality);
		UEIvtrEquip item = new UEIvtrEquip(mSelectEssence.id, 0u);
		if (mDlgItem != null)
		{
			mDlgItem.SetItem(item);
		}
		DATA_TYPE dt;
		EQUIPMENT_COMPOSE_CONFIG eQUIPMENT_COMPOSE_CONFIG = UEGlobal.GetGame().DataMan.GetData(mSelectEssence.compose_conf_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPMENT_COMPOSE_CONFIG;
		if (eQUIPMENT_COMPOSE_CONFIG == null)
		{
			return;
		}
		int count = mMatrialList.Count;
		mMatrialList.Clear();
		bool materialEnough = false;
		bool alternativeEnough = false;
		bool moneyEnough = false;
		UEEqiupForgeMan.GetInstance().CheckComposeCondition(mSelectEssence, MaterialCheckbox.IsChecked(), true, ref mMatrialList, ref materialEnough, ref alternativeEnough, ref moneyEnough);
		MaterialCheckbox.Show(!materialEnough);
		isEnoughMatrial = materialEnough;
		if (!materialEnough && MaterialCheckbox.IsChecked())
		{
			isEnoughMatrial = alternativeEnough;
		}
		for (int j = 0; j < cellList.Count; j++)
		{
			if (j < mMatrialList.Count)
			{
				onCreateMaterialCell(cellList[j], j);
				cellList[j].gameObject.SetActive(true);
			}
			else
			{
				cellList[j].gameObject.SetActive(false);
			}
		}
		mCheckMaterial = false;
		if (mMatrialList.Count == count)
		{
			return;
		}
		_playTween.StopAll();
		_playTween.onFinished.Clear();
		if (count == 2 || (count == 0 && mMatrialList.Count == 3))
		{
			_playTween.tweenGroup = 2;
			_playTween.ResetTween(true);
			_playTween.Play(true);
		}
		switch (count)
		{
		case 0:
			if (mMatrialList.Count != 2)
			{
				break;
			}
			goto case 3;
		case 3:
			_playTween.tweenGroup = 1;
			_playTween.ResetTween(true);
			_playTween.Play(true);
			break;
		}
	}

	public void RefreshBagEquip()
	{
		PackEquipList.Clear();
		if (mSelectEssence != null && mBagInventory != null)
		{
			List<UEIvtrItem> list = new List<UEIvtrItem>();
			for (int i = 0; i < mBagInventory.GetSize(); i++)
			{
				UEIvtrItem item = mBagInventory.GetItem(i);
				if (item != null && item.Tid == mSelectEssence.id)
				{
					BAG_EQUIP_ITEM item2 = new BAG_EQUIP_ITEM
					{
						packIndex = i,
						ivtrEquip = item
					};
					PackEquipList.Add(item2);
				}
			}
		}
		_bagView.Init(PackEquipList.Count, OnCreateBagItemCell, OnSelectBagItemCell);
		_bagView.UpdateView();
	}

	private void ComposeEquipClick()
	{
		if (mSelectEssence != null)
		{
			UIUtility.ShowIvtrItemHover(mDlgItem.IvtrItem);
		}
	}

	private void OnCreateBagItemCell(DlgGridCell item, int index)
	{
		DlgInventoryItem component = item.GetComponent<DlgInventoryItem>();
		if (!(component == null))
		{
			component.SetItem(PackEquipList[index].ivtrEquip);
		}
	}

	private void OnSelectBagItemCell(DlgGridCell item, int index)
	{
		UIUtility.ShowIvtrItemHover(PackEquipList[index].ivtrEquip, DlgEquipHover.From.OtherOwnEquip, EQUIPMENT_SLOT.INVALID, PackEquipList[index].packIndex);
	}

	private void onCreateMaterialCell(DlgGridCell item, int index)
	{
		UISprite cellComponent = item.GetCellComponent<UISprite>(0);
		UILabel cellComponent2 = item.GetCellComponent<UILabel>(1);
		UISprite cellComponent3 = item.GetCellComponent<UISprite>(2);
		UISprite cellComponent4 = item.GetCellComponent<UISprite>(3);
		if (cellComponent != null)
		{
			cellComponent.gameObject.SetActive(true);
			UEUITools.SetSpriteName(cellComponent, mMatrialList[index].requireItem.GetIconName());
		}
		if (cellComponent3 != null)
		{
			if (mCheckMaterial && cellComponent3.spriteName != mMatrialList[index].requireItem.GetIconName())
			{
				UEUITools.PlayTween(item.gameObject, 10);
			}
			UEUITools.SetSpriteName(cellComponent3, mMatrialList[index].requireItem.GetIconName());
		}
		if (cellComponent2 != null)
		{
			cellComponent2.gameObject.SetActive(true);
			cellComponent2.text = string.Format("{0}/{1}", mMatrialList[index].bagCount, mMatrialList[index].needCount);
			if (mMatrialList[index].bagCount < mMatrialList[index].needCount)
			{
				cellComponent2.color = Color.red;
			}
			else
			{
				cellComponent2.color = mMatrialList[index].requireItem.GetNameColor();
			}
		}
		if (cellComponent4 != null)
		{
			uint levelPathId = mMatrialList[index].requireItem.GetLevelPathId();
			if (levelPathId == 0)
			{
				cellComponent4.gameObject.SetActive(false);
				return;
			}
			cellComponent4.gameObject.SetActive(true);
			UEUITools.SetSpriteName(cellComponent4, UIUtility.GetSpNameById(levelPathId));
		}
	}

	private void ComposeHandler()
	{
		if (mSelectEssence == null || UEGlobal.GetHostTreasure() == null || !UEGlobal.GetHostTreasure().CheckMoney(mSelectEssence.money_compose, true))
		{
			return;
		}
		if (!isEnoughMatrial)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("COMPOSE_NOTENOUGH_MATRIAL"));
			return;
		}
		uint[] array = new uint[mMatrialList.Count];
		for (int i = 0; i < mMatrialList.Count; i++)
		{
			array[i] = mMatrialList[i].requireItem.Tid;
		}
		UEC2SCmd.CmdEquipCompose(mSelectEssence.id, array);
	}

	public void ComposeResult(uint tid)
	{
		if (tid != mSelectEssence.id)
		{
			return;
		}
		_playTween.StopAll();
		if (mMatrialList.Count == 2)
		{
			_playTween.tweenGroup = 4;
		}
		else if (mMatrialList.Count == 3)
		{
			_playTween.tweenGroup = 3;
		}
		for (int i = 0; i < _materialView.GetCellCount(); i++)
		{
			UISprite cellComponent = _materialView.GetCell(i).GetCellComponent<UISprite>(2);
			if (cellComponent != null)
			{
				cellComponent.gameObject.SetActive(true);
			}
		}
		_playTween.ResetTween(true);
		_playTween.onFinished.Clear();
		_playTween.onFinished.Add(new EventDelegate(ComposeTweenResult));
		_playTween.Play(true);
		RefreshMaterial();
	}

	private void ComposeTweenResult()
	{
		_playTween.ResetTween(true);
		for (int i = 0; i < _materialView.GetCellCount(); i++)
		{
			UISprite cellComponent = _materialView.GetCell(i).GetCellComponent<UISprite>(2);
			if (cellComponent != null)
			{
				cellComponent.gameObject.SetActive(false);
			}
		}
		UEGlobal.AddUIEffect(_effectPath, _effectNode.transform);
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (index >= 0 && mMatrialList.Count > 0 && index < mMatrialList.Count)
		{
			UIUtility.ShowIvtrItemHover(mMatrialList[index].requireItem);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (counter != null && counter.IncCounter(cnt))
		{
			CheckEquipList();
			CheckOther();
		}
	}

	private void CheckEquipList()
	{
		if (tempEssenceList == null || mCurrentData == null)
		{
			return;
		}
		int defaultEquipLv = UEEqiupForgeMan.GetInstance().GetDefaultEquipLv();
		if (mCurrentData.level > defaultEquipLv)
		{
			return;
		}
		List<UEEqiupForgeMan.COMPOSE_MATERIAL> materialList = null;
		bool materialEnough = false;
		bool alternativeEnough = false;
		bool moneyEnough = false;
		for (int i = 0; i < tempEssenceList.Count; i++)
		{
			UEEqiupForgeMan.GetInstance().CheckComposeCondition(tempEssenceList[i], true, false, ref materialList, ref materialEnough, ref alternativeEnough, ref moneyEnough);
			DlgGridCell cell = _equipView.GetCell(i);
			if (cell == null)
			{
				continue;
			}
			if ((materialEnough || alternativeEnough) && moneyEnough)
			{
				if (UERedPointEquipCompose.IsBetterEquipment(tempEssenceList[i]))
				{
					cell.ShowRedPoint(true);
				}
				else
				{
					cell.ShowRedPoint(false);
				}
			}
			else
			{
				cell.ShowRedPoint(false);
			}
		}
	}

	private void CheckOther()
	{
		int defaultEquipLv = UEEqiupForgeMan.GetInstance().GetDefaultEquipLv();
		List<UEEqiupForgeMan.EQUIP_LEVEL_ID> equipList = UEEqiupForgeMan.GetInstance().EquipList;
		if (equipList == null)
		{
			return;
		}
		bool isShow = false;
		for (int i = 0; i < equipList.Count; i++)
		{
			if (equipList[i].level > defaultEquipLv)
			{
				TypeViewCellRedPoint(i, false);
				continue;
			}
			List<EQUIPMENT_ESSENCE> professionEquip = UEEqiupForgeMan.GetInstance().GetProfessionEquip(equipList[i]);
			if (professionEquip == null)
			{
				continue;
			}
			List<UEEqiupForgeMan.COMPOSE_MATERIAL> materialList = null;
			bool materialEnough = false;
			bool alternativeEnough = false;
			bool moneyEnough = false;
			for (int j = 0; j < professionEquip.Count; j++)
			{
				UEEqiupForgeMan.GetInstance().CheckComposeCondition(professionEquip[j], true, false, ref materialList, ref materialEnough, ref alternativeEnough, ref moneyEnough);
				if ((materialEnough || alternativeEnough) && moneyEnough)
				{
					if (UERedPointEquipCompose.IsBetterEquipment(professionEquip[j]))
					{
						TypeViewCellRedPoint(i, true);
						if (mCurrentData != null && equipList[i].id != mCurrentData.id)
						{
							isShow = true;
						}
						break;
					}
					TypeViewCellRedPoint(i, false);
				}
				else
				{
					TypeViewCellRedPoint(i, false);
				}
			}
		}
		if (_typeCheck != null)
		{
			_typeCheck.ShowRedPoint(isShow);
		}
	}

	private void TypeViewCellRedPoint(int index, bool isShow)
	{
		if (_typeView != null)
		{
			DlgGridCell cell = _typeView.GetCell(index);
			if (cell != null)
			{
				cell.ShowRedPoint(isShow);
			}
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int result;
		if (string.IsNullOrEmpty(str) || !int.TryParse(str, out result) || mEquipTypeList == null)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < mEquipTypeList.Count; i++)
		{
			List<EQUIPMENT_ESSENCE> professionEquip = UEEqiupForgeMan.GetInstance().GetProfessionEquip(mEquipTypeList[i]);
			for (int j = 0; j < professionEquip.Count; j++)
			{
				if (professionEquip[j].id == result)
				{
					num = j;
					break;
				}
			}
			if (num != -1)
			{
				num2 = i;
				break;
			}
		}
		if (num != -1 && num2 != -1)
		{
			mCurrentData = mEquipTypeList[num2];
			RefreshEquip();
			if (_equipView != null)
			{
				_equipView.SelectCell(num);
				_equipView.ScrollToCell(num);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mEquipTypeList = null;
		tempEssenceList = null;
		mMatrialList = null;
	}
}
