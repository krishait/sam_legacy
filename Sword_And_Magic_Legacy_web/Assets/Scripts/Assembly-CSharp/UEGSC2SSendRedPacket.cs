using GNET.Common;

public class UEGSC2SSendRedPacket : UEGSCmd
{
	public byte packet_type;

	public int total_amout;

	public int total_num;

	public bool use_prop;

	public UEGSC2SSendRedPacket()
		: base(200)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(packet_type);
		octetsStreamLE.marshal(total_amout);
		octetsStreamLE.marshal(total_num);
		octetsStreamLE.marshal(use_prop);
		return octetsStreamLE;
	}
}
