using GNET.Common;

namespace GNET
{
	public class LeagueDemise_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public long target_player_id;

		public const int PROTOCOL_TYPE = 921;

		public LeagueDemise_Re()
			: base(921)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			target_player_id = 0L;
		}

		public override object Clone()
		{
			LeagueDemise_Re leagueDemise_Re = new LeagueDemise_Re();
			leagueDemise_Re.retcode = retcode;
			leagueDemise_Re.roleid = roleid;
			leagueDemise_Re.uclient_sid = uclient_sid;
			leagueDemise_Re.target_player_id = target_player_id;
			return leagueDemise_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(target_player_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
