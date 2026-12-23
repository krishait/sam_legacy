using GNET.Common;

namespace GNET.Rpcdata
{
	public class EnemyInfo : MarshalData
	{
		public long roleid;

		public sbyte blonline;

		public byte level;

		public byte prof;

		public Octets name;

		public byte gender;

		public int line_id;

		public int world_tid;

		public int pktime;

		public EnemyInfo()
		{
			roleid = 0L;
			blonline = 0;
			level = 0;
			prof = 0;
			name = new Octets();
			gender = 0;
			line_id = 0;
			world_tid = 0;
			pktime = 0;
		}

		public override object Clone()
		{
			EnemyInfo enemyInfo = new EnemyInfo();
			enemyInfo.roleid = roleid;
			enemyInfo.blonline = blonline;
			enemyInfo.level = level;
			enemyInfo.prof = prof;
			enemyInfo.name = (Octets)name.Clone();
			enemyInfo.gender = gender;
			enemyInfo.line_id = line_id;
			enemyInfo.world_tid = world_tid;
			enemyInfo.pktime = pktime;
			return enemyInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(blonline);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(name);
			os.marshal(gender);
			os.marshal(line_id);
			os.marshal(world_tid);
			os.marshal(pktime);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref blonline);
			os.unmarshal(ref level);
			os.unmarshal(ref prof);
			os.unmarshal(name);
			os.unmarshal(ref gender);
			os.unmarshal(ref line_id);
			os.unmarshal(ref world_tid);
			os.unmarshal(ref pktime);
			return os;
		}
	}
}
