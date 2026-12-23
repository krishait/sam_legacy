using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetMailList_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<MailHeader> mail_list;

		public const int PROTOCOL_TYPE = 403;

		public GetMailList_Re()
			: base(403)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			mail_list = new RpcDataVector<MailHeader>();
		}

		public override object Clone()
		{
			GetMailList_Re getMailList_Re = new GetMailList_Re();
			getMailList_Re.retcode = retcode;
			getMailList_Re.roleid = roleid;
			getMailList_Re.uclient_sid = uclient_sid;
			getMailList_Re.mail_list = (RpcDataVector<MailHeader>)mail_list.Clone();
			return getMailList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_list);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(mail_list);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 163840;
		}
	}
}
