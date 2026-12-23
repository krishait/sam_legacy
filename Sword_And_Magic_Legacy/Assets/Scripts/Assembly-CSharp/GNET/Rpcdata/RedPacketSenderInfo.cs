using GNET.Common;

namespace GNET.Rpcdata
{
	public class RedPacketSenderInfo : MarshalData
	{
		public long roleid;

		public Octets name;

		public byte prof;

		public byte gender;

		public long leagueid;

		public RedPacketSenderInfo()
		{
			roleid = 0L;
			name = new Octets();
			prof = 0;
			gender = 0;
			leagueid = 0L;
		}

		public override object Clone()
		{
			RedPacketSenderInfo redPacketSenderInfo = new RedPacketSenderInfo();
			redPacketSenderInfo.roleid = roleid;
			redPacketSenderInfo.name = (Octets)name.Clone();
			redPacketSenderInfo.prof = prof;
			redPacketSenderInfo.gender = gender;
			redPacketSenderInfo.leagueid = leagueid;
			return redPacketSenderInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(prof);
			os.marshal(gender);
			os.marshal(leagueid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			os.unmarshal(ref leagueid);
			return os;
		}
	}
}
