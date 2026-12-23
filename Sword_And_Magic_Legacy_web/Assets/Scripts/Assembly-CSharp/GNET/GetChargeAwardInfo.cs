using GNET.Common;

namespace GNET
{
	public class GetChargeAwardInfo : Protocol
	{
		public Octets accountid;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 226;

		public GetChargeAwardInfo()
			: base(226)
		{
			accountid = new Octets();
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetChargeAwardInfo getChargeAwardInfo = new GetChargeAwardInfo();
			getChargeAwardInfo.accountid = (Octets)accountid.Clone();
			getChargeAwardInfo.roleid = roleid;
			getChargeAwardInfo.uclient_sid = uclient_sid;
			return getChargeAwardInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
