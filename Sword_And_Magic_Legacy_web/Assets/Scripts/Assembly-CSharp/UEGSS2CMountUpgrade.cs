using GNET.Common;

public class UEGSS2CMountUpgrade : UEGSCmd
{
	public int mountID;

	public byte slot;

	public byte result;

	public byte[] mountStar;

	public UEGSS2CMountUpgrade()
		: base(226)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mountID = os.unmarshal_int();
		slot = os.unmarshal_byte();
		result = os.unmarshal_byte();
		mountStar = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			mountStar[i] = os.unmarshal_byte();
		}
	}
}
