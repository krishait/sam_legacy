using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class TeamMemberInfoNotify : Protocol
	{
		public long team_id;

		public RpcDataVector<TeamMemberInfo> infos;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 622;

		public TeamMemberInfoNotify()
			: base(622)
		{
			team_id = 0L;
			infos = new RpcDataVector<TeamMemberInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamMemberInfoNotify teamMemberInfoNotify = new TeamMemberInfoNotify();
			teamMemberInfoNotify.team_id = team_id;
			teamMemberInfoNotify.infos = (RpcDataVector<TeamMemberInfo>)infos.Clone();
			teamMemberInfoNotify.uclient_sid = uclient_sid;
			return teamMemberInfoNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(team_id);
			os.marshal(infos);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref team_id);
			os.unmarshal(infos);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 10240;
		}
	}
}
