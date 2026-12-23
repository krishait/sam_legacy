using GNET.Common;

public class UEGSC2SNPCSevServ : UEGSCmd
{
	public UENPCSev npcSev;

	public UEGSC2SNPCSevServ()
		: base(7)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE os = base.Marshal();
		return npcSev.Marshal(os);
	}
}
