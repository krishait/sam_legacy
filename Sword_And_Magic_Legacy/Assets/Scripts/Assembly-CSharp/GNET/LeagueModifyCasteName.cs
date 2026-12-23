using GNET.Common;

namespace GNET
{
	public class LeagueModifyCasteName : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public byte caste;

		public Octets caste_name;

		public const int PROTOCOL_TYPE = 926;

		public LeagueModifyCasteName()
			: base(926)
		{
			roleid = 0L;
			uclient_sid = 0u;
			caste = 0;
			caste_name = new Octets();
		}

		public override object Clone()
		{
			LeagueModifyCasteName leagueModifyCasteName = new LeagueModifyCasteName();
			leagueModifyCasteName.roleid = roleid;
			leagueModifyCasteName.uclient_sid = uclient_sid;
			leagueModifyCasteName.caste = caste;
			leagueModifyCasteName.caste_name = (Octets)caste_name.Clone();
			return leagueModifyCasteName;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(caste);
			os.marshal(caste_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref caste);
			os.unmarshal(caste_name);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
