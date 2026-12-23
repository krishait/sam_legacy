using GNET.Common;

namespace GNET
{
	public class WorldChat : Protocol
	{
		public byte channel;

		public byte emotion;

		public byte src_vip;

		public long roleid;

		public Octets name;

		public Octets msg;

		public Octets data;

		public const int PROTOCOL_TYPE = 112;

		public WorldChat()
			: base(112)
		{
			channel = 0;
			emotion = 0;
			src_vip = 0;
			roleid = 0L;
			name = new Octets();
			msg = new Octets();
			data = new Octets();
		}

		public override object Clone()
		{
			WorldChat worldChat = new WorldChat();
			worldChat.channel = channel;
			worldChat.emotion = emotion;
			worldChat.src_vip = src_vip;
			worldChat.roleid = roleid;
			worldChat.name = (Octets)name.Clone();
			worldChat.msg = (Octets)msg.Clone();
			worldChat.data = (Octets)data.Clone();
			return worldChat;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(channel);
			os.marshal(emotion);
			os.marshal(src_vip);
			os.marshal(roleid);
			os.marshal(name);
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
			os.unmarshal(name);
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
