using GNET.Common;

namespace GNET
{
	public class ModifyLeagueAnnounce : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public Octets league_announce;

		public const int PROTOCOL_TYPE = 960;

		public ModifyLeagueAnnounce()
			: base(960)
		{
			roleid = 0L;
			uclient_sid = 0u;
			league_announce = new Octets();
		}

		public override object Clone()
		{
			ModifyLeagueAnnounce modifyLeagueAnnounce = new ModifyLeagueAnnounce();
			modifyLeagueAnnounce.roleid = roleid;
			modifyLeagueAnnounce.uclient_sid = uclient_sid;
			modifyLeagueAnnounce.league_announce = (Octets)league_announce.Clone();
			return modifyLeagueAnnounce;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(league_announce);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(league_announce);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
