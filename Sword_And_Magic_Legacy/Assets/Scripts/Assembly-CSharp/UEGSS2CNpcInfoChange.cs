using GNET.Common;

public class UEGSS2CNpcInfoChange : UEGSCmd
{
	public InfoNPC npcInfo;

	public UEGSS2CNpcInfoChange()
		: base(63)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		npcInfo = new InfoNPC();
		npcInfo.UnMarshal(os);
	}
}
