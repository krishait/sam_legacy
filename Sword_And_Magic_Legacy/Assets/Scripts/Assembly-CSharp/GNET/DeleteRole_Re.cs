using GNET.Common;

namespace GNET
{
	public class DeleteRole_Re : Protocol
	{
		public int result;

		public long roleid;

		public uint uclient_sid;

		public int delete_time;

		public const int PROTOCOL_TYPE = 28;

		public DeleteRole_Re()
			: base(28)
		{
			result = 0;
			roleid = 0L;
			uclient_sid = 0u;
			delete_time = 0;
		}

		public override object Clone()
		{
			DeleteRole_Re deleteRole_Re = new DeleteRole_Re();
			deleteRole_Re.result = result;
			deleteRole_Re.roleid = roleid;
			deleteRole_Re.uclient_sid = uclient_sid;
			deleteRole_Re.delete_time = delete_time;
			return deleteRole_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(delete_time);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref delete_time);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
