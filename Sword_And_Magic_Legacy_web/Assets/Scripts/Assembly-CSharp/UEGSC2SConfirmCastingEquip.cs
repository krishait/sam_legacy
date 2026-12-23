using GNET.Common;

public class UEGSC2SConfirmCastingEquip : UEGSCmd
{
	public byte inventory_type;

	public short equip_index;

	public int equip_id;

	public bool isSave;

	public UEGSC2SConfirmCastingEquip()
		: base(162)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(inventory_type);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(equip_id);
		octetsStreamLE.marshal(isSave);
		return octetsStreamLE;
	}
}
