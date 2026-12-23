using GNET.Common;

namespace GNET.Rpcdata
{
	public class TempFriendInfo : MarshalData
	{
		public long roleid;

		public sbyte blonline;

		public byte level;

		public byte prof;

		public Octets name;

		public byte gender;

		public int line_id;

		public int world_tid;

		public int time;

		public TempFriendInfo()
		{
			roleid = 0L;
			blonline = 0;
			level = 0;
			prof = 0;
			name = new Octets();
			gender = 0;
			line_id = 0;
			world_tid = 0;
			time = 0;
		}

		public override object Clone()
		{
			TempFriendInfo tempFriendInfo = new TempFriendInfo();
			tempFriendInfo.roleid = roleid;
			tempFriendInfo.blonline = blonline;
			tempFriendInfo.level = level;
			tempFriendInfo.prof = prof;
			tempFriendInfo.name = (Octets)name.Clone();
			tempFriendInfo.gender = gender;
			tempFriendInfo.line_id = line_id;
			tempFriendInfo.world_tid = world_tid;
			tempFriendInfo.time = time;
			return tempFriendInfo;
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
			os.marshal(time);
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
			os.unmarshal(ref time);
			return os;
		}
	}
}
