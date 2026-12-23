using GNET.Common;

public class UEGSC2SPathMoveSegEnd : UEGSCmd
{
	public uint path_id;

	public int path_seg;

	public UEGSC2SPathMoveSegEnd()
		: base(34)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(path_id);
		octetsStreamLE.marshal(path_seg);
		return octetsStreamLE;
	}
}
