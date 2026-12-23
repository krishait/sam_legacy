using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class NormalHouseListGet_Re : Protocol
	{
		public int world_id;

		public int uclient_sid;

		public RpcDataVector<HouseItem> house_item_vector;

		public const int PROTOCOL_TYPE = 1532;

		public NormalHouseListGet_Re()
			: base(1532)
		{
			world_id = 0;
			uclient_sid = 0;
			house_item_vector = new RpcDataVector<HouseItem>();
		}

		public override object Clone()
		{
			NormalHouseListGet_Re normalHouseListGet_Re = new NormalHouseListGet_Re();
			normalHouseListGet_Re.world_id = world_id;
			normalHouseListGet_Re.uclient_sid = uclient_sid;
			normalHouseListGet_Re.house_item_vector = (RpcDataVector<HouseItem>)house_item_vector.Clone();
			return normalHouseListGet_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(world_id);
			os.marshal(uclient_sid);
			os.marshal(house_item_vector);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref world_id);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(house_item_vector);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
