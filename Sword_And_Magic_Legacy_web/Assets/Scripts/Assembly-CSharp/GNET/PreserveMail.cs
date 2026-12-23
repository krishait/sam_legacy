using GNET.Common;

namespace GNET
{
	public class PreserveMail : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public byte preserve;

		public const int PROTOCOL_TYPE = 410;

		public PreserveMail()
			: base(410)
		{
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
			preserve = 0;
		}

		public override object Clone()
		{
			PreserveMail preserveMail = new PreserveMail();
			preserveMail.roleid = roleid;
			preserveMail.uclient_sid = uclient_sid;
			preserveMail.mail_id = mail_id;
			preserveMail.preserve = preserve;
			return preserveMail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			os.marshal(preserve);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref mail_id);
			os.unmarshal(ref preserve);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
