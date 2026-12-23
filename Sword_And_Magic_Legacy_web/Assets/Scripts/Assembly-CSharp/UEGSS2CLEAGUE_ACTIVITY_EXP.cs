using GNET.Common;

public class UEGSS2CLEAGUE_ACTIVITY_EXP : UEGSCmd
{
	public byte type;

	public long exp;

	public UEGSS2CLEAGUE_ACTIVITY_EXP()
		: base(167)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		type = os.unmarshal_byte();
		exp = os.unmarshal_long();
	}
}
