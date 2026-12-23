using GNET.Common;

namespace GNET
{
	public class WithdrawLeague_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 917;

		public WithdrawLeague_Re()
			: base(917)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			WithdrawLeague_Re withdrawLeague_Re = new WithdrawLeague_Re();
			withdrawLeague_Re.retcode = retcode;
			withdrawLeague_Re.roleid = roleid;
			withdrawLeague_Re.uclient_sid = uclient_sid;
			return withdrawLeague_Re;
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
