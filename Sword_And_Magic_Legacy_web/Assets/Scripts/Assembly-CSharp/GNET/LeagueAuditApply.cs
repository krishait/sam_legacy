using GNET.Common;

namespace GNET
{
	public class LeagueAuditApply : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long apply_player_id;

		public byte bAgree;

		public const int PROTOCOL_TYPE = 914;

		public LeagueAuditApply()
			: base(914)
		{
			roleid = 0L;
			uclient_sid = 0u;
			apply_player_id = 0L;
			bAgree = 0;
		}

		public override object Clone()
		{
			LeagueAuditApply leagueAuditApply = new LeagueAuditApply();
			leagueAuditApply.roleid = roleid;
			leagueAuditApply.uclient_sid = uclient_sid;
			leagueAuditApply.apply_player_id = apply_player_id;
			leagueAuditApply.bAgree = bAgree;
			return leagueAuditApply;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(apply_player_id);
			os.marshal(bAgree);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref apply_player_id);
			os.unmarshal(ref bAgree);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
