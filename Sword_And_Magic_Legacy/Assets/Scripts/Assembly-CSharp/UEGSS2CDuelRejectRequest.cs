using GNET.Common;

public class UEGSS2CDuelRejectRequest : UEGSCmd
{
	public long player_id;

	public UEGSS2CDuelRejectRequest()
		: base(192)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
	}
}
