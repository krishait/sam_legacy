using GNET.Common;

public class UEGSS2CSetLongCoolDown : UEGSCmd
{
	public int id;

	public byte cd_type;

	public byte limit_count;

	public int timestamp;

	public UEGSS2CSetLongCoolDown()
		: base(253)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_int();
		cd_type = os.unmarshal_byte();
		limit_count = os.unmarshal_byte();
		timestamp = os.unmarshal_int();
	}
}
