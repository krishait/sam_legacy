using GNET.Common;

namespace GNET
{
	public class GetLeagueActivityCfg : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint act_type;

		public const int PROTOCOL_TYPE = 984;

		public GetLeagueActivityCfg()
			: base(984)
		{
			roleid = 0L;
			uclient_sid = 0u;
			act_type = 0u;
		}

		public override object Clone()
		{
			GetLeagueActivityCfg getLeagueActivityCfg = new GetLeagueActivityCfg();
			getLeagueActivityCfg.roleid = roleid;
			getLeagueActivityCfg.uclient_sid = uclient_sid;
			getLeagueActivityCfg.act_type = act_type;
			return getLeagueActivityCfg;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(act_type);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref act_type);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
