using GNET.Common;
using UEServantDef;

public class UEGSC2SServantEquipOp : UEGSCmd
{
	public SERVANT_OP_TYPE op_type;

	public int servant_id;

	public int servant_equip_mask;

	public ushort equip_index;

	public int is_use_protect_item;

	public int bless_item_num;

	public UEGSC2SServantEquipOp()
		: base(233)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal((int)op_type);
		octetsStreamLE.marshal(servant_id);
		octetsStreamLE.marshal(servant_equip_mask);
		octetsStreamLE.marshal(equip_index);
		octetsStreamLE.marshal(is_use_protect_item);
		octetsStreamLE.marshal(bless_item_num);
		return octetsStreamLE;
	}
}
