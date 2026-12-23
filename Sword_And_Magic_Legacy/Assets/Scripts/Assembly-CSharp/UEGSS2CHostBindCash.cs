using GNET.Common;

public class UEGSS2CHostBindCash : UEGSCmd
{
	public int amount;

	public int modify;

	public int source;

	public int param;

	public UEGSS2CHostBindCash()
		: base(124)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		amount = os.unmarshal_int();
		modify = os.unmarshal_int();
		source = os.unmarshal_int();
		param = os.unmarshal_int();
	}
}
