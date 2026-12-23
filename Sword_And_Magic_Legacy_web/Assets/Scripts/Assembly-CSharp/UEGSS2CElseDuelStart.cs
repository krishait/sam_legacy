using GNET.Common;

public class UEGSS2CElseDuelStart : UEGSCmd
{
	public long player_id;

	public UEGSS2CElseDuelStart()
		: base(196)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
	}
}
