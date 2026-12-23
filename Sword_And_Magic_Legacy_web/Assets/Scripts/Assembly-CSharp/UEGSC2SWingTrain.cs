using GNET.Common;

public class UEGSC2SWingTrain : UEGSCmd
{
	public uint wingID;

	public byte is_use_substitue;

	public UEGSC2SWingTrain()
		: base(119)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(wingID);
		octetsStreamLE.marshal(is_use_substitue);
		return octetsStreamLE;
	}
}
