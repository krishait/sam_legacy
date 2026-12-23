using GNET.Common;

public class UEGSS2CSelfBaseProp : UEGSCmd
{
	public UEHostDef.HostBaseProp host_prop;

	public UEHostDef.SpecialBaseProp[] special_props = new UEHostDef.SpecialBaseProp[5];

	public UEGSS2CSelfBaseProp()
		: base(381)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		host_prop = new UEHostDef.HostBaseProp();
		host_prop.max_hp = os.unmarshal_int();
		host_prop.def = os.unmarshal_int();
		host_prop.dmg_low_high = os.unmarshal_int();
		host_prop.dmg_high = os.unmarshal_int();
		host_prop.hit = os.unmarshal_int();
		host_prop.evade = os.unmarshal_int();
		for (int i = 0; i < special_props.Length; i++)
		{
			special_props[i] = new UEHostDef.SpecialBaseProp();
			special_props[i].dmg = os.unmarshal_int();
			special_props[i].def = os.unmarshal_int();
			special_props[i].max_hp = os.unmarshal_int();
		}
	}
}
