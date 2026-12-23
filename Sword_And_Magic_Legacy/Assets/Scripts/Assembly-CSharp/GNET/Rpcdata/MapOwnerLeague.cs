using GNET.Common;

namespace GNET.Rpcdata
{
	public class MapOwnerLeague : MarshalData
	{
		public uint map_tid;

		public long league_id;

		public Octets league_name;

		public MapOwnerLeague()
		{
			map_tid = 0u;
			league_id = 0L;
			league_name = new Octets();
		}

		public override object Clone()
		{
			MapOwnerLeague mapOwnerLeague = new MapOwnerLeague();
			mapOwnerLeague.map_tid = map_tid;
			mapOwnerLeague.league_id = league_id;
			mapOwnerLeague.league_name = (Octets)league_name.Clone();
			return mapOwnerLeague;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(map_tid);
			os.marshal(league_id);
			os.marshal(league_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref map_tid);
			os.unmarshal(ref league_id);
			os.unmarshal(league_name);
			return os;
		}
	}
}
