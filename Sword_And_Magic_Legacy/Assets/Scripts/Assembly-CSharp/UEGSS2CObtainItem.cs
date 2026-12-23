using GNET.Common;

public class UEGSS2CObtainItem : UEGSCmd
{
	public uint tid;

	public uint expire_date;

	public ushort amount;

	public ushort slot_amount;

	public byte where;

	public ushort index;

	public byte bind;

	public UEGSS2CObtainItem()
		: base(77)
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
		index = os.unmarshal_ushort();
		bind = os.unmarshal_byte();
	}
}
