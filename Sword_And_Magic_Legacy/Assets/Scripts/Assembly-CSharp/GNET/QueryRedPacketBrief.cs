using GNET.Common;

namespace GNET
{
	public class QueryRedPacketBrief : Protocol
	{
		public long roleid;

		public byte packet_type;

		public const int PROTOCOL_TYPE = 3007;

		public QueryRedPacketBrief()
			: base(3007)
		{
			roleid = 0L;
			packet_type = 0;
		}

		public override object Clone()
		{
			QueryRedPacketBrief queryRedPacketBrief = new QueryRedPacketBrief();
			queryRedPacketBrief.roleid = roleid;
			queryRedPacketBrief.packet_type = packet_type;
			return queryRedPacketBrief;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(packet_type);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref packet_type);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
