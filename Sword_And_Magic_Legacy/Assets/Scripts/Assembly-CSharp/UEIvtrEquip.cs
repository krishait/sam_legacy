using System;
using System.Collections.Generic;
using UEEngine;

public class UEIvtrEquip : UEIvtrItem
{
	public enum EQUIP_TYPE
	{
		EQUIP_UNKNOWN = -1,
		EQUIP_WEAPON = 0,
		EQUIP_ARMOR = 1,
		EQUIP_FASHION = 2,
		EQUIP_WING = 3,
		EQUIP_MAGICWEAPON = 4
	}

	public enum EQUIP_STATE
	{
		OK = 0,
		ERROR = 1,
		LEV = 2,
		GENDER = 3,
		PROF = 4,
		LESS_GEM_SLOT = 5,
		LESS_SOUL_STAR = 6
	}

	public enum PROP_ENHANCE_TYPE
	{
		ATK = 0,
		DEF = 1,
		HP = 2,
		MP = 3,
		MINGZHONG = 4,
		SHANBI = 5,
		NUM = 6
	}

	public class ENHANCE_PROPERTY
	{
		public int damageMin;

		public int damageMax;

		public int damageAvg;

		public int defence;

		public int hpAdded;

		public int mpAdded;

		public int hit;

		public int dodge;

		public int reinforceLv;

		public float reinforceRatio;

		public float nextReinforceRatio;

		public float reinforceRatioChanged;

		public float nextRefinforceRatioChanged;

		public uint reinforceNeedTid;

		public uint reinforceNeedCount;

		public uint reinforceNeedMoney;

		public float reinforceSucRatio;

		public int magicWeaponLevel;

		public int magicWeaponExp;

		public int[] magicWeaponExpTable = new int[100];

		public int magicWeaponSkillId;

		public int magicWeaponSkillLevel;

		public int magicWeaponSkillNextLevel;

		public float essFightPower;

		public int refineFightPower;

		public int specAddonFightPower;

		public int reinforceMaxLv
		{
			get
			{
				ENHANCE_LEVEL_LIMIT_CONFIG enhanceLevelConfig = UEDataUtil.GetEnhanceLevelConfig();
				int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
				if (enhanceLevelConfig != null && hostPlayerLevel < enhanceLevelConfig.level_limit.Length)
				{
					return (int)enhanceLevelConfig.level_limit[hostPlayerLevel];
				}
				return 0;
			}
		}

		public bool IsHasAtk()
		{
			return damageMin > 0 && damageMax > 0;
		}

		public bool IsHasDef()
		{
			return defence > 0;
		}

		public bool IsHasHpAdded()
		{
			return hpAdded > 0;
		}

		public bool IsHasMpAdded()
		{
			return mpAdded > 0;
		}

		public bool IsHasHit()
		{
			return hit > 0;
		}

		public bool IsHasDodge()
		{
			return dodge > 0;
		}

		public ENHANCE_PROPERTY Clone()
		{
			return MemberwiseClone() as ENHANCE_PROPERTY;
		}
	}

	public const int MAX_GEM_NUM = 4;

	public bool ShowSuiteFlag;

	public int SoulStarLimit;

	public EQUIPMENT_ESSENCE DBEssence { get; set; }

	public EQUIPMENT_PROPERTY_RANDOM_CONFIG RandomConfig { get; set; }

	public UEIvtrEquipDynaData DynaData { get; set; }

	public UPGRADE_EQUIP_CONFIG UpgradeConfig { get; set; }

	public CASTING_EQUIP_CONFIG RecastConfig { get; set; }

	public int LevelReq { get; set; }

	public uint ProfReq { get; set; }

	public uint GenderReq { get; set; }

	public uint EquipMask { get; set; }

	public int RefineMaxLev { get; set; }

	public uint SuiteConfID { get; set; }

	public uint MaxGemSlotNum { get; set; }

	public string CompareDesc { get; set; }

	public int GemTypeMask { get; set; }

	public ENHANCE_PROPERTY EquipProp { get; set; }

	public string NamePre { get; set; }

	public int AdvanceMaxLevel { get; set; }

	public UEIvtrEquip(uint tid, uint expire)
		: base(tid, expire)
	{
		base.ClassID = IVTR_ITEMCLASS.ICID_EQUIP;
		DBEssence = UEDataUtil.GetEquipEssence(tid);
		if (DBEssence == null)
		{
			return;
		}
		DataMan dataMan = ((UEGlobal.GetGame() == null) ? null : UEGlobal.GetDataMan());
		if (dataMan != null)
		{
			DATA_TYPE dt;
			RandomConfig = (EQUIPMENT_PROPERTY_RANDOM_CONFIG)dataMan.GetData((uint)DBEssence.prop_ran_id, ID_SPACE.ID_SPACE_CONFIG, out dt);
			if (dt != DATA_TYPE.DT_EQUIPMENT_PROPERTY_RANDOM_CONFIG)
			{
				RandomConfig = null;
			}
			if (DBEssence.can_upgrade)
			{
				UpgradeConfig = (UPGRADE_EQUIP_CONFIG)dataMan.GetData(DBEssence.upgrade_config_id, ID_SPACE.ID_SPACE_CONFIG, out dt);
			}
			if (DBEssence.casting_tmpl_id != 0)
			{
				RecastConfig = (CASTING_EQUIP_CONFIG)dataMan.GetData(DBEssence.casting_tmpl_id, ID_SPACE.ID_SPACE_CONFIG, out dt);
			}
			SoulStarLimit = DBEssence.equipsoul_limit_star;
			AdvanceMaxLevel = DBEssence.max_advance_level;
			InitItemCommonData(DBEssence.item_prop);
			LevelReq = DBEssence.require_level;
			ProfReq = DBEssence.character_combo_id;
			GenderReq = DBEssence.require_gender;
			EquipMask = DBEssence.equip_mask;
			base.Quality = DBEssence.item_prop.item_quality;
			SuiteConfID = DBEssence.id_suit_conf;
			ShowSuiteFlag = DBEssence.show_suit_flag == 1;
			MaxGemSlotNum = DBEssence.gem_slot_num;
			base.Name = DBEssence.name;
			base.NeedDetail = true;
			NamePre = string.Empty;
			GemTypeMask = 0;
			DynaData = new UEIvtrEquipDynaData();
			EquipProp = new ENHANCE_PROPERTY();
			if (DynaData != null && DynaData.equip_advance != null)
			{
				DynaData.equip_advance.BindIvtrEquip(this);
			}
			CalEquipProp();
		}
	}

	public UEIvtrEquip(UEIvtrEquip equip)
		: base(equip)
	{
		DBEssence = equip.DBEssence;
		RandomConfig = equip.RandomConfig;
		DynaData = equip.DynaData.Clone();
		LevelReq = equip.LevelReq;
		ProfReq = equip.ProfReq;
		GenderReq = equip.GenderReq;
		EquipMask = equip.EquipMask;
		RefineMaxLev = equip.RefineMaxLev;
		SuiteConfID = equip.SuiteConfID;
		ShowSuiteFlag = equip.ShowSuiteFlag;
		MaxGemSlotNum = equip.MaxGemSlotNum;
		CompareDesc = equip.CompareDesc;
		GemTypeMask = equip.GemTypeMask;
		EquipProp = equip.EquipProp.Clone();
		NamePre = equip.NamePre;
		SoulStarLimit = equip.SoulStarLimit;
		AdvanceMaxLevel = equip.AdvanceMaxLevel;
	}

	public override UEIvtrItem Clone()
	{
		return new UEIvtrEquip(this);
	}

	public override bool SetItemInfo(byte[] infoData)
	{
		base.SetItemInfo(infoData);
		if (!DynaData.SetItemInfo(infoData))
		{
			DynaData.DefaultInfo();
		}
		if (DBEssence != null)
		{
			base.Name = DBEssence.name;
		}
		CalEquipProp();
		UpdateInfoMD5();
		return true;
	}

	public virtual bool SetItemInfo(UEIvtrItem item)
	{
		if (item != null)
		{
			return false;
		}
		if (item.ClassID != IVTR_ITEMCLASS.ICID_EQUIP)
		{
			return false;
		}
		UEIvtrEquip uEIvtrEquip = (UEIvtrEquip)item;
		if (uEIvtrEquip != null)
		{
			return false;
		}
		DynaData = uEIvtrEquip.DynaData;
		if (DBEssence != null)
		{
			base.Name = DBEssence.name;
		}
		return true;
	}

	public override bool SetEmptyInfo()
	{
		return base.SetEmptyInfo();
	}

