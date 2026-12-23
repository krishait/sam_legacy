using GNET.Common;

public class UEGSC2SCastingEquip : UEGSCmd
{
	public byte inventory_type;

	public short equip_index;

	public int equip_id;

	public bool substitute;

	public UEGSC2SCastingEquip()
		: base(161)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(inventory_type);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(equip_id);
		octetsStreamLE.marshal(substitute);
		return octetsStreamLE;
	}
}
