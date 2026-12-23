using GNET.Common;

public class UEGSS2CApocalypseMazeDrop : UEGSCmd
{
	public int drop_id;

	public int drop_num;

	public UEGSS2CApocalypseMazeDrop()
		: base(379)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		drop_id = os.unmarshal_int();
		drop_num = os.unmarshal_int();
	}
}
