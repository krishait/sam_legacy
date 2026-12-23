using GNET.Common;

namespace GNET
{
	public class BlockPlayerMail : Protocol
	{
		public long roleid;

		public long target_roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 429;

		public BlockPlayerMail()
			: base(429)
		{
			roleid = 0L;
			target_roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			BlockPlayerMail blockPlayerMail = new BlockPlayerMail();
			blockPlayerMail.roleid = roleid;
			blockPlayerMail.target_roleid = target_roleid;
			blockPlayerMail.uclient_sid = uclient_sid;
			return blockPlayerMail;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(target_roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref target_roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
