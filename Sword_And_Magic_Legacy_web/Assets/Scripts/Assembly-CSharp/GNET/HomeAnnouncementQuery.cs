using GNET.Common;

namespace GNET
{
	public class HomeAnnouncementQuery : Protocol
	{
		public long roleid_Raise;

		public long roleid_Query;

		public const int PROTOCOL_TYPE = 1535;

		public HomeAnnouncementQuery()
			: base(1535)
		{
			roleid_Raise = 0L;
			roleid_Query = 0L;
		}

		public override object Clone()
		{
			HomeAnnouncementQuery homeAnnouncementQuery = new HomeAnnouncementQuery();
			homeAnnouncementQuery.roleid_Raise = roleid_Raise;
			homeAnnouncementQuery.roleid_Query = roleid_Query;
			return homeAnnouncementQuery;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid_Raise);
			os.marshal(roleid_Query);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid_Raise);
			os.unmarshal(ref roleid_Query);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
