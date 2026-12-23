using GNET.Common;

public class UEGSS2CServantPayback : UEGSCmd
{
	public uint servant_tid;

	public uint stone_tid;

	public short stone_num;

	public UEGSS2CServantPayback()
		: base(214)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		servant_tid = os.unmarshal_uint();
		stone_tid = os.unmarshal_uint();
		stone_num = os.unmarshal_short();
	}
}
