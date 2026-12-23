using GNET.Common;

public class UEGSS2CSwapItem : UEGSCmd
{
	public byte location1;

	public byte location2;

	public ushort index1;

	public ushort index2;

	public byte effectLvl;

	public UEGSS2CSwapItem()
		: base(71)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		location1 = os.unmarshal_byte();
		location2 = os.unmarshal_byte();
		index1 = os.unmarshal_ushort();
		index2 = os.unmarshal_ushort();
		effectLvl = os.unmarshal_byte();
	}
}
