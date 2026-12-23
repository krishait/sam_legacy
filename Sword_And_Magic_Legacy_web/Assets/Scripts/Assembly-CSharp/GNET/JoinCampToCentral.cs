using GNET.Common;

namespace GNET
{
	public class JoinCampToCentral : Protocol
	{
		public long roleid;

		public int cluster_id;

		public byte camp_id;

		public int boom;

		public int op;

		public long league_id;

		public const int PROTOCOL_TYPE = 1125;

		public JoinCampToCentral()
			: base(1125)
		{
			roleid = 0L;
			cluster_id = 0;
			camp_id = 0;
			boom = 0;
			op = 0;
			league_id = 0L;
		}

		public override object Clone()
		{
			JoinCampToCentral joinCampToCentral = new JoinCampToCentral();
			joinCampToCentral.roleid = roleid;
			joinCampToCentral.cluster_id = cluster_id;
			joinCampToCentral.camp_id = camp_id;
			joinCampToCentral.boom = boom;
			joinCampToCentral.op = op;
			joinCampToCentral.league_id = league_id;
			return joinCampToCentral;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(cluster_id);
			os.marshal(camp_id);
			os.marshal(boom);
			os.marshal(op);
			os.marshal(league_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref cluster_id);
			os.unmarshal(ref camp_id);
			os.unmarshal(ref boom);
			os.unmarshal(ref op);
			os.unmarshal(ref league_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
