using GNET.Common;

public class UEGSC2SBuyVipGift : UEGSCmd
{
	public byte level;

	public UEGSC2SBuyVipGift()
		: base(82)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(level);
		return octetsStreamLE;
	}
}
