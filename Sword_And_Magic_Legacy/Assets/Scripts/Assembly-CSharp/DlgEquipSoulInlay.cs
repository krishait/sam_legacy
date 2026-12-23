using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgEquipSoulInlay : DlgPanel
{
	public class EquipSoulInfo
	{
		public UEIvtrEquipSoul EquipSoul;

		public int solt;
	}

	public DlgSimpleGridView EquipView;

	public DlgScrollView SoulView;

	public DlgEquipSoulItem SoulItem;

	public GameObject LockNode;

	public DlgCheckBox SlotCheckBox;

	public UISprite SoulBg;

	public UILabel NameLabel;

	public UILabel InlayLimitLabel;

	public DlgButton UnlayBtn;

	public DlgEquipSoulPropCell BaseProp;

	public DlgGridView AddonPropView;

	public DlgGridView SuitInfoView;

	public DlgButton HelpBtn;

	public GameObject ExplainNode;

	private List<EquipSoulInfo> EquipSoulLst = new List<EquipSoulInfo>();

	private int mCurEquipIndex;

	private UEIvtrEquip mCurEquip;

	private bool mInlayState;

	private int mEquipSuitNum;

	private List<SuiteInfo> mSuiteLst;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (SlotCheckBox != null)
		{
			SlotCheckBox.SetOnCheckCallback(SlotOnCheck);
		}
		if (EquipView != null)
		{
			EquipView.Init(EquipCellCreate, EquipCellSelect);
			EquipView.UpdateView(0);
		}
		if (UnlayBtn != null)
		{
			UnlayBtn.SetOnClickCallback(UnLayBtnOnClick);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnPressDownCallback(HelpPressDown);
			HelpBtn.SetOnPressUpCallback(HelpPressUp);
		}
		if (ExplainNode != null)
		{
			ExplainNode.SetActive(false);
		}
	}

	private void HelpPressDown()
	{
		if (ExplainNode != null)
		{
			ExplainNode.SetActive(true);
		}
	}

	private void HelpPressUp()
	{
		if (ExplainNode != null)
		{
			ExplainNode.SetActive(false);
		}
	}

	private void SlotOnCheck(bool Checked)
	{
		mInlayState = Checked;
		if (!(SoulView != null))
		{
			return;
		}
		for (int i = 0; i < SoulView.GetCellCount(); i++)
		{
			DlgEquipSoulInlayCell dlgEquipSoulInlayCell = SoulView.GetCell(i) as DlgEquipSoulInlayCell;
			if (dlgEquipSoulInlayCell != null && EquipSoulLst != null && i < EquipSoulLst.Count && EquipSoulLst[i].EquipSoul != null)
			{
				bool canInlay = EquipSoulLst[i].EquipSoul.CheckInlay(mCurEquip);
				dlgEquipSoulInlayCell.SetInlayState(canInlay, mInlayState);
			}
		}
	}

	private void EquipCellCreate(DlgGridCell cell, int index)
	{
		UEIvtrItem uEIvtrItem = null;
		DlgEquipWithSoulItem dlgEquipWithSoulItem = null;
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			uEIvtrItem = hostEquipment.GetItem(index);
			dlgEquipWithSoulItem = cell.GetComponent<DlgEquipWithSoulItem>();
			if (dlgEquipWithSoulItem != null)
			{
				dlgEquipWithSoulItem.SetItem(uEIvtrItem);
			}
		}
	}

	private void EquipCellSelect(DlgGridCell cell, int index)
	{
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			mCurEquipIndex = index;
			mCurEquip = hostEquipment.GetItem(index) as UEIvtrEquip;
			if (SoulBg != null)
			{
				string equipDefaultIcon = UIUtility.GetEquipDefaultIcon((uint)(1 << index));
				UEUITools.SetSpriteName(SoulBg, equipDefaultIcon);
			}
			mInlayState = false;
			ShowSoulInfo();
			ShowPackSouls();
		}
	}

	private void ShowSoulInfo()
	{
		mSuiteLst = null;
		UEIvtrEquipSoul uEIvtrEquipSoul = ((mCurEquip != null) ? mCurEquip.GetInlayEquipSoul() : null);
		if (mCurEquip == null || mCurEquip.DBEssence == null || mCurEquip.DBEssence.equipsoul_limit_star == 0)
		{
			if (InlayLimitLabel != null)
			{
				if (mCurEquip != null)
				{
					InlayLimitLabel.text = UEGlobal.GetString("EQUIP_SOUL_PART_NOSOUL");
				}
				else
				{
					InlayLimitLabel.text = string.Empty;
				}
			}
			if (SlotCheckBox != null)
			{
				SlotCheckBox.Show(false);
			}
			if (LockNode != null)
			{
				LockNode.SetActive(true);
			}
			if (NameLabel != null)
			{
				NameLabel.text = UEGlobal.GetString("EQUIP_SOUL_INLAY_NO_SOUL_NAME");
			}
			if (BaseProp != null)
			{
				BaseProp.SetPropInfo(null);
			}
			if (SoulItem != null)
			{
				SoulItem.SetItem(null);
			}
			if (UnlayBtn != null)
			{
				UnlayBtn.Show(false);
			}
		}
		else
		{
			if (InlayLimitLabel != null)
			{
				InlayLimitLabel.text = string.Format(UEGlobal.GetString("EQUIP_SOUL_INLAY_STAR_LIMIT"), mCurEquip.DBEssence.equipsoul_limit_star);
			}
			if (LockNode != null)
			{
				LockNode.SetActive(false);
			}
			if (uEIvtrEquipSoul == null)
			{
				if (NameLabel != null)
				{
					NameLabel.text = UEGlobal.GetString("EQUIP_SOUL_INLAY_NO_SOUL_NAME");
				}
				if (SoulItem != null)
				{
					SoulItem.SetItem(null);
				}
				mInlayState = false;
				if (SlotCheckBox != null)
				{
					SlotCheckBox.Show(true);
					SlotCheckBox.SetChecked(false, false);
				}
				if (UnlayBtn != null)
				{
					UnlayBtn.Show(false);
				}
				if (BaseProp != null)
				{
					BaseProp.SetPropInfo(null);
				}
			}
			else
			{
				if (NameLabel != null)
				{
					if (uEIvtrEquipSoul.GetReinforceLv() == 0)
					{
						NameLabel.text = uEIvtrEquipSoul.Name;
					}
					else
					{
						NameLabel.text = string.Format(UEGlobal.GetString("EQUIP_SOUL_INLAY_SOUL_NAME"), uEIvtrEquipSoul.Name, uEIvtrEquipSoul.GetReinforceLv());
					}
				}
				if (SoulItem != null)
				{
					SoulItem.SetItem(uEIvtrEquipSoul);
				}
				if (UnlayBtn != null)
				{
					UnlayBtn.Show(true);
				}
				mInlayState = false;
				if (SlotCheckBox != null)
				{
					SlotCheckBox.Show(false);
					SlotCheckBox.SetChecked(false, false);
				}
				if (BaseProp != null)
				{
					BaseProp.SetPropInfo(uEIvtrEquipSoul.BaseAddonProp);
				}
			}
		}
		int cellCount = 4;
		if (uEIvtrEquipSoul != null && uEIvtrEquipSoul.AddonPropLst.Count > 0)
		{
			cellCount = uEIvtrEquipSoul.AddonPropLst.Count;
		}
		if (AddonPropView != null)
		{
			AddonPropView.Init(cellCount, AddonPropCellCreate);
			AddonPropView.UpdateView();
		}
		if (uEIvtrEquipSoul != null)
		{
			mSuiteLst = uEIvtrEquipSoul.GetSuitProp();
			mEquipSuitNum = 0;
			if (uEIvtrEquipSoul.DBEssence != null)
			{
				uint id_suit = uEIvtrEquipSoul.DBEssence.id_suit;
				UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
				if (hostPack != null)
				{
					for (int i = 0; i < hostPack.GetSize(); i++)
					{
						UEIvtrItem item = hostPack.GetItem(i);
						if (item == null || item.ClassID != IVTR_ITEMCLASS.ICID_EQUIP)
						{
							continue;
						}
						UEIvtrEquip uEIvtrEquip = item as UEIvtrEquip;
						if (uEIvtrEquip != null)
						{
							UEIvtrEquipSoul inlayEquipSoul = uEIvtrEquip.GetInlayEquipSoul();
							if (inlayEquipSoul != null && inlayEquipSoul.DBEssence != null && inlayEquipSoul.DBEssence.id_suit == id_suit)
							{
								mEquipSuitNum++;
							}
						}
					}
				}
			}
		}
		int cellCount2 = 0;
		if (mSuiteLst != null)
		{
			cellCount2 = mSuiteLst.Count;
		}
		if (SuitInfoView != null)
		{
			SuitInfoView.Init(cellCount2, SuiteCellCreate);
			SuitInfoView.UpdateView();
		}
	}

	private void SuiteCellCreate(DlgGridCell cell, int index)
	{
		SuiteInfo suiteInfo = mSuiteLst[index];
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < suiteInfo.addonLst.Count; i++)
		{
			stringBuilder.Append(suiteInfo.addonLst[i].GetDesc());
			if (i < suiteInfo.addonLst.Count - 1)
			{
				stringBuilder.AppendLine();
			}
		}
		string text = string.Format(UEGlobal.GetString("EQUIP_SOUL_SUITE_PROP"), suiteInfo.SoulNum, stringBuilder.ToString());
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = text;
		}
		if (mEquipSuitNum >= suiteInfo.SoulNum)
		{
			cell.SetGray(false);
		}
		else
		{
			cell.SetGray(true);
		}
	}

	private void AddonPropCellCreate(DlgGridCell cell, int index)
	{
		DlgEquipSoulPropCell cellComponent = cell.GetCellComponent<DlgEquipSoulPropCell>(0);
		if (!(cellComponent == null))
		{
			UEIvtrEquipSoul uEIvtrEquipSoul = ((mCurEquip != null) ? mCurEquip.GetInlayEquipSoul() : null);
			if (uEIvtrEquipSoul == null || index >= uEIvtrEquipSoul.AddonPropLst.Count)
			{
				cellComponent.SetPropInfo(null);
			}
			else
			{
				cellComponent.SetPropInfo(uEIvtrEquipSoul.AddonPropLst[index]);
			}
		}
	}

	private void ShowPackSouls()
	{
		if (mCurEquip == null)
		{
			EquipSoulLst.Clear();
			if (SoulView != null)
			{
				SoulView.Show(false);
			}
			return;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		UEIvtrItem uEIvtrItem = null;
		UEIvtrEquipSoul uEIvtrEquipSoul = null;
		if (hostPack == null)
		{
			return;
		}
		EquipSoulLst.Clear();
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			uEIvtrItem = hostPack.GetItem(i);
			if (uEIvtrItem != null && uEIvtrItem.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL)
			{
				uEIvtrEquipSoul = uEIvtrItem as UEIvtrEquipSoul;
				if (uEIvtrEquipSoul.CheckInlayType(mCurEquip))
				{
					EquipSoulInfo equipSoulInfo = new EquipSoulInfo();
					equipSoulInfo.EquipSoul = uEIvtrEquipSoul;
					equipSoulInfo.solt = i;
					EquipSoulLst.Add(equipSoulInfo);
				}
			}
		}
		EquipSoulLst.Sort(SoulSort);
		if (SoulView != null)
		{
			SoulView.Show(true);
			SoulView.Init(EquipSoulLst.Count, SoulCellCreate, SoulCellSelect);
			SoulView.UpdateView();
		}
	}

	private int SoulSort(EquipSoulInfo soulA, EquipSoulInfo soulB)
	{
		if (soulA.EquipSoul == null || soulB.EquipSoul == null)
		{
			return 0;
		}
		if (soulA.EquipSoul.Star > soulB.EquipSoul.Star)
		{
			return -1;
		}
		if (soulA.EquipSoul.Star < soulB.EquipSoul.Star)
		{
			return 1;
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
		DlgEquipSoulInlayCell dlgEquipSoulInlayCell = cell as DlgEquipSoulInlayCell;
		if (dlgEquipSoulInlayCell != null)
		{
			dlgEquipSoulInlayCell.SetItem(EquipSoulLst[index].EquipSoul);
			bool canInlay = EquipSoulLst[index].EquipSoul.CheckInlay(mCurEquip);
			dlgEquipSoulInlayCell.SetInlayState(canInlay, mInlayState);
		}
	}

	private void SoulCellSelect(DlgGridCell cell, int index)
	{
		if (EquipSoulLst[index] == null || EquipSoulLst[index].EquipSoul == null)
		{
			return;
		}
		if (mInlayState)
		{
			if (EquipSoulLst[index].EquipSoul.CheckInlay(mCurEquip, true))
			{
				UEC2SCmd.EquipSoulInlay(mCurEquipIndex, EquipSoulLst[index].solt, EquipSoulLst[index].EquipSoul.Tid);
			}
			return;
		}
		EquipSoulLst[index].EquipSoul.ShowNewTag = false;
		DlgEquipSoulInlayCell dlgEquipSoulInlayCell = cell as DlgEquipSoulInlayCell;
		if (cell != null)
		{
			dlgEquipSoulInlayCell.RefreshNewTag();
		}
		UIUtility.ShowIvtrItemHover(EquipSoulLst[index].EquipSoul);
	}

	private void UnLayBtnOnClick()
	{
		if (mCurEquip != null)
		{
			UEIvtrEquipSoul inlayEquipSoul = mCurEquip.GetInlayEquipSoul();
			if (inlayEquipSoul != null)
			{
				UEC2SCmd.EquipSoulRemove(mCurEquipIndex, inlayEquipSoul.Tid);
			}
		}
	}

	private void RefreshEquipCell(int equipIndex)
	{
		UEIvtrItem uEIvtrItem = null;
		DlgEquipWithSoulItem dlgEquipWithSoulItem = null;
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			uEIvtrItem = hostEquipment.GetItem(equipIndex);
			if (EquipView != null)
			{
				DlgGridCell cell = EquipView.GetCell(equipIndex);
				if (cell != null)
				{
					dlgEquipWithSoulItem = cell.GetComponent<DlgEquipWithSoulItem>();
				}
			}
			if (dlgEquipWithSoulItem != null)
			{
				dlgEquipWithSoulItem.SetItem(uEIvtrItem);
			}
		}
		if (equipIndex == mCurEquipIndex)
		{
			ShowSoulInfo();
			ShowPackSouls();
		}
	}

	public void InlayRe(int equipIndex)
	{
		RefreshEquipCell(equipIndex);
	}

	public void RemoveRe(int equipIndex)
	{
		RefreshEquipCell(equipIndex);
	}

	public void SelectEquip(int index)
	{
		if (EquipView != null && index >= 0 && index < EquipView.GetCellCount())
		{
			EquipView.SelectCell(index);
		}
	}
}
