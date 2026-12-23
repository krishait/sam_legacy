using GNET.Common;

namespace GNET.Rpcdata
{
	public class ExtraInfo : MarshalData
	{
		public long roleid;

		public sbyte blonline;

		public byte level;

		public byte prof;

		public Octets name;

		public byte gender;

		public int line_id;

		public int world_tid;

		public ExtraInfo()
		{
			roleid = 0L;
			blonline = 0;
			level = 0;
			prof = 0;
			name = new Octets();
			gender = 0;
			line_id = 0;
			world_tid = 0;
		}

		public override object Clone()
		{
			ExtraInfo extraInfo = new ExtraInfo();
			extraInfo.roleid = roleid;
			extraInfo.blonline = blonline;
			extraInfo.level = level;
			extraInfo.prof = prof;
			extraInfo.name = (Octets)name.Clone();
			extraInfo.gender = gender;
			extraInfo.line_id = line_id;
			extraInfo.world_tid = world_tid;
			return extraInfo;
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
			return os;
		}
	}
}
