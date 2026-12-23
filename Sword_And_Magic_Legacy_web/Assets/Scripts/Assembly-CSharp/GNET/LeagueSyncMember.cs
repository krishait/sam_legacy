using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class LeagueSyncMember : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public LeagueMemberChangeInfo member_change_info;

		public const int PROTOCOL_TYPE = 956;

		public LeagueSyncMember()
			: base(956)
		{
			roleid = 0L;
			uclient_sid = 0u;
			member_change_info = new LeagueMemberChangeInfo();
		}

		public override object Clone()
		{
			LeagueSyncMember leagueSyncMember = new LeagueSyncMember();
			leagueSyncMember.roleid = roleid;
			leagueSyncMember.uclient_sid = uclient_sid;
			leagueSyncMember.member_change_info = (LeagueMemberChangeInfo)member_change_info.Clone();
			return leagueSyncMember;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(member_change_info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(member_change_info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
