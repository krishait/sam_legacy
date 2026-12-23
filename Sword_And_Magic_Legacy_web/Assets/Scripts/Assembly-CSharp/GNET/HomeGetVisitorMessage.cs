using GNET.Common;

namespace GNET
{
	public class HomeGetVisitorMessage : Protocol
	{
		public long owner_id;

		public long visitor_id;

		public const int PROTOCOL_TYPE = 1559;

		public HomeGetVisitorMessage()
			: base(1559)
		{
			owner_id = 0L;
			visitor_id = 0L;
		}

		public override object Clone()
		{
			HomeGetVisitorMessage homeGetVisitorMessage = new HomeGetVisitorMessage();
			homeGetVisitorMessage.owner_id = owner_id;
			homeGetVisitorMessage.visitor_id = visitor_id;
			return homeGetVisitorMessage;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(owner_id);
			os.marshal(visitor_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref owner_id);
			os.unmarshal(ref visitor_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
