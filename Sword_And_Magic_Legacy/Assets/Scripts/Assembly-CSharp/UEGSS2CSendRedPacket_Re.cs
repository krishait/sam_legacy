using GNET.Common;

public class UEGSS2CSendRedPacket_Re : UEGSCmd
{
	public int retcode;

	public int id;

	public int type;

	public int send_amout;

	public UEGSS2CSendRedPacket_Re()
		: base(337)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
		id = os.unmarshal_int();
		type = os.unmarshal_int();
		send_amout = os.unmarshal_int();
	}
}
