using GNET.Common;

public class UEGSS2CDuelRecvRequest : UEGSCmd
{
	public long player_id;

	public UEGSS2CDuelRecvRequest()
		: base(191)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
	}
}
