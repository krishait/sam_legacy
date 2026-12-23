using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class AnnounceForbidInfo : Protocol
	{
		public Octets account_id;

		public uint uclient_sid;

		public RoleForbid forbid;

		public sbyte disconnect;

		public const int PROTOCOL_TYPE = 152;

		public AnnounceForbidInfo()
			: base(152)
		{
			account_id = new Octets();
			uclient_sid = 0u;
			forbid = new RoleForbid();
			disconnect = 0;
		}

		public override object Clone()
		{
			AnnounceForbidInfo announceForbidInfo = new AnnounceForbidInfo();
			announceForbidInfo.account_id = (Octets)account_id.Clone();
			announceForbidInfo.uclient_sid = uclient_sid;
			announceForbidInfo.forbid = (RoleForbid)forbid.Clone();
			announceForbidInfo.disconnect = disconnect;
			return announceForbidInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(account_id);
			os.marshal(uclient_sid);
			os.marshal(forbid);
			os.marshal(disconnect);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(account_id);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(forbid);
			os.unmarshal(ref disconnect);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
