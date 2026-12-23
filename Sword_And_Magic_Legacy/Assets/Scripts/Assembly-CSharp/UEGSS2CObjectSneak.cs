using GNET.Common;

public class UEGSS2CObjectSneak : UEGSCmd
{
	public long idObject;

	public bool sneak;

	public UEGSS2CObjectSneak()
		: base(26)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idObject = os.unmarshal_long();
		sneak = os.unmarshal_boolean();
	}
}
