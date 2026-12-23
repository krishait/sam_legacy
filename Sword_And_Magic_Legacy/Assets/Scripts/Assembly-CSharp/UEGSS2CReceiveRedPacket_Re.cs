using GNET.Common;

public class UEGSS2CReceiveRedPacket_Re : UEGSCmd
{
	public int retcode;

	public uint packet_id;

	public int received_amout;

	public int packet_status;

	public UEGSS2CReceiveRedPacket_Re()
		: base(338)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
		packet_id = os.unmarshal_uint();
		received_amout = os.unmarshal_int();
		packet_status = os.unmarshal_int();
	}
}
