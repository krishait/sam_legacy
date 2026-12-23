using GNET.Common;

public class UEGSS2CNPCDied : UEGSCmd
{
	public long idNPC;

	public long idKiller;

	public bool knockBack;

	public bool corpse_delay;

	public byte damage_type;

	public UEGSS2CNPCDied()
		: base(15)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idNPC = os.unmarshal_long();
		idKiller = os.unmarshal_long();
		knockBack = os.unmarshal_boolean();
		corpse_delay = os.unmarshal_boolean();
		damage_type = os.unmarshal_byte();
	}
}
