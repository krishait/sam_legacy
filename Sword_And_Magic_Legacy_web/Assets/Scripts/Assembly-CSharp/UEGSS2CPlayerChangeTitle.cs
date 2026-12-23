using GNET.Common;

public class UEGSS2CPlayerChangeTitle : UEGSCmd
{
	public long who;

	public byte category;

	public int title;

	public UEGSS2CPlayerChangeTitle()
		: base(136)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		category = os.unmarshal_byte();
		title = os.unmarshal_int();
	}
}
