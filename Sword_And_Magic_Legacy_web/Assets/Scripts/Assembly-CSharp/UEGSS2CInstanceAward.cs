using GNET.Common;

public class UEGSS2CInstanceAward : UEGSCmd
{
	public uint item_id;

	public int item_cound;

	public UEGSS2CInstanceAward()
		: base(105)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		item_id = os.unmarshal_uint();
		item_cound = os.unmarshal_int();
	}
}
