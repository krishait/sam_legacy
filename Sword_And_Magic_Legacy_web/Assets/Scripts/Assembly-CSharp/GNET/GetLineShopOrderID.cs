using GNET.Common;

namespace GNET
{
	public class GetLineShopOrderID : Protocol
	{
		public Octets accountid;

		public long roleid;

		public int game_id;

		public int channel_id;

		public int cluster_id;

		public Octets goods_id;

		public const int PROTOCOL_TYPE = 508;

		public GetLineShopOrderID()
			: base(508)
		{
			accountid = new Octets();
			roleid = 0L;
			game_id = 0;
			channel_id = 0;
			cluster_id = 0;
			goods_id = new Octets();
		}

		public override object Clone()
		{
			GetLineShopOrderID getLineShopOrderID = new GetLineShopOrderID();
			getLineShopOrderID.accountid = (Octets)accountid.Clone();
			getLineShopOrderID.roleid = roleid;
			getLineShopOrderID.game_id = game_id;
			getLineShopOrderID.channel_id = channel_id;
			getLineShopOrderID.cluster_id = cluster_id;
			getLineShopOrderID.goods_id = (Octets)goods_id.Clone();
			return getLineShopOrderID;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(game_id);
			os.marshal(channel_id);
			os.marshal(cluster_id);
			os.marshal(goods_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(ref game_id);
			os.unmarshal(ref channel_id);
			os.unmarshal(ref cluster_id);
			os.unmarshal(goods_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
