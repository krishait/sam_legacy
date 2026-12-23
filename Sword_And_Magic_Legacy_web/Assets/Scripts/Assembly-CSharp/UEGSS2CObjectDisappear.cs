using GNET.Common;

public class UEGSS2CObjectDisappear : UEGSCmd
{
	public long idObj;

	public UEGSS2CObjectDisappear()
		: base(16)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idObj = os.unmarshal_long();
	}
}
