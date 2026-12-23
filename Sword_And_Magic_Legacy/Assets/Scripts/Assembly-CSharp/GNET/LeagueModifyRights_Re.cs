using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class LeagueModifyRights_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<LeagueRightsInfo> rights;

		public const int PROTOCOL_TYPE = 925;

		public LeagueModifyRights_Re()
			: base(925)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			rights = new RpcDataVector<LeagueRightsInfo>();
		}

		public override object Clone()
		{
			LeagueModifyRights_Re leagueModifyRights_Re = new LeagueModifyRights_Re();
			leagueModifyRights_Re.retcode = retcode;
			leagueModifyRights_Re.roleid = roleid;
			leagueModifyRights_Re.uclient_sid = uclient_sid;
			leagueModifyRights_Re.rights = (RpcDataVector<LeagueRightsInfo>)rights.Clone();
			return leagueModifyRights_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(rights);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
