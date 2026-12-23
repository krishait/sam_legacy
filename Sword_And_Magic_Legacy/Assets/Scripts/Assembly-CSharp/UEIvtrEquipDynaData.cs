using System;
using System.Collections.Generic;
using System.IO;

public class UEIvtrEquipDynaData
{
	public enum ESSENCE_ID
	{
		EQUIP = 1,
		NAME = 2,
		INLAY = 3,
		MERGE = 4,
		PROCESS = 5,
		MAGIC_WEAPON = 6,
		EQUIP_UPGRADE = 7,
		EQUIP_SOUL = 8,
		EQUIP_ADVANCE = 9
	}

	public class equip_base_prop_ratio
	{
		public float max_hp;

		public float max_mp;

		public float attack;

		public float armor;

		public float dmg;

		public float dmg_var;

		public float def;

		public equip_base_prop_ratio()
		{
			max_hp = 0f;
			max_mp = 0f;
			attack = 0f;
			armor = 0f;
			max_hp = 0f;
			dmg = 0f;
			dmg_var = 0f;
			def = 0f;
		}

		public equip_base_prop_ratio Clone()
		{
			equip_base_prop_ratio equip_base_prop_ratio2 = new equip_base_prop_ratio();
			equip_base_prop_ratio2.max_hp = max_hp;
			equip_base_prop_ratio2.max_mp = max_mp;
			equip_base_prop_ratio2.attack = attack;
			equip_base_prop_ratio2.armor = armor;
			equip_base_prop_ratio2.dmg = dmg;
			equip_base_prop_ratio2.dmg_var = dmg_var;
			equip_base_prop_ratio2.def = def;
			return equip_base_prop_ratio2;
		}

		public void ReadData(BinaryReader br)
		{
			max_hp = br.ReadSingle();
			max_mp = br.ReadSingle();
			attack = br.ReadSingle();
			armor = br.ReadSingle();
			dmg = br.ReadSingle();
			dmg_var = br.ReadSingle();
			def = br.ReadSingle();
		}
	}

	public class RefineAddOn
	{
		public short id;

		public float ratio;

		public void ReadData(BinaryReader br)
		{
			id = br.ReadInt16();
			ratio = br.ReadSingle();
			if (Math.Abs(1f - ratio) < 0.0001f)
			{
				ratio = 1f;
			}
		}
	}

	public class equip_essence
	{
		public sbyte name_len;

		public sbyte enhance_level;

		public equip_base_prop_ratio prop_ratio;

		public uint flags;

		public RefineAddOn[] refine_addon = new RefineAddOn[6];

		public short spec_addon_group;

		public uint id_combo_suit;

		public int unused0;

		public void ReadData(BinaryReader br, sbyte data_len)
		{
			byte[] buffer = br.ReadBytes(data_len);
			using (MemoryStream input = new MemoryStream(buffer))
			{
				using (BinaryReader binaryReader = new BinaryReader(input))
				{
					name_len = binaryReader.ReadSByte();
					enhance_level = binaryReader.ReadSByte();
					prop_ratio = new equip_base_prop_ratio();
					prop_ratio.ReadData(binaryReader);
					flags = binaryReader.ReadUInt32();
					for (int i = 0; i < refine_addon.Length; i++)
					{
						refine_addon[i] = new RefineAddOn();
						refine_addon[i].ReadData(binaryReader);
					}
					spec_addon_group = binaryReader.ReadInt16();
					id_combo_suit = binaryReader.ReadUInt32();
					unused0 = binaryReader.ReadInt32();
				}
			}
		}
	}

	public class merge_essence
	{
		public ushort merge_enhance_type;

		public int merge_enhance_value;

		public ushort[] merge_enhance_addon_group = new ushort[4];
	}

	public class process_essence
	{
		public ushort process_addon_group;

		public uint process_addon_expire_time;
	}

	public class inlay_essence
	{
		public byte num;

		public uint[] gem_id;

		public void ReadData(BinaryReader br, sbyte data_len)
		{
			byte[] buffer = br.ReadBytes(data_len);
			using (MemoryStream input = new MemoryStream(buffer))
			{
				using (BinaryReader binaryReader = new BinaryReader(input))
				{
					num = binaryReader.ReadByte();
					gem_id = new uint[num];
					for (int i = 0; i < num; i++)
					{
						gem_id[i] = binaryReader.ReadUInt32();
					}
				}
			}
		}
	}

