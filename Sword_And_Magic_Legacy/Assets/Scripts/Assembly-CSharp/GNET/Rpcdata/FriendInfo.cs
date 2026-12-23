using GNET.Common;

namespace GNET.Rpcdata
{
	public class FriendInfo : MarshalData
	{
		public long roleid;

		public sbyte bltwoway;

		public sbyte blonline;

		public byte level;

		public byte prof;

		public Octets name;

		public byte gender;

		public int line_id;

		public int world_tid;

		public Octets accountid;

		public Octets provider_type;

		public int reserved0;

		public int reserved1;

		public int reserved2;

		public int reserved3;

		public int reserved4;

		public FriendInfo()
		{
			roleid = 0L;
			bltwoway = 0;
			blonline = 0;
			level = 0;
			prof = 0;
			name = new Octets();
			gender = 0;
			line_id = 0;
			world_tid = 0;
			accountid = new Octets();
			provider_type = new Octets();
			reserved0 = 0;
			reserved1 = 0;
			reserved2 = 0;
			reserved3 = 0;
			reserved4 = 0;
		}

		public override object Clone()
		{
			FriendInfo friendInfo = new FriendInfo();
			friendInfo.roleid = roleid;
			friendInfo.bltwoway = bltwoway;
			friendInfo.blonline = blonline;
			friendInfo.level = level;
			friendInfo.prof = prof;
			friendInfo.name = (Octets)name.Clone();
			friendInfo.gender = gender;
			friendInfo.line_id = line_id;
			friendInfo.world_tid = world_tid;
			friendInfo.accountid = (Octets)accountid.Clone();
			friendInfo.provider_type = (Octets)provider_type.Clone();
			friendInfo.reserved0 = reserved0;
			friendInfo.reserved1 = reserved1;
			friendInfo.reserved2 = reserved2;
			friendInfo.reserved3 = reserved3;
			friendInfo.reserved4 = reserved4;
			return friendInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(bltwoway);
			os.marshal(blonline);
			os.marshal(level);
			os.marshal(prof);
			os.marshal(name);
			os.marshal(gender);
			os.marshal(line_id);
			os.marshal(world_tid);
			os.marshal(accountid);
			os.marshal(provider_type);
			os.marshal(reserved0);
			os.marshal(reserved1);
			os.marshal(reserved2);
			os.marshal(reserved3);
			os.marshal(reserved4);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref bltwoway);
			os.unmarshal(ref blonline);
			os.unmarshal(ref level);
			os.unmarshal(ref prof);
			os.unmarshal(name);
			os.unmarshal(ref gender);
			os.unmarshal(ref line_id);
			os.unmarshal(ref world_tid);
			os.unmarshal(accountid);
			os.unmarshal(provider_type);
			os.unmarshal(ref reserved0);
			os.unmarshal(ref reserved1);
			os.unmarshal(ref reserved2);
			os.unmarshal(ref reserved3);
			os.unmarshal(ref reserved4);
			return os;
		}
	}
}
