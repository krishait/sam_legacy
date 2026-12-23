using GNET.Common;

public class UEGSS2COfflineRobot : UEGSCmd
{
	public int retcode;

	public UEGSS2COfflineRobot()
		: base(282)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
	}
}
