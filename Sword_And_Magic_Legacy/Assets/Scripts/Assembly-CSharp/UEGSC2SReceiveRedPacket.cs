using GNET.Common;

public class UEGSC2SReceiveRedPacket : UEGSCmd
{
	public uint packet_id;

	public UEGSC2SReceiveRedPacket()
		: base(201)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(packet_id);
		return octetsStreamLE;
	}
}
