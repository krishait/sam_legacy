using GNET.Common;

namespace GNET
{
	public class HomeAccessUpdate_Re : Protocol
	{
		public long uclient_sid;

		public int retcode;

		public sbyte is_couple;

		public sbyte is_friend;

		public sbyte is_league;

		public sbyte is_team;

		public sbyte is_strange;

		public const int PROTOCOL_TYPE = 1540;

		public HomeAccessUpdate_Re()
			: base(1540)
		{
			uclient_sid = 0L;
			retcode = 0;
			is_couple = 0;
			is_friend = 0;
			is_league = 0;
			is_team = 0;
			is_strange = 0;
		}

		public override object Clone()
		{
			HomeAccessUpdate_Re homeAccessUpdate_Re = new HomeAccessUpdate_Re();
			homeAccessUpdate_Re.uclient_sid = uclient_sid;
			homeAccessUpdate_Re.retcode = retcode;
			homeAccessUpdate_Re.is_couple = is_couple;
			homeAccessUpdate_Re.is_friend = is_friend;
			homeAccessUpdate_Re.is_league = is_league;
			homeAccessUpdate_Re.is_team = is_team;
			homeAccessUpdate_Re.is_strange = is_strange;
			return homeAccessUpdate_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(uclient_sid);
			os.marshal(retcode);
			os.marshal(is_couple);
			os.marshal(is_friend);
			os.marshal(is_league);
			os.marshal(is_team);
			os.marshal(is_strange);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref retcode);
			os.unmarshal(ref is_couple);
			os.unmarshal(ref is_friend);
			os.unmarshal(ref is_league);
			os.unmarshal(ref is_team);
			os.unmarshal(ref is_strange);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
