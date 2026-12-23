using GNET.Common;

public class UEGSS2CServantUnlockSummonLocationRe : UEGSCmd
{
	public short ret;

	public byte location_num;

	public UEGSS2CServantUnlockSummonLocationRe()
		: base(215)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		ret = os.unmarshal_short();
		location_num = os.unmarshal_byte();
	}
}
