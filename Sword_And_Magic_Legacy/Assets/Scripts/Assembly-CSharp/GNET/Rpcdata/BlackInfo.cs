using GNET.Common;

namespace GNET.Rpcdata
{
	public class BlackInfo : MarshalData
	{
		public long roleid;

		public sbyte blonline;

		public byte level;

		public byte prof;

		public Octets name;

		public byte gender;

		public BlackInfo()
		{
			roleid = 0L;
			blonline = 0;
			level = 0;
			prof = 0;
			name = new Octets();
			gender = 0;
		}

		public override object Clone()
		{
			BlackInfo blackInfo = new BlackInfo();
			blackInfo.roleid = roleid;
			blackInfo.blonline = blonline;
			blackInfo.level = level;
			blackInfo.prof = prof;
			blackInfo.name = (Octets)name.Clone();
			blackInfo.gender = gender;
			return blackInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(blonline);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(name);
			os.marshal(gender);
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
			return os;
		}
	}
}
