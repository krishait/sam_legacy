using GNET.Common;

public class UEGSS2CPK_LEVEL_NOTIFY : UEGSCmd
{
	public long roleId;

	public byte pkLevel;

	public UEGSS2CPK_LEVEL_NOTIFY()
		: base(131)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		roleId = os.unmarshal_long();
		pkLevel = os.unmarshal_byte();
	}
}
