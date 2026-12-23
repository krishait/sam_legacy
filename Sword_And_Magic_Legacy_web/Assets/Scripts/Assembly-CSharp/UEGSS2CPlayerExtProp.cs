using GNET.Common;

public class UEGSS2CPlayerExtProp : UEGSCmd
{
	public byte diffTip;

	public int maxHp;

	public int maxMp;

	public int maxXp;

	public int[] hpGen = new int[2];

	public int[] mpGen = new int[2];

	public int[] xpGen = new int[2];

	public int[] propDmg = new int[5];

	public int[] propDef = new int[5];

	public int luckHealRate;

	public int[] master = new int[15];

	public int[] resist = new int[15];

	public float runSpeed;

	public float mountSpeed;

	public float flySpeed;

	public int attack;

	public int armor;

	public int dmgLow;

	public int dmgHigh;

	public int def;

	public int specDamage;

	public int specDefense;

	public float dmgRatio;

	public int critRate;

	public float critDmgRatio;

	public int impairCritRate;

	public float impairCritDmgRatio;

	public int luckDmgRate;

	public int directDmgRate;

	public int expAddon;

	public int healAddon;

	public float fatigue;

	public int rout;

	public int block;

	public int impale;

	public int fortitude;

	public int strength;

	public int agility;

	public int intelligence;

	public int belief;

	public int constitution;

	public int attack_master;

	public int attack_resist;

	public UEGSS2CPlayerExtProp()
		: base(251)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		diffTip = os.unmarshal_byte();
		maxHp = os.unmarshal_int();
		maxMp = os.unmarshal_int();
		maxXp = os.unmarshal_int();
		for (int i = 0; i < hpGen.Length; i++)
		{
			hpGen[i] = os.unmarshal_int();
		}
		for (int j = 0; j < mpGen.Length; j++)
		{
			mpGen[j] = os.unmarshal_int();
		}
		for (int k = 0; k < xpGen.Length; k++)
		{
			xpGen[k] = os.unmarshal_int();
		}
		for (int l = 0; l < propDmg.Length; l++)
		{
			propDmg[l] = os.unmarshal_int();
		}
		for (int m = 0; m < propDef.Length; m++)
		{
			propDef[m] = os.unmarshal_int();
		}
		luckHealRate = os.unmarshal_int();
		for (int n = 0; n < master.Length; n++)
		{
			master[n] = os.unmarshal_int();
		}
		for (int num = 0; num < resist.Length; num++)
		{
			resist[num] = os.unmarshal_int();
		}
		runSpeed = os.unmarshal_float();
		mountSpeed = os.unmarshal_float();
		flySpeed = os.unmarshal_float();
		attack = os.unmarshal_int();
		armor = os.unmarshal_int();
		dmgLow = os.unmarshal_int();
		dmgHigh = os.unmarshal_int();
		def = os.unmarshal_int();
		specDamage = os.unmarshal_int();
		specDefense = os.unmarshal_int();
		dmgRatio = os.unmarshal_float();
		critRate = os.unmarshal_int();
		critDmgRatio = os.unmarshal_float();
		impairCritRate = os.unmarshal_int();
		impairCritDmgRatio = os.unmarshal_float();
		luckDmgRate = os.unmarshal_int();
		directDmgRate = os.unmarshal_int();
		expAddon = os.unmarshal_int();
		healAddon = os.unmarshal_int();
		fatigue = os.unmarshal_float();
		rout = os.unmarshal_int();
		block = os.unmarshal_int();
		impale = os.unmarshal_int();
		fortitude = os.unmarshal_int();
		strength = os.unmarshal_int();
		agility = os.unmarshal_int();
		intelligence = os.unmarshal_int();
		belief = os.unmarshal_int();
		constitution = os.unmarshal_int();
		attack_master = os.unmarshal_int();
		attack_resist = os.unmarshal_int();
	}
}
