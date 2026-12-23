using GNET.Common;

public class UEGSS2CEquipCompose : UEGSCmd
{
	public short result;

	public uint equip_tid;

	public UEGSS2CEquipCompose()
		: base(147)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_short();
		equip_tid = os.unmarshal_uint();
	}
}
