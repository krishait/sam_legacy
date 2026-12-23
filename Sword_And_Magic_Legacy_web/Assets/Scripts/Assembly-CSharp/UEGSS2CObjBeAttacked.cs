using GNET.Common;

public class UEGSS2CObjBeAttacked : UEGSCmd
{
	public long attacker;

	public long victim;

	public int damage;

	public ushort skill;

	public byte level;

	public UENetDef.GP_DAMAGE_FLAG flags;

	public byte attack_stage;

	public float[] actAni = new float[8];

	public UEGSS2CObjBeAttacked()
		: base(45)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		attacker = os.unmarshal_long();
		victim = os.unmarshal_long();
		damage = os.unmarshal_int();
		skill = os.unmarshal_ushort();
		level = os.unmarshal_byte();
		flags = (UENetDef.GP_DAMAGE_FLAG)os.unmarshal_int();
		attack_stage = os.unmarshal_byte();
		for (int i = 0; i < actAni.Length; i++)
		{
			actAni[i] = os.unmarshal_float();
		}
	}
}
