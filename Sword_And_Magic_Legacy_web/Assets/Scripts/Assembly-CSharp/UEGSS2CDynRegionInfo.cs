using GNET.Common;

public class UEGSS2CDynRegionInfo : UEGSCmd
{
	public int mapid;

	public short valid_count;

	public uint[] valid_regions;

	public UEGSS2CDynRegionInfo()
		: base(95)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mapid = os.unmarshal_int();
		valid_count = os.unmarshal_short();
		if (valid_count > 0)
		{
			valid_regions = new uint[valid_count];
			for (int i = 0; i < valid_regions.Length; i++)
			{
				valid_regions[i] = os.unmarshal_uint();
			}
		}
	}
}
