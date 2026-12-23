using GNET.Common;

namespace GNET
{
	public class HomeOpenWorldListGet_Re : Protocol
	{
		public int uclient_sid;

		public IntVector open_world_list;

		public const int PROTOCOL_TYPE = 1544;

		public HomeOpenWorldListGet_Re()
			: base(1544)
		{
			uclient_sid = 0;
			open_world_list = new IntVector();
		}

		public override object Clone()
		{
			HomeOpenWorldListGet_Re homeOpenWorldListGet_Re = new HomeOpenWorldListGet_Re();
			homeOpenWorldListGet_Re.uclient_sid = uclient_sid;
			homeOpenWorldListGet_Re.open_world_list = (IntVector)open_world_list.Clone();
			return homeOpenWorldListGet_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(uclient_sid);
			os.marshal(open_world_list);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref uclient_sid);
			os.unmarshal(open_world_list);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
