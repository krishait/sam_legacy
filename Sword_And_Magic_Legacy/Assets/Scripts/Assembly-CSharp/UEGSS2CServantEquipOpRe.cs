using GNET.Common;
using UEServantDef;

public class UEGSS2CServantEquipOpRe : UEGSCmd
{
	public SERVANT_OP_TYPE op_type;

	public int result;

	public int servant_id;

	public int servant_equip_mask;

	public ushort equip_index;

	public int upgrade_result;

	public UEGSS2CServantEquipOpRe()
		: base(373)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		op_type = (SERVANT_OP_TYPE)os.unmarshal_int();
		result = os.unmarshal_int();
		servant_id = os.unmarshal_int();
		servant_equip_mask = os.unmarshal_int();
		equip_index = os.unmarshal_ushort();
		upgrade_result = os.unmarshal_int();
	}
}
