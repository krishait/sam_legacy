using GNET.Common;

namespace GNET
{
	public class GetMail : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public const int PROTOCOL_TYPE = 404;

		public GetMail()
			: base(404)
		{
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
		}

		public override object Clone()
		{
			GetMail getMail = new GetMail();
			getMail.roleid = roleid;
			getMail.uclient_sid = uclient_sid;
			getMail.mail_id = mail_id;
			return getMail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref mail_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
