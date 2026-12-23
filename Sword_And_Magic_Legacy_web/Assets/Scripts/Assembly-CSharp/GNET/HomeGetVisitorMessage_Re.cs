using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class HomeGetVisitorMessage_Re : Protocol
	{
		public uint uclient_sid;

		public RpcDataVector<VisitorMessage> message_vector;

		public int high;

		public int middle;

		public int low;

		public const int PROTOCOL_TYPE = 1560;

		public HomeGetVisitorMessage_Re()
			: base(1560)
		{
			uclient_sid = 0u;
			message_vector = new RpcDataVector<VisitorMessage>();
			high = 0;
			middle = 0;
			low = 0;
		}

		public override object Clone()
		{
			HomeGetVisitorMessage_Re homeGetVisitorMessage_Re = new HomeGetVisitorMessage_Re();
			homeGetVisitorMessage_Re.uclient_sid = uclient_sid;
			homeGetVisitorMessage_Re.message_vector = (RpcDataVector<VisitorMessage>)message_vector.Clone();
			homeGetVisitorMessage_Re.high = high;
			homeGetVisitorMessage_Re.middle = middle;
			homeGetVisitorMessage_Re.low = low;
			return homeGetVisitorMessage_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(uclient_sid);
			os.marshal(message_vector);
			os.marshal(high);
			os.marshal(middle);
			os.marshal(low);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref uclient_sid);
			os.unmarshal(message_vector);
			os.unmarshal(ref high);
			os.unmarshal(ref middle);
			os.unmarshal(ref low);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
