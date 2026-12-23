using GNET.Common;

namespace GNET
{
	public class PreserveMail_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public byte preserve;

		public const int PROTOCOL_TYPE = 411;

		public PreserveMail_Re()
			: base(411)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
			preserve = 0;
		}

		public override object Clone()
		{
			PreserveMail_Re preserveMail_Re = new PreserveMail_Re();
			preserveMail_Re.retcode = retcode;
			preserveMail_Re.roleid = roleid;
			preserveMail_Re.uclient_sid = uclient_sid;
			preserveMail_Re.mail_id = mail_id;
			preserveMail_Re.preserve = preserve;
			return preserveMail_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			os.marshal(preserve);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
