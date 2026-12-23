using GNET.Common;

namespace GNET
{
	public class CreateLeague : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public byte cost_type;

		public Octets league_name;

		public const int PROTOCOL_TYPE = 900;

		public CreateLeague()
			: base(900)
		{
			roleid = 0L;
			uclient_sid = 0u;
			cost_type = 0;
			league_name = new Octets();
		}

		public override object Clone()
		{
			CreateLeague createLeague = new CreateLeague();
			createLeague.roleid = roleid;
			createLeague.uclient_sid = uclient_sid;
			createLeague.cost_type = cost_type;
			createLeague.league_name = (Octets)league_name.Clone();
			return createLeague;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(cost_type);
			os.marshal(league_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref cost_type);
			os.unmarshal(league_name);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
