using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class LeagueModifyRights : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<LeagueRightsInfo> rights;

		public const int PROTOCOL_TYPE = 924;

		public LeagueModifyRights()
			: base(924)
		{
			roleid = 0L;
			uclient_sid = 0u;
			rights = new RpcDataVector<LeagueRightsInfo>();
		}

		public override object Clone()
		{
			LeagueModifyRights leagueModifyRights = new LeagueModifyRights();
			leagueModifyRights.roleid = roleid;
			leagueModifyRights.uclient_sid = uclient_sid;
			leagueModifyRights.rights = (RpcDataVector<LeagueRightsInfo>)rights.Clone();
			return leagueModifyRights;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(rights);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(rights);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
