using GNET.Common;

namespace GNET
{
	public class GMShutDownServer : Protocol
	{
		public int left_time;

		public const int PROTOCOL_TYPE = 1053;

		public GMShutDownServer()
			: base(1053)
		{
			left_time = 0;
		}

		public override object Clone()
		{
			GMShutDownServer gMShutDownServer = new GMShutDownServer();
			gMShutDownServer.left_time = left_time;
			return gMShutDownServer;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(left_time);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref left_time);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
