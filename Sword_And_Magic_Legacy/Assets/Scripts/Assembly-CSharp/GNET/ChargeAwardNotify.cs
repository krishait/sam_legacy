using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class ChargeAwardNotify : Protocol
	{
		public Octets accountid;

		public long roleid;

		public uint uclient_sid;

		public int cash_add;

		public RpcDataVector<ChargeAwardInfo> award;

		public const int PROTOCOL_TYPE = 225;

		public ChargeAwardNotify()
			: base(225)
		{
			accountid = new Octets();
			roleid = 0L;
			uclient_sid = 0u;
			cash_add = 0;
			award = new RpcDataVector<ChargeAwardInfo>();
		}

		public override object Clone()
		{
			ChargeAwardNotify chargeAwardNotify = new ChargeAwardNotify();
			chargeAwardNotify.accountid = (Octets)accountid.Clone();
			chargeAwardNotify.roleid = roleid;
			chargeAwardNotify.uclient_sid = uclient_sid;
			chargeAwardNotify.cash_add = cash_add;
			chargeAwardNotify.award = (RpcDataVector<ChargeAwardInfo>)award.Clone();
			return chargeAwardNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(cash_add);
			os.marshal(award);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref cash_add);
			os.unmarshal(award);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 10240;
		}
	}
}
