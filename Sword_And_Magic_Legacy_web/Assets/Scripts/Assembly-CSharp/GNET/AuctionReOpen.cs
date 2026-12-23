using GNET.Common;

namespace GNET
{
	public class AuctionReOpen : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public uint item_id;

		public uint item_count;

		public uint price;

		public const int PROTOCOL_TYPE = 1031;

		public AuctionReOpen()
			: base(1031)
		{
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
			item_id = 0u;
			item_count = 0u;
			price = 0u;
		}

		public override object Clone()
		{
			AuctionReOpen auctionReOpen = new AuctionReOpen();
			auctionReOpen.roleid = roleid;
			auctionReOpen.uclient_sid = uclient_sid;
			auctionReOpen.mail_id = mail_id;
			auctionReOpen.item_id = item_id;
			auctionReOpen.item_count = item_count;
			auctionReOpen.price = price;
			return auctionReOpen;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			os.marshal(item_id);
			os.marshal(item_count);
			os.marshal(price);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref mail_id);
			os.unmarshal(ref item_id);
			os.unmarshal(ref item_count);
			os.unmarshal(ref price);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
