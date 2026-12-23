using GNET.Common;

namespace GNET
{
	public class GetLeagueMemberInfo : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public uint page;

		public const int PROTOCOL_TYPE = 946;

		public GetLeagueMemberInfo()
			: base(946)
		{
			roleid = 0L;
			uclient_sid = 0u;
			page = 0u;
		}

		public override object Clone()
		{
			GetLeagueMemberInfo getLeagueMemberInfo = new GetLeagueMemberInfo();
			getLeagueMemberInfo.roleid = roleid;
			getLeagueMemberInfo.uclient_sid = uclient_sid;
			getLeagueMemberInfo.page = page;
			return getLeagueMemberInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(page);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref page);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
