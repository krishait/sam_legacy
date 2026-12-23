using GNET.Common;

public class UEGSS2CPK_VALUE_NOTIFY : UEGSCmd
{
	public long roleId;

	public int pkValue;

	public UEGSS2CPK_VALUE_NOTIFY()
		: base(132)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		roleId = os.unmarshal_long();
		pkValue = os.unmarshal_int();
	}
}
