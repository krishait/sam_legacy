using GNET.Common;

public class UEGSS2CAccountReputationChange : UEGSCmd
{
	public int index;

	public int new_reputation;

	private bool isnotify;

	public UEGSS2CAccountReputationChange()
		: base(142)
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
