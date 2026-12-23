using GNET.Common;

namespace GNET
{
	public class AnnounceNewMail : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public int unread_count;

		public UShortVector mail_ids;

		public const int PROTOCOL_TYPE = 401;

		public AnnounceNewMail()
			: base(401)
		{
			roleid = 0L;
			uclient_sid = 0u;
			unread_count = 0;
			mail_ids = new UShortVector();
		}

		public override object Clone()
		{
			AnnounceNewMail announceNewMail = new AnnounceNewMail();
			announceNewMail.roleid = roleid;
			announceNewMail.uclient_sid = uclient_sid;
			announceNewMail.unread_count = unread_count;
			announceNewMail.mail_ids = (UShortVector)mail_ids.Clone();
			return announceNewMail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(unread_count);
			os.marshal(mail_ids);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref unread_count);
			os.unmarshal(mail_ids);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
