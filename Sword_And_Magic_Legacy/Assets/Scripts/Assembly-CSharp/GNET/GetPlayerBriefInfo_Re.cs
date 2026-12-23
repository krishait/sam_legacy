using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetPlayerBriefInfo_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<PlayerBriefInfo> playerlist;

		public int reason;

		public const int PROTOCOL_TYPE = 134;

		public GetPlayerBriefInfo_Re()
			: base(134)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			playerlist = new RpcDataVector<PlayerBriefInfo>();
			reason = 0;
		}

		public override object Clone()
		{
			GetPlayerBriefInfo_Re getPlayerBriefInfo_Re = new GetPlayerBriefInfo_Re();
			getPlayerBriefInfo_Re.retcode = retcode;
			getPlayerBriefInfo_Re.roleid = roleid;
			getPlayerBriefInfo_Re.uclient_sid = uclient_sid;
			getPlayerBriefInfo_Re.playerlist = (RpcDataVector<PlayerBriefInfo>)playerlist.Clone();
			getPlayerBriefInfo_Re.reason = reason;
			return getPlayerBriefInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(playerlist);
			os.marshal(reason);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(playerlist);
			os.unmarshal(ref reason);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 204800;
		}
	}
}
