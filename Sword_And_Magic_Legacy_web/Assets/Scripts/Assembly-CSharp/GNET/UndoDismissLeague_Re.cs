using GNET.Common;

namespace GNET
{
	public class UndoDismissLeague_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 934;

		public UndoDismissLeague_Re()
			: base(934)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			UndoDismissLeague_Re undoDismissLeague_Re = new UndoDismissLeague_Re();
			undoDismissLeague_Re.retcode = retcode;
			undoDismissLeague_Re.roleid = roleid;
			undoDismissLeague_Re.uclient_sid = uclient_sid;
			return undoDismissLeague_Re;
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
