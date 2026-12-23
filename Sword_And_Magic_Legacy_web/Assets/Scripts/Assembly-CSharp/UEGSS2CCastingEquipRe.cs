using GNET.Common;

public class UEGSS2CCastingEquipRe : UEGSCmd
{
	public byte inventoryIndex;

	public short slot;

	public bool recastRe;

	public UEGSS2CCastingEquipRe()
		: base(296)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		inventoryIndex = os.unmarshal_byte();
		slot = os.unmarshal_short();
		recastRe = os.unmarshal_int() == 0;
	}
}
