using GNET.Common;

public class UEGSS2CReturnStatus : UEGSCmd
{
	public bool is_return_role;

	public int last_return_time;

	public UEGSS2CReturnStatus()
		: base(360)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		is_return_role = os.unmarshal_boolean();
		last_return_time = os.unmarshal_int();
	}
}
