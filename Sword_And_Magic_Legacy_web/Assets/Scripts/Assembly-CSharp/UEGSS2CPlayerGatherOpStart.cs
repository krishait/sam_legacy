using GNET.Common;

public class UEGSS2CPlayerGatherOpStart : UEGSCmd
{
	public long pid;

	public long mid;

	public byte use_time_in_sec;

	public UEGSS2CPlayerGatherOpStart()
		: base(91)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pid = os.unmarshal_long();
		mid = os.unmarshal_long();
		use_time_in_sec = os.unmarshal_byte();
	}
}
