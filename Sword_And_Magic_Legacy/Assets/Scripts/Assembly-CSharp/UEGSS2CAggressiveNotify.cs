using GNET.Common;

public class UEGSS2CAggressiveNotify : UEGSCmd
{
	public long id;

	public bool isAggressive;

	public UEGSS2CAggressiveNotify()
		: base(19)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		isAggressive = ((os.unmarshal_byte() > 0) ? true : false);
	}
}
