using GNET.Common;

namespace GNET
{
	public class GetAuctionMailAttach_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public byte have_cash;

		public const int PROTOCOL_TYPE = 1035;

		public GetAuctionMailAttach_Re()
			: base(1035)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
			have_cash = 0;
		}

		public override object Clone()
		{
			GetAuctionMailAttach_Re getAuctionMailAttach_Re = new GetAuctionMailAttach_Re();
			getAuctionMailAttach_Re.retcode = retcode;
			getAuctionMailAttach_Re.roleid = roleid;
			getAuctionMailAttach_Re.uclient_sid = uclient_sid;
			getAuctionMailAttach_Re.mail_id = mail_id;
			getAuctionMailAttach_Re.have_cash = have_cash;
			return getAuctionMailAttach_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			os.marshal(have_cash);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref mail_id);
			os.unmarshal(ref have_cash);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
