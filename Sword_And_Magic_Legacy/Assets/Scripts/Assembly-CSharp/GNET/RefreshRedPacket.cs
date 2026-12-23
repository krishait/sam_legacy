using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class RefreshRedPacket : Protocol
	{
		public byte channel;

		public RedPacketBrief packet_brief;

		public const int PROTOCOL_TYPE = 3011;

		public RefreshRedPacket()
			: base(3011)
		{
			channel = 0;
			packet_brief = new RedPacketBrief();
		}

		public override object Clone()
		{
			RefreshRedPacket refreshRedPacket = new RefreshRedPacket();
			refreshRedPacket.channel = channel;
			refreshRedPacket.packet_brief = (RedPacketBrief)packet_brief.Clone();
			return refreshRedPacket;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(channel);
			os.marshal(packet_brief);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref channel);
			os.unmarshal(packet_brief);
			return os;
		}
	}
}
