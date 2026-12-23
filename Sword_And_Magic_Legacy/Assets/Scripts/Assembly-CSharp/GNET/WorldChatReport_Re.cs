using GNET.Common;

namespace GNET
{
	public class WorldChatReport_Re : Protocol
	{
		public int retcode;

		public long src_roleid;

		public long dst_roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 119;

		public WorldChatReport_Re()
			: base(119)
		{
			retcode = 0;
			src_roleid = 0L;
			dst_roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			WorldChatReport_Re worldChatReport_Re = new WorldChatReport_Re();
			worldChatReport_Re.retcode = retcode;
			worldChatReport_Re.src_roleid = src_roleid;
			worldChatReport_Re.dst_roleid = dst_roleid;
			worldChatReport_Re.uclient_sid = uclient_sid;
			return worldChatReport_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(src_roleid);
			os.marshal(dst_roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
