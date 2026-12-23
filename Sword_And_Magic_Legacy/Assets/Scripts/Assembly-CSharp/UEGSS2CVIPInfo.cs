using GNET.Common;

public class UEGSS2CVIPInfo : UEGSCmd
{
	public byte viplevel;

	public int cash_add;

	public int vip_gift_received;

	public UEGSS2CVIPInfo()
		: base(223)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		viplevel = os.unmarshal_byte();
		cash_add = os.unmarshal_int();
		vip_gift_received = os.unmarshal_int();
	}
}
