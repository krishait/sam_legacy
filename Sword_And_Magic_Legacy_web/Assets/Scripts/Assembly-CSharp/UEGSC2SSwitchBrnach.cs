using GNET.Common;

public class UEGSC2SSwitchBrnach : UEGSCmd
{
	public byte branch_id;

	public UEGSC2SSwitchBrnach()
		: base(53)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(branch_id);
		return octetsStreamLE;
	}
}
