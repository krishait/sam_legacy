using GNET.Common;

public class UEGSC2STaskDiceItem : UEGSCmd
{
	public byte item_loction;

	public ushort item_index;

	public int item_tid;

	public UEGSC2STaskDiceItem()
		: base(232)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(item_loction);
		octetsStreamLE.marshal(item_index);
		octetsStreamLE.marshal(item_tid);
		return octetsStreamLE;
	}
}
