using GNET.Common;

namespace GNET.Rpcdata
{
	public class RoleClusterInfo : MarshalData
	{
		public long roleid;

		public Octets name;

		public byte level;

		public byte prof;

		public byte gender;

		public int cluster_id;

		public RoleClusterInfo()
		{
			roleid = 0L;
			name = new Octets();
			level = 0;
			prof = 0;
			gender = 0;
			cluster_id = 0;
		}

		public override object Clone()
		{
			RoleClusterInfo roleClusterInfo = new RoleClusterInfo();
			roleClusterInfo.roleid = roleid;
			roleClusterInfo.name = (Octets)name.Clone();
			roleClusterInfo.level = level;
			roleClusterInfo.prof = prof;
			roleClusterInfo.gender = gender;
			roleClusterInfo.cluster_id = cluster_id;
			return roleClusterInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(gender);
			os.marshal(cluster_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref level);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			os.unmarshal(ref cluster_id);
			return os;
		}
	}
}
