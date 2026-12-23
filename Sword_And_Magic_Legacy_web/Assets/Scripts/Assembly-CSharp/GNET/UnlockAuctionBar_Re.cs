using GNET.Common;

namespace GNET
{
	public class UnlockAuctionBar_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public byte auction_bar_unlocked;

		public const int PROTOCOL_TYPE = 1046;

		public UnlockAuctionBar_Re()
			: base(1046)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			auction_bar_unlocked = 0;
		}

		public override object Clone()
		{
			UnlockAuctionBar_Re unlockAuctionBar_Re = new UnlockAuctionBar_Re();
			unlockAuctionBar_Re.retcode = retcode;
			unlockAuctionBar_Re.roleid = roleid;
			unlockAuctionBar_Re.uclient_sid = uclient_sid;
			unlockAuctionBar_Re.auction_bar_unlocked = auction_bar_unlocked;
			return unlockAuctionBar_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(auction_bar_unlocked);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref auction_bar_unlocked);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
