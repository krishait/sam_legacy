using GNET.Common;

public class UEGSC2SFastShopping : UEGSCmd
{
	public uint itemId;

	public int amount;

	public UEGSC2SFastShopping()
		: base(71)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(itemId);
		octetsStreamLE.marshal(amount);
		return octetsStreamLE;
	}
}
