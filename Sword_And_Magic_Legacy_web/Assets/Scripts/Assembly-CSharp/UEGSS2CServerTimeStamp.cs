using GNET.Common;

public class UEGSS2CServerTimeStamp : UEGSCmd
{
	public int time;

	public int timezone_bias;

	public int shutdown_time;

	public int open_timestamp;

	public int merage_timestamp;

	public UEGSS2CServerTimeStamp()
		: base(39)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		time = os.unmarshal_int();
		timezone_bias = os.unmarshal_int();
		shutdown_time = os.unmarshal_int();
		open_timestamp = os.unmarshal_int();
		merage_timestamp = os.unmarshal_int();
	}
}
