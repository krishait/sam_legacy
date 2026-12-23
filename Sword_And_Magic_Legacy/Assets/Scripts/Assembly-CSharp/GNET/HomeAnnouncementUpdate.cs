using GNET.Common;

namespace GNET
{
	public class HomeAnnouncementUpdate : Protocol
	{
		public long roleid;

		public Octets data;

		public const int PROTOCOL_TYPE = 1533;

		public HomeAnnouncementUpdate()
			: base(1533)
		{
			roleid = 0L;
			data = new Octets();
		}

		public override object Clone()
		{
			HomeAnnouncementUpdate homeAnnouncementUpdate = new HomeAnnouncementUpdate();
			homeAnnouncementUpdate.roleid = roleid;
			homeAnnouncementUpdate.data = (Octets)data.Clone();
			return homeAnnouncementUpdate;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(data);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
