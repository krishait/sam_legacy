using GNET.Common;

public class UEGSS2CRefineResult : UEGSCmd
{
	public byte packType;

	public uint index;

	public byte refineIndex;

	public sbyte result;

	public int srcCount;

	public int dstCount;

	public UEGSS2CRefineResult()
		: base(259)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		packType = os.unmarshal_byte();
		index = os.unmarshal_uint();
		refineIndex = os.unmarshal_byte();
		result = os.unmarshal_sbyte();
		srcCount = os.unmarshal_int();
		dstCount = os.unmarshal_int();
	}
}
