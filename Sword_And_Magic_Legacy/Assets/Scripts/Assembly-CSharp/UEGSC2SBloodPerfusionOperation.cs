using GNET.Common;

public class UEGSC2SBloodPerfusionOperation : UEGSCmd
{
	public int op;

	public int skill_type;

	public UEGSC2SBloodPerfusionOperation()
		: base(191)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(op);
		octetsStreamLE.marshal(skill_type);
		return octetsStreamLE;
	}
}
