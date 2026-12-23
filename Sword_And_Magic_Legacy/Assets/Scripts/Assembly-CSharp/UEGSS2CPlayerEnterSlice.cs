using GNET.Common;

public class UEGSS2CPlayerEnterSlice : UEGSCmd
{
	public InfoPlayer info;

	public UEGSS2CPlayerEnterSlice()
		: base(7)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		info = new InfoPlayer();
		info.UnMarshal(os);
	}
}
