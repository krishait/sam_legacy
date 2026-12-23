using GNET.Common;

public class UEGSS2CWingQuenchRe : UEGSCmd
{
	public int wing_tid;

	public byte success;

	public int success_times;

	public int pointIndex;

	public int type;

	public int value;

	public UEGSS2CWingQuenchRe()
		: base(329)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		wing_tid = os.unmarshal_int();
		success = os.unmarshal_byte();
		success_times = os.unmarshal_int();
		pointIndex = os.unmarshal_int();
		type = os.unmarshal_int();
		value = os.unmarshal_int();
	}
}
