using GNET.Common;

public class UEGSS2CDuelCancel : UEGSCmd
{
	public long player_id;

	public UEGSS2CDuelCancel()
		: base(194)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
	}
}
