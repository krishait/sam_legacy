using GNET.Common;

public class UEGSS2CObjectFightBubbleNotify : UEGSCmd
{
	public long id;

	public UENetDef.GP_DAMAGE_FLAG flags;

	public UEGSS2CObjectFightBubbleNotify()
		: base(202)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		flags = (UENetDef.GP_DAMAGE_FLAG)os.unmarshal_byte();
	}
}
