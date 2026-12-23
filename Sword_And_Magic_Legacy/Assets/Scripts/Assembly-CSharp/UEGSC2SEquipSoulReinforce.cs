using GNET.Common;

public class UEGSC2SEquipSoulReinforce : UEGSCmd
{
	public byte packType;

	public short index;

	public uint equip_tid;

	public uint soul_tid;

	public UEGSC2SEquipSoulReinforce()
		: base(210)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(packType);
		octetsStreamLE.marshal(index);
		octetsStreamLE.marshal(equip_tid);
		octetsStreamLE.marshal(soul_tid);
		return octetsStreamLE;
	}
}
