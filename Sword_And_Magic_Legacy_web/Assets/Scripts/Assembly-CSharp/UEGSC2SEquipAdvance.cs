using GNET.Common;

public class UEGSC2SEquipAdvance : UEGSCmd
{
	public byte location;

	public ushort equip_index;

	public int equip_tid;

	public UEGSC2SEquipAdvance()
		: base(223)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(location);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(equip_tid);
		return octetsStreamLE;
	}
}
