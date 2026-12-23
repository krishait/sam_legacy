using GNET.Common;

public class UEGSS2CUnlockInventorySlot : UEGSCmd
{
	public byte where;

	public ushort index;

	public UEGSS2CUnlockInventorySlot()
		: base(86)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		where = os.unmarshal_byte();
		index = os.unmarshal_ushort();
	}
}
