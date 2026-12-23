using GNET.Common;

namespace GNET
{
	public class HomeAnnouncementUpdate_Re : Protocol
	{
		public int uclient_sid;

		public sbyte retcode;

		public const int PROTOCOL_TYPE = 1534;

		public HomeAnnouncementUpdate_Re()
			: base(1534)
		{
			uclient_sid = 0;
			retcode = 0;
		}

		public override object Clone()
		{
			HomeAnnouncementUpdate_Re homeAnnouncementUpdate_Re = new HomeAnnouncementUpdate_Re();
			homeAnnouncementUpdate_Re.uclient_sid = uclient_sid;
			homeAnnouncementUpdate_Re.retcode = retcode;
			return homeAnnouncementUpdate_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(uclient_sid);
			os.marshal(retcode);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref retcode);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
