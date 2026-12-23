using System.Collections.Generic;
using UnityEngine;

public class DlgEquipSoulReinforce : DlgPanel
{
	public class EquipSoulInfo
	{
		public int Solt;

		public UEIvtrEquipSoul EquipSoul;

		public bool IsChecked;

		public IVTR_TYPE IvtrType;

		public uint EquipTid;
	}

	public enum filter_type
	{
		star = 0,
		type = 1
	}

	public DlgCheckBox StarCheckBox;

	public DlgCheckBox TypeCheckBox;

	public DlgScrollView StarView;

	public DlgScrollView TypeView;

	public DlgScrollView SoulView;

	public UILabel NameLabel;

	public DlgEquipSoulItem SoulItem;

	public UISprite PartIcon;

	public UILabel CurLvLabel;

	public GameObject NextNode;

	public UILabel NextLVLabel;

	public GameObject LvStageNode;

	public DlgEquipSoulPropCell BaseProp;

	public DlgGridView AddonPropView;

	public GameObject ReinforceNode;

	public UILabel NeedMaterialLabel;

	public UILabel HaveMaterialLabel;

	public DlgInventoryItem MaterialItem;

	public DlgButton MaterialHoverBtn;

	public GameObject MaxReinforceNode;

	public DlgButton ReinforceBtn;

	public DlgButton HelpBtn;

	public GameObject ExplainNode;

	public GameObject FirstNode;

	public GameObject EndNode;

	private List<EquipSoulInfo> mPackSoulLst = new List<EquipSoulInfo>();

	private EquipSoulInfo mCurrentEquipSoul;

	private uint mCurMatiralId;

	private int mPreReinforceLv;

	private AddonProp mPreBaseProp;

	private List<AddonProp> mPreAddonLst = new List<AddonProp>();

