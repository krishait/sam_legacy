using System.Collections.Generic;

public class UEEqiupForgeMan
{
	public class EQUIP_LEVEL_ID
	{
		public int id;

		public int level;

		public string name;

		public List<int> warriorEquipTids;

		public List<int> demonEquipTids;

		public List<int> mageEquipTids;

		public List<int> dangerEquipTids;

		public List<int> archerEquipTids;

		public List<int> duelistEquipTids;

		private List<EQUIPMENT_ESSENCE> mWarriorEquips;

		private List<EQUIPMENT_ESSENCE> mDemonEquips;

		private List<EQUIPMENT_ESSENCE> mMageEquips;

		private List<EQUIPMENT_ESSENCE> mDangerEquips;

		private List<EQUIPMENT_ESSENCE> mArcherEquips;

		private List<EQUIPMENT_ESSENCE> mDuelistEquips;

		public List<EQUIPMENT_ESSENCE> GetWarriorEquips()
		{
			if (mWarriorEquips != null)
			{
				return mWarriorEquips;
			}
			mWarriorEquips = GetEssence(warriorEquipTids);
			return mWarriorEquips;
		}

		public List<EQUIPMENT_ESSENCE> GetDemonEquips()
		{
			if (mDemonEquips != null)
			{
				return mDemonEquips;
			}
			mDemonEquips = GetEssence(demonEquipTids);
			return mDemonEquips;
		}

		public List<EQUIPMENT_ESSENCE> GetMageEquips()
		{
			if (mMageEquips != null)
			{
				return mMageEquips;
			}
			mMageEquips = GetEssence(mageEquipTids);
			return mMageEquips;
		}

		public List<EQUIPMENT_ESSENCE> GetDangerEquips()
		{
			if (mDangerEquips != null)
			{
				return mDangerEquips;
			}
			mDangerEquips = GetEssence(dangerEquipTids);
			return mDangerEquips;
		}

		public List<EQUIPMENT_ESSENCE> GetArcherEquips()
		{
			if (mArcherEquips != null)
			{
				return mArcherEquips;
			}
			mArcherEquips = GetEssence(archerEquipTids);
			return mArcherEquips;
		}

		public List<EQUIPMENT_ESSENCE> GetDueListEquips()
		{
			if (mDuelistEquips != null)
			{
				return mDuelistEquips;
			}
			mDuelistEquips = GetEssence(duelistEquipTids);
			return mDuelistEquips;
		}

		private List<EQUIPMENT_ESSENCE> GetEssence(List<int> tids)
		{
			if (tids == null)
			{
				return null;
			}
			List<EQUIPMENT_ESSENCE> list = new List<EQUIPMENT_ESSENCE>();
			for (int i = 0; i < tids.Count; i++)
			{
				DATA_TYPE dt;
				EQUIPMENT_ESSENCE eQUIPMENT_ESSENCE = UEGlobal.GetGame().DataMan.GetData((uint)tids[i], ID_SPACE.ID_SPACE_ESSENCE, out dt) as EQUIPMENT_ESSENCE;
				if (eQUIPMENT_ESSENCE != null)
				{
					list.Add(eQUIPMENT_ESSENCE);
				}
			}
			return list;
		}
	}

	public struct COMPOSE_MATERIAL
	{
		public UEIvtrItem requireItem;

		public int bagCount;

		public int needCount;
	}

	private static UEEqiupForgeMan mInstance;

	public List<EQUIP_LEVEL_ID> EquipList = new List<EQUIP_LEVEL_ID>();

	private UEEqiupForgeMan()
	{
	}

	public static UEEqiupForgeMan GetInstance()
	{
		if (mInstance == null)
		{
			mInstance = new UEEqiupForgeMan();
			mInstance.InitEquipInfo();
		}
		return mInstance;
	}

