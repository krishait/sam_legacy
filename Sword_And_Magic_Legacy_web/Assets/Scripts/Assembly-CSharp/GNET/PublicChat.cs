using GNET.Common;

namespace GNET
{
	public class PublicChat : Protocol
	{
		public byte channel;

		public byte emotion;

		public byte src_vip;

		public long roleid;

		public uint uclient_sid;

		public Octets msg;

		public Octets data;

		public const int PROTOCOL_TYPE = 114;

		public PublicChat()
			: base(114)
		{
			channel = 0;
			emotion = 0;
			src_vip = 0;
			roleid = 0L;
			uclient_sid = 0u;
			msg = new Octets();
			data = new Octets();
		}

		public override object Clone()
		{
			PublicChat publicChat = new PublicChat();
			publicChat.channel = channel;
			publicChat.emotion = emotion;
			publicChat.src_vip = src_vip;
			publicChat.roleid = roleid;
			publicChat.uclient_sid = uclient_sid;
			publicChat.msg = (Octets)msg.Clone();
			publicChat.data = (Octets)data.Clone();
			return publicChat;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(channel);
			os.marshal(emotion);
			os.marshal(src_vip);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(msg);
			os.marshal(data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref channel);
			os.unmarshal(ref emotion);
			os.unmarshal(ref src_vip);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(msg);
			os.unmarshal(data);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
