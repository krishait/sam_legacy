using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetLeagueMemberInfo_Re : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint page;

		public uint page_total;

		public RpcDataVector<LeagueMemberInfo> members;

		public const int PROTOCOL_TYPE = 947;

		public GetLeagueMemberInfo_Re()
			: base(947)
		{
			roleid = 0L;
			uclient_sid = 0u;
			page = 0u;
			page_total = 0u;
			members = new RpcDataVector<LeagueMemberInfo>();
		}

		public override object Clone()
		{
			GetLeagueMemberInfo_Re getLeagueMemberInfo_Re = new GetLeagueMemberInfo_Re();
			getLeagueMemberInfo_Re.roleid = roleid;
			getLeagueMemberInfo_Re.uclient_sid = uclient_sid;
			getLeagueMemberInfo_Re.page = page;
			getLeagueMemberInfo_Re.page_total = page_total;
			getLeagueMemberInfo_Re.members = (RpcDataVector<LeagueMemberInfo>)members.Clone();
			return getLeagueMemberInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(page);
			os.marshal(page_total);
			os.marshal(members);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref page);
			os.unmarshal(ref page_total);
			os.unmarshal(members);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 40960;
		}
	}
}
