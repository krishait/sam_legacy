using GNET.Common;

public class UEGSS2CSubObjEnterWorld : UEGSCmd
{
	public InfoSubObj info;

	public UEGSS2CSubObjEnterWorld()
		: base(57)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info = new InfoSubObj();
		info.UnMarshal(os);
	}
}
