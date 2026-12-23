using GNET.Common;

public class UEGSS2CMoveItem : UEGSCmd
{
	public byte location;

	public ushort src;

	public ushort dest;

	public ushort count;

	public UEGSS2CMoveItem()
		: base(70)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		location = os.unmarshal_byte();
		src = os.unmarshal_ushort();
		dest = os.unmarshal_ushort();
		count = os.unmarshal_ushort();
	}
}
