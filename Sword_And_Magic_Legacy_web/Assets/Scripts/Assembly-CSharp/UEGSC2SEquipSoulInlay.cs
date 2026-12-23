using GNET.Common;

public class UEGSC2SEquipSoulInlay : UEGSCmd
{
	public byte packType;

	public short equip_index;

	public short soul_index;

	public uint tid;

	public UEGSC2SEquipSoulInlay()
		: base(208)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(packType);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(soul_index);
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
