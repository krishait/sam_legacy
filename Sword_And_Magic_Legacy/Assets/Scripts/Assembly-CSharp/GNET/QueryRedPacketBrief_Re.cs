using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class QueryRedPacketBrief_Re : Protocol
	{
		public long roleid;

		public RpcDataVector<RedPacketBrief> redpacket_list;

		public const int PROTOCOL_TYPE = 3008;

		public QueryRedPacketBrief_Re()
			: base(3008)
		{
			roleid = 0L;
			redpacket_list = new RpcDataVector<RedPacketBrief>();
		}

		public override object Clone()
		{
			QueryRedPacketBrief_Re queryRedPacketBrief_Re = new QueryRedPacketBrief_Re();
			queryRedPacketBrief_Re.roleid = roleid;
			queryRedPacketBrief_Re.redpacket_list = (RpcDataVector<RedPacketBrief>)redpacket_list.Clone();
			return queryRedPacketBrief_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(redpacket_list);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(redpacket_list);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
