using GNET.Common;

public class UEGSS2CNPCEnterWorld : UEGSCmd
{
	public InfoNPC npcInfo;

	public UEGSS2CNPCEnterWorld()
		: base(11)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		npcInfo = new InfoNPC();
		npcInfo.UnMarshal(os);
	}
}
