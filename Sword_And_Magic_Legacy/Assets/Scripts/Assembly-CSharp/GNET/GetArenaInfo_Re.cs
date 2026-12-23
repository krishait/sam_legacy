using GNET.Common;

namespace GNET
{
	public class GetArenaInfo_Re : Protocol
	{
		public long roleid;

		public int arena_rank;

		public int arena_status;

		public int arena_day_win;

		public int arena_day_total;

		public int arena_week_win;

		public int arena_week_total;

		public int arena_best_day_win;

		public int arena_best_day_total;

		public int arena_best_week_win;

		public int arena_best_week_total;

		public int arena_reset_times;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 665;

		public GetArenaInfo_Re()
			: base(665)
		{
			roleid = 0L;
			arena_rank = 0;
			arena_status = 0;
			arena_day_win = 0;
			arena_day_total = 0;
			arena_week_win = 0;
			arena_week_total = 0;
			arena_best_day_win = 0;
			arena_best_day_total = 0;
			arena_best_week_win = 0;
			arena_best_week_total = 0;
			arena_reset_times = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetArenaInfo_Re getArenaInfo_Re = new GetArenaInfo_Re();
			getArenaInfo_Re.roleid = roleid;
			getArenaInfo_Re.arena_rank = arena_rank;
			getArenaInfo_Re.arena_status = arena_status;
			getArenaInfo_Re.arena_day_win = arena_day_win;
			getArenaInfo_Re.arena_day_total = arena_day_total;
			getArenaInfo_Re.arena_week_win = arena_week_win;
			getArenaInfo_Re.arena_week_total = arena_week_total;
			getArenaInfo_Re.arena_best_day_win = arena_best_day_win;
			getArenaInfo_Re.arena_best_day_total = arena_best_day_total;
			getArenaInfo_Re.arena_best_week_win = arena_best_week_win;
			getArenaInfo_Re.arena_best_week_total = arena_best_week_total;
			getArenaInfo_Re.arena_reset_times = arena_reset_times;
			getArenaInfo_Re.uclient_sid = uclient_sid;
			return getArenaInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(arena_rank);
			os.marshal(arena_status);
			os.marshal(arena_day_win);
			os.marshal(arena_day_total);
			os.marshal(arena_week_win);
			os.marshal(arena_week_total);
			os.marshal(arena_best_day_win);
			os.marshal(arena_best_day_total);
			os.marshal(arena_best_week_win);
			os.marshal(arena_best_week_total);
			os.marshal(arena_reset_times);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref arena_rank);
			os.unmarshal(ref arena_status);
			os.unmarshal(ref arena_day_win);
			os.unmarshal(ref arena_day_total);
			os.unmarshal(ref arena_week_win);
			os.unmarshal(ref arena_week_total);
			os.unmarshal(ref arena_best_day_win);
			os.unmarshal(ref arena_best_day_total);
			os.unmarshal(ref arena_best_week_win);
			os.unmarshal(ref arena_best_week_total);
			os.unmarshal(ref arena_reset_times);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
