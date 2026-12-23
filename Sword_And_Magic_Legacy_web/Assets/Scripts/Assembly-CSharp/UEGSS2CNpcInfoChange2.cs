using GNET.Common;

public class UEGSS2CNpcInfoChange2 : UEGSCmd
{
	public NPCInfoChange2 npcInfo;

	public UEGSS2CNpcInfoChange2()
		: base(64)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		npcInfo = new NPCInfoChange2();
		npcInfo.UnMarshal(os);
	}
}
