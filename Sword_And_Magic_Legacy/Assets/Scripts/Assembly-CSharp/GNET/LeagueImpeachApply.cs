using GNET.Common;

namespace GNET
{
	public class LeagueImpeachApply : Protocol
	{
		public long roleid;

		public int option;

		public const int PROTOCOL_TYPE = 1151;

		public LeagueImpeachApply()
			: base(1151)
		{
			roleid = 0L;
			option = 0;
		}

		public override object Clone()
		{
			LeagueImpeachApply leagueImpeachApply = new LeagueImpeachApply();
			leagueImpeachApply.roleid = roleid;
			leagueImpeachApply.option = option;
			return leagueImpeachApply;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(option);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref option);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
