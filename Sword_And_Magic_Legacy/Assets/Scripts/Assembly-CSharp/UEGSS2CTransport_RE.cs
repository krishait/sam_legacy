using GNET.Common;

public class UEGSS2CTransport_RE : UEGSCmd
{
	public byte ret;

	public UEGSS2CTransport_RE()
		: base(159)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		ret = os.unmarshal_byte();
	}
}
