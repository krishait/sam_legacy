using GNET.Common;

namespace GNET
{
	public class HomeWorldOpenCountDown : Protocol
	{
		public long roleid;

		public const int PROTOCOL_TYPE = 1555;

		public HomeWorldOpenCountDown()
			: base(1555)
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			HomeWorldOpenCountDown homeWorldOpenCountDown = new HomeWorldOpenCountDown();
			homeWorldOpenCountDown.roleid = roleid;
			return homeWorldOpenCountDown;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
