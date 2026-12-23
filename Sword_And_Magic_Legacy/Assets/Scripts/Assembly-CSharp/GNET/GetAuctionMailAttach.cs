using GNET.Common;

namespace GNET
{
	public class GetAuctionMailAttach : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public ushort mail_id;

		public const int PROTOCOL_TYPE = 1034;

		public GetAuctionMailAttach()
			: base(1034)
		{
			roleid = 0L;
			uclient_sid = 0u;
			mail_id = 0;
		}

		public override object Clone()
		{
			GetAuctionMailAttach getAuctionMailAttach = new GetAuctionMailAttach();
			getAuctionMailAttach.roleid = roleid;
			getAuctionMailAttach.uclient_sid = uclient_sid;
			getAuctionMailAttach.mail_id = mail_id;
			return getAuctionMailAttach;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref mail_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
