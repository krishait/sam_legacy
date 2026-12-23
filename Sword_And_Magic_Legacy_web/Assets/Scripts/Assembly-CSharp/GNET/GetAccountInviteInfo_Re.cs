using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetAccountInviteInfo_Re : Protocol
	{
		public long roleid;

		public RpcDataVector<HestiaAccountInviteInfo> invites;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1707;

		public GetAccountInviteInfo_Re()
			: base(1707)
		{
			roleid = 0L;
			invites = new RpcDataVector<HestiaAccountInviteInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetAccountInviteInfo_Re getAccountInviteInfo_Re = new GetAccountInviteInfo_Re();
			getAccountInviteInfo_Re.roleid = roleid;
			getAccountInviteInfo_Re.invites = (RpcDataVector<HestiaAccountInviteInfo>)invites.Clone();
			getAccountInviteInfo_Re.uclient_sid = uclient_sid;
			return getAccountInviteInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(invites);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(invites);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 20480;
		}
	}
}
