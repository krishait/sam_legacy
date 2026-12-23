using GNET.Common;

public class UEGSS2CHorcruxBreak : UEGSCmd
{
	public uint horcruxId;

	public byte result;

	public byte level;

	public byte[] horcruxStar;

	public float bless;

	public UEGSS2CHorcruxBreak()
		: base(319)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		horcruxId = os.unmarshal_uint();
		result = os.unmarshal_byte();
		level = os.unmarshal_byte();
		horcruxStar = new byte[8];
		for (int i = 0; i < 8; i++)
		{
			horcruxStar[i] = os.unmarshal_byte();
		}
		bless = os.unmarshal_float();
	}
}
