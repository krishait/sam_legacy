using GNET.Common;

public class UEGSC2SMergeEquip : UEGSCmd
{
	public byte mode;

	public short equip_index;

	public uint equip_id;

	public short material_index;

	public uint material_id;

	public byte slot;

	public byte special_item_num;

	public UEGSC2SMergeEquip()
		: base(27)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(mode);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(equip_id);
		octetsStreamLE.marshal(material_index);
		octetsStreamLE.marshal(material_id);
		octetsStreamLE.marshal(slot);
		octetsStreamLE.marshal(special_item_num);
		return octetsStreamLE;
	}
}
