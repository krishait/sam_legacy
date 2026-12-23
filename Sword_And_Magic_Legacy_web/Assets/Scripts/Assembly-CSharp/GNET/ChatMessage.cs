using GNET.Common;

namespace GNET
{
	public class ChatMessage : Protocol
	{
		public byte channel;

		public byte emotion;

		public byte src_vip;

		public long src_roleid;

		public Octets msg;

		public Octets data;

		public const int PROTOCOL_TYPE = 113;

		public ChatMessage()
			: base(113)
		{
			channel = 0;
			emotion = 0;
			src_vip = 0;
			src_roleid = 0L;
			msg = new Octets();
			data = new Octets();
		}

		public override object Clone()
		{
			ChatMessage chatMessage = new ChatMessage();
			chatMessage.channel = channel;
			chatMessage.emotion = emotion;
			chatMessage.src_vip = src_vip;
			chatMessage.src_roleid = src_roleid;
			chatMessage.msg = (Octets)msg.Clone();
			chatMessage.data = (Octets)data.Clone();
			return chatMessage;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(channel);
			os.marshal(emotion);
			os.marshal(src_vip);
			os.marshal(src_roleid);
			os.marshal(msg);
			os.marshal(data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref channel);
			os.unmarshal(ref emotion);
			os.unmarshal(ref src_vip);
			os.unmarshal(ref src_roleid);
			os.unmarshal(msg);
			os.unmarshal(data);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
