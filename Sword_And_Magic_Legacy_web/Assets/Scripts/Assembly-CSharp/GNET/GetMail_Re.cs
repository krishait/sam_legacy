using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetMail_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public Mail mail;

		public const int PROTOCOL_TYPE = 405;

		public GetMail_Re()
			: base(405)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			mail = new Mail();
		}

		public override object Clone()
		{
			GetMail_Re getMail_Re = new GetMail_Re();
			getMail_Re.retcode = retcode;
			getMail_Re.roleid = roleid;
			getMail_Re.uclient_sid = uclient_sid;
			getMail_Re.mail = (Mail)mail.Clone();
			return getMail_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(mail);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
