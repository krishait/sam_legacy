using GNET.Common;

public class UEGSS2COutofSightList : UEGSCmd
{
	public uint count;

	public long[] idList;

	public UEGSS2COutofSightList()
		: base(29)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_uint();
		idList = new long[count];
		for (int i = 0; i < count; i++)
		{
			idList[i] = os.unmarshal_long();
		}
	}
}
