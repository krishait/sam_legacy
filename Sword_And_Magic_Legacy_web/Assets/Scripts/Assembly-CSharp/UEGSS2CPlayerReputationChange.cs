using GNET.Common;

public class UEGSS2CPlayerReputationChange : UEGSCmd
{
	public int index;

	public int new_reputation;

	private bool isnotify;

	public UEGSS2CPlayerReputationChange()
		: base(139)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		index = os.unmarshal_int();
		new_reputation = os.unmarshal_int();
		isnotify = os.unmarshal_byte() != 0;
	}
}
