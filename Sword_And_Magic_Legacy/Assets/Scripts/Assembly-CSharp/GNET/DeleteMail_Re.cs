using GNET.Common;

namespace GNET
{
	public class DeleteMail_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public const int PROTOCOL_TYPE = 409;

		public DeleteMail_Re()
			: base(409)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
		}

		public override object Clone()
		{
			DeleteMail_Re deleteMail_Re = new DeleteMail_Re();
			deleteMail_Re.retcode = retcode;
			deleteMail_Re.roleid = roleid;
			deleteMail_Re.uclient_sid = uclient_sid;
			deleteMail_Re.mail_id = mail_id;
			return deleteMail_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
