using GNET.Common;

namespace GNET
{
	public class PlayerEnterCamp : Protocol
	{
		public long roleid;

		public byte camp;

		public uint fight_value;

		public int cluster_id;

		public Octets accountid;

		public byte level;

		public const int PROTOCOL_TYPE = 1129;

		public PlayerEnterCamp()
			: base(1129)
		{
			roleid = 0L;
			camp = 0;
			fight_value = 0u;
			cluster_id = 0;
			accountid = new Octets();
			level = 0;
		}

		public override object Clone()
		{
			PlayerEnterCamp playerEnterCamp = new PlayerEnterCamp();
			playerEnterCamp.roleid = roleid;
			playerEnterCamp.camp = camp;
			playerEnterCamp.fight_value = fight_value;
			playerEnterCamp.cluster_id = cluster_id;
			playerEnterCamp.accountid = (Octets)accountid.Clone();
			playerEnterCamp.level = level;
			return playerEnterCamp;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(camp);
			os.marshal(fight_value);
			os.marshal(cluster_id);
			os.marshal(accountid);
			os.marshal(level);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref camp);
			os.unmarshal(ref fight_value);
			os.unmarshal(ref cluster_id);
			os.unmarshal(accountid);
			os.unmarshal(ref level);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
