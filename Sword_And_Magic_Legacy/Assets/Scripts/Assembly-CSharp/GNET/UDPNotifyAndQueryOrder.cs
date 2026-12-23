using GNET.Common;

namespace GNET
{
	public class UDPNotifyAndQueryOrder : Protocol
	{
		public Octets accountid;

		public long roleid;

		public int cluster_id;

		public Octets token;

		public Octets orderid;

		public Octets goods_id;

		public Octets clientid;

		public Octets sign;

		public const int PROTOCOL_TYPE = 513;

		public UDPNotifyAndQueryOrder()
			: base(513)
		{
			accountid = new Octets();
			roleid = 0L;
			cluster_id = 0;
			token = new Octets();
			orderid = new Octets();
			goods_id = new Octets();
			clientid = new Octets();
			sign = new Octets();
		}

		public override object Clone()
		{
			UDPNotifyAndQueryOrder uDPNotifyAndQueryOrder = new UDPNotifyAndQueryOrder();
			uDPNotifyAndQueryOrder.accountid = (Octets)accountid.Clone();
			uDPNotifyAndQueryOrder.roleid = roleid;
			uDPNotifyAndQueryOrder.cluster_id = cluster_id;
			uDPNotifyAndQueryOrder.token = (Octets)token.Clone();
			uDPNotifyAndQueryOrder.orderid = (Octets)orderid.Clone();
			uDPNotifyAndQueryOrder.goods_id = (Octets)goods_id.Clone();
			uDPNotifyAndQueryOrder.clientid = (Octets)clientid.Clone();
			uDPNotifyAndQueryOrder.sign = (Octets)sign.Clone();
			return uDPNotifyAndQueryOrder;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(cluster_id);
			os.marshal(token);
			os.marshal(orderid);
			os.marshal(goods_id);
			os.marshal(clientid);
			os.marshal(sign);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(ref cluster_id);
			os.unmarshal(token);
			os.unmarshal(orderid);
			os.unmarshal(goods_id);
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
