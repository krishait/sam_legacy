using System.Collections.Generic;
using System.Text;

public class DlgEquipDecompose : DlgPanel
{
	private class MaterialData
	{
		public uint itemId;

		public int MaxCount;

		public int MinCount;

		public bool isBind;
	}

	public DlgGridView _bagGridView;

	public DlgGridView _materialGridView;

	public DlgCheckBox _professionCheckBox;

	public DlgCheckBox _greenCheckBox;

	public DlgCheckBox _blueCheckBox;

	public DlgCheckBox _purpleCheckBox;

	public DlgButton _decomposeBtn;

	private List<UEIvtrEquip> mEquiplist = new List<UEIvtrEquip>();

	private List<int> mEquipIndex = new List<int>();

	private bool[] checkCondition = new bool[4];

	private List<MaterialData> mCurMaterialList = new List<MaterialData>();

	private Dictionary<int, MaterialData> mMaterialDic = new Dictionary<int, MaterialData>();

	private int mNeedMoney;

	private MERGE_EQUIP_CONFIG mMergeConfig;

	public override void OnInit()
	{
		base.OnInit();
		_professionCheckBox.SetOnCheckCallback(ProfessionCheck);
		_greenCheckBox.SetOnCheckCallback(GreenCheck);
		_blueCheckBox.SetOnCheckCallback(BlueCheck);
		_purpleCheckBox.SetOnCheckCallback(PurpleCheck);
		_decomposeBtn.SetOnClickCallback(DecomposeHandler);
		checkCondition[0] = true;
		checkCondition[1] = true;
		checkCondition[2] = true;
		checkCondition[3] = false;
		mMergeConfig = UEDataUtil.GetMergeEquipConfig();
	}

	public void RefreshData()
	{
		RefreshEquip();
		CheckAllEquipCheck();
		RefreshMatrial();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshData();
		_professionCheckBox.SetChecked(checkCondition[0], false);
		_greenCheckBox.SetChecked(checkCondition[1], false);
		_blueCheckBox.SetChecked(checkCondition[2], false);
		_purpleCheckBox.SetChecked(checkCondition[3], false);
	}

	private void RefreshEquip()
	{
		GetDecomposeEquip();
		_bagGridView.Init(mEquiplist.Count, EquipCellCreate, EquipCellSelect);
		_bagGridView.SetOnLongPressCallback(EquipCellLongPress);
		_bagGridView.UpdateView();
	}

