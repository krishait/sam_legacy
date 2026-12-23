using GNET.Common;

namespace GNET
{
	public class GetLeagueActivityCfg_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public uint act_type;

		public int remain_time;

		public const int PROTOCOL_TYPE = 985;

		public GetLeagueActivityCfg_Re()
			: base(985)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
			act_type = 0u;
			remain_time = 0;
		}

		public override object Clone()
		{
			GetLeagueActivityCfg_Re getLeagueActivityCfg_Re = new GetLeagueActivityCfg_Re();
			getLeagueActivityCfg_Re.retcode = retcode;
			getLeagueActivityCfg_Re.roleid = roleid;
			getLeagueActivityCfg_Re.uclient_sid = uclient_sid;
			getLeagueActivityCfg_Re.act_type = act_type;
			getLeagueActivityCfg_Re.remain_time = remain_time;
			return getLeagueActivityCfg_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(act_type);
			os.marshal(remain_time);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref act_type);
			os.unmarshal(ref remain_time);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
