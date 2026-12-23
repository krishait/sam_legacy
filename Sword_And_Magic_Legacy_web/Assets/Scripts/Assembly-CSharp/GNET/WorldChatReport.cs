using GNET.Common;

namespace GNET
{
	public class WorldChatReport : Protocol
	{
		public long src_roleid;

		public long dst_roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 118;

		public WorldChatReport()
			: base(118)
		{
			src_roleid = 0L;
			dst_roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			WorldChatReport worldChatReport = new WorldChatReport();
			worldChatReport.src_roleid = src_roleid;
			worldChatReport.dst_roleid = dst_roleid;
			worldChatReport.uclient_sid = uclient_sid;
			return worldChatReport;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(src_roleid);
			os.marshal(dst_roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref src_roleid);
			os.unmarshal(ref dst_roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
