using GNET.Common;

public class UEGSS2CEquipSoulReinforce_Re : UEGSCmd
{
	public int retcode;

	public IVTR_TYPE packType;

	public int index;

	public UEGSS2CEquipSoulReinforce_Re()
		: base(347)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
		packType = (IVTR_TYPE)os.unmarshal_byte();
		index = os.unmarshal_short();
	}
}
