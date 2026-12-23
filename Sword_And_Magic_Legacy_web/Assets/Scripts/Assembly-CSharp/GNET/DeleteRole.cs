using GNET.Common;

namespace GNET
{
	public class DeleteRole : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 27;

		public DeleteRole()
			: base(27)
		{
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			DeleteRole deleteRole = new DeleteRole();
			deleteRole.roleid = roleid;
			deleteRole.uclient_sid = uclient_sid;
			return deleteRole;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
