using GNET.Common;

public class UEGSS2CObjectBuffTakeEffect : UEGSCmd
{
	public long id;

	public ushort buff;

	public UEGSS2CObjectBuffTakeEffect()
		: base(51)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		buff = os.unmarshal_ushort();
	}
}
