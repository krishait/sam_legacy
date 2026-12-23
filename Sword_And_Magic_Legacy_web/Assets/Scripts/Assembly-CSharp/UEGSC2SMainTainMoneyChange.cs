using GNET.Common;

public class UEGSC2SMainTainMoneyChange : UEGSCmd
{
	public int money;

	public UEGSC2SMainTainMoneyChange()
		: base(178)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(money);
		return octetsStreamLE;
	}
}
