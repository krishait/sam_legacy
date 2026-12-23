using GNET.Common;

public class UEGSC2SActiveServantSkill : UEGSCmd
{
	public uint servant_shape_tid;

	public UEGSC2SActiveServantSkill()
		: base(129)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(servant_shape_tid);
		return octetsStreamLE;
	}
}
