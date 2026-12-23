using GNET.Common;

namespace GNET.Rpcdata
{
	public class RedPacketBrief : MarshalData
	{
		public uint id;

		public long sender_id;

		public Octets sender_name;

		public int total_amount;

		public RedPacketBrief()
		{
			id = 0u;
			sender_id = 0L;
			sender_name = new Octets();
			total_amount = 0;
		}

		public override object Clone()
		{
			RedPacketBrief redPacketBrief = new RedPacketBrief();
			redPacketBrief.id = id;
			redPacketBrief.sender_id = sender_id;
			redPacketBrief.sender_name = (Octets)sender_name.Clone();
			redPacketBrief.total_amount = total_amount;
			return redPacketBrief;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(id);
			os.marshal(sender_id);
			os.marshal(sender_name);
			os.marshal(total_amount);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref id);
			os.unmarshal(ref sender_id);
			os.unmarshal(sender_name);
			os.unmarshal(ref total_amount);
			return os;
		}
	}
}
