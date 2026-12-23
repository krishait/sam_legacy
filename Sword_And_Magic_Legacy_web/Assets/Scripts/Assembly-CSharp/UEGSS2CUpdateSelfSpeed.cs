using GNET.Common;

public class UEGSS2CUpdateSelfSpeed : UEGSCmd
{
	public float speed;

	public float mount_speed;

	public float fly_speed;

	public UEGSS2CUpdateSelfSpeed()
		: base(67)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		speed = os.unmarshal_float();
		mount_speed = os.unmarshal_float();
		fly_speed = os.unmarshal_float();
	}
}
