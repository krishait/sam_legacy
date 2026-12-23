using GNET.Common;

namespace GNET.Rpcdata
{
	public class VitalRoleData : MarshalData
	{
		public Octets accountid;

		public int cash_total;

		public int cash_used;

		public int cash_serial;

		public RoleBag bag;

		public VitalRoleData()
		{
			accountid = new Octets();
			cash_total = 0;
			cash_used = 0;
			cash_serial = 0;
			bag = new RoleBag();
		}

		public override object Clone()
		{
			VitalRoleData vitalRoleData = new VitalRoleData();
			vitalRoleData.accountid = (Octets)accountid.Clone();
			vitalRoleData.cash_total = cash_total;
			vitalRoleData.cash_used = cash_used;
			vitalRoleData.cash_serial = cash_serial;
			vitalRoleData.bag = (RoleBag)bag.Clone();
			return vitalRoleData;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(cash_total);
			os.marshal(cash_used);
			os.marshal(cash_serial);
			os.marshal(bag);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref cash_total);
			os.unmarshal(ref cash_used);
			os.unmarshal(ref cash_serial);
			os.unmarshal(bag);
			return os;
		}
	}
}
