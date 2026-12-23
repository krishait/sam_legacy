using GNET.Common;

public class UEGSC2SSwitchProf : UEGSCmd
{
	public byte target_prof;

	public byte target_branch;

	public byte target_gender;

	public UEGSC2SSwitchProf()
		: base(197)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(target_prof);
		octetsStreamLE.marshal(target_branch);
		octetsStreamLE.marshal(target_gender);
		return octetsStreamLE;
	}
}
