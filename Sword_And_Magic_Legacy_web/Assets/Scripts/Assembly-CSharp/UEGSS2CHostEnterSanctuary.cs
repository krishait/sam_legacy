using GNET.Common;

public class UEGSS2CHostEnterSanctuary : UEGSCmd
{
	public int instancesId;

	public UEGSS2CHostEnterSanctuary()
		: base(143)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		instancesId = os.unmarshal_int();
	}
}
