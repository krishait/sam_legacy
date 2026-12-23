using GNET.Common;

namespace GNET
{
	public class ApplyJoinLeague_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public long league_id;

		public const int PROTOCOL_TYPE = 913;

		public ApplyJoinLeague_Re()
			: base(913)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			league_id = 0L;
		}

		public override object Clone()
		{
			ApplyJoinLeague_Re applyJoinLeague_Re = new ApplyJoinLeague_Re();
			applyJoinLeague_Re.retcode = retcode;
			applyJoinLeague_Re.roleid = roleid;
			applyJoinLeague_Re.uclient_sid = uclient_sid;
			applyJoinLeague_Re.league_id = league_id;
			return applyJoinLeague_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(league_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref league_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