	public class equip_upgrade_essence
	{
		public int level;

		public byte recast;

		public RefineAddOn[] addons = new RefineAddOn[6];

		public short spec_addon_group;

		public equip_base_prop_ratio prop_ratio;

		public void ReadData(BinaryReader br, sbyte data_len)
		{
			byte[] buffer = br.ReadBytes(data_len);
			using (MemoryStream input = new MemoryStream(buffer))
			{
				using (BinaryReader binaryReader = new BinaryReader(input))
				{
					level = binaryReader.ReadInt32();
					recast = binaryReader.ReadByte();
					for (int i = 0; i < addons.Length; i++)
					{
						addons[i] = new RefineAddOn();
						addons[i].ReadData(binaryReader);
					}
					spec_addon_group = binaryReader.ReadInt16();
					prop_ratio = new equip_base_prop_ratio();
					prop_ratio.ReadData(binaryReader);
				}
			}
		}
	}

	public class magic_weapon_essence
	{
		public int level;

		public int exp;

		public int unused0;

		public int unused1;
	}

	public sbyte enhance_level;

	public equip_base_prop_ratio prop_ratio;

	public uint flags;

	public RefineAddOn[] refine_addon = new RefineAddOn[6];

	public short spec_addon_group;

	public uint id_combo_suit;

	public string name;

	public List<short> enhance_value;

	public ushort merge_enhance_type;

	public int merge_enhance_value;

	public ushort[] merge_enhance_addon_group = new ushort[4];

	public ushort process_addon_group;

	public uint process_addon_expire_time;

	public byte inlay_num;

	public uint[] inlay_id = new uint[1];

	public int magic_weapon_level;

	public int magic_weapon_exp;

	public int upgrade_level;

	public RefineAddOn[] recast_refine_addon = new RefineAddOn[6];

	public bool recast_flags_complete;

	public short recast_spec_addon_group;

	public equip_base_prop_ratio recast_prop_ratio;

	public UEIvtrEquipSoul equip_soul;

	public UEIvtrEquipAdvance equip_advance;

	public int special_merge_item_num;

	public UEIvtrEquipDynaData()
	{
		enhance_value = new List<short>();
		equip_advance = new UEIvtrEquipAdvance();
		DefaultInfo();
	}

	public UEIvtrEquipDynaData Clone()
	{
		UEIvtrEquipDynaData uEIvtrEquipDynaData = new UEIvtrEquipDynaData();
		uEIvtrEquipDynaData.enhance_level = enhance_level;
		uEIvtrEquipDynaData.prop_ratio = prop_ratio.Clone();
		uEIvtrEquipDynaData.flags = flags;
		for (int i = 0; i < refine_addon.Length; i++)
		{
			uEIvtrEquipDynaData.refine_addon[i] = refine_addon[i];
		}
		uEIvtrEquipDynaData.spec_addon_group = spec_addon_group;
		uEIvtrEquipDynaData.id_combo_suit = id_combo_suit;
		uEIvtrEquipDynaData.name = name;
		uEIvtrEquipDynaData.enhance_value = new List<short>(enhance_value);
		uEIvtrEquipDynaData.merge_enhance_type = merge_enhance_type;
		uEIvtrEquipDynaData.merge_enhance_value = merge_enhance_value;
		for (int j = 0; j < merge_enhance_addon_group.Length; j++)
		{
			uEIvtrEquipDynaData.merge_enhance_addon_group[j] = merge_enhance_addon_group[j];
		}
		uEIvtrEquipDynaData.process_addon_group = process_addon_group;
		uEIvtrEquipDynaData.process_addon_expire_time = process_addon_expire_time;
		uEIvtrEquipDynaData.inlay_num = inlay_num;
		if (inlay_id != null)
		{
			for (int k = 0; k < inlay_id.Length; k++)
			{
				uEIvtrEquipDynaData.inlay_id[k] = inlay_id[k];
			}
		}
		uEIvtrEquipDynaData.magic_weapon_level = magic_weapon_level;
		uEIvtrEquipDynaData.magic_weapon_exp = magic_weapon_exp;
		uEIvtrEquipDynaData.upgrade_level = upgrade_level;
		uEIvtrEquipDynaData.recast_refine_addon = recast_refine_addon;
		uEIvtrEquipDynaData.recast_flags_complete = recast_flags_complete;
		uEIvtrEquipDynaData.recast_spec_addon_group = recast_spec_addon_group;
		uEIvtrEquipDynaData.recast_prop_ratio = recast_prop_ratio;
		uEIvtrEquipDynaData.equip_soul = equip_soul;
		uEIvtrEquipDynaData.equip_advance = equip_advance;
		return uEIvtrEquipDynaData;
	}

