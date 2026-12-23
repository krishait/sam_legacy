using GNET.Common;

public class UEGSS2CVitalInfo : UEGSCmd
{
	public int vital;

	public short times_today;

	public int delta;

	public byte reason;

	public UEGSS2CVitalInfo()
		: base(222)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		vital = os.unmarshal_int();
		times_today = os.unmarshal_short();
		delta = os.unmarshal_int();
		reason = os.unmarshal_byte();
	}
}
