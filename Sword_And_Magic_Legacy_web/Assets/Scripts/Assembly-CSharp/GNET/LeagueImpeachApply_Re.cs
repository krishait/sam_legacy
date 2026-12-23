using GNET.Common;

namespace GNET
{
	public class LeagueImpeachApply_Re : Protocol
	{
		public long roleid;

		public int can_impeach;

		public int impeached;

		public int start_time;

		public uint retcode;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 1152;

		public LeagueImpeachApply_Re()
			: base(1152)
		{
			roleid = 0L;
			can_impeach = 0;
			impeached = 0;
			start_time = 0;
			retcode = 0u;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			LeagueImpeachApply_Re leagueImpeachApply_Re = new LeagueImpeachApply_Re();
			leagueImpeachApply_Re.roleid = roleid;
			leagueImpeachApply_Re.can_impeach = can_impeach;
			leagueImpeachApply_Re.impeached = impeached;
			leagueImpeachApply_Re.start_time = start_time;
			leagueImpeachApply_Re.retcode = retcode;
			leagueImpeachApply_Re.uclient_sid = uclient_sid;
			return leagueImpeachApply_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(can_impeach);
			os.marshal(impeached);
			os.marshal(start_time);
			os.marshal(retcode);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref can_impeach);
			os.unmarshal(ref impeached);
			os.unmarshal(ref start_time);
			os.unmarshal(ref retcode);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
