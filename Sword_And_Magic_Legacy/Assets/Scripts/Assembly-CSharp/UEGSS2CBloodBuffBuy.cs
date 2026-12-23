using GNET.Common;

public class UEGSS2CBloodBuffBuy : UEGSCmd
{
	public int buffId;

	public uint coinleft;

	public bool isSucceed;

	public UEGSS2CBloodBuffBuy()
		: base(293)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		buffId = os.unmarshal_int();
		coinleft = os.unmarshal_uint();
		isSucceed = os.unmarshal_boolean();
	}
}
