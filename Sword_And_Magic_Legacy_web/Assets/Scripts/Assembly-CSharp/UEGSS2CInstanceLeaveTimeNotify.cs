using GNET.Common;

public class UEGSS2CInstanceLeaveTimeNotify : UEGSCmd
{
	public enum LEAVE_TYPE
	{
		KICKOUT_INVALID = -1,
		KICKOUT_LEAVE = 0,
		KICKOUT_NOTEAM = 1,
		KICKOUT_WIN = 2,
		KICKOUT_LOSE = 3,
		KICKOUT_CLOSE = 4,
		KICKOUT_DISCONNECT = 5
	}

	public int countdown_time;

	public int reason;

	public UEGSS2CInstanceLeaveTimeNotify()
		: base(104)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		countdown_time = os.unmarshal_int();
		reason = os.unmarshal_int();
	}
}
