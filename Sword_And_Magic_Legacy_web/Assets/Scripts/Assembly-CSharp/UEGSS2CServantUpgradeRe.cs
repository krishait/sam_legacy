using GNET.Common;

public class UEGSS2CServantUpgradeRe : UEGSCmd
{
	public short ret;

	public uint tid;

	public byte star_num;

	public UEGSS2CServantUpgradeRe()
		: base(217)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		ret = os.unmarshal_short();
		tid = os.unmarshal_uint();
		star_num = os.unmarshal_byte();
	}
}
