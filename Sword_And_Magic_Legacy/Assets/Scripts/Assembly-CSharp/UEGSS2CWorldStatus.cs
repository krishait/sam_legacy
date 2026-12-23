using GNET.Common;

public class UEGSS2CWorldStatus : UEGSCmd
{
	public byte worldType;

	public int param1;

	public int param2;

	public long param3;

	public long param4;

	public UEGSS2CWorldStatus()
		: base(1)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		worldType = os.unmarshal_byte();
		param1 = os.unmarshal_int();
		param2 = os.unmarshal_int();
		param3 = os.unmarshal_long();
		param4 = os.unmarshal_long();
	}
}
