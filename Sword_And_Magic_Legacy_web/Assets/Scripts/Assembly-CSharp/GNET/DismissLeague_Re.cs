using GNET.Common;

namespace GNET
{
	public class DismissLeague_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 909;

		public DismissLeague_Re()
			: base(909)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			DismissLeague_Re dismissLeague_Re = new DismissLeague_Re();
			dismissLeague_Re.retcode = retcode;
			dismissLeague_Re.roleid = roleid;
			dismissLeague_Re.uclient_sid = uclient_sid;
			return dismissLeague_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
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
