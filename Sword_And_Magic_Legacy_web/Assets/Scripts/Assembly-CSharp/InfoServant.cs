using GNET.Common;

public class InfoServant
{
	public struct SKILL
	{
		public ushort skill;

		public int point;
	}

	public uint tid;

	public byte star_num;

	public byte level;

	public long exp;

	public float attack_factor;

	public float hp_factor;

	public float defense_factor;

	public int fight_power;

	public int attack;

	public int defence;

	public int hp;

	public short skill_num;

	public SKILL[] skill_point;

	public short servant_equip_num;

	public UEIvtrServantEquip[] servant_equips;

	public void UnMarshal(OctetsStreamLE os)
	{
		tid = os.unmarshal_uint();
		star_num = os.unmarshal_byte();
		level = os.unmarshal_byte();
		exp = os.unmarshal_long();
		attack_factor = os.unmarshal_float();
		hp_factor = os.unmarshal_float();
		defense_factor = os.unmarshal_float();
		fight_power = os.unmarshal_int();
		attack = os.unmarshal_int();
		defence = os.unmarshal_int();
		hp = os.unmarshal_int();
		skill_num = os.unmarshal_short();
		if (skill_num > 0)
		{
			skill_point = new SKILL[skill_num];
			for (int i = 0; i < skill_num; i++)
			{
				skill_point[i].skill = os.unmarshal_ushort();
				skill_point[i].point = os.unmarshal_int();
			}
		}
		servant_equip_num = os.unmarshal_short();
		if (servant_equip_num <= 0)
		{
			return;
		}
		servant_equips = new UEIvtrServantEquip[servant_equip_num];
		for (int j = 0; j < servant_equips.Length; j++)
		{
			uint num = os.unmarshal_uint();
			byte[] array = new byte[8];
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = os.unmarshal_byte();
			}
			if (num != 0)
			{
				UEIvtrServantEquip uEIvtrServantEquip = UEIvtrItem.CreateItem(num, 0u, 1, array) as UEIvtrServantEquip;
				servant_equips[j] = uEIvtrServantEquip;
			}
		}
	}
}
