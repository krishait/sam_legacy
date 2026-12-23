using GNET.Common;

public class UEGSS2CErrorMessage : UEGSCmd
{
	public int message;

	public byte paramCount;

	public int[] arrParam;

	public UEGSS2CErrorMessage()
		: base(20)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		message = os.unmarshal_int();
		paramCount = os.unmarshal_byte();
		if (paramCount > 0)
		{
			arrParam = new int[paramCount];
			for (int i = 0; i < paramCount; i++)
			{
				arrParam[i] = os.unmarshal_int();
			}
		}
	}
}
