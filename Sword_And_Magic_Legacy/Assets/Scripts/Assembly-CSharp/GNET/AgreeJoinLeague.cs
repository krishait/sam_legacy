using GNET.Common;

namespace GNET
{
	public class AgreeJoinLeague : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long league_id;

		public long inviter_id;

		public byte agree;

		public const int PROTOCOL_TYPE = 943;

		public AgreeJoinLeague()
			: base(943)
		{
			roleid = 0L;
			uclient_sid = 0u;
			league_id = 0L;
			inviter_id = 0L;
			agree = 0;
		}

		public override object Clone()
		{
			AgreeJoinLeague agreeJoinLeague = new AgreeJoinLeague();
			agreeJoinLeague.roleid = roleid;
			agreeJoinLeague.uclient_sid = uclient_sid;
			agreeJoinLeague.league_id = league_id;
			agreeJoinLeague.inviter_id = inviter_id;
			agreeJoinLeague.agree = agree;
			return agreeJoinLeague;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(league_id);
			os.marshal(inviter_id);
			os.marshal(agree);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref league_id);
			os.unmarshal(ref inviter_id);
			os.unmarshal(ref agree);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
