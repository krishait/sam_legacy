using GNET.Common;

namespace GNET
{
	public class GetIntimeTop : Protocol
	{
		public long roleid;

		public int tid;

		public int pageid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 852;

		public GetIntimeTop()
			: base(852)
		{
			roleid = 0L;
			tid = 0;
			pageid = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetIntimeTop getIntimeTop = new GetIntimeTop();
			getIntimeTop.roleid = roleid;
			getIntimeTop.tid = tid;
			getIntimeTop.pageid = pageid;
			getIntimeTop.uclient_sid = uclient_sid;
			return getIntimeTop;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(tid);
			os.marshal(pageid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref tid);
			os.unmarshal(ref pageid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
