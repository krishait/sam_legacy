using GNET.Common;

namespace GNET
{
	public class GetLineShopOrderID_Re : Protocol
	{
		public int retcode;

		public Octets accountid;

		public long roleid;

		public Octets goods_id;

		public Octets order_id;

		public const int PROTOCOL_TYPE = 509;

		public GetLineShopOrderID_Re()
			: base(509)
		{
			retcode = 0;
			accountid = new Octets();
			roleid = 0L;
			goods_id = new Octets();
			order_id = new Octets();
		}

		public override object Clone()
		{
			GetLineShopOrderID_Re getLineShopOrderID_Re = new GetLineShopOrderID_Re();
			getLineShopOrderID_Re.retcode = retcode;
			getLineShopOrderID_Re.accountid = (Octets)accountid.Clone();
			getLineShopOrderID_Re.roleid = roleid;
			getLineShopOrderID_Re.goods_id = (Octets)goods_id.Clone();
			getLineShopOrderID_Re.order_id = (Octets)order_id.Clone();
			return getLineShopOrderID_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(goods_id);
			os.marshal(order_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(goods_id);
			os.unmarshal(order_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
