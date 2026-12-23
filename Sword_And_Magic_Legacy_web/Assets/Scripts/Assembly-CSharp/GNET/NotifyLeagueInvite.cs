using GNET.Common;

namespace GNET
{
	public class NotifyLeagueInvite : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long inviter_id;

		public Octets inviter_name;

		public byte inviter_level;

		public byte inviter_prof;

		public byte inviter_gender;

		public long league_id;

		public Octets league_name;

		public const int PROTOCOL_TYPE = 954;

		public NotifyLeagueInvite()
			: base(954)
		{
			roleid = 0L;
			uclient_sid = 0u;
			inviter_id = 0L;
			inviter_name = new Octets();
			inviter_level = 0;
			inviter_prof = 0;
			inviter_gender = 0;
			league_id = 0L;
			league_name = new Octets();
		}

		public override object Clone()
		{
			NotifyLeagueInvite notifyLeagueInvite = new NotifyLeagueInvite();
			notifyLeagueInvite.roleid = roleid;
			notifyLeagueInvite.uclient_sid = uclient_sid;
			notifyLeagueInvite.inviter_id = inviter_id;
			notifyLeagueInvite.inviter_name = (Octets)inviter_name.Clone();
			notifyLeagueInvite.inviter_level = inviter_level;
			notifyLeagueInvite.inviter_prof = inviter_prof;
			notifyLeagueInvite.inviter_gender = inviter_gender;
			notifyLeagueInvite.league_id = league_id;
			notifyLeagueInvite.league_name = (Octets)league_name.Clone();
			return notifyLeagueInvite;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(inviter_id);
			os.marshal(inviter_name);
			os.marshal(inviter_level);
			os.marshal(inviter_prof);
			os.marshal(inviter_gender);
			os.marshal(league_id);
			os.marshal(league_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref inviter_id);
			os.unmarshal(inviter_name);
			os.unmarshal(ref inviter_level);
			os.unmarshal(ref inviter_prof);
			os.unmarshal(ref inviter_gender);
			os.unmarshal(ref league_id);
			os.unmarshal(league_name);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
