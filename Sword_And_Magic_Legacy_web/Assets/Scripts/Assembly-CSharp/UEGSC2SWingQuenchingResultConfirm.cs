using GNET.Common;

public class UEGSC2SWingQuenchingResultConfirm : UEGSCmd
{
	public int wing_tid;

	public int pointIndex;

	public bool isSave;

	public UEGSC2SWingQuenchingResultConfirm()
		: base(193)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(wing_tid);
		octetsStreamLE.marshal(pointIndex);
		octetsStreamLE.marshal(isSave);
		return octetsStreamLE;
	}
}
