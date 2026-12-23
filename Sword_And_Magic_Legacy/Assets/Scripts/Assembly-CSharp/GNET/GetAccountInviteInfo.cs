using GNET.Common;

namespace GNET
{
	public class GetAccountInviteInfo : Protocol
	{
		public long roleid;

		public Octets accountid;

		public const int PROTOCOL_TYPE = 1706;

		public GetAccountInviteInfo()
			: base(1706)
		{
			roleid = 0L;
			accountid = new Octets();
		}

		public override object Clone()
		{
			GetAccountInviteInfo getAccountInviteInfo = new GetAccountInviteInfo();
			getAccountInviteInfo.roleid = roleid;
			getAccountInviteInfo.accountid = (Octets)accountid.Clone();
			return getAccountInviteInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(accountid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(accountid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
