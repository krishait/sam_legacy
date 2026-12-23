using GNET.Common;

namespace GNET.Rpcdata
{
	public class RedPacketDetail : MarshalData
	{
		public uint id;

		public RedPacketSenderInfo sender;

		public int total_num;

		public int received_num;

		public RedPacketReceiverInfo luckiest_receiver;

		public RpcDataVector<RedPacketReceiverInfo> receiver_list;

		public RedPacketDetail()
		{
			id = 0u;
			sender = new RedPacketSenderInfo();
			total_num = 0;
			received_num = 0;
			luckiest_receiver = new RedPacketReceiverInfo();
			receiver_list = new RpcDataVector<RedPacketReceiverInfo>();
		}

		public override object Clone()
		{
			RedPacketDetail redPacketDetail = new RedPacketDetail();
			redPacketDetail.id = id;
			redPacketDetail.sender = (RedPacketSenderInfo)sender.Clone();
			redPacketDetail.total_num = total_num;
			redPacketDetail.received_num = received_num;
			redPacketDetail.luckiest_receiver = (RedPacketReceiverInfo)luckiest_receiver.Clone();
			redPacketDetail.receiver_list = (RpcDataVector<RedPacketReceiverInfo>)receiver_list.Clone();
			return redPacketDetail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(id);
			os.marshal(sender);
			os.marshal(total_num);
			os.marshal(received_num);
			os.marshal(luckiest_receiver);
			os.marshal(receiver_list);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref id);
			os.unmarshal(sender);
			os.unmarshal(ref total_num);
			os.unmarshal(ref received_num);
			os.unmarshal(luckiest_receiver);
			os.unmarshal(receiver_list);
			return os;
		}
	}
}
