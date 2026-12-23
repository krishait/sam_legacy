using GNET.Common;

public class UEGSS2CDynRegionChgInfo : UEGSCmd
{
	public int mapid;

	public bool valid;

	public short count;

	public uint[] regions;

	public UEGSS2CDynRegionChgInfo()
		: base(96)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mapid = os.unmarshal_int();
		valid = ((os.unmarshal_byte() != 0) ? true : false);
		count = os.unmarshal_short();
		if (count > 0)
		{
			regions = new uint[count];
			for (int i = 0; i < regions.Length; i++)
			{
				regions[i] = os.unmarshal_uint();
			}
		}
	}
}
