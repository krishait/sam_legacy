using GNET.Common;

// Claude: S2C 382 ACTIVE_GENERAL_GROWTH_RE from the gsext server extension.
//   result 0 = ok, 1 = not allowed, 2 = bad request; pack_id 0 = nothing active
public class UEGSS2CActiveGeneralGrowthRe : UEGSCmd
{
	public byte type;

	public byte result;

	public long roleid;

	public int lib_id;

	public int pack_id;

	public UEGSS2CActiveGeneralGrowthRe()
		: base(382)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		type = os.unmarshal_byte();
		result = os.unmarshal_byte();
		roleid = os.unmarshal_long();
		lib_id = os.unmarshal_int();
		pack_id = os.unmarshal_int();
	}
}
