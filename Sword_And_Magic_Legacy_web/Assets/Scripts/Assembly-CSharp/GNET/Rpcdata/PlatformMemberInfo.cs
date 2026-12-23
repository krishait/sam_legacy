using GNET.Common;

namespace GNET.Rpcdata
{
	public class PlatformMemberInfo : MarshalData
	{
		public Octets accountid;

		public long roleid;

		public Octets name;

		public byte level;

		public byte prof;

		public byte gender;

		public int score;

		public uint gate_sid;

		public uint uclient_sid;

		public int cluster_id;

		public sbyte random_register;

		public PlatformMemberInfo()
		{
			accountid = new Octets();
			roleid = 0L;
			name = new Octets();
			level = 0;
			prof = 0;
			gender = 0;
			score = 0;
			gate_sid = 0u;
			uclient_sid = 0u;
			cluster_id = 0;
			random_register = 0;
		}

		public override object Clone()
		{
			PlatformMemberInfo platformMemberInfo = new PlatformMemberInfo();
			platformMemberInfo.accountid = (Octets)accountid.Clone();
			platformMemberInfo.roleid = roleid;
			platformMemberInfo.name = (Octets)name.Clone();
			platformMemberInfo.level = level;
			platformMemberInfo.prof = prof;
			platformMemberInfo.gender = gender;
			platformMemberInfo.score = score;
			platformMemberInfo.gate_sid = gate_sid;
			platformMemberInfo.uclient_sid = uclient_sid;
			platformMemberInfo.cluster_id = cluster_id;
			platformMemberInfo.random_register = random_register;
			return platformMemberInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(gender);
			os.marshal(score);
			os.marshal(gate_sid);
			os.marshal(uclient_sid);
			os.marshal(cluster_id);
			os.marshal(random_register);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref level);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			os.unmarshal(ref score);
			os.unmarshal(ref gate_sid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref cluster_id);
			os.unmarshal(ref random_register);
			return os;
		}
	}
}
