using GNET.Common;

namespace GNET
{
	public class HomeMaintainQuery : Protocol
	{
		public long roleid;

		public const int PROTOCOL_TYPE = 1537;

		public HomeMaintainQuery()
			: base(1537)
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			HomeMaintainQuery homeMaintainQuery = new HomeMaintainQuery();
			homeMaintainQuery.roleid = roleid;
			return homeMaintainQuery;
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
