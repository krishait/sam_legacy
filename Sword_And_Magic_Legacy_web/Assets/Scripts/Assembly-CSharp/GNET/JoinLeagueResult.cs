using GNET.Common;

namespace GNET
{
	public class JoinLeagueResult : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public byte bAgree;

		public const int PROTOCOL_TYPE = 952;

		public JoinLeagueResult()
			: base(952)
		{
			roleid = 0L;
			uclient_sid = 0u;
			bAgree = 0;
		}

		public override object Clone()
		{
			JoinLeagueResult joinLeagueResult = new JoinLeagueResult();
			joinLeagueResult.roleid = roleid;
			joinLeagueResult.uclient_sid = uclient_sid;
			joinLeagueResult.bAgree = bAgree;
			return joinLeagueResult;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(bAgree);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref bAgree);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
