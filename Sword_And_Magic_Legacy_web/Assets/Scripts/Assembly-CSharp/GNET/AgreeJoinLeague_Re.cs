using GNET.Common;

namespace GNET
{
	public class AgreeJoinLeague_Re : Protocol
	{
		public uint retcode;

		public long roleid;

		public uint uclient_sid;

		public byte agree;

		public const int PROTOCOL_TYPE = 944;

		public AgreeJoinLeague_Re()
			: base(944)
		{
			retcode = 0u;
			roleid = 0L;
			uclient_sid = 0u;
			agree = 0;
		}

		public override object Clone()
		{
			AgreeJoinLeague_Re agreeJoinLeague_Re = new AgreeJoinLeague_Re();
			agreeJoinLeague_Re.retcode = retcode;
			agreeJoinLeague_Re.roleid = roleid;
			agreeJoinLeague_Re.uclient_sid = uclient_sid;
			agreeJoinLeague_Re.agree = agree;
			return agreeJoinLeague_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(agree);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref agree);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