	public void DefaultInfo()
	{
		enhance_level = 0;
		id_combo_suit = 0u;
		inlay_num = 0;
		spec_addon_group = 0;
		name = string.Empty;
		enhance_value.Clear();
		merge_enhance_type = 0;
		merge_enhance_value = 0;
		process_addon_group = 0;
		process_addon_expire_time = 0u;
		magic_weapon_level = 0;
		magic_weapon_exp = 0;
		recast_flags_complete = true;
		prop_ratio = new equip_base_prop_ratio();
		upgrade_level = 0;
		recast_spec_addon_group = 0;
		recast_prop_ratio = new equip_base_prop_ratio();
		equip_soul = null;
		special_merge_item_num = 0;
		if (equip_advance != null)
		{
			equip_advance.SetDefaultValueInDynaData();
		}
	}

	public bool SetItemInfo(byte[] infoData)
	{
		DefaultInfo();
		if (infoData == null)
		{
			return false;
		}
		if (infoData.Length <= 0)
		{
			return false;
		}
		using (MemoryStream memoryStream = new MemoryStream(infoData))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				ushort num = binaryReader.ReadUInt16();
				ushort num2 = binaryReader.ReadUInt16();
				for (ushort num3 = 0; num3 < num; num3++)
				{
					sbyte b = binaryReader.ReadSByte();
					sbyte b2 = binaryReader.ReadSByte();
					sbyte b3 = binaryReader.ReadSByte();
					sbyte b4 = binaryReader.ReadSByte();
					switch ((ESSENCE_ID)b)
					{
					case ESSENCE_ID.EQUIP:
					{
						equip_essence equip_essence2 = new equip_essence();
						equip_essence2.ReadData(binaryReader, b3);
						enhance_level = equip_essence2.enhance_level;
						prop_ratio = equip_essence2.prop_ratio;
						flags = equip_essence2.flags;
						refine_addon = equip_essence2.refine_addon;
						spec_addon_group = equip_essence2.spec_addon_group;
						id_combo_suit = equip_essence2.id_combo_suit;
						break;
					}
					case ESSENCE_ID.INLAY:
					{
						inlay_essence inlay_essence2 = new inlay_essence();
						inlay_essence2.ReadData(binaryReader, b3);
						inlay_num = inlay_essence2.num;
						inlay_id = inlay_essence2.gem_id;
						break;
					}
					case ESSENCE_ID.EQUIP_UPGRADE:
					{
						equip_upgrade_essence equip_upgrade_essence2 = new equip_upgrade_essence();
						equip_upgrade_essence2.ReadData(binaryReader, b3);
						upgrade_level = equip_upgrade_essence2.level;
						recast_flags_complete = equip_upgrade_essence2.recast == 0;
						recast_refine_addon = equip_upgrade_essence2.addons;
						recast_spec_addon_group = equip_upgrade_essence2.spec_addon_group;
						recast_prop_ratio = equip_upgrade_essence2.prop_ratio;
						break;
					}
					case ESSENCE_ID.EQUIP_SOUL:
					{
						EquipSoulDynaBaseData equipSoulDynaBaseData = new EquipSoulDynaBaseData();
						equipSoulDynaBaseData.ReadData(binaryReader, b3);
						equip_soul = new UEIvtrEquipSoul(equipSoulDynaBaseData.tid, 0u);
						equip_soul.SetSoulBaseData(equipSoulDynaBaseData);
						break;
					}
					case ESSENCE_ID.EQUIP_ADVANCE:
					{
						EquipAdvanceDynamicaData equipAdvanceDynamicaData = new EquipAdvanceDynamicaData();
						equipAdvanceDynamicaData.ReadData(binaryReader, b3);
						if (equip_advance != null)
						{
							equip_advance.ReadAdvanceDynaData(equipAdvanceDynamicaData);
						}
						special_merge_item_num = equipAdvanceDynamicaData.special_merge_item_num;
						break;
					}
					}
				}
				memoryStream.Close();
				binaryReader.Close();
			}
		}
		return true;
	}
}
