using GNET.Common;

public class UEGSS2CNPCEnterSlice : UEGSCmd
{
	public InfoNPC npcInfo;

	public UEGSS2CNPCEnterSlice()
		: base(6)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		npcInfo = new InfoNPC();
		npcInfo.UnMarshal(os);
	}
}
