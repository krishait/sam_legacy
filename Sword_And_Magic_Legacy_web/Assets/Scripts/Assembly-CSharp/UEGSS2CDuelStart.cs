using GNET.Common;

public class UEGSS2CDuelStart : UEGSCmd
{
	public long player_id;

	public UEGSS2CDuelStart()
		: base(195)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
	}
}
