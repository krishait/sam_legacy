using GNET.Common;

public class UEGSC2SEquipSoulRemove : UEGSCmd
{
	public byte packType;

	public short equip_index;

	public uint tid;

	public UEGSC2SEquipSoulRemove()
		: base(209)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(packType);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(tid);
		return octetsStreamLE;
	}
}
