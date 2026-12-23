using GNET.Common;

public class UEGSC2SReinforce : UEGSCmd
{
	public ushort item_index;

	public int item_id;

	public UEGSC2SReinforce()
		: base(26)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(item_index);
		octetsStreamLE.marshal(item_id);
		return octetsStreamLE;
	}
}
