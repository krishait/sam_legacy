using GNET.Common;

namespace GNET
{
	public class SendFlowers_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public int send_flowers;

		public int money;

		public Octets name;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 155;

		public SendFlowers_Re()
			: base(155)
		{
			retcode = 0;
			roleid = 0L;
			send_flowers = 0;
			money = 0;
			name = new Octets();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			SendFlowers_Re sendFlowers_Re = new SendFlowers_Re();
			sendFlowers_Re.retcode = retcode;
			sendFlowers_Re.roleid = roleid;
			sendFlowers_Re.send_flowers = send_flowers;
			sendFlowers_Re.money = money;
			sendFlowers_Re.name = (Octets)name.Clone();
			sendFlowers_Re.uclient_sid = uclient_sid;
			return sendFlowers_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(send_flowers);
			os.marshal(money);
			os.marshal(name);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref send_flowers);
			os.unmarshal(ref money);
			os.unmarshal(name);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
