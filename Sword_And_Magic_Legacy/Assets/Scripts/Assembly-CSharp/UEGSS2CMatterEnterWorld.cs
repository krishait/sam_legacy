using GNET.Common;

public class UEGSS2CMatterEnterWorld : UEGSCmd
{
	public InfoMatter matterInfo;

	public UEGSS2CMatterEnterWorld()
		: base(13)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		matterInfo = new InfoMatter();
		matterInfo.UnMarshal(os);
	}
}