	private void InitEquipInfo()
	{
		List<UIDataCompose> lstCompose = UIDataUtil.GetLstCompose();
		if (lstCompose != null)
		{
			for (int i = 0; i < lstCompose.Count; i++)
			{
				EQUIP_LEVEL_ID eQUIP_LEVEL_ID = new EQUIP_LEVEL_ID();
				eQUIP_LEVEL_ID.id = lstCompose[i].id;
				eQUIP_LEVEL_ID.level = lstCompose[i].lv;
				eQUIP_LEVEL_ID.name = lstCompose[i].name;
				eQUIP_LEVEL_ID.warriorEquipTids = new List<int>();
				GetEquipTid(lstCompose[i].warriorEquips, ref eQUIP_LEVEL_ID.warriorEquipTids);
				eQUIP_LEVEL_ID.demonEquipTids = new List<int>();
				GetEquipTid(lstCompose[i].demonEquips, ref eQUIP_LEVEL_ID.demonEquipTids);
				eQUIP_LEVEL_ID.mageEquipTids = new List<int>();
				GetEquipTid(lstCompose[i].mageEquips, ref eQUIP_LEVEL_ID.mageEquipTids);
				eQUIP_LEVEL_ID.dangerEquipTids = new List<int>();
				GetEquipTid(lstCompose[i].dangerEquips, ref eQUIP_LEVEL_ID.dangerEquipTids);
				eQUIP_LEVEL_ID.archerEquipTids = new List<int>();
				GetEquipTid(lstCompose[i].archerEquips, ref eQUIP_LEVEL_ID.archerEquipTids);
				eQUIP_LEVEL_ID.duelistEquipTids = new List<int>();
				GetEquipTid(lstCompose[i].duelistEquips, ref eQUIP_LEVEL_ID.duelistEquipTids);
				EquipList.Add(eQUIP_LEVEL_ID);
			}
		}
	}

