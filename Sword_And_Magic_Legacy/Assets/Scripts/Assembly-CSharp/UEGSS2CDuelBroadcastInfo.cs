using GNET.Common;

public class UEGSS2CDuelBroadcastInfo : UEGSCmd
{
	public enum STATE
	{
		REQUEST = 0,
		REPLY_RECV = 1,
		REPLY_REJECT = 2,
		REPLY_TIMEOUT = 3
	}

	public long player_id_1;

	public long player_id_2;

	public byte type;

	public UEGSS2CDuelBroadcastInfo()
		: base(198)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id_1 = os.unmarshal_long();
		player_id_2 = os.unmarshal_long();
		type = os.unmarshal_byte();
	}
}
