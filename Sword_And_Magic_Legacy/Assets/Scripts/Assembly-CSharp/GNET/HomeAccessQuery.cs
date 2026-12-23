using GNET.Common;

namespace GNET
{
	public class HomeAccessQuery : Protocol
	{
		public long roleid;

		public const int PROTOCOL_TYPE = 1541;

		public HomeAccessQuery()
			: base(1541)
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			HomeAccessQuery homeAccessQuery = new HomeAccessQuery();
			homeAccessQuery.roleid = roleid;
			return homeAccessQuery;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
