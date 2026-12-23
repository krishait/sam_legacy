using GNET.Common;

public class UEGSS2CMountEquipEmpowerResult : UEGSCmd
{
	public uint power;

	public UEGSS2CMountEquipEmpowerResult()
		: base(268)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		power = os.unmarshal_uint();
	}
}
