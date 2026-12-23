using System.Collections.Generic;

public class DlgEquipSoulFilterBase : DlgPanel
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

	public DlgCheckBox StarCheckBox;

	public DlgCheckBox TypeCheckBox;

	public DlgGridView StarView;

	public DlgGridView TypeView;

	public DlgScrollView SoulView;

	protected List<EquipSoulInfo> mPackSoulLst = new List<EquipSoulInfo>();

	protected filter_type mFilterType;

	protected List<bool> mFilterInfo = new List<bool>();

	public override void OnPostInit()
	{
		base.OnPostInit();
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
			StarView.Init(UEIvtrEquipSoul.MAX_STAR, StarCellCreate, StarCellSelect);
			StarView.UpdateView();
		}
		if (TypeView != null)
		{
			TypeView.Init(UEIvtrEquipSoul.MAX_STAR, TypeCellCreate, TypeCellSelect);
			TypeView.UpdateView();
		}
		GetPackEquipSoul();
		if (SoulView != null)
		{
			SoulView.Init(mPackSoulLst.Count, SoulCellCreate, SoulCellSelect);
			SoulView.UpdateView();
		}
	}

	protected virtual void GetPackEquipSoul()
	{
	}

	protected virtual void StarCheckCallBack(bool check)
	{
		if (TypeCheckBox != null)
		{
			TypeCheckBox.SetChecked(!check, false);
		}
		if (TypeView != null)
		{
			TypeView.Show(false);
		}
		if (StarView != null)
		{
			StarView.Show(true);
		}
		mFilterType = filter_type.star;
	}

	protected virtual void TypeCheckCallBack(bool check)
	{
		if (StarCheckBox != null)
		{
			StarCheckBox.SetChecked(!check, false);
		}
		if (StarView != null)
		{
			StarView.Show(false);
		}
		if (TypeView != null)
		{
			TypeView.Show(true);
		}
		mFilterType = filter_type.type;
	}

	private void StarCellCreate(DlgGridCell cell, int index)
	{
	}

	private void StarCellSelect(DlgGridCell cell, int index)
	{
		DlgCheckBox cellComponent = cell.GetCellComponent<DlgCheckBox>(0);
		if (cellComponent != null)
		{
			cellComponent.SetChecked(!cellComponent.IsChecked(), false);
			if (index < mFilterInfo.Count)
			{
				mFilterInfo[index] = cellComponent.IsChecked();
			}
		}
		RefreshSoulCheck();
	}

	private void TypeCellCreate(DlgGridCell cell, int index)
	{
	}

	private void TypeCellSelect(DlgGridCell cell, int index)
	{
		DlgCheckBox cellComponent = cell.GetCellComponent<DlgCheckBox>(0);
		if (cellComponent != null)
		{
			cellComponent.SetChecked(!cellComponent.IsChecked(), false);
			if (index < mFilterInfo.Count)
			{
				mFilterInfo[index] = cellComponent.IsChecked();
			}
		}
		RefreshSoulCheck();
	}

	private void SoulCellCreate(DlgGridCell cell, int index)
	{
		DlgEquipSoulItem cellComponent = cell.GetCellComponent<DlgEquipSoulItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(mPackSoulLst[index].EquipSoul);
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
		if (index < mPackSoulLst.Count)
		{
			EquipSoulInfo equipSoulInfo = mPackSoulLst[index];
			if (equipSoulInfo != null)
			{
				equipSoulInfo.IsChecked = cellComponent.IsChecked();
			}
		}
	}

	protected void RefreshSoulCheck()
	{
		for (int i = 0; i < mPackSoulLst.Count; i++)
		{
			bool isChecked = false;
			if (mFilterType == filter_type.star)
			{
				int num = (int)(mPackSoulLst[i].EquipSoul.Star - 1);
				if (num >= 0 && num < mFilterInfo.Count && mFilterInfo[num])
				{
					isChecked = true;
				}
			}
			else if (mFilterType == filter_type.type)
			{
				for (EQUIPMENT_SLOT eQUIPMENT_SLOT = EQUIPMENT_SLOT.WEAPON; eQUIPMENT_SLOT < EQUIPMENT_SLOT.COUNT; eQUIPMENT_SLOT++)
				{
					if ((mPackSoulLst[i].EquipSoul.GetInlayMask() & (1 << (int)eQUIPMENT_SLOT)) != 0)
					{
						isChecked = true;
						break;
					}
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

	protected virtual void RefreshResult()
	{
	}
}
