using GNET.Common;

namespace GNET
{
	public class TokenRefresh : Protocol
	{
		public Octets accountid;

		public long roleid;

		public Octets token;

		public const int PROTOCOL_TYPE = 899;

		public TokenRefresh()
			: base(899)
		{
			accountid = new Octets();
			roleid = 0L;
			token = new Octets();
		}

		public override object Clone()
		{
			TokenRefresh tokenRefresh = new TokenRefresh();
			tokenRefresh.accountid = (Octets)accountid.Clone();
			tokenRefresh.roleid = roleid;
			tokenRefresh.token = (Octets)token.Clone();
			return tokenRefresh;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(token);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(token);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 102400;
		}
	}
}
