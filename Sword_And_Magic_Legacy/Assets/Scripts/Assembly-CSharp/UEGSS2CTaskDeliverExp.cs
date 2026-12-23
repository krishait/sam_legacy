using GNET.Common;

public class UEGSS2CTaskDeliverExp : UEGSCmd
{
	public long exp;

	public int sp;

	public UEGSS2CTaskDeliverExp()
		: base(117)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		exp = os.unmarshal_long();
		sp = os.unmarshal_int();
	}
}
