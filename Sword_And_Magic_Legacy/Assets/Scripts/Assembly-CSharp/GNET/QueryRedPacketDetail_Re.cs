using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class QueryRedPacketDetail_Re : Protocol
	{
		public long roleid;

		public RedPacketDetail packet_detail;

		public const int PROTOCOL_TYPE = 3010;

		public QueryRedPacketDetail_Re()
			: base(3010)
		{
			roleid = 0L;
			packet_detail = new RedPacketDetail();
		}

		public override object Clone()
		{
			QueryRedPacketDetail_Re queryRedPacketDetail_Re = new QueryRedPacketDetail_Re();
			queryRedPacketDetail_Re.roleid = roleid;
			queryRedPacketDetail_Re.packet_detail = (RedPacketDetail)packet_detail.Clone();
			return queryRedPacketDetail_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(packet_detail);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(packet_detail);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
