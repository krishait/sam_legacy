using System.IO;

public class UEIvtrEquipSoulDynaData
{
	public enum ESSENCE_ID
	{
		EQUIP_SOUL = 1
	}

	public uint tid;

	public int reinforceLv;

	public int stars;

	public uint suit_id;

	public EquipSoulDynaBaseData.EquipSoulProp baseProp;

	public int addon_prop_num;

	public EquipSoulDynaBaseData.EquipSoulProp[] addon_prop = new EquipSoulDynaBaseData.EquipSoulProp[4];

	public int power;

	public float base_prop_ratio;

	public int equipMask;

	public UEIvtrEquipSoulDynaData()
	{
	}

	public UEIvtrEquipSoulDynaData(UEIvtrEquipSoulDynaData dynaData)
	{
		if (dynaData != null)
		{
			tid = dynaData.tid;
			reinforceLv = dynaData.reinforceLv;
			stars = dynaData.stars;
			suit_id = dynaData.suit_id;
			if (dynaData.baseProp != null)
			{
				baseProp = dynaData.baseProp.Clone();
			}
			addon_prop_num = dynaData.addon_prop_num;
			for (int i = 0; i < addon_prop.Length; i++)
			{
				addon_prop[i] = dynaData.addon_prop[i].Clone();
			}
			power = dynaData.power;
			base_prop_ratio = dynaData.base_prop_ratio;
			equipMask = dynaData.equipMask;
		}
	}

	public UEIvtrEquipSoulDynaData Clone()
	{
		return new UEIvtrEquipSoulDynaData(this);
	}

	public bool SetItemInfo(BinaryReader br)
	{
		ushort num = br.ReadUInt16();
		ushort num2 = br.ReadUInt16();
		for (int i = 0; i < num; i++)
		{
			sbyte b = br.ReadSByte();
			sbyte b2 = br.ReadSByte();
			sbyte b3 = br.ReadSByte();
			sbyte b4 = br.ReadSByte();
			ESSENCE_ID eSSENCE_ID = (ESSENCE_ID)b;
			if (eSSENCE_ID == ESSENCE_ID.EQUIP_SOUL)
			{
				EquipSoulDynaBaseData equipSoulDynaBaseData = new EquipSoulDynaBaseData();
				equipSoulDynaBaseData.ReadData(br, b3);
				SetBaseInfo(equipSoulDynaBaseData);
			}
		}
		return true;
	}

	public void SetBaseInfo(EquipSoulDynaBaseData baseData)
	{
		tid = baseData.tid;
		reinforceLv = baseData.reinforceLv;
		stars = baseData.stars;
		suit_id = baseData.suit_id;
		baseProp = baseData.baseProp;
		addon_prop_num = baseData.addon_prop_num;
		addon_prop = baseData.addon_prop;
		power = baseData.power;
		base_prop_ratio = baseData.base_prop_ratio;
		equipMask = baseData.equip_mask;
	}
}
