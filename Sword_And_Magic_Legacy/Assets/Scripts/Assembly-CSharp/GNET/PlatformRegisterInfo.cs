using GNET.Common;

namespace GNET
{
	public class PlatformRegisterInfo : Protocol
	{
		public long roleid;

		public int platform_type;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 707;

		public PlatformRegisterInfo()
			: base(707)
		{
			roleid = 0L;
			platform_type = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformRegisterInfo platformRegisterInfo = new PlatformRegisterInfo();
			platformRegisterInfo.roleid = roleid;
			platformRegisterInfo.platform_type = platform_type;
			platformRegisterInfo.uclient_sid = uclient_sid;
			return platformRegisterInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref platform_type);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
