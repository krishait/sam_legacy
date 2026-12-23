using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class TeamJoinMember : Protocol
	{
		public long team_id;

		public TeamMember member;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 610;

		public TeamJoinMember()
			: base(610)
		{
			team_id = 0L;
			member = new TeamMember();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamJoinMember teamJoinMember = new TeamJoinMember();
			teamJoinMember.team_id = team_id;
			teamJoinMember.member = (TeamMember)member.Clone();
			teamJoinMember.uclient_sid = uclient_sid;
			return teamJoinMember;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(member);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(member);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
