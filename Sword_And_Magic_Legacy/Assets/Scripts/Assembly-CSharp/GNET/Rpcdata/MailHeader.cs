using GNET.Common;

namespace GNET.Rpcdata
{
	public class MailHeader : MarshalData
	{
		public ushort id;

		public long sender;

		public byte sender_type;

		public long receiver;

		public Octets title;

		public int send_time;

		public byte attribute;

		public Octets sender_name;

		public MailHeader()
		{
			id = 0;
			sender = 0L;
			sender_type = 0;
			receiver = 0L;
			title = new Octets();
			send_time = 0;
			attribute = 0;
			sender_name = new Octets();
		}

		public override object Clone()
		{
			MailHeader mailHeader = new MailHeader();
			mailHeader.id = id;
			mailHeader.sender = sender;
			mailHeader.sender_type = sender_type;
			mailHeader.receiver = receiver;
			mailHeader.title = (Octets)title.Clone();
			mailHeader.send_time = send_time;
			mailHeader.attribute = attribute;
			mailHeader.sender_name = (Octets)sender_name.Clone();
			return mailHeader;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(id);
			os.marshal(sender);
			os.marshal(sender_type);
			os.marshal(receiver);
			os.marshal(title);
			os.marshal(send_time);
			os.marshal(attribute);
			os.marshal(sender_name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref id);
			os.unmarshal(ref sender);
			os.unmarshal(ref sender_type);
			os.unmarshal(ref receiver);
			os.unmarshal(title);
			os.unmarshal(ref send_time);
			os.unmarshal(ref attribute);
			os.unmarshal(sender_name);
			return os;
		}
	}
}
