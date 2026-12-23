using GNET.Common;

public class UEGSS2CGemInlayResult : UEGSCmd
{
	public byte where;

	public uint index;

	public uint gem_Index;

	public byte slot;

	public int result;

	public UEGSS2CGemInlayResult()
		: base(255)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		where = os.unmarshal_byte();
		index = os.unmarshal_uint();
		gem_Index = os.unmarshal_uint();
		slot = os.unmarshal_byte();
		result = os.unmarshal_int();
	}
}
