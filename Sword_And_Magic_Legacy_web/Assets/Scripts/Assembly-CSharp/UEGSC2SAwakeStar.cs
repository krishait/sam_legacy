using GNET.Common;

public class UEGSC2SAwakeStar : UEGSCmd
{
	public int LuckyID;

	public UEGSC2SAwakeStar()
		: base(206)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(LuckyID);
		return octetsStreamLE;
	}
}
