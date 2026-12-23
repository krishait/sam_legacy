using GNET.Common;

public class UEGSS2CUseItemRe : UEGSCmd
{
	public int result;

	public byte item_loction;

	public ushort item_index;

	public int item_tid;

	public UEGSS2CUseItemRe()
		: base(372)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_int();
		item_loction = os.unmarshal_byte();
		item_index = os.unmarshal_ushort();
		item_tid = os.unmarshal_int();
	}
}
