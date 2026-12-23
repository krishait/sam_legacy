using GNET.Common;

public class UEGSS2CMountBreak : UEGSCmd
{
	private const int MOUNTATTRNUM = 8;

	public int mountID;

	public byte result;

	public byte level;

	public byte[] mountStar;

	public int bless;

	public UEGSS2CMountBreak()
		: base(227)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mountID = os.unmarshal_int();
		result = os.unmarshal_byte();
		level = os.unmarshal_byte();
		mountStar = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			mountStar[i] = os.unmarshal_byte();
		}
		bless = os.unmarshal_int();
	}
}
