using GNET.Common;

public class UEGSS2CLeaveSlice : UEGSCmd
{
	public long id;

	public UEGSS2CLeaveSlice()
		: base(8)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
	}
}
