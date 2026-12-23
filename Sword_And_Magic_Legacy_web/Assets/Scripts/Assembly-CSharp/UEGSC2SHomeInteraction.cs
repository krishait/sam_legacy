using GNET.Common;

public class UEGSC2SHomeInteraction : UEGSCmd
{
	public int furniture_index;

	public int interaction_index;

	public long roleId;

	public UEGSC2SHomeInteraction()
		: base(177)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(furniture_index);
		octetsStreamLE.marshal(interaction_index);
		octetsStreamLE.marshal(roleId);
		return octetsStreamLE;
	}
}
