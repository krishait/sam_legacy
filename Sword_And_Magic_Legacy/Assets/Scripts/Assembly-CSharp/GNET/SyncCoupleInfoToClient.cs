using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class SyncCoupleInfoToClient : Protocol
	{
		public long roleid;

		public CoupleMember member;

		public uint uclient_sid;

		public int handle;

		public const int PROTOCOL_TYPE = 882;

		public SyncCoupleInfoToClient()
			: base(882)
		{
			roleid = 0L;
			member = new CoupleMember();
			uclient_sid = 0u;
			handle = 0;
		}

		public override object Clone()
		{
			SyncCoupleInfoToClient syncCoupleInfoToClient = new SyncCoupleInfoToClient();
			syncCoupleInfoToClient.roleid = roleid;
			syncCoupleInfoToClient.member = (CoupleMember)member.Clone();
			syncCoupleInfoToClient.uclient_sid = uclient_sid;
			syncCoupleInfoToClient.handle = handle;
			return syncCoupleInfoToClient;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(member);
			os.marshal(uclient_sid);
			os.marshal(handle);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(member);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref handle);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
