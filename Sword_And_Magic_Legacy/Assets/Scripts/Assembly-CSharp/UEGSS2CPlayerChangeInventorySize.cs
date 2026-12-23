using GNET.Common;

public class UEGSS2CPlayerChangeInventorySize : UEGSCmd
{
	public byte location;

	public int new_size;

	public UEGSS2CPlayerChangeInventorySize()
		: base(90)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		location = os.unmarshal_byte();
		new_size = os.unmarshal_int();
	}
}
