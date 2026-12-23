using GNET.Common;

namespace GNET
{
	public class LeagueDemise : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public long target_player_id;

		public const int PROTOCOL_TYPE = 920;

		public LeagueDemise()
			: base(920)
		{
			roleid = 0L;
			uclient_sid = 0u;
			target_player_id = 0L;
		}

		public override object Clone()
		{
			LeagueDemise leagueDemise = new LeagueDemise();
			leagueDemise.roleid = roleid;
			leagueDemise.uclient_sid = uclient_sid;
			leagueDemise.target_player_id = target_player_id;
			return leagueDemise;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(target_player_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref target_player_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
