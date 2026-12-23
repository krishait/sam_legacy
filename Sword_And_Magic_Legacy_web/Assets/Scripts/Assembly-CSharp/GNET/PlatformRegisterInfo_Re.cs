using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class PlatformRegisterInfo_Re : Protocol
	{
		public long roleid;

		public int platform_type;

		public RpcDataVector<RegisterInfo> info_list;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 708;

		public PlatformRegisterInfo_Re()
			: base(708)
		{
			roleid = 0L;
			platform_type = 0;
			info_list = new RpcDataVector<RegisterInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			PlatformRegisterInfo_Re platformRegisterInfo_Re = new PlatformRegisterInfo_Re();
			platformRegisterInfo_Re.roleid = roleid;
			platformRegisterInfo_Re.platform_type = platform_type;
			platformRegisterInfo_Re.info_list = (RpcDataVector<RegisterInfo>)info_list.Clone();
			platformRegisterInfo_Re.uclient_sid = uclient_sid;
			return platformRegisterInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(platform_type);
			os.marshal(info_list);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref platform_type);
			os.unmarshal(info_list);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 40960;
		}
	}
}