	private UECounter mtickCounter;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (ReinforceBtn != null)
		{
			ReinforceBtn.SetOnClickCallback(ReinforceBtnOnClick);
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
		if (StarCheckBox != null)
		{
			StarCheckBox.SetChecked(true);
		}
		if (MaterialHoverBtn != null)
		{
			MaterialHoverBtn.SetOnClickCallback(MateiralHoverOnClick);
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
		mtickCounter = new UECounter();
		mtickCounter.period = 300u;
		RefreshArrow();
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

	protected virtual void StarCheckCallBack(bool check)
	{
		if (TypeCheckBox != null)
		{
			TypeCheckBox.SetChecked(!check, false);
		}
		if (check)
		{
			FilterChange(filter_type.star);
		}
		else
		{
			FilterChange(filter_type.type);
		}
	}

	protected virtual void TypeCheckCallBack(bool check)
	{
		if (StarCheckBox != null)
		{
			StarCheckBox.SetChecked(!check, false);
		}
		if (check)
		{
			FilterChange(filter_type.type);
		}
		else
		{
			FilterChange(filter_type.star);
		}
	}

	private void FilterChange(filter_type type)
	{
		if (TypeView != null)
		{
			TypeView.Show(type == filter_type.type);
			if (type == filter_type.type)
			{
				TypeView.SelectCell(0);
			}
		}
		if (StarView != null)
		{
			StarView.Show(type == filter_type.star);
			if (type == filter_type.star)
			{
				StarView.SelectCell(0);
			}
		}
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
		GetPackEquipSoul(filter_type.star, index);
	}

	private void TypeCellCreate(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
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
		GetPackEquipSoul(filter_type.type, index);
	}

	private void GetPackEquipSoul(filter_type filter, int index)
	{
		mPackSoulLst.Clear();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null && item.ClassID == IVTR_ITEMCLASS.ICID_EQUIP)
			{
				UEIvtrEquipSoul inlayEquipSoul = (item as UEIvtrEquip).GetInlayEquipSoul();
				if (FilterSoul(inlayEquipSoul, filter, index))
				{
					EquipSoulInfo equipSoulInfo = new EquipSoulInfo();
					equipSoulInfo.Solt = i;
					equipSoulInfo.EquipSoul = inlayEquipSoul;
					equipSoulInfo.IvtrType = IVTR_TYPE.IVTR_EQUIPMENT;
					equipSoulInfo.EquipTid = item.Tid;
					mPackSoulLst.Add(equipSoulInfo);
				}
			}
		}
		mPackSoulLst.Sort(SoulSort);
		List<EquipSoulInfo> list = new List<EquipSoulInfo>();
		hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		for (int j = 0; j < hostPack.GetSize(); j++)
		{
			UEIvtrItem item2 = hostPack.GetItem(j);
			if (item2 != null && item2.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL && FilterSoul(item2 as UEIvtrEquipSoul, filter, index))
			{
				EquipSoulInfo equipSoulInfo2 = new EquipSoulInfo();
				equipSoulInfo2.Solt = j;
				equipSoulInfo2.EquipSoul = item2 as UEIvtrEquipSoul;
				equipSoulInfo2.IvtrType = IVTR_TYPE.IVTR_EQUIP_PACK;
				equipSoulInfo2.EquipTid = 0u;
				list.Add(equipSoulInfo2);
			}
		}
		list.Sort(SoulSort);
		mPackSoulLst.AddRange(list);
		mCurrentEquipSoul = null;
		if (SoulView != null)
		{
			SoulView.Init(mPackSoulLst.Count, SoulCellCreate, SoulCellSelect);
			SoulView.UpdateView(0);
		}
		if (mPackSoulLst.Count == 0)
		{
			ShowSoulInfo();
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
		DlgEquipSoulItem cellComponent = cell.GetCellComponent<DlgEquipSoulItem>(0);
		if (cellComponent != null)
		{
			cellComponent.SetItem(mPackSoulLst[index].EquipSoul);
			cellComponent.SetIsEquiped(mPackSoulLst[index].IvtrType == IVTR_TYPE.IVTR_EQUIPMENT);
		}
	}

	private void SoulCellSelect(DlgGridCell cell, int index)
	{
		mCurrentEquipSoul = mPackSoulLst[index];
		ShowSoulInfo();
	}

	private void ShowSoulInfo()
	{
		mPreReinforceLv = 0;
		mPreBaseProp = null;
		int cellCount = 4;
		if (mCurrentEquipSoul == null || mCurrentEquipSoul.EquipSoul == null)
		{
			if (NameLabel != null)
			{
				NameLabel.text = UEGlobal.GetString("EQUIP_SOUL_DEFAULT_NAME");
			}
			if (SoulItem != null)
			{
				SoulItem.SetItem(null);
			}
			UEUITools.SetSpriteName(PartIcon, UIUtility.GetEquipDefaultIcon(1u));
			if (CurLvLabel != null)
			{
				CurLvLabel.text = "0";
			}
			if (NextNode != null)
			{
				NextNode.SetActive(false);
			}
			if (BaseProp != null)
			{
				BaseProp.SetPropInfo(null);
			}
			if (ReinforceNode != null)
			{
				ReinforceNode.SetActive(true);
			}
			if (ReinforceBtn != null)
			{
				ReinforceBtn.SetEnable(false);
			}
			if (MaxReinforceNode != null)
			{
				MaxReinforceNode.SetActive(false);
			}
			if (NeedMaterialLabel != null)
			{
				NeedMaterialLabel.text = string.Empty;
			}
			mCurMatiralId = 0u;
			int num = 0;
			if (UEGlobal.GetClientSpecialConf() != null)
			{
				mCurMatiralId = UEGlobal.GetClientSpecialConf().EquipSoulDefaultId;
				UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
				if (hostPackSet != null)
				{
					num = hostPackSet.GetItemNum(mCurMatiralId);
				}
			}
			if (HaveMaterialLabel != null)
			{
				HaveMaterialLabel.text = string.Format(UEGlobal.GetString("OWN"), num);
			}
			if (MaterialItem != null)
			{
				MaterialItem.SetItem(mCurMatiralId);
			}
		}
		else
		{
			if (ReinforceBtn != null)
			{
				ReinforceBtn.SetEnable(true);
				ReinforceBtn.SetGray(false);
			}
			if (NameLabel != null)
			{
				NameLabel.text = mCurrentEquipSoul.EquipSoul.Name;
			}
			if (SoulItem != null)
			{
				SoulItem.SetItem(mCurrentEquipSoul.EquipSoul);
			}
			UEUITools.SetSpriteName(PartIcon, UIUtility.GetEquipDefaultIcon(mCurrentEquipSoul.EquipSoul.GetInlayMask()));
			int num2 = (mPreReinforceLv = mCurrentEquipSoul.EquipSoul.GetReinforceLv());
			if (mCurrentEquipSoul.EquipSoul.IsReinforceMax())
			{
				if (CurLvLabel != null)
				{
					CurLvLabel.text = string.Format(UEGlobal.GetString("EQUIP_SOUL_MAX_LV"), num2);
				}
				if (NextNode != null)
				{
					NextNode.SetActive(false);
				}
				if (BaseProp != null)
				{
					BaseProp.SetPropInfo(mCurrentEquipSoul.EquipSoul.BaseAddonProp);
				}
				if (ReinforceNode != null)
				{
					ReinforceNode.SetActive(false);
				}
				if (MaxReinforceNode != null)
				{
					MaxReinforceNode.SetActive(true);
				}
			}
			else
			{
				if (LvStageNode != null)
				{
					LvStageNode.SetActive(mCurrentEquipSoul.EquipSoul.IsReinforceLvStage(num2 + 1));
				}
				if (CurLvLabel != null)
				{
					CurLvLabel.text = mCurrentEquipSoul.EquipSoul.GetReinforceLv().ToString();
				}
				if (NextNode != null)
				{
					NextNode.SetActive(true);
				}
				if (NextLVLabel != null)
				{
					NextLVLabel.text = (num2 + 1).ToString();
				}
				if (BaseProp != null && mCurrentEquipSoul.EquipSoul.DynaData != null && mCurrentEquipSoul.EquipSoul.DynaData.baseProp != null && mCurrentEquipSoul.EquipSoul.DBEssence != null)
				{
					float base_prop_ratio = mCurrentEquipSoul.EquipSoul.DynaData.base_prop_ratio;
					int num3 = mCurrentEquipSoul.EquipSoul.GetReinforceLv() + 1;
					float num4 = 0f;
					uint id_enhance_conf = mCurrentEquipSoul.EquipSoul.DBEssence.id_enhance_conf;
					DATA_TYPE dt;
					EQUIPSOUL_REINFORCE_CONFIG eQUIPSOUL_REINFORCE_CONFIG = UEGlobal.GetDataMan().GetData(id_enhance_conf, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPSOUL_REINFORCE_CONFIG;
					if (eQUIPSOUL_REINFORCE_CONFIG != null)
					{
						num4 = base_prop_ratio * (1f + (float)num3 * eQUIPSOUL_REINFORCE_CONFIG.upgarade_ratio);
					}
					REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData(mCurrentEquipSoul.EquipSoul.DynaData.baseProp.id, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
					if (rEFINE_ADDON_CONFIG != null)
					{
						AddonProp addonProp = new AddonProp();
						addonProp.refineAddonConf = rEFINE_ADDON_CONFIG;
						addonProp.type = rEFINE_ADDON_CONFIG.prop_type;
						addonProp.isInt = rEFINE_ADDON_CONFIG.diff == 0;
						if (rEFINE_ADDON_CONFIG.diff == 0)
						{
							addonProp.intValue = (int)(rEFINE_ADDON_CONFIG.high * num4);
						}
						else
						{
							addonProp.floatValue = rEFINE_ADDON_CONFIG.high * num4;
						}
						BaseProp.SetPropInfo(mCurrentEquipSoul.EquipSoul.BaseAddonProp, addonProp);
					}
				}
				if (ReinforceNode != null)
				{
					ReinforceNode.SetActive(true);
				}
				if (MaxReinforceNode != null)
				{
					MaxReinforceNode.SetActive(false);
				}
				int num5 = 0;
				uint itemId;
				int itemNum;
				GetMaterial(out itemId, out itemNum);
				mCurMatiralId = itemId;
				if (MaterialItem != null)
				{
					MaterialItem.SetItem(itemId);
				}
				UEHostPackSet hostPackSet2 = UEGlobal.GetHostPackSet();
				if (hostPackSet2 != null)
				{
					num5 = hostPackSet2.GetItemNum(itemId);
				}
				if (HaveMaterialLabel != null)
				{
					HaveMaterialLabel.text = string.Format(UEGlobal.GetString("OWN"), num5);
				}
				if (NeedMaterialLabel != null)
				{
					NeedMaterialLabel.text = string.Format(UEGlobal.GetString("CONSUME"), itemNum);
				}
				if (NeedMaterialLabel != null)
				{
					if (num5 >= itemNum)
					{
						NeedMaterialLabel.color = Color.green;
					}
					else
					{
						NeedMaterialLabel.color = Color.red;
					}
				}
			}
			if (mCurrentEquipSoul.EquipSoul.BaseAddonProp != null)
			{
				mPreBaseProp = mCurrentEquipSoul.EquipSoul.BaseAddonProp.Clone();
			}
			mPreAddonLst.Clear();
			for (int i = 0; i < mCurrentEquipSoul.EquipSoul.AddonPropLst.Count; i++)
			{
				mPreAddonLst.Add(mCurrentEquipSoul.EquipSoul.AddonPropLst[i].Clone());
			}
			if (mCurrentEquipSoul.EquipSoul.AddonPropLst.Count > 0)
			{
				cellCount = mCurrentEquipSoul.EquipSoul.AddonPropLst.Count;
			}
		}
		if (AddonPropView != null)
		{
			AddonPropView.Init(cellCount, AddonPropCellCreate);
			AddonPropView.UpdateView();
		}
	}

	private bool GetMaterial(out uint itemId, out int itemNum)
	{
		itemId = 0u;
		itemNum = 0;
		if (mCurrentEquipSoul != null && mCurrentEquipSoul.EquipSoul != null && mCurrentEquipSoul.EquipSoul.DBEssence != null)
		{
			int reinforceLv = mCurrentEquipSoul.EquipSoul.GetReinforceLv();
			uint id_enhance_conf = mCurrentEquipSoul.EquipSoul.DBEssence.id_enhance_conf;
			DATA_TYPE dt;
			EQUIPSOUL_REINFORCE_CONFIG eQUIPSOUL_REINFORCE_CONFIG = UEGlobal.GetDataMan().GetData(id_enhance_conf, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPSOUL_REINFORCE_CONFIG;
			if (eQUIPSOUL_REINFORCE_CONFIG != null && reinforceLv < eQUIPSOUL_REINFORCE_CONFIG.items.Length)
			{
				itemId = eQUIPSOUL_REINFORCE_CONFIG.items[reinforceLv].reinforce_item_id;
				itemNum = (int)eQUIPSOUL_REINFORCE_CONFIG.items[reinforceLv].reinforce_item_num;
				return true;
			}
		}
		return false;
	}

	private void AddonPropCellCreate(DlgGridCell cell, int index)
	{
		DlgEquipSoulPropCell cellComponent = cell.GetCellComponent<DlgEquipSoulPropCell>(0);
		if (cellComponent != null)
		{
			UEIvtrEquipSoul uEIvtrEquipSoul = ((mCurrentEquipSoul != null) ? mCurrentEquipSoul.EquipSoul : null);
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

	private bool FilterSoul(UEIvtrEquipSoul soul, filter_type filter, int index)
	{
		if (soul == null)
		{
			return false;
		}
		if (index == 0)
		{
			return true;
		}
		switch (filter)
		{
		case filter_type.star:
			if (soul.Star == index)
			{
				return true;
			}
			break;
		case filter_type.type:
		{
			int num = index - 1;
			int num2 = 0;
			num2 = ((num != 8 && num != 9) ? (1 << num) : 768);
			if ((soul.GetInlayMask() & num2) != 0)
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	private void ReinforceBtnOnClick()
	{
		if (mCurrentEquipSoul == null)
		{
			return;
		}
		if (mCurrentEquipSoul.EquipSoul.IsReinforceMax())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_REINFORCE_ERR_LV"));
			return;
		}
		int num = 0;
		uint itemId;
		int itemNum;
		GetMaterial(out itemId, out itemNum);
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			num = hostPackSet.GetItemNum(itemId);
		}
		if (num < itemNum)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_REINFORCE_ERR"));
		}
		else
		{
			UEC2SCmd.EquipSoulReinforce(mCurrentEquipSoul.IvtrType, mCurrentEquipSoul.Solt, mCurrentEquipSoul.EquipTid, mCurrentEquipSoul.EquipSoul.Tid);
		}
	}

	public void ReinforceRe(IVTR_TYPE packType, int index)
	{
		for (int i = 0; i < mPackSoulLst.Count; i++)
		{
			if (mPackSoulLst[i].IvtrType != packType || mPackSoulLst[i].Solt != index)
			{
				continue;
			}
			if (packType == IVTR_TYPE.IVTR_EQUIPMENT)
			{
				UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
				if (hostPack != null)
				{
					UEIvtrEquip uEIvtrEquip = hostPack.GetItem(index) as UEIvtrEquip;
					if (uEIvtrEquip != null)
					{
						mPackSoulLst[i].EquipSoul = uEIvtrEquip.GetInlayEquipSoul();
					}
				}
			}
			if (!(SoulView != null))
			{
				break;
			}
			DlgGridCell cell = SoulView.GetCell(i);
			if (cell != null)
			{
				DlgEquipSoulItem cellComponent = cell.GetCellComponent<DlgEquipSoulItem>(0);
				if (cellComponent != null)
				{
					cellComponent.SetItem(mPackSoulLst[i].EquipSoul);
				}
			}
			break;
		}
		if (mCurrentEquipSoul == null || mCurrentEquipSoul.EquipSoul == null)
		{
			return;
		}
		int reinforceLv = mCurrentEquipSoul.EquipSoul.GetReinforceLv();
		int preLv = mPreReinforceLv;
		AddonProp preBaseProp = mPreBaseProp;
		List<AddonProp> list = new List<AddonProp>();
		for (int j = 0; j < mPreAddonLst.Count; j++)
		{
			list.Add(mPreAddonLst[j]);
		}
		ShowSoulInfo();
		if (mCurrentEquipSoul.Solt != index || !mCurrentEquipSoul.EquipSoul.IsReinforceLvStage(reinforceLv))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_SOUL_REINFORCE_OK"));
			return;
		}
		DlgEquipSoulReinforceSuc dlgEquipSoulReinforceSuc = UEGlobal.GetUIMan().OpenDialog<DlgEquipSoulReinforceSuc>();
		if (dlgEquipSoulReinforceSuc != null)
		{
			dlgEquipSoulReinforceSuc.SetInfo(mCurrentEquipSoul.EquipSoul, preLv, preBaseProp, list);
		}
	}

	private void MateiralHoverOnClick()
	{
		if (MaterialItem != null)
		{
			UIUtility.ShowIvtrItemHover(mCurMatiralId);
		}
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
