using GNET.Common;

public class UEGSS2CApocalypseMazeRe : UEGSCmd
{
	public enum EventResultType
	{
		RE_SPECIAL_BARRIER_CHOOSE = 0,
		RE_CHOOSE_LAYER = 1,
		RE_BUY_TICKET = 2,
		RE_USE_TICKET = 3,
		RE_MOVE_POSITION = 4
	}

	public int eventType;

	public int retcode;

	public UEGSS2CApocalypseMazeRe()
		: base(378)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		eventType = os.unmarshal_int();
		retcode = os.unmarshal_int();
	}
}
