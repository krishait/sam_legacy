using GNET.Common;

namespace GNET
{
	public class HomeSetVisitorMessage : Protocol
	{
		public long owner_id;

		public long visitor_id;

		public Octets content;

		public int trigger_type;

		public const int PROTOCOL_TYPE = 1561;

		public HomeSetVisitorMessage()
			: base(1561)
		{
			owner_id = 0L;
			visitor_id = 0L;
			content = new Octets();
			trigger_type = 0;
		}

		public override object Clone()
		{
			HomeSetVisitorMessage homeSetVisitorMessage = new HomeSetVisitorMessage();
			homeSetVisitorMessage.owner_id = owner_id;
			homeSetVisitorMessage.visitor_id = visitor_id;
			homeSetVisitorMessage.content = (Octets)content.Clone();
			homeSetVisitorMessage.trigger_type = trigger_type;
			return homeSetVisitorMessage;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(owner_id);
			os.marshal(visitor_id);
			os.marshal(content);
			os.marshal(trigger_type);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref owner_id);
			os.unmarshal(ref visitor_id);
			os.unmarshal(content);
			os.unmarshal(ref trigger_type);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
