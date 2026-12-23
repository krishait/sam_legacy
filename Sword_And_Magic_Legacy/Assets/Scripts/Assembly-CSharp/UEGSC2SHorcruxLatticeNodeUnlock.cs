using GNET.Common;

public class UEGSC2SHorcruxLatticeNodeUnlock : UEGSCmd
{
	public int horcrux_id;

	public int node_id;

	public UEGSC2SHorcruxLatticeNodeUnlock()
		: base(217)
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
