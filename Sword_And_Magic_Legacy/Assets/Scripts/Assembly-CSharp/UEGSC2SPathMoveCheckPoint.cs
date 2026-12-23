using GNET.Common;

public class UEGSC2SPathMoveCheckPoint : UEGSCmd
{
	public int point_idx;

	public UEGSC2SPathMoveCheckPoint()
		: base(35)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(point_idx);
		return octetsStreamLE;
	}
}
