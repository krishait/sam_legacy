using GNET.Common;

public class UEGSS2CSubObjEnterSlice : UEGSCmd
{
	public InfoSubObj info;

	public UEGSS2CSubObjEnterSlice()
		: base(56)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info = new InfoSubObj();
		info.UnMarshal(os);
	}
}
