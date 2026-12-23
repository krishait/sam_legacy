using GNET.Common;

namespace GNET
{
	public class DelFromBlackList : Protocol
	{
		public long src_roleid;

		public long dst_roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 817;

		public DelFromBlackList()
			: base(817)
		{
			src_roleid = 0L;
			dst_roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			DelFromBlackList delFromBlackList = new DelFromBlackList();
			delFromBlackList.src_roleid = src_roleid;
			delFromBlackList.dst_roleid = dst_roleid;
			delFromBlackList.uclient_sid = uclient_sid;
			return delFromBlackList;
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
