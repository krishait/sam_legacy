using GNET.Common;

namespace GNET
{
	public class HomeMaintainQuery_Re : Protocol
	{
		public int retcode;

		public int uclient_sid;

		public int time;

		public int money;

		public int statu;

		public int next_maintain_money;

		public int takeback_time;

		public const int PROTOCOL_TYPE = 1538;

		public HomeMaintainQuery_Re()
			: base(1538)
		{
			retcode = 0;
			uclient_sid = 0;
			time = 0;
			money = 0;
			statu = 0;
			next_maintain_money = 0;
			takeback_time = 0;
		}

		public override object Clone()
		{
			HomeMaintainQuery_Re homeMaintainQuery_Re = new HomeMaintainQuery_Re();
			homeMaintainQuery_Re.retcode = retcode;
			homeMaintainQuery_Re.uclient_sid = uclient_sid;
			homeMaintainQuery_Re.time = time;
			homeMaintainQuery_Re.money = money;
			homeMaintainQuery_Re.statu = statu;
			homeMaintainQuery_Re.next_maintain_money = next_maintain_money;
			homeMaintainQuery_Re.takeback_time = takeback_time;
			return homeMaintainQuery_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(uclient_sid);
			os.marshal(time);
			os.marshal(money);
			os.marshal(statu);
			os.marshal(next_maintain_money);
			os.marshal(takeback_time);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref time);
			os.unmarshal(ref money);
			os.unmarshal(ref statu);
			os.unmarshal(ref next_maintain_money);
			os.unmarshal(ref takeback_time);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
