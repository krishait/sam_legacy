using GNET.Common;

public class UEGSS2CItemToMoney : UEGSCmd
{
	public uint tid;

	public int count;

	public long money;

	public UEGSS2CItemToMoney()
		: base(157)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_uint();
		count = os.unmarshal_int();
		money = os.unmarshal_long();
	}
}
