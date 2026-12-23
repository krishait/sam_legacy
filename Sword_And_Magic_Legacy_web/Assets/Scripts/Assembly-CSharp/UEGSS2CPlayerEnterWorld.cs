using GNET.Common;

public class UEGSS2CPlayerEnterWorld : UEGSCmd
{
	public InfoPlayer playerInfo;

	public UEGSS2CPlayerEnterWorld()
		: base(12)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		playerInfo = new InfoPlayer();
		playerInfo.UnMarshal(os);
	}
}
