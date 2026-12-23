using GNET.Common;

public class UEGSS2CMountRide : UEGSCmd
{
	public long tid;

	public int mountID;

	public byte level;

	public byte type;

	public byte active;

	public UEGSS2CMountRide()
		: base(228)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_long();
		mountID = os.unmarshal_int();
		level = os.unmarshal_byte();
		type = os.unmarshal_byte();
		active = os.unmarshal_byte();
	}
}
