using GNET.Common;

public class UEGSS2CPickupItem : UEGSCmd
{
	public uint tid;

	public uint expire_date;

	public ushort amount;

	public ushort slot_amount;

	public byte where;

	public short index;

	public bool bind;

	public UEGSS2CPickupItem()
		: base(79)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_uint();
		expire_date = os.unmarshal_uint();
		amount = os.unmarshal_ushort();
		slot_amount = os.unmarshal_ushort();
		where = os.unmarshal_byte();
		index = os.unmarshal_short();
		bind = ((os.unmarshal_byte() > 0) ? true : false);
	}
}
