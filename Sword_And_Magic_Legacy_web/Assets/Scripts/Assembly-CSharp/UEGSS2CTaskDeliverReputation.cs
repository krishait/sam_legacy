using GNET.Common;

public class UEGSS2CTaskDeliverReputation : UEGSCmd
{
	public long reputation;

	public UEGSS2CTaskDeliverReputation()
		: base(119)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		reputation = os.unmarshal_long();
	}
}
