using GNET.Common;

public class UEGSC2SHorcruxLatticeUpgradeNode : UEGSCmd
{
	public int horcrux_id;

	public int node_id;

	public UEGSC2SHorcruxLatticeUpgradeNode()
		: base(218)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(horcrux_id);
		octetsStreamLE.marshal(node_id);
		return octetsStreamLE;
	}
}
