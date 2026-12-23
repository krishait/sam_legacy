using GNET.Common;

public class UEGSC2SStopCharge : UEGSCmd
{
	public ushort skill_id;

	public UEGSC2SStopCharge()
		: base(13)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skill_id);
		return octetsStreamLE;
	}
}
