using GNET.Common;

namespace GNET
{
	public class UDPQueryOrder : Protocol
	{
		public Octets accountid;

		public long roleid;

		public Octets token;

		public Octets orderid;

		public Octets clientid;

		public Octets sign;

		public const int PROTOCOL_TYPE = 512;

		public UDPQueryOrder()
			: base(512)
		{
			accountid = new Octets();
			roleid = 0L;
			token = new Octets();
			orderid = new Octets();
			clientid = new Octets();
			sign = new Octets();
		}

		public override object Clone()
		{
			UDPQueryOrder uDPQueryOrder = new UDPQueryOrder();
			uDPQueryOrder.accountid = (Octets)accountid.Clone();
			uDPQueryOrder.roleid = roleid;
			uDPQueryOrder.token = (Octets)token.Clone();
			uDPQueryOrder.orderid = (Octets)orderid.Clone();
			uDPQueryOrder.clientid = (Octets)clientid.Clone();
			uDPQueryOrder.sign = (Octets)sign.Clone();
			return uDPQueryOrder;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(token);
			os.marshal(orderid);
			os.marshal(clientid);
			os.marshal(sign);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(token);
			os.unmarshal(orderid);
			os.unmarshal(clientid);
			os.unmarshal(sign);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
