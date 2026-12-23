using GNET.Common;

public class UEGSS2CBossBreakNotify : UEGSCmd
{
	public long bossId;

	public bool isEnter;

	public byte dur_sec;

	public int bp;

	public UEGSS2CBossBreakNotify()
		: base(203)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		bossId = os.unmarshal_long();
		isEnter = os.unmarshal_byte() == 0;
		dur_sec = os.unmarshal_byte();
		bp = os.unmarshal_int();
	}
}
