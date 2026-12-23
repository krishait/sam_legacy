using GNET.Common;

public class UEGSS2CEquipSoulRemove_Re : UEGSCmd
{
	public int retcode;

	public IVTR_TYPE packType;

	public int index;

	public UEGSS2CEquipSoulRemove_Re()
		: base(346)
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
