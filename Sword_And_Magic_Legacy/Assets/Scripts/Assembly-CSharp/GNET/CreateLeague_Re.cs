using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class CreateLeague_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public LeagueInfo league_info;

		public const int PROTOCOL_TYPE = 901;

		public CreateLeague_Re()
			: base(901)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			league_info = new LeagueInfo();
		}

		public override object Clone()
		{
			CreateLeague_Re createLeague_Re = new CreateLeague_Re();
			createLeague_Re.retcode = retcode;
			createLeague_Re.roleid = roleid;
			createLeague_Re.uclient_sid = uclient_sid;
			createLeague_Re.league_info = (LeagueInfo)league_info.Clone();
			return createLeague_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(league_info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(league_info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1048576;
		}
	}
}
