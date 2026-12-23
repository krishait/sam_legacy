using GNET.Common;

public class UEGSS2CUpgradeEquipRe : UEGSCmd
{
	public byte inventoryIndex;

	public short slot;

	public sbyte level;

	public UEGSS2CUpgradeEquipRe()
		: base(294)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		inventoryIndex = os.unmarshal_byte();
		slot = os.unmarshal_short();
		level = os.unmarshal_sbyte();
	}
}
