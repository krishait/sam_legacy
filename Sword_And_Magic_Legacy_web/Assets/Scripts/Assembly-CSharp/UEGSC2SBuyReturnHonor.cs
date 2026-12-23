using GNET.Common;

public class UEGSC2SBuyReturnHonor : UEGSCmd
{
	public int activeId;

	public UEGSC2SBuyReturnHonor()
		: base(215)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(activeId);
		return octetsStreamLE;
	}
}
