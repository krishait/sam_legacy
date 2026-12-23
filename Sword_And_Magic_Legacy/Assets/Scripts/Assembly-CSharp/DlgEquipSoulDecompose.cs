using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgEquipSoulDecompose : DlgPanel
{
	public class EquipSoulInfo
	{
		public int Solt;

		public UEIvtrEquipSoul EquipSoul;

		public bool IsChecked;

		public IVTR_TYPE IvtrType;
	}

	public enum filter_type
	{
		star = 0,
		type = 1
	}

	public class DecmoposeResultItem
	{
		public uint ItemId;

		public int Count;
	}

	public DlgCheckBox StarCheckBox;

	public DlgCheckBox TypeCheckBox;

	public DlgScrollView StarView;

	public DlgScrollView TypeView;

	public DlgScrollView SoulView;

	public DlgScrollView ResultView;

	public DlgButton DecomposeBtn;

	public GameObject FirstNode;

	public GameObject EndNode;

	private List<EquipSoulInfo> mPackSoulLst = new List<EquipSoulInfo>();

	private filter_type mFilterType;

	private List<bool> mFilterInfo = new List<bool>();

	private Dictionary<uint, int> DecomposeResult = new Dictionary<uint, int>();

	private List<DecmoposeResultItem> mDeResLst = new List<DecmoposeResultItem>();

	private UECounter mtickCounter;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (DecomposeBtn != null)
		{
			DecomposeBtn.SetOnClickCallback(DecomposeOnClick);
		}
		if (StarCheckBox != null)
		{
			StarCheckBox.SetOnCheckCallback(StarCheckCallBack);
		}
		if (TypeCheckBox != null)
		{
			TypeCheckBox.SetOnCheckCallback(TypeCheckCallBack);
		}
		if (StarView != null)
		{
			StarView.Init(UEDataUtil.GetSpecialIDConfig().equip_soul_open_max_star + 1, StarCellCreate, StarCellSelect);
			StarView.UpdateView();
		}
		if (TypeView != null)
		{
			TypeView.Init(10, TypeCellCreate, TypeCellSelect);
			TypeView.UpdateView();
		}
		RefreshPackEquipSoul();
		if (StarCheckBox != null)
		{
			StarCheckBox.SetChecked(true);
		}
		mtickCounter = new UECounter();
		mtickCounter.period = 300u;
		RefreshArrow();
	}

	private void RefreshPackEquipSoul()
	{
		mPackSoulLst.Clear();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null && item.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL)
			{
				EquipSoulInfo equipSoulInfo = new EquipSoulInfo();
				equipSoulInfo.Solt = i;
				equipSoulInfo.EquipSoul = item as UEIvtrEquipSoul;
				equipSoulInfo.IsChecked = false;
				equipSoulInfo.IvtrType = IVTR_TYPE.IVTR_EQUIP_PACK;
				mPackSoulLst.Add(equipSoulInfo);
			}
		}
		mPackSoulLst.Sort(SoulSort);
		if (SoulView != null)
		{
			SoulView.Init(mPackSoulLst.Count, SoulCellCreate, SoulCellSelect);
			SoulView.SetOnLongPressCallback(SoulCellLongPress);
			SoulView.UpdateView();
		}
	}

	private int SoulSort(EquipSoulInfo soulA, EquipSoulInfo soulB)
	{
		if (soulA.EquipSoul == null || soulB.EquipSoul == null)
		{
			return 0;
		}
		if (mFilterType == filter_type.star)
		{
			if (soulA.EquipSoul.Star > soulB.EquipSoul.Star)
			{
				return 1;
			}
			if (soulA.EquipSoul.Star < soulB.EquipSoul.Star)
			{
				return -1;
			}
			if (soulA.EquipSoul.GetInlayPartIndex() > soulB.EquipSoul.GetInlayPartIndex())
			{
				return 1;
			}
			if (soulA.EquipSoul.GetInlayPartIndex() < soulB.EquipSoul.GetInlayPartIndex())
			{
				return -1;
			}
		}
		else
		{
			if (soulA.EquipSoul.GetInlayPartIndex() > soulB.EquipSoul.GetInlayPartIndex())
			{
				return 1;
			}
			if (soulA.EquipSoul.GetInlayPartIndex() < soulB.EquipSoul.GetInlayPartIndex())
			{
				return -1;
			}
			if (soulA.EquipSoul.Star > soulB.EquipSoul.Star)
			{
				return 1;
			}
			if (soulA.EquipSoul.Star < soulB.EquipSoul.Star)
			{
				return -1;
			}
		}
		if (soulA.EquipSoul.GetScore() > soulB.EquipSoul.GetScore())
		{
			return -1;
		}
		if (soulA.EquipSoul.GetScore() < soulB.EquipSoul.GetScore())
		{
			return 1;
		}
		if (soulA.EquipSoul.GetReinforceLv() > soulB.EquipSoul.GetReinforceLv())
		{
			return -1;
		}
		if (soulA.EquipSoul.GetReinforceLv() < soulB.EquipSoul.GetReinforceLv())
		{
			return 1;
		}
		if (soulA.EquipSoul.Tid > soulB.EquipSoul.Tid)
		{
			return -1;
		}
		if (soulA.EquipSoul.Tid < soulB.EquipSoul.Tid)
		{
			return 1;
		}
		return 0;
	}

	private void SoulCellCreate(DlgGridCell cell, int index)
	{
		DlgEquipSoulItem cellComponent = cell.GetCellComponent<DlgEquipSoulItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(mPackSoulLst[index].EquipSoul);
		}
		DlgCheckBox cellComponent2 = cell.GetCellComponent<DlgCheckBox>(1);
		if (cellComponent2 != null)
		{
			cellComponent2.SetChecked(false, false);
		}
	}

	private void SoulCellSelect(DlgGridCell cell, int index)
	{
		DlgCheckBox cellComponent = cell.GetCellComponent<DlgCheckBox>(1);
		if (!(cellComponent != null))
		{
			return;
		}
		cellComponent.SetChecked(!cellComponent.IsChecked(), false);
		bool isChecked = cellComponent.IsChecked();
		if (index < mPackSoulLst.Count)
		{
			EquipSoulInfo equipSoulInfo = mPackSoulLst[index];
			if (equipSoulInfo != null)
			{
				equipSoulInfo.IsChecked = isChecked;
			}
			ChangeResultItem(equipSoulInfo);
			RefreshResultView();
		}
	}

	private void SoulCellLongPress(DlgGridCell cell, int index)
	{
		if (mPackSoulLst != null && index < mPackSoulLst.Count)
		{
			EquipSoulInfo equipSoulInfo = mPackSoulLst[index];
			UIUtility.ShowIvtrItemHover(equipSoulInfo.EquipSoul);
		}
	}

	private void StarCheckCallBack(bool check)
	{
		if (TypeCheckBox != null)
		{
			TypeCheckBox.SetChecked(!check, false);
		}
		if (TypeView != null)
		{
			TypeView.Show(!check);
		}
		if (StarView != null)
		{
			StarView.Show(check);
		}
		if (check)
		{
			mFilterType = filter_type.star;
		}
		else
		{
			mFilterType = filter_type.type;
		}
		RefreshPackEquipSoul();
		FilterChange();
	}

	private void TypeCheckCallBack(bool check)
	{
		if (StarCheckBox != null)
		{
			StarCheckBox.SetChecked(!check, false);
		}
		if (StarView != null)
		{
			StarView.Show(!check);
		}
		if (TypeView != null)
		{
			TypeView.Show(check);
		}
		if (check)
		{
			mFilterType = filter_type.type;
		}
		else
		{
			mFilterType = filter_type.star;
		}
		RefreshPackEquipSoul();
		FilterChange();
	}

	private void FilterChange()
	{
		if (mFilterType == filter_type.star && StarView != null)
		{
			int cellCount = StarView.GetCellCount();
			mFilterInfo.Clear();
			for (int i = 0; i < cellCount; i++)
			{
				DlgGridCell cell = StarView.GetCell(i);
				if (cell != null)
				{
					DlgCheckBox cellComponent = cell.GetCellComponent<DlgCheckBox>(0);
					if (cellComponent != null)
					{
						cellComponent.SetChecked(false, false);
					}
					mFilterInfo.Add(false);
				}
			}
		}
		else if (mFilterType == filter_type.type && TypeView != null)
		{
			int cellCount2 = TypeView.GetCellCount();
			mFilterInfo.Clear();
			for (int j = 0; j < cellCount2; j++)
			{
				DlgGridCell cell2 = TypeView.GetCell(j);
				if (cell2 != null)
				{
					DlgCheckBox cellComponent2 = cell2.GetCellComponent<DlgCheckBox>(0);
					if (cellComponent2 != null)
					{
						cellComponent2.SetChecked(false, false);
					}
					mFilterInfo.Add(false);
				}
			}
		}
		RefreshSoulCheck(0);
	}

	private void StarCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(1);
		UISprite cellComponent2 = cell.GetCellComponent<UISprite>(2);
		if (index == 0)
		{
			if (cellComponent != null)
			{
				cellComponent.gameObject.SetActive(false);
			}
			if (cellComponent2 != null)
			{
				cellComponent2.gameObject.SetActive(true);
			}
			return;
		}
		if (cellComponent != null)
		{
			cellComponent.gameObject.SetActive(true);
			cellComponent.text = string.Format(UEGlobal.GetString("EQUIP_SOUL_PROP_STAR"), index);
		}
		if (cellComponent2 != null)
		{
			cellComponent2.gameObject.SetActive(false);
		}
	}

	private void StarCellSelect(DlgGridCell cell, int index)
	{
		bool flag = false;
		if (index < mFilterInfo.Count)
		{
			flag = !mFilterInfo[index];
		}
		SetCellCheck(index, flag, filter_type.star);
		if (index == 0)
		{
			for (int i = 1; i < mFilterInfo.Count; i++)
			{
				SetCellCheck(i, mFilterInfo[0], filter_type.star);
			}
		}
		else if (!flag)
		{
			SetCellCheck(0, false, filter_type.star);
		}
		RefreshSoulCheck(index);
	}

	private void TypeCellCreate(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(1);
		if (index == 0)
		{
			UEUITools.SetSpriteName(cellComponent, "Equip_Soul_All");
			return;
		}
		int num = index - 1;
		UEUITools.SetSpriteName(cellComponent, UIUtility.GetEquipDefaultIcon((uint)(1 << num)));
	}

	private void TypeCellSelect(DlgGridCell cell, int index)
	{
		bool flag = false;
		if (index < mFilterInfo.Count)
		{
			flag = !mFilterInfo[index];
		}
		SetCellCheck(index, flag, filter_type.type);
		if (index == 0)
		{
			for (int i = 1; i < mFilterInfo.Count; i++)
			{
				SetCellCheck(i, mFilterInfo[0], filter_type.type);
			}
		}
		else if (!flag)
		{
			SetCellCheck(0, false, filter_type.type);
		}
		RefreshSoulCheck(index);
	}

	private void SetCellCheck(int index, bool ischeck, filter_type filterType)
	{
		DlgGridCell dlgGridCell = null;
		if (filterType == filter_type.star && StarView != null)
		{
			dlgGridCell = StarView.GetCell(index);
		}
		else if (filterType == filter_type.type && TypeView != null)
		{
			dlgGridCell = TypeView.GetCell(index);
		}
		if (dlgGridCell != null)
		{
			DlgCheckBox cellComponent = dlgGridCell.GetCellComponent<DlgCheckBox>(0);
			if (cellComponent != null)
			{
				cellComponent.SetChecked(ischeck);
			}
			if (index < mFilterInfo.Count)
			{
				mFilterInfo[index] = ischeck;
			}
		}
	}

	private void RefreshSoulCheck(int checkIndex)
	{
		for (int i = 0; i < mPackSoulLst.Count; i++)
		{
			bool isChecked = false;
			if (mFilterType == filter_type.star)
			{
				if (checkIndex > 0)
				{
					if (mPackSoulLst[i].EquipSoul.Star != checkIndex)
					{
						continue;
					}
					isChecked = mFilterInfo[checkIndex];
				}
				else if (mFilterInfo.Count > 0)
				{
					isChecked = mFilterInfo[0];
				}
			}
			else if (mFilterType == filter_type.type)
			{
				if (checkIndex > 0)
				{
					int num = checkIndex - 1;
					int num2 = 0;
					num2 = ((num != 8 && num != 9) ? (1 << num) : 768);
					if ((mPackSoulLst[i].EquipSoul.GetInlayMask() & num2) == 0)
					{
						continue;
					}
					isChecked = mFilterInfo[checkIndex];
				}
				else if (mFilterInfo.Count > 0)
				{
					isChecked = mFilterInfo[0];
				}
			}
			mPackSoulLst[i].IsChecked = isChecked;
			if (!(SoulView != null))
			{
				continue;
			}
			DlgGridCell cell = SoulView.GetCell(i);
			if (cell != null)
			{
				DlgCheckBox cellComponent = cell.GetCellComponent<DlgCheckBox>(1);
				if (cellComponent != null)
				{
					cellComponent.SetChecked(isChecked, false);
				}
			}
		}
		RefreshResult();
	}

	private void RefreshResult()
	{
		DecomposeResult.Clear();
		for (int i = 0; i < mPackSoulLst.Count; i++)
		{
			if (mPackSoulLst[i].IsChecked)
			{
				ChangeResultItem(mPackSoulLst[i]);
			}
		}
		RefreshResultView();
	}

	private void ChangeResultItem(EquipSoulInfo soulInfo)
	{
		if (soulInfo == null)
		{
			return;
		}
		uint id_decompose_conf = soulInfo.EquipSoul.DBEssence.id_decompose_conf;
		DATA_TYPE dt;
		EQUIPSOUL_DECOMPOSE_CONFIG eQUIPSOUL_DECOMPOSE_CONFIG = UEGlobal.GetDataMan().GetData(id_decompose_conf, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPSOUL_DECOMPOSE_CONFIG;
		if (eQUIPSOUL_DECOMPOSE_CONFIG == null)
		{
			return;
		}
		int reinforceLv = soulInfo.EquipSoul.GetReinforceLv();
		if (reinforceLv < 0 || reinforceLv >= eQUIPSOUL_DECOMPOSE_CONFIG.decomposeInfos.Length)
		{
			return;
		}
		for (int i = 0; i < eQUIPSOUL_DECOMPOSE_CONFIG.decomposeInfos[reinforceLv].items.Length; i++)
		{
			uint decompose_item_id = eQUIPSOUL_DECOMPOSE_CONFIG.decomposeInfos[reinforceLv].items[i].decompose_item_id;
			int decompose_item_num = (int)eQUIPSOUL_DECOMPOSE_CONFIG.decomposeInfos[reinforceLv].items[i].decompose_item_num;
			if (decompose_item_id == 0 || decompose_item_num == 0)
			{
				continue;
			}
			int num = 0;
			if (soulInfo.IsChecked)
			{
				if (!DecomposeResult.ContainsKey(decompose_item_id))
				{
					DecomposeResult[decompose_item_id] = 0;
				}
				num = decompose_item_num + DecomposeResult[decompose_item_id];
				DecomposeResult[decompose_item_id] = num;
			}
			else if (DecomposeResult.ContainsKey(decompose_item_id))
			{
				num = DecomposeResult[decompose_item_id] - decompose_item_num;
				if (num <= 0)
				{
					DecomposeResult.Remove(decompose_item_id);
					if (num < 0)
					{
						UELogMan.LogWarning("reduce equipSoulDecompose result, final < 0");
					}
				}
				else
				{
					DecomposeResult[decompose_item_id] = num;
				}
			}
			else
			{
				UELogMan.LogWarning("reduce equipSoulDecompose result, why no result");
			}
		}
	}

	private void RefreshResultView()
	{
		mDeResLst.Clear();
		Dictionary<uint, int>.Enumerator enumerator = DecomposeResult.GetEnumerator();
		while (enumerator.MoveNext())
		{
			DecmoposeResultItem decmoposeResultItem = new DecmoposeResultItem();
			decmoposeResultItem.ItemId = enumerator.Current.Key;
			decmoposeResultItem.Count = enumerator.Current.Value;
			mDeResLst.Add(decmoposeResultItem);
		}
		if (ResultView != null)
		{
			ResultView.Init(mDeResLst.Count, ResultCellCreate, ResultCellSelect);
			ResultView.UpdateView();
		}
	}

	private void ResultCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(UEDataUtil.GetIvrtInfo(mDeResLst[index].ItemId), mDeResLst[index].Count);
		}
	}

	private void ResultCellSelect(DlgGridCell cell, int index)
	{
	}

	private void DecomposeOnClick()
	{
		List<UEGSC2SEquipSoulDecompose.decompose_info> list = new List<UEGSC2SEquipSoulDecompose.decompose_info>();
		for (int i = 0; i < mPackSoulLst.Count; i++)
		{
			if (mPackSoulLst[i] != null && mPackSoulLst[i].IsChecked)
			{
				list.Add(new UEGSC2SEquipSoulDecompose.decompose_info
				{
					index = (short)mPackSoulLst[i].Solt,
					tid = mPackSoulLst[i].EquipSoul.Tid
				});
			}
		}
		if (list.Count == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_DECOMPOSE_ERR_NO"));
		}
		else
		{
			UEC2SCmd.EquipSoulDecompose(list);
		}
	}

	public void DecomposeRe()
	{
		for (int i = 0; i < mFilterInfo.Count; i++)
		{
			SetCellCheck(i, false, mFilterType);
		}
		RefreshPackEquipSoul();
		RefreshResult();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mtickCounter != null)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mtickCounter.IncCounter(cnt))
			{
				mtickCounter.Reset();
				RefreshArrow();
			}
		}
	}

	private void RefreshArrow()
	{
		bool flag = false;
		bool flag2 = false;
		if (StarView != null && StarView.IsShow())
		{
			DlgGridCell cell = StarView.GetCell(0);
			if (cell != null)
			{
				flag = StarView.IsCellInView(cell);
			}
			DlgGridCell cell2 = StarView.GetCell(StarView.GetCellCount() - 1);
			if (cell2 != null)
			{
				flag2 = StarView.IsCellInView(cell2);
			}
		}
		else if (TypeView != null && TypeView.IsShow())
		{
			DlgGridCell cell3 = TypeView.GetCell(0);
			if (cell3 != null)
			{
				flag = TypeView.IsCellInView(cell3);
			}
			DlgGridCell cell4 = TypeView.GetCell(TypeView.GetCellCount() - 1);
			if (cell4 != null)
			{
				flag2 = TypeView.IsCellInView(cell4);
			}
		}
		if (FirstNode != null)
		{
			FirstNode.SetActive(!flag);
		}
		if (EndNode != null)
		{
			EndNode.SetActive(!flag2);
		}
	}
}
