using GNET.Common;

public class UEGSS2CBloodArenaPASSDATA : UEGSCmd
{
	public long pass;

	public long pass_today;

	public UEGSS2CBloodArenaPASSDATA()
		: base(301)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pass = os.unmarshal_long();
		pass_today = os.unmarshal_long();
	}
}
