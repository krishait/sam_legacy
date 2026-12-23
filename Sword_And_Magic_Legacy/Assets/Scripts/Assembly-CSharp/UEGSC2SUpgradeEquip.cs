using GNET.Common;

public class UEGSC2SUpgradeEquip : UEGSCmd
{
	public byte inventory_type;

	public short equip_index;

	public int equip_id;

	public UEGSC2SUpgradeEquip()
		: base(158)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(inventory_type);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(equip_id);
		return octetsStreamLE;
	}
}
