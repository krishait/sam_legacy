using GNET.Common;

public class UEGSS2CMountEquipSlotCultivateRe : UEGSCmd
{
	public int mountId;

	public int slot;

	public int cultivate_num;

	public int quality;

	public UEGSS2CMountEquipSlotCultivateRe()
		: base(324)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		mountId = os.unmarshal_int();
		slot = os.unmarshal_int();
		cultivate_num = os.unmarshal_int();
		quality = os.unmarshal_int();
	}
}
