using GNET.Common;

namespace GNET
{
	public class QueryNewNotify_Re : Protocol
	{
		public long roleid;

		public int flag;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 441;

		public QueryNewNotify_Re()
			: base(441)
		{
			roleid = 0L;
			flag = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			QueryNewNotify_Re queryNewNotify_Re = new QueryNewNotify_Re();
			queryNewNotify_Re.roleid = roleid;
			queryNewNotify_Re.flag = flag;
			queryNewNotify_Re.uclient_sid = uclient_sid;
			return queryNewNotify_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(flag);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref flag);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
