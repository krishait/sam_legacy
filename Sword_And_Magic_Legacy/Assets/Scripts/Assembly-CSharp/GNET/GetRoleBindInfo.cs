using GNET.Common;

namespace GNET
{
	public class GetRoleBindInfo : Protocol
	{
		public long roleid;

		public const int PROTOCOL_TYPE = 3067;

		public GetRoleBindInfo()
			: base(3067)
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			GetRoleBindInfo getRoleBindInfo = new GetRoleBindInfo();
			getRoleBindInfo.roleid = roleid;
			return getRoleBindInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