	private void GetEquipTid(string equipStr, ref List<int> tidList)
	{
		if (string.IsNullOrEmpty(equipStr))
		{
			return;
		}
		string[] array = equipStr.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			int result;
			if (int.TryParse(array[i], out result))
			{
				tidList.Add(result);
			}
		}
	}

	public int GetDefaultEquipLv()
	{
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		int num = -1;
		for (int i = 0; i < EquipList.Count; i++)
		{
			if (EquipList[i].level > hostPlayerLevel)
			{
				num = ((i != 0) ? EquipList[i - 1].level : EquipList[0].level);
				break;
			}
		}
		if (num == -1 && EquipList.Count > 0)
		{
			num = EquipList[EquipList.Count - 1].level;
		}
		return num;
	}

	public List<EQUIP_LEVEL_ID> GetMatchEquip()
	{
		List<EQUIP_LEVEL_ID> list = new List<EQUIP_LEVEL_ID>();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		for (int i = 0; i < EquipList.Count; i++)
		{
			if (EquipList[i].level <= hostPlayerLevel)
			{
				list.Add(EquipList[i]);
				continue;
			}
			list.Add(EquipList[i]);
			break;
		}
		return list;
	}

	public EQUIP_LEVEL_ID GetComposeDefaultType()
	{
		int defaultEquipLv = GetDefaultEquipLv();
		for (int i = 0; i < EquipList.Count; i++)
		{
			if (EquipList[i].level == defaultEquipLv)
			{
				return EquipList[i];
			}
		}
		return null;
	}

	public List<EQUIP_LEVEL_ID> GetComposeMatchTypes()
	{
		List<EQUIP_LEVEL_ID> list = new List<EQUIP_LEVEL_ID>();
		int defaultEquipLv = GetDefaultEquipLv();
		for (int i = 0; i < EquipList.Count; i++)
		{
			if (EquipList[i].level <= defaultEquipLv)
			{
				list.Add(EquipList[i]);
			}
		}
		return list;
	}

	public List<EQUIPMENT_ESSENCE> GetProfessionEquip(EQUIP_LEVEL_ID levelEquip)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (levelEquip == null || hostPlayer == null)
		{
			return null;
		}
		if (hostPlayer.Profession == 1)
		{
			return levelEquip.GetWarriorEquips();
		}
		if (hostPlayer.Profession == 2)
		{
			return levelEquip.GetDemonEquips();
		}
		if (hostPlayer.Profession == 3)
		{
			return levelEquip.GetMageEquips();
		}
		if (hostPlayer.Profession == 4)
		{
			return levelEquip.GetDangerEquips();
		}
		if (hostPlayer.Profession == 5)
		{
			return levelEquip.GetArcherEquips();
		}
		if (hostPlayer.Profession == 6)
		{
			return levelEquip.GetDueListEquips();
		}
		return null;
	}

	public void CheckComposeCondition(EQUIPMENT_ESSENCE essence, bool checkAlternative, bool createMaterialList, ref List<COMPOSE_MATERIAL> materialList, ref bool materialEnough, ref bool alternativeEnough, ref bool moneyEnough)
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		DATA_TYPE dt;
		EQUIPMENT_COMPOSE_CONFIG eQUIPMENT_COMPOSE_CONFIG = UEGlobal.GetGame().DataMan.GetData(essence.compose_conf_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as EQUIPMENT_COMPOSE_CONFIG;
		if (eQUIPMENT_COMPOSE_CONFIG == null || hostPack == null)
		{
			return;
		}
		if (UEGlobal.GetHostTreasure() != null && UEGlobal.GetHostTreasure().CheckMoney(essence.money_compose))
		{
			moneyEnough = true;
		}
		else
		{
			moneyEnough = false;
		}
		materialEnough = true;
		alternativeEnough = true;
		if (createMaterialList)
		{
			materialList = new List<COMPOSE_MATERIAL>();
		}
		for (int i = 0; i < eQUIPMENT_COMPOSE_CONFIG.require_items.Length; i++)
		{
			if (eQUIPMENT_COMPOSE_CONFIG.require_items[i].item_id <= 0)
			{
				continue;
			}
			bool flag = true;
			int itemTotalNum = hostPack.GetItemTotalNum((uint)eQUIPMENT_COMPOSE_CONFIG.require_items[i].item_id);
			int num = 0;
			if (itemTotalNum < eQUIPMENT_COMPOSE_CONFIG.require_items[i].item_count)
			{
				flag = false;
				materialEnough = false;
			}
			if (!flag)
			{
				if (eQUIPMENT_COMPOSE_CONFIG.require_items[i].alternative_item_id > 0)
				{
					num = hostPack.GetItemTotalNum((uint)eQUIPMENT_COMPOSE_CONFIG.require_items[i].alternative_item_id);
					if (num < eQUIPMENT_COMPOSE_CONFIG.require_items[i].alternative_item_count)
					{
						alternativeEnough = false;
					}
				}
				else
				{
					alternativeEnough = false;
				}
			}
			if (createMaterialList)
			{
				if (!flag && eQUIPMENT_COMPOSE_CONFIG.require_items[i].alternative_item_id > 0 && checkAlternative)
				{
					COMPOSE_MATERIAL item = default(COMPOSE_MATERIAL);
					item.requireItem = UEIvtrItem.CreateItem((uint)eQUIPMENT_COMPOSE_CONFIG.require_items[i].item_id, 0u, 1);
					item.requireItem = UEIvtrItem.CreateItem((uint)eQUIPMENT_COMPOSE_CONFIG.require_items[i].alternative_item_id, 0u, 1);
					item.bagCount = num;
					item.needCount = eQUIPMENT_COMPOSE_CONFIG.require_items[i].alternative_item_count;
					materialList.Add(item);
				}
				else
				{
					COMPOSE_MATERIAL item2 = new COMPOSE_MATERIAL
					{
						requireItem = UEIvtrItem.CreateItem((uint)eQUIPMENT_COMPOSE_CONFIG.require_items[i].item_id, 0u, 1),
						bagCount = itemTotalNum,
						needCount = eQUIPMENT_COMPOSE_CONFIG.require_items[i].item_count
					};
					materialList.Add(item2);
				}
			}
		}
	}
}
