using GNET.Common;

namespace GNET
{
	public class FriendStatus : Protocol
	{
		public int status;

		public uint uclient_sid;

		public long roleid;

		public Octets name;

		public byte level;

		public byte prof;

		public byte gender;

		public const int PROTOCOL_TYPE = 813;

		public FriendStatus()
			: base(813)
		{
			status = 0;
			uclient_sid = 0u;
			roleid = 0L;
			name = new Octets();
			level = 0;
			prof = 0;
			gender = 0;
		}

		public override object Clone()
		{
			FriendStatus friendStatus = new FriendStatus();
			friendStatus.status = status;
			friendStatus.uclient_sid = uclient_sid;
			friendStatus.roleid = roleid;
			friendStatus.name = (Octets)name.Clone();
			friendStatus.level = level;
			friendStatus.prof = prof;
			friendStatus.gender = gender;
			return friendStatus;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(status);
			os.marshal(uclient_sid);
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(gender);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref status);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref level);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
