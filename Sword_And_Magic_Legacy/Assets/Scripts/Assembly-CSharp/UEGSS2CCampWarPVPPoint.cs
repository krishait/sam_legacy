using GNET.Common;

public class UEGSS2CCampWarPVPPoint : UEGSCmd
{
	public int CampAPoint;

	public int CampBPoint;

	public int WinCamp;

	public UEGSS2CCampWarPVPPoint()
		: base(273)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		CampAPoint = os.unmarshal_int();
		CampBPoint = os.unmarshal_int();
		WinCamp = os.unmarshal_int();
	}
}
