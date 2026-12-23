using GNET.Common;

public class UEGSS2CUseChatSkin_RE : UEGSCmd
{
	public int skin_id;

	public int retcode;

	public UEGSS2CUseChatSkin_RE()
		: base(340)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		skin_id = os.unmarshal_int();
		retcode = os.unmarshal_int();
	}
}
