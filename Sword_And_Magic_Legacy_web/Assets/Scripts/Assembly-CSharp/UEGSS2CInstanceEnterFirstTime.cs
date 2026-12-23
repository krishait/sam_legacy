using GNET.Common;

public class UEGSS2CInstanceEnterFirstTime : UEGSCmd
{
	public uint inst_id;

	public byte first_time;

	public UEGSS2CInstanceEnterFirstTime()
		: base(106)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		inst_id = os.unmarshal_uint();
		first_time = os.unmarshal_byte();
	}
}
