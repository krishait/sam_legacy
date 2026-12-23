using GNET.Common;

namespace GNET.Rpcdata
{
	public class AuctionInfo : MarshalData
	{
		public uint auction_id;

		public long roleid;

		public uint item_id;

		public int item_location;

		public uint item_pos;

		public long end_time;

		public uint price;

		public uint count;

		public uint cost;

		public Octets role_name;

		public long buyer;

		public float auction_tax;

		public AuctionInfo()
		{
			auction_id = 0u;
			roleid = 0L;
			item_id = 0u;
			item_location = 0;
			item_pos = 0u;
			end_time = 0L;
			price = 0u;
			count = 0u;
			cost = 0u;
			role_name = new Octets();
			buyer = 0L;
			auction_tax = 0f;
		}

		public override object Clone()
		{
			AuctionInfo auctionInfo = new AuctionInfo();
			auctionInfo.auction_id = auction_id;
			auctionInfo.roleid = roleid;
			auctionInfo.item_id = item_id;
			auctionInfo.item_location = item_location;
			auctionInfo.item_pos = item_pos;
			auctionInfo.end_time = end_time;
			auctionInfo.price = price;
			auctionInfo.count = count;
			auctionInfo.cost = cost;
			auctionInfo.role_name = (Octets)role_name.Clone();
			auctionInfo.buyer = buyer;
			auctionInfo.auction_tax = auction_tax;
			return auctionInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(auction_id);
			os.marshal(roleid);
			os.marshal(item_id);
			os.marshal(item_location);
			os.marshal(item_pos);
			os.marshal(end_time);
			os.marshal(price);
			os.marshal(count);
			os.marshal(cost);
			os.marshal(role_name);
			os.marshal(buyer);
			os.marshal(auction_tax);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref auction_id);
			os.unmarshal(ref roleid);
			os.unmarshal(ref item_id);
			os.unmarshal(ref item_location);
			os.unmarshal(ref item_pos);
			os.unmarshal(ref end_time);
			os.unmarshal(ref price);
			os.unmarshal(ref count);
			os.unmarshal(ref cost);
			os.unmarshal(role_name);
			os.unmarshal(ref buyer);
			os.unmarshal(ref auction_tax);
			return os;
		}
	}
}
