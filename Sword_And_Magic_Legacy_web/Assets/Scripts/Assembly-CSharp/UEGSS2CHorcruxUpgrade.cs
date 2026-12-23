using GNET.Common;

public class UEGSS2CHorcruxUpgrade : UEGSCmd
{
	public uint horcruxId;

	public byte slot;

	public byte[] horcruxStar;

	public UEGSS2CHorcruxUpgrade()
		: base(318)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		horcruxId = os.unmarshal_uint();
		slot = os.unmarshal_byte();
		horcruxStar = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			horcruxStar[i] = os.unmarshal_byte();
		}
	}
}
