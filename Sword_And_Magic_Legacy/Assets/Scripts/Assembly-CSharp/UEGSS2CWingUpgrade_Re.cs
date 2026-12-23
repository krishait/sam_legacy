using GNET.Common;

public class UEGSS2CWingUpgrade_Re : UEGSCmd
{
	public int wingID;

	public bool bSucceed;

	public byte level;

	public int[] sub_level;

	public int bless;

	public UEGSS2CWingUpgrade_Re()
		: base(247)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		wingID = os.unmarshal_int();
		bSucceed = ((os.unmarshal_byte() <= 0) ? true : false);
		level = os.unmarshal_byte();
		sub_level = new int[10];
		for (int i = 0; i < sub_level.Length; i++)
		{
			sub_level[i] = os.unmarshal_int();
		}
		bless = os.unmarshal_int();
	}
}
