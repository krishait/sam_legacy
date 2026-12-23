using GNET.Common;

public class UEGSS2CPlayerReputation : UEGSCmd
{
	public int[] reputation = new int[64];

	public byte[] flag = new byte[8];

	public UEGSS2CPlayerReputation()
		: base(138)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		for (int i = 0; i < reputation.Length; i++)
		{
			reputation[i] = os.unmarshal_int();
		}
		for (int j = 0; j < flag.Length; j++)
		{
			flag[j] = os.unmarshal_byte();
		}
	}
}
