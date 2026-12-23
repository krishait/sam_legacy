using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetCampRoleRank_Re : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<CampRoleRank> role_ranks;

		public CampMyRank my_rank;

		public const int PROTOCOL_TYPE = 1116;

		public GetCampRoleRank_Re()
			: base(1116)
		{
			roleid = 0L;
			uclient_sid = 0u;
			role_ranks = new RpcDataVector<CampRoleRank>();
			my_rank = new CampMyRank();
		}

		public override object Clone()
		{
			GetCampRoleRank_Re getCampRoleRank_Re = new GetCampRoleRank_Re();
			getCampRoleRank_Re.roleid = roleid;
			getCampRoleRank_Re.uclient_sid = uclient_sid;
			getCampRoleRank_Re.role_ranks = (RpcDataVector<CampRoleRank>)role_ranks.Clone();
			getCampRoleRank_Re.my_rank = (CampMyRank)my_rank.Clone();
			return getCampRoleRank_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(role_ranks);
			os.marshal(my_rank);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(role_ranks);
			os.unmarshal(my_rank);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 20480;
		}
	}
}
