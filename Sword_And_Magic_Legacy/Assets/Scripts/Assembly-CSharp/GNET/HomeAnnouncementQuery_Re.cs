using GNET.Common;

namespace GNET
{
	public class HomeAnnouncementQuery_Re : Protocol
	{
		public int uclient_sid;

		public sbyte retcode;

		public long roleid;

		public Octets data;

		public Octets league_name;

		public byte prof;

		public byte gender;

		public const int PROTOCOL_TYPE = 1536;

		public HomeAnnouncementQuery_Re()
			: base(1536)
		{
			uclient_sid = 0;
			retcode = 0;
			roleid = 0L;
			data = new Octets();
			league_name = new Octets();
			prof = 0;
			gender = 0;
		}

		public override object Clone()
		{
			HomeAnnouncementQuery_Re homeAnnouncementQuery_Re = new HomeAnnouncementQuery_Re();
			homeAnnouncementQuery_Re.uclient_sid = uclient_sid;
			homeAnnouncementQuery_Re.retcode = retcode;
			homeAnnouncementQuery_Re.roleid = roleid;
			homeAnnouncementQuery_Re.data = (Octets)data.Clone();
			homeAnnouncementQuery_Re.league_name = (Octets)league_name.Clone();
			homeAnnouncementQuery_Re.prof = prof;
			homeAnnouncementQuery_Re.gender = gender;
			return homeAnnouncementQuery_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(uclient_sid);
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(data);
			os.marshal(league_name);
			os.marshal(prof);
			os.marshal(gender);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(data);
			os.unmarshal(league_name);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
