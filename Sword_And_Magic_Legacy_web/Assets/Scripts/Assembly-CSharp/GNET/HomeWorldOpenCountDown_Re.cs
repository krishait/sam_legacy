using GNET.Common;

namespace GNET
{
	public class HomeWorldOpenCountDown_Re : Protocol
	{
		public long uclient_sid;

		public byte index;

		public int now;

		public int limit;

		public const int PROTOCOL_TYPE = 1556;

		public HomeWorldOpenCountDown_Re()
			: base(1556)
		{
			uclient_sid = 0L;
			index = 0;
			now = 0;
			limit = 0;
		}

		public override object Clone()
		{
			HomeWorldOpenCountDown_Re homeWorldOpenCountDown_Re = new HomeWorldOpenCountDown_Re();
			homeWorldOpenCountDown_Re.uclient_sid = uclient_sid;
			homeWorldOpenCountDown_Re.index = index;
			homeWorldOpenCountDown_Re.now = now;
			homeWorldOpenCountDown_Re.limit = limit;
			return homeWorldOpenCountDown_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(uclient_sid);
			os.marshal(index);
			os.marshal(now);
			os.marshal(limit);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref index);
			os.unmarshal(ref now);
			os.unmarshal(ref limit);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
