using GNET.Common;

public class UEGSS2CGemRemoveResult : UEGSCmd
{
	public byte where;

	public uint index;

	public byte slot;

	public int packSlot;

	public int result;

	public UEGSS2CGemRemoveResult()
		: base(256)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		where = os.unmarshal_byte();
		index = os.unmarshal_uint();
		slot = os.unmarshal_byte();
		packSlot = os.unmarshal_int();
		result = os.unmarshal_int();
	}
}
