using GNET.Common;

namespace GNET
{
	public class UnlockAuctionBar : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public byte bars;

		public const int PROTOCOL_TYPE = 1044;

		public UnlockAuctionBar()
			: base(1044)
		{
			roleid = 0L;
			uclient_sid = 0u;
			bars = 0;
		}

		public override object Clone()
		{
			UnlockAuctionBar unlockAuctionBar = new UnlockAuctionBar();
			unlockAuctionBar.roleid = roleid;
			unlockAuctionBar.uclient_sid = uclient_sid;
			unlockAuctionBar.bars = bars;
			return unlockAuctionBar;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(bars);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref bars);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
