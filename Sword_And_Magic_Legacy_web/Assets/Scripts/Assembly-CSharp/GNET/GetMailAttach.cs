using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetMailAttach : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public VitalRoleData vdata;

		public const int PROTOCOL_TYPE = 406;

		public GetMailAttach()
			: base(406)
		{
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
			vdata = new VitalRoleData();
		}

		public override object Clone()
		{
			GetMailAttach getMailAttach = new GetMailAttach();
			getMailAttach.roleid = roleid;
			getMailAttach.uclient_sid = uclient_sid;
			getMailAttach.mail_id = mail_id;
			getMailAttach.vdata = (VitalRoleData)vdata.Clone();
			return getMailAttach;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			os.marshal(vdata);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref mail_id);
			os.unmarshal(vdata);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
