using GNET.Common;

namespace GNET
{
	public class PrivateChat : Protocol
	{
		public byte emotion;

		public byte src_vip;

		public Octets src_name;

		public long src_roleid;

		public Octets dst_name;

		public long dst_roleid;

		public Octets msg;

		public Octets data;

		public const int PROTOCOL_TYPE = 111;

		public PrivateChat()
			: base(111)
		{
			emotion = 0;
			src_vip = 0;
			src_name = new Octets();
			src_roleid = 0L;
			dst_name = new Octets();
			dst_roleid = 0L;
			msg = new Octets();
			data = new Octets();
		}

		public override object Clone()
		{
			PrivateChat privateChat = new PrivateChat();
			privateChat.emotion = emotion;
			privateChat.src_vip = src_vip;
			privateChat.src_name = (Octets)src_name.Clone();
			privateChat.src_roleid = src_roleid;
			privateChat.dst_name = (Octets)dst_name.Clone();
			privateChat.dst_roleid = dst_roleid;
			privateChat.msg = (Octets)msg.Clone();
			privateChat.data = (Octets)data.Clone();
			return privateChat;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(emotion);
			os.marshal(src_vip);
			os.marshal(src_name);
			os.marshal(src_roleid);
			os.marshal(dst_name);
			os.marshal(dst_roleid);
			os.marshal(msg);
			os.marshal(data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref emotion);
			os.unmarshal(ref src_vip);
			os.unmarshal(src_name);
			os.unmarshal(ref src_roleid);
			os.unmarshal(dst_name);
			os.unmarshal(ref dst_roleid);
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