	private void EquipCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.gameObject.GetComponent<DlgInventoryItem>();
		component.SetItem(mEquiplist[index]);
	}

	private void EquipCellSelect(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
		if (!(cellComponent == null))
		{
			bool activeSelf = cellComponent.gameObject.activeSelf;
			cellComponent.gameObject.SetActive(!activeSelf);
			if (activeSelf)
			{
				ReduceMatrial(mEquiplist[index]);
			}
			else
			{
				AddMatrial(mEquiplist[index]);
			}
			RefreshMatrial();
		}
	}

	private void EquipCellLongPress(DlgGridCell cell, int index)
	{
		if (index >= 0 && index < mEquiplist.Count)
		{
			UIUtility.ShowIvtrItemHover(mEquiplist[index]);
		}
	}

	public void SelectEquip(UEIvtrEquip equip)
	{
		for (int i = 0; i < mEquiplist.Count; i++)
		{
			if (mEquiplist[i] != equip)
			{
				continue;
			}
			DlgGridCell cell = _bagGridView.GetCell(i);
			if (!(cell == null))
			{
				UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
				if (!(cellComponent == null) && !cellComponent.gameObject.activeSelf)
				{
					cellComponent.gameObject.SetActive(true);
					AddMatrial(equip);
					RefreshMatrial();
				}
			}
			break;
		}
	}

	private void ProfessionCheck(bool b)
	{
		checkCondition[0] = b;
		CheckAllEquipCheck();
	}

	private void GreenCheck(bool b)
	{
		checkCondition[1] = b;
		CheckAllEquipCheck();
	}

	private void BlueCheck(bool b)
	{
		checkCondition[2] = b;
		CheckAllEquipCheck();
	}

	private void PurpleCheck(bool b)
	{
		checkCondition[3] = b;
		CheckAllEquipCheck();
	}

	private void CheckAllEquipCheck()
	{
		List<DlgGridCell> cellList = _bagGridView.GetCellList();
		if (cellList == null || mEquiplist == null || cellList.Count != mEquiplist.Count)
		{
			return;
		}
		mMaterialDic.Clear();
		mNeedMoney = 0;
		for (int i = 0; i < cellList.Count; i++)
		{
			UISprite cellComponent = cellList[i].GetCellComponent<UISprite>(0);
			bool flag = CheckCondition(mEquiplist[i]);
			cellComponent.gameObject.SetActive(flag);
			if (flag)
			{
				AddMatrial(mEquiplist[i]);
			}
		}
		RefreshMatrial();
	}

	private void AddMatrial(UEIvtrEquip equipItem)
	{
		DATA_TYPE dt;
		EQUIPMENT_DECOMPOSE_CONFIG eQUIPMENT_DECOMPOSE_CONFIG = UEGlobal.GetGame().DataMan.GetData(equipItem.DBEssence.decompose_conf_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPMENT_DECOMPOSE_CONFIG;
		if (eQUIPMENT_DECOMPOSE_CONFIG == null)
		{
			return;
		}
		MaterialData value = null;
		for (int i = 0; i < eQUIPMENT_DECOMPOSE_CONFIG.output_items.Length; i++)
		{
			if (eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_id > 0)
			{
				if (!mMaterialDic.TryGetValue(eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_id, out value))
				{
					value = new MaterialData();
					value.itemId = (uint)eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_id;
					value.MaxCount = 0;
					value.MinCount = 0;
					mMaterialDic.Add(eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_id, value);
				}
				value.MaxCount += eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_count_max;
				value.MinCount += eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_count_min;
				value.isBind = eQUIPMENT_DECOMPOSE_CONFIG.is_bind == 1;
			}
		}
		if (equipItem.DynaData.special_merge_item_num != 0 && mMergeConfig != null)
		{
			if (!mMaterialDic.TryGetValue(mMergeConfig.special_item_id, out value))
			{
				value = new MaterialData();
				value.itemId = (uint)mMergeConfig.special_item_id;
				value.MaxCount = 0;
				value.MinCount = 0;
				mMaterialDic.Add(mMergeConfig.special_item_id, value);
			}
			value.MaxCount += equipItem.DynaData.special_merge_item_num;
			value.MinCount += equipItem.DynaData.special_merge_item_num;
			value.isBind = true;
		}
		mNeedMoney += (int)equipItem.DBEssence.money_decompose;
		AddMaterialByEquipAdvanceInfo(equipItem);
	}

	private void AddMaterialByEquipAdvanceInfo(UEIvtrEquip equipItem)
	{
		if (equipItem == null)
		{
			return;
		}
		UEIvtrEquipAdvance equipAdvanceInfo = equipItem.GetEquipAdvanceInfo();
		if (equipAdvanceInfo == null || !equipAdvanceInfo.CanEquipAdvance())
		{
			return;
		}
		Dictionary<int, int> equipDecomposeReturnMaterialAndAmount = equipAdvanceInfo.GetEquipDecomposeReturnMaterialAndAmount();
		if (equipDecomposeReturnMaterialAndAmount == null)
		{
			return;
		}
		MaterialData value = null;
		Dictionary<int, int>.Enumerator enumerator = equipDecomposeReturnMaterialAndAmount.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Key > 0 && enumerator.Current.Value > 0)
			{
				if (!mMaterialDic.TryGetValue(enumerator.Current.Key, out value))
				{
					value = new MaterialData();
					value.itemId = (uint)enumerator.Current.Key;
					value.MaxCount = 0;
					value.MinCount = 0;
					mMaterialDic.Add(enumerator.Current.Key, value);
				}
				value.MaxCount += enumerator.Current.Value;
				value.MinCount += enumerator.Current.Value;
				value.isBind = true;
			}
		}
	}

	private void ReduceMatrial(UEIvtrEquip equipItem)
	{
		DATA_TYPE dt;
		EQUIPMENT_DECOMPOSE_CONFIG eQUIPMENT_DECOMPOSE_CONFIG = UEGlobal.GetGame().DataMan.GetData(equipItem.DBEssence.decompose_conf_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPMENT_DECOMPOSE_CONFIG;
		if (eQUIPMENT_DECOMPOSE_CONFIG == null)
		{
			return;
		}
		MaterialData value = null;
		for (int i = 0; i < eQUIPMENT_DECOMPOSE_CONFIG.output_items.Length; i++)
		{
			if (eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_id > 0 && mMaterialDic.TryGetValue(eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_id, out value))
			{
				value.MaxCount -= eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_count_max;
				value.MinCount -= eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_count_min;
				if (value.MaxCount <= 0)
				{
					mMaterialDic.Remove(eQUIPMENT_DECOMPOSE_CONFIG.output_items[i].item_id);
				}
			}
		}
		if (equipItem.DynaData.special_merge_item_num > 0 && mMergeConfig != null && mMaterialDic.TryGetValue(mMergeConfig.special_item_id, out value))
		{
			value.MaxCount -= equipItem.DynaData.special_merge_item_num;
			value.MinCount -= equipItem.DynaData.special_merge_item_num;
			if (value.MaxCount <= 0)
			{
				mMaterialDic.Remove(mMergeConfig.special_item_id);
			}
		}
		mNeedMoney -= (int)equipItem.DBEssence.money_decompose;
		ReduceMaterialByEquipAdvanceInfo(equipItem);
	}

	private void ReduceMaterialByEquipAdvanceInfo(UEIvtrEquip equipItem)
	{
		if (equipItem == null)
		{
			return;
		}
		UEIvtrEquipAdvance equipAdvanceInfo = equipItem.GetEquipAdvanceInfo();
		if (equipAdvanceInfo == null || !equipAdvanceInfo.CanEquipAdvance())
		{
			return;
		}
		Dictionary<int, int> equipDecomposeReturnMaterialAndAmount = equipAdvanceInfo.GetEquipDecomposeReturnMaterialAndAmount();
		if (equipDecomposeReturnMaterialAndAmount == null)
		{
			return;
		}
		MaterialData value = null;
		Dictionary<int, int>.Enumerator enumerator = equipDecomposeReturnMaterialAndAmount.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Key > 0 && enumerator.Current.Value > 0 && mMaterialDic.TryGetValue(enumerator.Current.Key, out value))
			{
				value.MaxCount -= enumerator.Current.Value;
				value.MinCount -= enumerator.Current.Value;
				if (value.MaxCount <= 0)
				{
					mMaterialDic.Remove(enumerator.Current.Key);
				}
			}
		}
	}

	private void RefreshMatrial()
	{
		mCurMaterialList.Clear();
		Dictionary<int, MaterialData>.Enumerator enumerator = mMaterialDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			mCurMaterialList.Add(enumerator.Current.Value);
		}
		_materialGridView.Init(mCurMaterialList.Count, MaterialCreate, MaterialSelect);
		_materialGridView.UpdateView();
	}

	private void MaterialCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(mCurMaterialList[index].itemId, 0u, 2);
			uEIvtrItem.SetBind(mCurMaterialList[index].isBind);
			component.SetItem(uEIvtrItem);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(mCurMaterialList[index].MinCount.ToString());
			stringBuilder.Append("~");
			stringBuilder.Append(mCurMaterialList[index].MaxCount.ToString());
			if (component._countLabel != null)
			{
				component._countLabel.text = stringBuilder.ToString();
			}
		}
	}

	private void MaterialSelect(DlgGridCell cell, int index)
	{
		if (index >= 0 && index < mCurMaterialList.Count)
		{
			UIUtility.ShowIvtrItemHover(mCurMaterialList[index].itemId);
		}
	}

	private void GetDecomposeEquip()
	{
		mEquiplist.Clear();
		mEquipIndex.Clear();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		int size = hostPack.GetSize();
		for (int i = 0; i < size; i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null)
			{
				UEIvtrEquip uEIvtrEquip = item as UEIvtrEquip;
				if (uEIvtrEquip != null && uEIvtrEquip.CanDecompose())
				{
					mEquiplist.Add(uEIvtrEquip);
					mEquipIndex.Add(i);
				}
			}
		}
	}

	private bool CheckCondition(UEIvtrEquip equip)
	{
		if (checkCondition[0] && CheckPrefession(equip))
		{
			return true;
		}
		if (checkCondition[1] && CheckQuality(equip, 2))
		{
			return true;
		}
		if (checkCondition[2] && CheckQuality(equip, 3))
		{
			return true;
		}
		if (checkCondition[3] && CheckQuality(equip, 4))
		{
			return true;
		}
		return false;
	}

	private bool CheckPrefession(UEIvtrEquip equip)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		long num = equip.ProfReq & (1 << hostPlayer.Profession);
		if (num == 0 && equip.IsBind())
		{
			return true;
		}
		return false;
	}

	private bool CheckQuality(UEIvtrEquip equip, int quality)
	{
		return equip.Quality == quality;
	}

	private void DecomposeHandler()
	{
		List<DlgGridCell> cellList = _bagGridView.GetCellList();
		List<UEGSC2SDecomposeEquip.EQUIP> list = new List<UEGSC2SDecomposeEquip.EQUIP>();
		for (int i = 0; i < cellList.Count; i++)
		{
			UISprite cellComponent = cellList[i].GetCellComponent<UISprite>(0);
			if (cellComponent != null && cellComponent.gameObject.activeSelf)
			{
				list.Add(new UEGSC2SDecomposeEquip.EQUIP
				{
					tid = mEquiplist[i].Tid,
					index = (short)mEquipIndex[i]
				});
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		if (list.Count > 100)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("DECOMPOSE_TOOMUCH"), 100));
		}
		else if (UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(mNeedMoney, true))
		{
			UEGSC2SDecomposeEquip.EQUIP[] array = new UEGSC2SDecomposeEquip.EQUIP[list.Count];
			for (int j = 0; j < list.Count; j++)
			{
				array[j] = list[j];
			}
			UEC2SCmd.CmdEquipDeCompose(array);
		}
	}

	public void DeComposeResult(UEGSS2CEquipDecompose.PRODUCT[] products)
	{
		RefreshEquip();
		_professionCheckBox.SetChecked(false, false);
		_greenCheckBox.SetChecked(false, false);
		_blueCheckBox.SetChecked(false, false);
		_purpleCheckBox.SetChecked(false, false);
		List<DlgGridCell> cellList = _bagGridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			UISprite cellComponent = cellList[i].GetCellComponent<UISprite>(0);
			if (cellComponent != null)
			{
				cellComponent.gameObject.SetActive(false);
			}
		}
		List<DlgGridCell> cellList2 = _materialGridView.GetCellList();
		for (int j = 0; j < cellList2.Count; j++)
		{
			DlgInventoryItem component = cellList2[j].GetComponent<DlgInventoryItem>();
			if (component == null || component._countLabel == null)
			{
				continue;
			}
			for (int k = 0; k < products.Length; k++)
			{
				if (products[k].tid == mCurMaterialList[j].itemId)
				{
					component._countLabel.text = products[k].count.ToString();
				}
			}
		}
		mMaterialDic.Clear();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mEquiplist = null;
		mEquipIndex = null;
		mCurMaterialList = null;
		mMaterialDic = null;
	}
}