	public bool CanEquipPutOnBase(bool forverForbid)
	{
		if (IsEquipment())
		{
			EQUIP_STATE eQUIP_STATE = UEGlobal.GetHostPlayer().CanUseEquipment(this);
			if (!forverForbid)
			{
				if (eQUIP_STATE == EQUIP_STATE.PROF || eQUIP_STATE == EQUIP_STATE.GENDER || eQUIP_STATE == EQUIP_STATE.ERROR || eQUIP_STATE == EQUIP_STATE.LEV)
				{
					return false;
				}
			}
			else if (eQUIP_STATE == EQUIP_STATE.PROF || eQUIP_STATE == EQUIP_STATE.GENDER || eQUIP_STATE == EQUIP_STATE.ERROR)
			{
				return false;
			}
		}
		return true;
	}

	public bool Use(IVTR_TYPE packType, int slotPack, int slotEquipment = -1)
	{
		if (!CanUse(packType, slotPack))
		{
			return false;
		}
		switch (packType)
		{
		case IVTR_TYPE.IVTR_EQUIPMENT:
			return TakeOffItem(slotEquipment);
		case IVTR_TYPE.IVTR_EQUIP_PACK:
		{
			EQUIP_STATE eQUIP_STATE = UEGlobal.GetHostPlayer().CanUseEquipment(this);
			if (eQUIP_STATE != EQUIP_STATE.OK)
			{
				switch (eQUIP_STATE)
				{
				case EQUIP_STATE.LESS_GEM_SLOT:
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("GEM_REFINE_UNLAY"), UEGlobal.GetString("GEM_REFINE_TITLE"), UnlayConfirm, slotEquipment);
					break;
				case EQUIP_STATE.LESS_SOUL_STAR:
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("EQUIP_SOUL_UNLAY_CONFIRM"), UEGlobal.GetString("GEM_REFINE_TITLE"), UnlaySoulConfirm, slotEquipment);
					break;
				default:
					UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_STATE_" + eQUIP_STATE));
					break;
				}
				return false;
			}
			if ((base.BindState & 2) != 0 && !IsBind())
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("EQUIP_BIND_CONFIRM"), null, BoundAndEquipCallBack, slotPack, slotEquipment);
				return false;
			}
			return EquipItem(slotPack, slotEquipment);
		}
		default:
			return false;
		}
	}

	private void UnlayConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int index = (int)info1;
			DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
			if (dlgEquipMain != null)
			{
				dlgEquipMain.OpenChild(DlgEquipMain.ChildPanelEnum.gem);
			}
			DlgGemMain dialog = UEGlobal.GetUIMan().GetDialog<DlgGemMain>();
			if (dialog != null)
			{
				dialog.ShowChild(DlgGemMain.GEM_CHILD.GEM_INLAY);
			}
			DlgGemInlay dialog2 = UEGlobal.GetUIMan().GetDialog<DlgGemInlay>();
			if (dialog2 != null)
			{
				dialog2.SelectEquip(index);
			}
		}
	}

	private void UnlaySoulConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int index = (int)info1;
			DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
			if (dlgEquipMain != null)
			{
				dlgEquipMain.OpenChild(DlgEquipMain.ChildPanelEnum.equipSoul);
			}
			DlgEquipSoulInlay dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipSoulInlay>();
			if (dialog != null)
			{
				dialog.SelectEquip(index);
			}
		}
	}

	private void BoundAndEquipCallBack(DlgMsgBox.MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)info1;
			int slotEquipment = (int)info2;
			UEIvtrEquip uEIvtrEquip = (UEIvtrEquip)UEGlobal.GetHostEquipPack().GetItem(num);
			if (uEIvtrEquip != null)
			{
				uEIvtrEquip.EquipItem(num, slotEquipment);
			}
		}
	}

	public override ItemUseError CheckItemIconState()
	{
		if (DBEssence == null)
		{
			return ItemUseError.ERR_COMMON;
		}
		return base.CheckItemIconState();
	}

	public bool EquipItem(int slotPack, int slotEquipment = -1)
	{
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		if (slotEquipment == -1)
		{
			for (int i = 0; i < 10; i++)
			{
				if (CanEquippedToSlot((EQUIPMENT_SLOT)i))
				{
					if (num2 < 0)
					{
						num2 = i;
					}
					UEIvtrItem packItem = UEGlobal.GetPackItem(IVTR_TYPE.IVTR_EQUIPMENT, i);
					if (packItem == null && num < 0)
					{
						num = i;
						break;
					}
				}
			}
			if (num >= 0)
			{
				num3 = num;
			}
			else
			{
				if (num2 < 0)
				{
					return false;
				}
				num3 = num2;
			}
		}
		else
		{
			num3 = slotEquipment;
		}
		UEC2SCmd.CmdSwapItem(IVTR_TYPE.IVTR_EQUIP_PACK, IVTR_TYPE.IVTR_EQUIPMENT, slotPack, num3);
		if (UEGlobal.GetHelpMan() != null)
		{
			UEGlobal.GetHelpMan().OnHelpEvent(5, (int)base.Tid);
		}
		DlgEquipHover dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipHover>();
		if (dialog != null && dialog.CurEquip != null && dialog.CurEquip == this)
		{
			dialog.Close();
		}
		return true;
	}

	public bool TakeOffItem(int slot)
	{
		UEInventory hostEquipPack = UEGlobal.GetHostEquipPack();
		int num = ((hostEquipPack == null) ? (-1) : hostEquipPack.SearchEmpty());
		if (num < 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOST_PACK_FULL"));
			return false;
		}
		UEC2SCmd.CmdSwapItem(IVTR_TYPE.IVTR_EQUIPMENT, IVTR_TYPE.IVTR_EQUIP_PACK, slot, num);
		return true;
	}

	public EQUIPMENT_SLOT GetEquipSlot()
	{
		for (EQUIPMENT_SLOT eQUIPMENT_SLOT = EQUIPMENT_SLOT.WEAPON; eQUIPMENT_SLOT < EQUIPMENT_SLOT.COUNT; eQUIPMENT_SLOT++)
		{
			if (eQUIPMENT_SLOT < EQUIPMENT_SLOT.RING1)
			{
				if (CanEquippedToSlot(eQUIPMENT_SLOT))
				{
					return eQUIPMENT_SLOT;
				}
			}
			else
			{
				if (!CanEquippedToSlot(eQUIPMENT_SLOT))
				{
					continue;
				}
				UEInventory hostEquipment = UEGlobal.GetHostEquipment();
				int num = 0;
				int num2 = 0;
				UEIvtrEquip uEIvtrEquip = (UEIvtrEquip)hostEquipment.GetItem(8);
				UEIvtrEquip uEIvtrEquip2 = (UEIvtrEquip)hostEquipment.GetItem(9);
				if (uEIvtrEquip != null && uEIvtrEquip == this)
				{
					return EQUIPMENT_SLOT.RING1;
				}
				if (uEIvtrEquip2 != null && uEIvtrEquip2 == this)
				{
					return EQUIPMENT_SLOT.RING2;
				}
				if (uEIvtrEquip != null && uEIvtrEquip2 != null)
				{
					num = uEIvtrEquip.GetFinalFightPower(false);
					num2 = uEIvtrEquip2.GetFinalFightPower(false);
					if (num <= num2)
					{
						return EQUIPMENT_SLOT.RING1;
					}
					return EQUIPMENT_SLOT.RING2;
				}
				if (uEIvtrEquip != null && uEIvtrEquip2 == null)
				{
					return EQUIPMENT_SLOT.RING2;
				}
				if (uEIvtrEquip == null && uEIvtrEquip2 != null)
				{
					return EQUIPMENT_SLOT.RING1;
				}
				if (uEIvtrEquip == null && uEIvtrEquip2 == null)
				{
					return EQUIPMENT_SLOT.RING1;
				}
			}
		}
		return EQUIPMENT_SLOT.INVALID;
	}

	public bool CanEquippedToSlot(EQUIPMENT_SLOT equipslot)
	{
		return ((EquipMask & (1 << (int)equipslot)) != 0) ? true : false;
	}

	public bool CanEquippedToProf(int prof)
	{
		return ((ProfReq & (1 << prof)) != 0) ? true : false;
	}

	public bool CanEquippedToGender(int gender)
	{
		return (GenderReq == gender || GenderReq == 2) ? true : false;
	}

	public bool CanEquippedToHost()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			return (CanEquippedToProf(UEGlobal.GetHostPlayer().Profession) && CanEquippedToGender(UEGlobal.GetHostPlayer().Gender)) ? true : false;
		}
		return false;
	}

	public int GetLevelRequirement()
	{
		if (DBEssence == null)
		{
			return 1;
		}
		if (DynaData != null && DynaData.upgrade_level > 0)
		{
			return DynaData.upgrade_level;
		}
		return LevelReq;
	}

	public virtual EQUIP_TYPE GetEquipmentType()
	{
		return (DBEssence == null) ? EQUIP_TYPE.EQUIP_UNKNOWN : ((EQUIP_TYPE)DBEssence.equip_type);
	}

	public virtual int GetEquipmentLevel()
	{
		return (DBEssence != null) ? DBEssence.level : 0;
	}

	public bool IsWeapon()
	{
		return GetEquipmentType() == EQUIP_TYPE.EQUIP_WEAPON;
	}

	public bool IsArmor()
	{
		return GetEquipmentType() == EQUIP_TYPE.EQUIP_ARMOR;
	}

	public bool IsFashion()
	{
		return GetEquipmentType() == EQUIP_TYPE.EQUIP_FASHION;
	}

	public override bool CompareItemSequence(UEIvtrItem item)
	{
		if (item == null)
		{
			return false;
		}
		if (base.ClassID == item.ClassID)
		{
			UEIvtrEquip uEIvtrEquip = (UEIvtrEquip)item;
			if (DynaData.enhance_level > uEIvtrEquip.DynaData.enhance_level)
			{
				return true;
			}
			if (DynaData.enhance_level < uEIvtrEquip.DynaData.enhance_level)
			{
				return false;
			}
			if (base.Quality > uEIvtrEquip.Quality)
			{
				return true;
			}
			if (base.Quality < uEIvtrEquip.Quality)
			{
				return false;
			}
			if (DBEssence.require_level > uEIvtrEquip.DBEssence.require_level)
			{
				return true;
			}
			if (DBEssence.require_level < uEIvtrEquip.DBEssence.require_level)
			{
				return false;
			}
			if (DBEssence.equip_mask < uEIvtrEquip.DBEssence.equip_mask)
			{
				return true;
			}
			if (DBEssence.equip_mask > uEIvtrEquip.DBEssence.equip_mask)
			{
				return false;
			}
		}
		return base.CompareItemSequence(item);
	}

	public float GetEnhanceRatio(int level)
	{
		int num = level - 1;
		if (num < 0)
		{
			return 0f;
		}
		if (num >= 40)
		{
			level = 39;
		}
		uint ext_ID = DBEssence.ext_ID;
		if (ext_ID != 0)
		{
			DATA_TYPE dt;
			ENHANCE_ADDON_CONFIG eNHANCE_ADDON_CONFIG = (ENHANCE_ADDON_CONFIG)UEGlobal.GetDataMan().GetData(ext_ID, ID_SPACE.ID_SPACE_CONFIG, out dt);
			if (eNHANCE_ADDON_CONFIG != null && dt == DATA_TYPE.DT_ENHANCE_ADDON_CONFIG)
			{
				return eNHANCE_ADDON_CONFIG.ratio_addon[num];
			}
		}
		return 0f;
	}

	public int GetNowGemNum()
	{
		if (DynaData == null || DynaData.inlay_id == null)
		{
			return 0;
		}
		int num = DynaData.inlay_id.Length;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (DynaData.inlay_id[i] != 0)
			{
				num2++;
			}
		}
		return num2;
	}

	public int GetSlotNum()
	{
		return DynaData.inlay_num;
	}

	public uint[] GetInlayGem()
	{
		if (DynaData != null)
		{
			return DynaData.inlay_id;
		}
		return null;
	}

	public int GetOpenHoleNum()
	{
		return DynaData.inlay_num;
	}

	public UI_ERROR_CODE CheckCanBaptize()
	{
		int num = DynaData.refine_addon.Length;
		for (int i = 0; i < num; i++)
		{
			if (DynaData.refine_addon[i].id != 0)
			{
				return UI_ERROR_CODE.ERRORCODE_SUCCESS;
			}
		}
		return UI_ERROR_CODE.ERRORCODE_30;
	}

	public int GetRefineIndex(int refineId)
	{
		if (DynaData == null)
		{
			return -1;
		}
		int result = -1;
		int num = DynaData.refine_addon.Length;
		for (int i = 0; i < num; i++)
		{
			if (DynaData.refine_addon[i] != null)
			{
				DATA_TYPE dt;
				REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = ((UEGlobal.GetDataMan() != null) ? (UEGlobal.GetDataMan().GetData((uint)DynaData.refine_addon[i].id, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG) : null);
				if (rEFINE_ADDON_CONFIG != null && rEFINE_ADDON_CONFIG.prop_type == refineId)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	public UI_ERROR_CODE CheckCanIntensify()
	{
		if (IsTopIntensifyLvl())
		{
			return UI_ERROR_CODE.ERRORCODE_26;
		}
		return UI_ERROR_CODE.ERRORCODE_SUCCESS;
	}

	public UI_ERROR_CODE CheckCanInlay()
	{
		if (GetNowGemNum() >= DynaData.inlay_num)
		{
			return UI_ERROR_CODE.ERRORCODE_29;
		}
		return UI_ERROR_CODE.ERRORCODE_SUCCESS;
	}

	public UI_ERROR_CODE CheckCanUninlay()
	{
		if (GetNowGemNum() > 0)
		{
			return UI_ERROR_CODE.ERRORCODE_SUCCESS;
		}
		return UI_ERROR_CODE.ERRORCODE_14;
	}

	public bool IsTopIntensifyLvl()
	{
		return EquipProp.reinforceLv >= EquipProp.reinforceMaxLv;
	}

	public UI_ERROR_CODE CheckCanIntensifyTransferSrc()
	{
		if (EquipProp == null || EquipProp.reinforceLv <= 0)
		{
			return UI_ERROR_CODE.ERRORCODE_3;
		}
		return UI_ERROR_CODE.ERRORCODE_SUCCESS;
	}

	public UI_ERROR_CODE CheckCanIntensifyTransferDst(IVTR_TYPE packType, int slot)
	{
		UEInventory uEInventory = ((UEGlobal.GetHostPackSet() == null) ? null : UEGlobal.GetHostPackSet().GetPack(packType));
		if (uEInventory == null)
		{
			return UI_ERROR_CODE.ERRORCODE_1;
		}
		UEIvtrItem item = uEInventory.GetItem(slot);
		if (item == null)
		{
			return UI_ERROR_CODE.ERRORCODE_1;
		}
		UEIvtrEquip uEIvtrEquip = (UEIvtrEquip)item;
		if (uEIvtrEquip == null || uEIvtrEquip.EquipProp == null || EquipProp == null)
		{
			return UI_ERROR_CODE.ERRORCODE_1;
		}
		if ((EquipMask & uEIvtrEquip.EquipMask) == 0)
		{
			return UI_ERROR_CODE.ERRORCODE_4;
		}
		if (uEIvtrEquip.EquipProp.reinforceLv <= EquipProp.reinforceLv)
		{
			return UI_ERROR_CODE.ERRORCODE_5;
		}
		if (uEIvtrEquip.GetLevelRequirement() > GetLevelRequirement())
		{
			return UI_ERROR_CODE.ERRORCODE_6;
		}
		return UI_ERROR_CODE.ERRORCODE_SUCCESS;
	}

	protected int VisualizeFloatPercent(int p)
	{
		return (int)((float)p * 100f + 0.5f);
	}

	public float GetUpgradeRatio(int lv)
	{
		if (DynaData != null && UpgradeConfig != null && lv > 0 && lv <= UpgradeConfig.all_upgrade_ratio.Length)
		{
			return UpgradeConfig.all_upgrade_ratio[lv - 1];
		}
		return 0f;
	}

	public int GetCompareAttribute(int essenceNum)
	{
		int reinforceAdd = 0;
		int upgradeAdd = 0;
		return GetAddAttribute(essenceNum, ref reinforceAdd, ref upgradeAdd);
	}

	protected int GetAddAttribute(int essenceNum, ref int reinforceAdd, ref int upgradeAdd)
	{
		float upgradeRatio = 0f;
		float reinforceRatio = 0f;
		if (EquipProp != null && EquipProp.reinforceLv > 0)
		{
			reinforceRatio = EquipProp.reinforceRatioChanged;
		}
		if (UpgradeConfig != null)
		{
			upgradeRatio = GetUpgradeRatio(DynaData.upgrade_level);
		}
		return GetAddAttribute(essenceNum, reinforceRatio, upgradeRatio, ref reinforceAdd, ref upgradeAdd);
	}

	public int GetAddAttribute(int essenceNum, float reinforceRatio, float upgradeRatio, ref int reinforceAdd, ref int upgradeAdd)
	{
		reinforceRatio++;
		upgradeRatio++;
		int num = UEMathUtil.Ceil((float)essenceNum * reinforceRatio * upgradeRatio);
		upgradeAdd = UEMathUtil.Ceil((float)essenceNum * upgradeRatio) - essenceNum;
		reinforceAdd = num - essenceNum - upgradeAdd;
		return num;
	}

	protected string GetAttackDesc(bool isRecast = false)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (isRecast)
		{
			if (DynaData.recast_prop_ratio == null)
			{
				return null;
			}
			if (RandomConfig == null)
			{
				return null;
			}
			int num4 = (int)((float)RandomConfig.dmg_var_point[5] * DynaData.recast_prop_ratio.dmg);
			num = DBEssence.min_dmg + num4;
			num2 = DBEssence.max_dmg + num4;
			int num5 = (int)((float)RandomConfig.dmg_max_point[5] * DynaData.recast_prop_ratio.dmg_var);
			num2 += num5;
			num3 = (num2 + num) / 2;
			if (num <= 0 || num2 <= 0)
			{
				return null;
			}
		}
		else
		{
			if (!EquipProp.IsHasAtk())
			{
				return null;
			}
			num = EquipProp.damageMin;
			num2 = EquipProp.damageMax;
			num3 = EquipProp.damageAvg;
		}
		string empty = string.Empty;
		string text = UEGlobal.GetString("ATTACK");
		if (IsWeapon())
		{
			int reinforceAdd = 0;
			int upgradeAdd = 0;
			GetAddAttribute(num, ref reinforceAdd, ref upgradeAdd);
			int reinforceAdd2 = 0;
			int upgradeAdd2 = 0;
			GetAddAttribute(num2, ref reinforceAdd2, ref upgradeAdd2);
			if (EquipProp.reinforceLv > 0)
			{
				return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_RANGE_INT_EXT_FORMAT"), text, num + upgradeAdd, num2 + upgradeAdd2, reinforceAdd, reinforceAdd2);
			}
			return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_RANGE_INT_FORMAT"), text, num + upgradeAdd, num2 + upgradeAdd2);
		}
		int reinforceAdd3 = 0;
		int upgradeAdd3 = 0;
		GetAddAttribute(num3, ref reinforceAdd3, ref upgradeAdd3);
		if (EquipProp.reinforceLv > 0)
		{
			return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_EXT_FORMAT"), text, num3 + upgradeAdd3, reinforceAdd3);
		}
		return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_FORMAT"), text, num3 + upgradeAdd3);
	}

	protected string GetDefenceDesc(bool isRecast = false)
	{
		int num = 0;
		if (isRecast)
		{
			if (DynaData.recast_prop_ratio == null)
			{
				return null;
			}
			if (RandomConfig == null)
			{
				return null;
			}
			int num2 = (int)((float)RandomConfig.def_point[5] * DynaData.recast_prop_ratio.def);
			num = DBEssence.defence + num2;
			if (num <= 0)
			{
				return null;
			}
		}
		else
		{
			if (!EquipProp.IsHasDef())
			{
				return null;
			}
			num = EquipProp.defence;
		}
		int reinforceAdd = 0;
		int upgradeAdd = 0;
		GetAddAttribute(num, ref reinforceAdd, ref upgradeAdd);
		string empty = string.Empty;
		string arg = UEGlobal.GetString("DEFENCE");
		if (EquipProp.reinforceLv > 0)
		{
			return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_EXT_FORMAT"), arg, num + upgradeAdd, reinforceAdd);
		}
		return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_FORMAT"), arg, num + upgradeAdd);
	}

	protected string GetHpDesc(bool isRecast = false)
	{
		int num = 0;
		if (isRecast)
		{
			if (DynaData.recast_prop_ratio == null)
			{
				return null;
			}
			if (RandomConfig == null)
			{
				return null;
			}
			int num2 = (int)((float)RandomConfig.hp_point[5] * DynaData.recast_prop_ratio.max_hp);
			num = DBEssence.hp + num2;
			if (num <= 0)
			{
				return null;
			}
		}
		else
		{
			if (!EquipProp.IsHasHpAdded())
			{
				return null;
			}
			num = EquipProp.hpAdded;
		}
		int reinforceAdd = 0;
		int upgradeAdd = 0;
		GetAddAttribute(num, ref reinforceAdd, ref upgradeAdd);
		string empty = string.Empty;
		string arg = UEGlobal.GetString("HP");
		if (EquipProp.reinforceLv > 0)
		{
			return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_EXT_FORMAT"), arg, num + upgradeAdd, reinforceAdd);
		}
		return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_FORMAT"), arg, num + upgradeAdd);
	}

	protected string GetHitDesc(bool isRecast = false)
	{
		int num = 0;
		if (isRecast)
		{
			if (DynaData.recast_prop_ratio == null)
			{
				return null;
			}
			if (RandomConfig == null)
			{
				return null;
			}
			int num2 = (int)((float)RandomConfig.hit_point[3] * DynaData.recast_prop_ratio.attack);
			num = DBEssence.hit + num2;
			if (num <= 0)
			{
				return null;
			}
		}
		else
		{
			if (!EquipProp.IsHasHit())
			{
				return null;
			}
			num = EquipProp.hit;
		}
		int reinforceAdd = 0;
		int upgradeAdd = 0;
		GetAddAttribute(num, ref reinforceAdd, ref upgradeAdd);
		string empty = string.Empty;
		string arg = UEGlobal.GetString("HIT");
		if (EquipProp.reinforceLv > 0)
		{
			return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_EXT_FORMAT"), arg, num + upgradeAdd, reinforceAdd);
		}
		return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_FORMAT"), arg, num + upgradeAdd);
	}

	protected string GetDodgeDesc(bool isRecast = false)
	{
		int num = 0;
		if (isRecast)
		{
			if (DynaData.recast_prop_ratio == null)
			{
				return null;
			}
			if (RandomConfig == null)
			{
				return null;
			}
			int num2 = (int)((float)RandomConfig.jouk_point[3] * DynaData.recast_prop_ratio.armor);
			num = DBEssence.dodge + num2;
			if (num <= 0)
			{
				return null;
			}
		}
		else
		{
			if (!EquipProp.IsHasDodge())
			{
				return null;
			}
			num = EquipProp.dodge;
		}
		int reinforceAdd = 0;
		int upgradeAdd = 0;
		GetAddAttribute(num, ref reinforceAdd, ref upgradeAdd);
		string empty = string.Empty;
		string arg = UEGlobal.GetString("ARMOR");
		if (EquipProp.reinforceLv > 0)
		{
			return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_EXT_FORMAT"), arg, num + upgradeAdd, reinforceAdd);
		}
		return empty + string.Format(UEGlobal.GetString("EQUIP_PROP_INT_FORMAT"), arg, num + upgradeAdd);
	}

	public List<string> GetBasePropDesc(bool isRecast = false)
	{
		List<string> list = new List<string>();
		string text = null;
		text = GetAttackDesc(isRecast);
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		text = GetDefenceDesc(isRecast);
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		text = GetHpDesc(isRecast);
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		text = GetHitDesc(isRecast);
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		text = GetDodgeDesc(isRecast);
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		return list;
	}

	protected virtual int GetSpecialLvl(string fmt)
	{
		int num = ((EquipProp != null) ? EquipProp.reinforceLv : 0);
		if (num > 0)
		{
			fmt = string.Format("+{0}", num);
			return num;
		}
		return -1;
	}

	public void GetSuiteEquipDesc(out string suitename, out string[] equipnames, out string[] addondescs)
	{
		if (DBEssence.id_suit_conf == 0)
		{
			suitename = null;
			equipnames = null;
			addondescs = null;
			return;
		}
		DATA_TYPE dt;
		SUITE_CONFIG sUITE_CONFIG = UEGlobal.GetDataMan().GetData(DBEssence.id_suit_conf, ID_SPACE.ID_SPACE_CONFIG, out dt) as SUITE_CONFIG;
		if (sUITE_CONFIG == null || dt != DATA_TYPE.DT_SUITE_CONFIG)
		{
			suitename = null;
			equipnames = null;
			addondescs = null;
			return;
		}
		bool[] arrEquiped;
		int suitCurEquipCount = GetSuitCurEquipCount(false, out arrEquiped);
		int num = 0;
		for (int i = 0; i < sUITE_CONFIG.equip_parts.Length; i++)
		{
			if (sUITE_CONFIG.equip_parts[i] != 0)
			{
				num++;
			}
		}
		suitename = string.Format(UEGlobal.GetString("EQUIP_PROP_SUIT_NAME"), sUITE_CONFIG.name, suitCurEquipCount, num);
		equipnames = new string[sUITE_CONFIG.equip_parts.Length];
		if (arrEquiped != null && arrEquiped.Length == sUITE_CONFIG.equip_parts.Length)
		{
			for (int j = 0; j < num; j++)
			{
				int colidx = (arrEquiped[j] ? 2 : 0);
				equipnames[j] = GetDescText(colidx, false, UEDataUtil.GetItemName(sUITE_CONFIG.equip_parts[j]));
			}
		}
		addondescs = new string[sUITE_CONFIG.active_addon_id.Length];
		int num2 = suitCurEquipCount - 1;
		for (int k = 0; k < sUITE_CONFIG.active_addon_id.Length; k++)
		{
			if (sUITE_CONFIG.active_addon_id[k] == 0)
			{
				continue;
			}
			ADDON_PACKAGE_CONFIG aDDON_PACKAGE_CONFIG = ((UEGlobal.GetDataMan() != null) ? (UEGlobal.GetDataMan().GetData(sUITE_CONFIG.active_addon_id[k], ID_SPACE.ID_SPACE_CONFIG, out dt) as ADDON_PACKAGE_CONFIG) : null);
			if (aDDON_PACKAGE_CONFIG != null && dt == DATA_TYPE.DT_ADDON_PACKAGE_CONFIG)
			{
				int colidx2 = ((k < num2) ? 2 : 0);
				List<AddonProp> addonPropsByAddonPackID = UEPropUtil.GetAddonPropsByAddonPackID(aDDON_PACKAGE_CONFIG.id);
				string text = null;
				if (addonPropsByAddonPackID != null && addonPropsByAddonPackID.Count > 0)
				{
					text = addonPropsByAddonPackID[0].GetDesc();
				}
				addondescs[k] = GetDescText(colidx2, false, UEGlobal.GetString("EQUIP_PROP_SUIT_ADDON"), k + 2, text);
			}
		}
	}

	private int GetSuitCurEquipCount(bool assumePuton, out bool[] arrEquiped)
	{
		DATA_TYPE dt;
		SUITE_CONFIG sUITE_CONFIG = UEGlobal.GetDataMan().GetData(DBEssence.id_suit_conf, ID_SPACE.ID_SPACE_CONFIG, out dt) as SUITE_CONFIG;
		if (sUITE_CONFIG == null || dt != DATA_TYPE.DT_SUITE_CONFIG)
		{
			arrEquiped = null;
			return 0;
		}
		arrEquiped = new bool[sUITE_CONFIG.equip_parts.Length];
		uint[] array = ((UEGlobal.GetHostPlayer() == null) ? null : UEGlobal.GetHostPlayer().Equips);
		if (array == null || array.Length <= 0)
		{
			return 0;
		}
		bool flag = false;
		int num = 0;
		List<uint> list = new List<uint>(array);
		for (int i = 0; i < sUITE_CONFIG.equip_parts.Length; i++)
		{
			if (sUITE_CONFIG.equip_parts[i] == 0)
			{
				continue;
			}
			int num2 = list.IndexOf(sUITE_CONFIG.equip_parts[i]);
			if (num2 != -1)
			{
				num++;
				arrEquiped[i] = true;
				list[num2] = 0u;
				if (sUITE_CONFIG.equip_parts[i] == base.Tid)
				{
					flag = true;
				}
			}
		}
		if (assumePuton && !flag)
		{
			for (int j = 0; j < sUITE_CONFIG.equip_parts.Length; j++)
			{
				if (sUITE_CONFIG.equip_parts[j] == base.Tid)
				{
					num++;
					arrEquiped[j] = true;
					break;
				}
			}
		}
		return num;
	}

	public int GetFinalFightPower(bool assumePuton)
	{
		if (EquipProp != null)
		{
			float enhanceFightPower = GetEnhanceFightPower(assumePuton);
			int equipAdvanceFightPower = GetEquipAdvanceFightPower();
			return (int)(EquipProp.essFightPower + (float)EquipProp.refineFightPower + (float)EquipProp.specAddonFightPower + enhanceFightPower + (float)equipAdvanceFightPower);
		}
		return -1;
	}

	private float GetEnhanceFightPower(bool assumePuton)
	{
		if (DBEssence == null)
		{
			return 0f;
		}
		UEInventory uEInventory = ((UEGlobal.GetHostPackSet() == null) ? null : UEGlobal.GetHostPackSet().GetPack(IVTR_TYPE.IVTR_EQUIPMENT));
		if (uEInventory == null)
		{
			return 0f;
		}
		float num = 0f;
		int num2 = uEInventory.FindItem(base.Tid);
		UEIvtrItem uEIvtrItem = null;
		if (num2 >= 0)
		{
			uEIvtrItem = uEInventory.GetItem(num2);
		}
		if (uEIvtrItem != null && uEIvtrItem == this && EquipProp != null)
		{
			num = EquipProp.reinforceRatioChanged;
		}
		else if (assumePuton)
		{
			UEIvtrEquip uEIvtrEquip = uEInventory.GetItem((int)GetEquipSlot()) as UEIvtrEquip;
			if (uEIvtrEquip != null && uEIvtrEquip.EquipProp != null)
			{
				num = uEIvtrEquip.EquipProp.reinforceRatioChanged;
			}
		}
		else
		{
			num = EquipProp.reinforceRatioChanged;
		}
		float upgradeRatio = GetUpgradeRatio(DynaData.upgrade_level);
		return CalEnhanceFightPower(num + 1f, upgradeRatio + 1f);
	}

	private List<uint> GetSuitAddonPacks(bool assumePuton)
	{
		List<uint> list = new List<uint>();
		bool[] arrEquiped;
		int suitCurEquipCount = GetSuitCurEquipCount(assumePuton, out arrEquiped);
		DATA_TYPE dt;
		SUITE_CONFIG sUITE_CONFIG = UEGlobal.GetDataMan().GetData(DBEssence.id_suit_conf, ID_SPACE.ID_SPACE_CONFIG, out dt) as SUITE_CONFIG;
		if (sUITE_CONFIG == null || dt != DATA_TYPE.DT_SUITE_CONFIG)
		{
			return list;
		}
		if (suitCurEquipCount > 0)
		{
			int num = suitCurEquipCount - 1;
			for (int i = 0; i < sUITE_CONFIG.active_addon_id.Length; i++)
			{
				if (sUITE_CONFIG.active_addon_id[i] != 0)
				{
					ADDON_PACKAGE_CONFIG aDDON_PACKAGE_CONFIG = UEGlobal.GetDataMan().GetData(sUITE_CONFIG.active_addon_id[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as ADDON_PACKAGE_CONFIG;
					if (aDDON_PACKAGE_CONFIG != null && dt == DATA_TYPE.DT_ADDON_PACKAGE_CONFIG && i < num)
					{
						list.Add(aDDON_PACKAGE_CONFIG.id);
					}
				}
			}
		}
		return list;
	}

	private List<AddonProp> GetSuitAddonProps(bool assumePuton)
	{
		List<AddonProp> list = new List<AddonProp>();
		List<uint> suitAddonPacks = GetSuitAddonPacks(assumePuton);
		for (int i = 0; i < suitAddonPacks.Count; i++)
		{
			if (suitAddonPacks[i] != 0)
			{
				DATA_TYPE dt;
				ADDON_PACKAGE_CONFIG aDDON_PACKAGE_CONFIG = UEGlobal.GetDataMan().GetData(suitAddonPacks[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as ADDON_PACKAGE_CONFIG;
				if (aDDON_PACKAGE_CONFIG != null && dt == DATA_TYPE.DT_ADDON_PACKAGE_CONFIG)
				{
					list.AddRange(UEPropUtil.GetAddonPropsByAddonPackID(aDDON_PACKAGE_CONFIG.id));
				}
			}
		}
		return list;
	}

	private int GetSuitFightPower(bool assumePuton)
	{
		int num = 0;
		List<uint> suitAddonPacks = GetSuitAddonPacks(assumePuton);
		for (int i = 0; i < suitAddonPacks.Count; i++)
		{
			if (suitAddonPacks[i] != 0)
			{
				DATA_TYPE dt;
				ADDON_PACKAGE_CONFIG aDDON_PACKAGE_CONFIG = UEGlobal.GetDataMan().GetData(suitAddonPacks[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as ADDON_PACKAGE_CONFIG;
				if (aDDON_PACKAGE_CONFIG != null && dt == DATA_TYPE.DT_ADDON_PACKAGE_CONFIG && aDDON_PACKAGE_CONFIG.fight_power > 0)
				{
					num += aDDON_PACKAGE_CONFIG.fight_power;
				}
			}
		}
		return num;
	}

	public string GetProfReqDesc()
	{
		bool flag = true;
		for (int i = 1; i < 7; i++)
		{
			if (((1 << i) & ProfReq) == 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return UEGlobal.GetString("ALL_PROF");
		}
		string text = string.Empty;
		int profession = UEGlobal.GetHostPlayer().Profession;
		int index = ((((1 << profession) & ProfReq) == 0) ? 6 : 2);
		for (int j = 1; j < 7; j++)
		{
			if (((1 << j) & ProfReq) != 0)
			{
				text += UEPlayerUtil.GetProfessionName(j);
				text += ",";
			}
		}
		text = text.TrimEnd(',');
		return UEUtility.GetColorStr(index) + text;
	}

	private void CalEquipProp()
	{
		if (DBEssence == null || EquipProp == null || DynaData == null)
		{
			return;
		}
		float num = 0f;
		if (RandomConfig != null)
		{
			int num2 = (int)((float)RandomConfig.dmg_var_point[5] * DynaData.prop_ratio.dmg);
			EquipProp.damageMin = DBEssence.min_dmg + num2;
			EquipProp.damageMax = DBEssence.max_dmg + num2;
			num += (float)num2 * 5f;
			int num3 = (int)((float)RandomConfig.dmg_max_point[5] * DynaData.prop_ratio.dmg_var);
			EquipProp.damageMax += num3;
			num += (float)num3 * 5f / 2f;
			EquipProp.damageAvg = (EquipProp.damageMin + EquipProp.damageMax) / 2;
			int num4 = (int)((float)RandomConfig.def_point[5] * DynaData.prop_ratio.def);
			EquipProp.defence = DBEssence.defence + num4;
			num += (float)num4 * 15f;
			int num5 = (int)((float)RandomConfig.hp_point[5] * DynaData.prop_ratio.max_hp);
			EquipProp.hpAdded = DBEssence.hp + num5;
			num += (float)num5 * 0.3f;
			int num6 = (int)((float)RandomConfig.hit_point[3] * DynaData.prop_ratio.attack);
			EquipProp.hit = DBEssence.hit + num6;
			num += (float)num6 * 12.5f;
			int num7 = (int)((float)RandomConfig.jouk_point[3] * DynaData.prop_ratio.armor);
			EquipProp.dodge = DBEssence.dodge + num7;
			num += (float)num7 * 12.5f;
		}
		else
		{
			EquipProp = new ENHANCE_PROPERTY();
			EquipProp.damageMin = DBEssence.min_dmg;
			EquipProp.damageMax = DBEssence.max_dmg;
			EquipProp.damageAvg = (EquipProp.damageMin + EquipProp.damageMax) / 2;
			EquipProp.defence = DBEssence.defence;
			EquipProp.hpAdded = DBEssence.hp;
			EquipProp.mpAdded = DBEssence.mp;
			EquipProp.hit = DBEssence.hit;
			EquipProp.dodge = DBEssence.dodge;
		}
		EquipProp.reinforceLv = DynaData.enhance_level;
		uint ext_ID = DBEssence.ext_ID;
		if (ext_ID != 0)
		{
			bool flag = false;
			float num8 = 0f;
			UEIvtrEquipAdvance equip_advance = DynaData.equip_advance;
			if (equip_advance != null && equip_advance.CanEquipAdvance() && equip_advance.GetCurrentEquipAdvanceLevel() > 1)
			{
				flag = true;
				num8 = 1f + equip_advance.GetCurrentEquipReinforceRatio();
			}
			DATA_TYPE dt;
			ENHANCE_ADDON_CONFIG eNHANCE_ADDON_CONFIG = (ENHANCE_ADDON_CONFIG)UEGlobal.GetDataMan().GetData(ext_ID, ID_SPACE.ID_SPACE_CONFIG, out dt);
			if (eNHANCE_ADDON_CONFIG != null && dt == DATA_TYPE.DT_ENHANCE_ADDON_CONFIG)
			{
				ENHANCE_RATIO_CONFIG eNHANCE_RATIO_CONFIG = (ENHANCE_RATIO_CONFIG)UEGlobal.GetDataMan().GetData(DBEssence.id_enhance_data_conf, ID_SPACE.ID_SPACE_CONFIG, out dt);
				if (EquipProp.reinforceLv > eNHANCE_ADDON_CONFIG.ratio_addon.Length - 1)
				{
					int num9 = eNHANCE_ADDON_CONFIG.ratio_addon.Length - 1;
					EquipProp.reinforceRatio = eNHANCE_ADDON_CONFIG.ratio_addon[num9];
					EquipProp.nextReinforceRatio = 0f;
					EquipProp.reinforceNeedTid = 0u;
					EquipProp.reinforceNeedCount = 0u;
					EquipProp.reinforceNeedMoney = 0u;
					EquipProp.reinforceSucRatio = 0f;
					if (flag)
					{
						EquipProp.reinforceRatioChanged = EquipProp.reinforceRatio * num8;
						EquipProp.nextRefinforceRatioChanged = 0f;
					}
					else
					{
						EquipProp.reinforceRatioChanged = EquipProp.reinforceRatio;
						EquipProp.nextRefinforceRatioChanged = 0f;
					}
				}
				else
				{
					if (EquipProp.reinforceLv > 0)
					{
						EquipProp.reinforceRatio = eNHANCE_ADDON_CONFIG.ratio_addon[EquipProp.reinforceLv - 1];
						EquipProp.nextReinforceRatio = eNHANCE_ADDON_CONFIG.ratio_addon[EquipProp.reinforceLv];
						if (flag)
						{
							EquipProp.reinforceRatioChanged = EquipProp.reinforceRatio * num8;
							EquipProp.nextRefinforceRatioChanged = EquipProp.nextReinforceRatio * num8;
						}
						else
						{
							EquipProp.reinforceRatioChanged = EquipProp.reinforceRatio;
							EquipProp.nextRefinforceRatioChanged = EquipProp.nextReinforceRatio;
						}
					}
					else
					{
						EquipProp.reinforceRatio = 0f;
						EquipProp.nextReinforceRatio = eNHANCE_ADDON_CONFIG.ratio_addon[0];
						if (flag)
						{
							EquipProp.reinforceRatioChanged = 0f;
							EquipProp.nextRefinforceRatioChanged = EquipProp.nextReinforceRatio * num8;
						}
						else
						{
							EquipProp.reinforceRatioChanged = 0f;
							EquipProp.nextRefinforceRatioChanged = EquipProp.nextReinforceRatio;
						}
					}
					if (eNHANCE_RATIO_CONFIG != null)
					{
						EquipProp.reinforceNeedTid = eNHANCE_RATIO_CONFIG.data_conf[EquipProp.reinforceLv].enhance_item_id1;
						EquipProp.reinforceNeedCount = eNHANCE_RATIO_CONFIG.data_conf[EquipProp.reinforceLv].enhance_item_num;
						EquipProp.reinforceNeedMoney = eNHANCE_RATIO_CONFIG.data_conf[EquipProp.reinforceLv].enhance_item_money;
						EquipProp.reinforceSucRatio = eNHANCE_RATIO_CONFIG.data_conf[EquipProp.reinforceLv].enhance_ratio_by_level;
					}
				}
			}
		}
		GEM_ESSENCE gEM_ESSENCE = null;
		GemTypeMask = 0;
		if (DynaData.inlay_id != null)
		{
			for (int i = 0; i < DynaData.inlay_id.Length; i++)
			{
				if (DynaData.inlay_id[i] != 0)
				{
					DATA_TYPE dt2;
					gEM_ESSENCE = UEGlobal.GetDataMan().GetData(DynaData.inlay_id[i], ID_SPACE.ID_SPACE_ESSENCE, out dt2) as GEM_ESSENCE;
					if (gEM_ESSENCE != null && dt2 == DATA_TYPE.DT_GEM_ESSENCE)
					{
						GemTypeMask |= 1 << gEM_ESSENCE.gem_type;
					}
				}
			}
		}
		EquipProp.essFightPower = DBEssence.fight_power + (int)num;
		if (DynaData.refine_addon != null)
		{
			int num10 = DynaData.refine_addon.Length;
			REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = null;
			EquipProp.refineFightPower = 0;
			for (int j = 0; j < num10; j++)
			{
				if (DynaData.refine_addon[j] == null || DynaData.refine_addon[j].id == 0)
				{
					continue;
				}
				if (DynaData.refine_addon[j].id < 0)
				{
					UELogMan.LogError(base.Tid + ", DynaData.refine_addon[i].id == " + DynaData.refine_addon[j].id);
					continue;
				}
				DATA_TYPE dt3;
				rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData((uint)DynaData.refine_addon[j].id, ID_SPACE.ID_SPACE_CONFIG, out dt3) as REFINE_ADDON_CONFIG;
				if (rEFINE_ADDON_CONFIG != null && dt3 == DATA_TYPE.DT_REFINE_ADDON_CONFIG)
				{
					float num11 = 1f;
					float num12 = 1f + GetEquipMergeStrengthenFactor();
					DATA_TYPE dt4;
					REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG2 = UEGlobal.GetDataMan().GetData((uint)DynaData.refine_addon[j].id, ID_SPACE.ID_SPACE_CONFIG, out dt4) as REFINE_ADDON_CONFIG;
					if (rEFINE_ADDON_CONFIG2 != null && dt4 == DATA_TYPE.DT_REFINE_ADDON_CONFIG && rEFINE_ADDON_CONFIG2.high != 0f)
					{
						num11 = rEFINE_ADDON_CONFIG2.high;
					}
					if (num11 >= 1f)
					{
						int refineAddonFightPower = UEPropUtil.GetRefineAddonFightPower(rEFINE_ADDON_CONFIG, 1f, rEFINE_ADDON_CONFIG.combat, this);
						EquipProp.refineFightPower += (int)((float)(int)(DynaData.refine_addon[j].ratio * (num11 * num12)) * ((float)refineAddonFightPower * num12 / (num11 * num12)));
					}
					else
					{
						EquipProp.refineFightPower += (int)(DynaData.refine_addon[j].ratio * (float)UEPropUtil.GetRefineAddonFightPower(rEFINE_ADDON_CONFIG, 1f, rEFINE_ADDON_CONFIG.combat, this) * num12);
					}
				}
			}
		}
		if (DynaData.spec_addon_group != 0)
		{
			if (DynaData.spec_addon_group < 0)
			{
				UELogMan.LogError(base.Tid + ", DynaData.spec_addon_group == " + DynaData.spec_addon_group);
			}
			else
			{
				EquipProp.specAddonFightPower = UEPropUtil.GetFightPowerByAddonPackID((uint)DynaData.spec_addon_group);
			}
		}
	}

	public List<string> GetAddonDesc(bool haveGemSlot = false, bool recast = false)
	{
		List<string> list = new List<string>();
		List<AddonProp> addon = GetAddon(haveGemSlot, recast);
		for (int i = 0; i < addon.Count; i++)
		{
			list.Add(addon[i].GetDesc());
		}
		return list;
	}

	public List<AddonProp> GetAddon(bool haveGemSlot = false, bool recast = false)
	{
		List<AddonProp> list = new List<AddonProp>();
		List<AddonProp> specAddonProps = GetSpecAddonProps(recast);
		for (int i = 0; i < specAddonProps.Count; i++)
		{
			if (specAddonProps[i] != null && (specAddonProps[i].type != 64 || haveGemSlot))
			{
				list.Add(specAddonProps[i]);
			}
		}
		specAddonProps = GetRefineAddonProps(recast);
		for (int j = 0; j < specAddonProps.Count; j++)
		{
			if (specAddonProps[j] != null && (specAddonProps[j].type != 64 || haveGemSlot))
			{
				list.Add(specAddonProps[j]);
			}
		}
		return list;
	}

	public int GetReinforceLevelAfterEquip()
	{
		UEIvtrEquip destEquip = UIUtility.GetDestEquip(this);
		return (destEquip != null && destEquip.EquipProp != null) ? destEquip.EquipProp.reinforceLv : 0;
	}

	public List<AddonProp> GetCompareBaseProps()
	{
		List<AddonProp> list = new List<AddonProp>();
		UEIvtrEquip destEquip = UIUtility.GetDestEquip(this);
		if (EquipProp.IsHasAtk())
		{
			if (IsWeapon())
			{
				AddonProp addonProp = new AddonProp();
				addonProp.type = 5u;
				addonProp.isInt = true;
				addonProp.intValue = GetCompareAttribute(EquipProp.damageMin);
				list.Add(addonProp);
				addonProp = new AddonProp();
				addonProp.type = 7u;
				addonProp.isInt = true;
				addonProp.intValue = GetCompareAttribute(EquipProp.damageMax);
				list.Add(addonProp);
			}
			else
			{
				AddonProp addonProp2 = new AddonProp();
				addonProp2.type = 5u;
				addonProp2.isInt = true;
				addonProp2.intValue = GetCompareAttribute(EquipProp.damageAvg);
				list.Add(addonProp2);
			}
		}
		if (EquipProp.IsHasDef())
		{
			AddonProp addonProp3 = new AddonProp();
			addonProp3.type = 17u;
			addonProp3.isInt = true;
			addonProp3.intValue = GetCompareAttribute(EquipProp.defence);
			list.Add(addonProp3);
		}
		if (EquipProp.IsHasHpAdded())
		{
			AddonProp addonProp4 = new AddonProp();
			addonProp4.type = 1u;
			addonProp4.isInt = true;
			addonProp4.intValue = GetCompareAttribute(EquipProp.hpAdded);
			list.Add(addonProp4);
		}
		if (EquipProp.IsHasHit())
		{
			AddonProp addonProp5 = new AddonProp();
			addonProp5.type = 9u;
			addonProp5.isInt = true;
			addonProp5.intValue = GetCompareAttribute(EquipProp.hit);
			list.Add(addonProp5);
		}
		if (EquipProp.IsHasDodge())
		{
			AddonProp addonProp6 = new AddonProp();
			addonProp6.type = 11u;
			addonProp6.isInt = true;
			addonProp6.intValue = GetCompareAttribute(EquipProp.dodge);
			list.Add(addonProp6);
		}
		return list;
	}

	public int GetAddonPropsNum()
	{
		if (DBEssence != null)
		{
			return Math.Max(DBEssence.addon_num, 1);
		}
		return 1;
	}

	private bool isGEMType(uint id)
	{
		DATA_TYPE dt;
		REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData(id, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
		if (rEFINE_ADDON_CONFIG != null && dt == DATA_TYPE.DT_REFINE_ADDON_CONFIG && rEFINE_ADDON_CONFIG.prop_type == 64)
		{
			return true;
		}
		return false;
	}

	public int GetHavePolish()
	{
		for (int i = 0; i < DynaData.refine_addon.Length; i++)
		{
			if ((DynaData.flags & (1 << i)) != 0 && DynaData.refine_addon[i].id > 0 && !isGEMType((uint)DynaData.refine_addon[i].id))
			{
				return i;
			}
		}
		return -1;
	}

	public List<AddonProp> GetRefineAddonProps(bool isReCast = false)
	{
		List<AddonProp> list = new List<AddonProp>();
		UEIvtrEquipDynaData.RefineAddOn[] array = (isReCast ? DynaData.recast_refine_addon : DynaData.refine_addon);
		if (array == null)
		{
			return list;
		}
		int num = array.Length;
		REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = null;
		for (int i = 0; i < num; i++)
		{
			if (array[i] == null || array[i].id == 0)
			{
				continue;
			}
			if (array[i].id < 0)
			{
				UELogMan.LogError(base.Tid + ", refine_addon[i].id == " + array[i].id);
				break;
			}
			DATA_TYPE dt;
			rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData((uint)array[i].id, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
			if (rEFINE_ADDON_CONFIG != null && dt == DATA_TYPE.DT_REFINE_ADDON_CONFIG)
			{
				AddonProp addonProp = new AddonProp();
				addonProp.refineAddonConf = rEFINE_ADDON_CONFIG;
				addonProp.type = rEFINE_ADDON_CONFIG.prop_type;
				addonProp.isInt = rEFINE_ADDON_CONFIG.diff == 0;
				addonProp.ratio = array[i].ratio;
				if (rEFINE_ADDON_CONFIG.diff == 0)
				{
					float f = rEFINE_ADDON_CONFIG.high * array[i].ratio * (1f + DynaData.equip_advance.GetEquipMergeStrengthenFactor());
					addonProp.intValue = UEMathUtil.FloatToInt(f, 0.001f);
				}
				else
				{
					addonProp.floatValue = rEFINE_ADDON_CONFIG.high * array[i].ratio * (1f + DynaData.equip_advance.GetEquipMergeStrengthenFactor());
				}
				list.Add(addonProp);
			}
		}
		return list;
	}

	public List<AddonProp> GetSpecAddonProps(bool recast = false)
	{
		if (recast)
		{
			return UEPropUtil.GetAddonPropsByAddonPackID((uint)DynaData.recast_spec_addon_group);
		}
		return UEPropUtil.GetAddonPropsByAddonPackID((uint)DynaData.spec_addon_group);
	}

	public List<REFINE_ADDON_CONFIG> GetEquipAllBaseRefineAddonConfigs()
	{
		List<REFINE_STORAGE_CONFIG> equipRefineStorage = GetEquipRefineStorage();
		if (equipRefineStorage == null || equipRefineStorage.Count <= 0)
		{
			return null;
		}
		List<REFINE_ADDON_CONFIG> list = new List<REFINE_ADDON_CONFIG>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < equipRefineStorage.Count; i++)
		{
			if (equipRefineStorage[i] == null || equipRefineStorage[i].num <= 0 || equipRefineStorage[i].packages == null || equipRefineStorage[i].num > equipRefineStorage[i].packages.Length)
			{
				continue;
			}
			for (int j = 0; j < equipRefineStorage[i].num; j++)
			{
				int id_tmpl = equipRefineStorage[i].packages[j].id_tmpl;
				if (id_tmpl > 0 && !list2.Contains(id_tmpl))
				{
					REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = null;
					DATA_TYPE dt;
					rEFINE_ADDON_CONFIG = UEGlobal.GetDataMan().GetData((uint)id_tmpl, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG;
					list2.Add(id_tmpl);
					if (rEFINE_ADDON_CONFIG != null)
					{
						list.Add(rEFINE_ADDON_CONFIG);
					}
				}
			}
		}
		return list;
	}

	private List<REFINE_STORAGE_CONFIG> GetEquipRefineStorage()
	{
		if (DBEssence == null || DBEssence.id_prop_storage == null)
		{
			return null;
		}
		List<REFINE_STORAGE_CONFIG> list = new List<REFINE_STORAGE_CONFIG>();
		for (int i = 0; i < DBEssence.id_prop_storage.Length; i++)
		{
			REFINE_STORAGE_CONFIG rEFINE_STORAGE_CONFIG = null;
			if (DBEssence.id_prop_storage[i] == 0)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < i; j++)
			{
				if (DBEssence.id_prop_storage[j] == DBEssence.id_prop_storage[i])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DATA_TYPE dt;
				rEFINE_STORAGE_CONFIG = UEGlobal.GetDataMan().GetData(DBEssence.id_prop_storage[i], ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_STORAGE_CONFIG;
				if (rEFINE_STORAGE_CONFIG != null)
				{
					list.Add(rEFINE_STORAGE_CONFIG);
				}
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		return null;
	}

	public Dictionary<uint, AddonProp> GetAllPropDic(bool assumePuton)
	{
		Dictionary<uint, AddonProp> dictionary = new Dictionary<uint, AddonProp>();
		List<AddonProp> compareBaseProps = GetCompareBaseProps();
		List<AddonProp> refineAddonProps = GetRefineAddonProps();
		List<AddonProp> specAddonProps = GetSpecAddonProps();
		List<AddonProp> suitAddonProps = GetSuitAddonProps(assumePuton);
		for (int i = 0; i < compareBaseProps.Count; i++)
		{
			AddonProp value;
			if (dictionary.TryGetValue(compareBaseProps[i].type, out value))
			{
				value.Add(compareBaseProps[i]);
			}
			else
			{
				dictionary.Add(compareBaseProps[i].type, compareBaseProps[i]);
			}
		}
		for (int j = 0; j < refineAddonProps.Count; j++)
		{
			AddonProp value2;
			if (dictionary.TryGetValue(refineAddonProps[j].type, out value2))
			{
				value2.Add(refineAddonProps[j]);
			}
			else
			{
				dictionary.Add(refineAddonProps[j].type, refineAddonProps[j]);
			}
		}
		for (int k = 0; k < specAddonProps.Count; k++)
		{
			AddonProp value3;
			if (dictionary.TryGetValue(specAddonProps[k].type, out value3))
			{
				value3.Add(specAddonProps[k]);
			}
			else
			{
				dictionary.Add(specAddonProps[k].type, specAddonProps[k]);
			}
		}
		for (int l = 0; l < suitAddonProps.Count; l++)
		{
			AddonProp value4;
			if (dictionary.TryGetValue(suitAddonProps[l].type, out value4))
			{
				value4.Add(suitAddonProps[l]);
			}
			else
			{
				dictionary.Add(suitAddonProps[l].type, suitAddonProps[l]);
			}
		}
		return dictionary;
	}

	public bool CanDecompose()
	{
		if (base.ClassID != IVTR_ITEMCLASS.ICID_EQUIP)
		{
			return false;
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		if (hostPack == null || hostPack.FindItem(base.Tid) < 0)
		{
			return false;
		}
		if (DBEssence.decompose_conf_id == 0)
		{
			return false;
		}
		return true;
	}

	public bool IsReCastComplete()
	{
		if (DynaData != null)
		{
			return DynaData.recast_flags_complete;
		}
		return false;
	}

	public UEIvtrEquipSoul GetInlayEquipSoul()
	{
		if (DynaData != null)
		{
			return DynaData.equip_soul;
		}
		return null;
	}

	public uint GetInlaySoulStar()
	{
		if (GetInlayEquipSoul() == null)
		{
			return 0u;
		}
		return GetInlayEquipSoul().Star;
	}

	public bool HaveGemSlotProp()
	{
		int refineIndex = GetRefineIndex(64);
		return refineIndex >= 0;
	}

	public UEIvtrEquipAdvance GetEquipAdvanceInfo()
	{
		if (DynaData != null && DynaData.equip_advance != null && DynaData.equip_advance.CanEquipAdvance())
		{
			return DynaData.equip_advance;
		}
		return null;
	}

	public bool CanEquipAdvance()
	{
		UEIvtrEquipAdvance equipAdvanceInfo = GetEquipAdvanceInfo();
		if (equipAdvanceInfo != null)
		{
			return equipAdvanceInfo.CanEquipAdvance();
		}
		return false;
	}

	public float GetEquipMergeStrengthenFactor()
	{
		UEIvtrEquipAdvance equipAdvanceInfo = GetEquipAdvanceInfo();
		if (equipAdvanceInfo != null)
		{
			return equipAdvanceInfo.GetEquipMergeStrengthenFactor();
		}
		return 0f;
	}

	public int GetEquipAdvanceFightPower()
	{
		UEIvtrEquipAdvance equipAdvanceInfo = GetEquipAdvanceInfo();
		if (equipAdvanceInfo != null)
		{
			return equipAdvanceInfo.GetEquipAdvancePower();
		}
		return 0;
	}

	public override int GetReinforceLv()
	{
		return EquipProp.reinforceLv;
	}

	public int CalEnhanceFightPower(float enhanceRatio, float updateRatio)
	{
		if (DBEssence == null)
		{
			return 0;
		}
		float num = 0f;
		int num2 = UEMathUtil.Ceil((float)DBEssence.min_dmg * updateRatio - (float)DBEssence.min_dmg);
		int num3 = UEMathUtil.Ceil((float)DBEssence.max_dmg * updateRatio - (float)DBEssence.max_dmg);
		num += (float)(num3 + num2) * 5f / 2f;
		int num4 = UEMathUtil.Ceil((float)DBEssence.defence * updateRatio - (float)DBEssence.defence);
		num += (float)num4 * 15f;
		int num5 = UEMathUtil.Ceil((float)DBEssence.hp * updateRatio - (float)DBEssence.hp);
		num += (float)num5 * 0.3f;
		int num6 = UEMathUtil.Ceil((float)DBEssence.hit * updateRatio - (float)DBEssence.hit);
		num += (float)num6 * 12.5f;
		int num7 = UEMathUtil.Ceil((float)DBEssence.dodge * updateRatio - (float)DBEssence.dodge);
		num += (float)num7 * 12.5f;
		return UEMathUtil.FloatToInt((EquipProp.essFightPower + (float)(int)num) * enhanceRatio - EquipProp.essFightPower);
	}
}
