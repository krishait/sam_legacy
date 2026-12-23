using GNET.Common;

public class UEGSS2CDuelPrepare : UEGSCmd
{
	public long player_id;

	public int delay;

	public UEGSS2CDuelPrepare()
		: base(193)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player_id = os.unmarshal_long();
		delay = os.unmarshal_int();
	}
}
