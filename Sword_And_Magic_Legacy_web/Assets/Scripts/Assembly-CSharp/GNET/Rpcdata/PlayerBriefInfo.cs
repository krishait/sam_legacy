using GNET.Common;

namespace GNET.Rpcdata
{
	public class PlayerBriefInfo : MarshalData
	{
		public long roleid;

		public Octets name;

		public byte gender;

		public byte prof;

		public byte branch;

		public byte level;

		public PlayerBriefInfo()
		{
			roleid = 0L;
			name = new Octets();
			gender = 0;
			prof = 0;
			branch = 0;
			level = 0;
		}

		public override object Clone()
		{
			PlayerBriefInfo playerBriefInfo = new PlayerBriefInfo();
			playerBriefInfo.roleid = roleid;
			playerBriefInfo.name = (Octets)name.Clone();
			playerBriefInfo.gender = gender;
			playerBriefInfo.prof = prof;
			playerBriefInfo.branch = branch;
			playerBriefInfo.level = level;
			return playerBriefInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(gender);
			os.marshal(prof);
			os.marshal(branch);
			os.marshal(level);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref gender);
			os.unmarshal(ref prof);
			os.unmarshal(ref branch);
			os.unmarshal(ref level);
			return os;
		}
	}
}
