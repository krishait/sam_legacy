using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class TeamListNotify : Protocol
	{
		public long team_id;

		public long leader_id;

		public byte team_type;

		public RpcDataVector<TeamMember> members;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 609;

		public TeamListNotify()
			: base(609)
		{
			team_id = 0L;
			leader_id = 0L;
			team_type = 0;
			members = new RpcDataVector<TeamMember>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamListNotify teamListNotify = new TeamListNotify();
			teamListNotify.team_id = team_id;
			teamListNotify.leader_id = leader_id;
			teamListNotify.team_type = team_type;
			teamListNotify.members = (RpcDataVector<TeamMember>)members.Clone();
			teamListNotify.uclient_sid = uclient_sid;
			return teamListNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(leader_id);
			os.marshal(team_type);
			os.marshal(members);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(ref leader_id);
			os.unmarshal(ref team_type);
			os.unmarshal(members);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
