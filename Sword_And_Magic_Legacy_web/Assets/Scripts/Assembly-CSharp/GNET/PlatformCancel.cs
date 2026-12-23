using GNET.Common;

namespace GNET
{
	public class PlatformCancel : Protocol
	{
		public long roleid;

		public int platform_type;

		public int tid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 705;

		public PlatformCancel()
			: base(705)
		{
			roleid = 0L;
			platform_type = 0;
			tid = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformCancel platformCancel = new PlatformCancel();
			platformCancel.roleid = roleid;
			platformCancel.platform_type = platform_type;
			platformCancel.tid = tid;
			platformCancel.uclient_sid = uclient_sid;
			return platformCancel;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(tid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref tid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
