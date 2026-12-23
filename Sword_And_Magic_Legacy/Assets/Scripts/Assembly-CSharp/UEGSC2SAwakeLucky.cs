using GNET.Common;

public class UEGSC2SAwakeLucky : UEGSCmd
{
	public int LuckyID;

	public UEGSC2SAwakeLucky()
		: base(205)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(LuckyID);
		return octetsStreamLE;
	}
}
