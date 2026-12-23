using GNET.Common;

namespace GNET
{
	public class GetAllMailAttach_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public UShortVector mail_ids;

		public const int PROTOCOL_TYPE = 425;

		public GetAllMailAttach_Re()
			: base(425)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			mail_ids = new UShortVector();
		}

		public override object Clone()
		{
			GetAllMailAttach_Re getAllMailAttach_Re = new GetAllMailAttach_Re();
			getAllMailAttach_Re.retcode = retcode;
			getAllMailAttach_Re.roleid = roleid;
			getAllMailAttach_Re.uclient_sid = uclient_sid;
			getAllMailAttach_Re.mail_ids = (UShortVector)mail_ids.Clone();
			return getAllMailAttach_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_ids);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(mail_ids);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
