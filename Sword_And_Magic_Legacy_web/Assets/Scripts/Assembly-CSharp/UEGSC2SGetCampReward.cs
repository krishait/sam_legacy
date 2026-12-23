using GNET.Common;

public class UEGSC2SGetCampReward : UEGSCmd
{
	public byte level;

	public UEGSC2SGetCampReward()
		: base(150)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(level);
		return octetsStreamLE;
	}
}
