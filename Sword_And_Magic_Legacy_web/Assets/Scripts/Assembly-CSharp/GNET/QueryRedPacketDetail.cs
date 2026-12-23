using GNET.Common;

namespace GNET
{
	public class QueryRedPacketDetail : Protocol
	{
		public long roleid;

		public uint packet_id;

		public const int PROTOCOL_TYPE = 3009;

		public QueryRedPacketDetail()
			: base(3009)
		{
			roleid = 0L;
			packet_id = 0u;
		}

		public override object Clone()
		{
			QueryRedPacketDetail queryRedPacketDetail = new QueryRedPacketDetail();
			queryRedPacketDetail.roleid = roleid;
			queryRedPacketDetail.packet_id = packet_id;
			return queryRedPacketDetail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(packet_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref packet_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
