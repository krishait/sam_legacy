using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class LeagueAddMember : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public LeagueMemberInfo member_info;

		public const int PROTOCOL_TYPE = 955;

		public LeagueAddMember()
			: base(955)
		{
			roleid = 0L;
			uclient_sid = 0u;
			member_info = new LeagueMemberInfo();
		}

		public override object Clone()
		{
			LeagueAddMember leagueAddMember = new LeagueAddMember();
			leagueAddMember.roleid = roleid;
			leagueAddMember.uclient_sid = uclient_sid;
			leagueAddMember.member_info = (LeagueMemberInfo)member_info.Clone();
			return leagueAddMember;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(member_info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(member_info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
