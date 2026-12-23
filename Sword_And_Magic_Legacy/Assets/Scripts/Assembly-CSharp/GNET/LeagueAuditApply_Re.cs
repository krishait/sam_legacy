using GNET.Common;

namespace GNET
{
	public class LeagueAuditApply_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public long apply_player_id;

		public byte bAgree;

		public const int PROTOCOL_TYPE = 915;

		public LeagueAuditApply_Re()
			: base(915)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			apply_player_id = 0L;
			bAgree = 0;
		}

		public override object Clone()
		{
			LeagueAuditApply_Re leagueAuditApply_Re = new LeagueAuditApply_Re();
			leagueAuditApply_Re.retcode = retcode;
			leagueAuditApply_Re.roleid = roleid;
			leagueAuditApply_Re.uclient_sid = uclient_sid;
			leagueAuditApply_Re.apply_player_id = apply_player_id;
			leagueAuditApply_Re.bAgree = bAgree;
			return leagueAuditApply_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(apply_player_id);
			os.marshal(bAgree);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
