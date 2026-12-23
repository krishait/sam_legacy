using GNET.Common;

public class UEGSS2CHomeAcutionRe : UEGSCmd
{
	public int retcode;

	public int world_id;

	public UEGSS2CSyncHouseInfo.house_info info = new UEGSS2CSyncHouseInfo.house_info();

	public UEGSS2CHomeAcutionRe()
		: base(292)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
		world_id = os.unmarshal_int();
		info.UnMarshal(os);
	}
}
