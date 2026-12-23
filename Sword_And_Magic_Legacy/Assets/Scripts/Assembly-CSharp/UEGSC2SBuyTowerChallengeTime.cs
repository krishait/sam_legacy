using GNET.Common;

public class UEGSC2SBuyTowerChallengeTime : UEGSCmd
{
	public byte buy_way;

	public UEGSC2SBuyTowerChallengeTime()
		: base(213)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(buy_way);
		return octetsStreamLE;
	}
}
