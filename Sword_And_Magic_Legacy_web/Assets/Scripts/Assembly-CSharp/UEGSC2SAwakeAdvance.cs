using GNET.Common;

public class UEGSC2SAwakeAdvance : UEGSCmd
{
	public int LuckyID;

	public UEGSC2SAwakeAdvance()
		: base(207)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(LuckyID);
		return octetsStreamLE;
	}
}
