using GNET.Common;

public class UEGSC2SHorcruxLatticeWashEdge : UEGSCmd
{
	public int horcrux_id;

	public int node_id;

	public int lock_edge_1_id;

	public int lock_edge_color_1 = -1;

	public int lock_edge_2_id;

	public int lock_edge_color_2 = -1;

	public UEGSC2SHorcruxLatticeWashEdge()
		: base(219)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(horcrux_id);
		octetsStreamLE.marshal(node_id);
		octetsStreamLE.marshal(lock_edge_1_id);
		octetsStreamLE.marshal(lock_edge_color_1);
		octetsStreamLE.marshal(lock_edge_2_id);
		octetsStreamLE.marshal(lock_edge_color_2);
		return octetsStreamLE;
	}
}
