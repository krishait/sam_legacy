using GNET.Common;

namespace GNET.Rpcdata
{
	public class RedPacketReceiverInfo : MarshalData
	{
		public long roleid;

		public Octets name;

		public int amount;

		public RedPacketReceiverInfo()
		{
			roleid = 0L;
			name = new Octets();
			amount = 0;
		}

		public override object Clone()
		{
			RedPacketReceiverInfo redPacketReceiverInfo = new RedPacketReceiverInfo();
			redPacketReceiverInfo.roleid = roleid;
			redPacketReceiverInfo.name = (Octets)name.Clone();
			redPacketReceiverInfo.amount = amount;
			return redPacketReceiverInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(amount);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref amount);
			return os;
		}
	}
}
