using GNET.Common;

public class UEGSC2SGemInlay : UEGSCmd
{
	public byte equip_location;

	public short equip_index;

	public short gem_index;

	public byte slot;

	public UEGSC2SGemInlay()
		: base(77)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(equip_location);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(gem_index);
		octetsStreamLE.marshal(slot);
		return octetsStreamLE;
	}
}
