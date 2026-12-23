using GNET.Common;

namespace GNET
{
	public class BlockPlayerMail_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public long target_roleid;

		public uint uclient_sid;

		public UShortVector mail_ids;

		public const int PROTOCOL_TYPE = 430;

		public BlockPlayerMail_Re()
			: base(430)
		{
			retcode = 0;
			roleid = 0L;
			target_roleid = 0L;
			uclient_sid = 0u;
			mail_ids = new UShortVector();
		}

		public override object Clone()
		{
			BlockPlayerMail_Re blockPlayerMail_Re = new BlockPlayerMail_Re();
			blockPlayerMail_Re.retcode = retcode;
			blockPlayerMail_Re.roleid = roleid;
			blockPlayerMail_Re.target_roleid = target_roleid;
			blockPlayerMail_Re.uclient_sid = uclient_sid;
			blockPlayerMail_Re.mail_ids = (UShortVector)mail_ids.Clone();
			return blockPlayerMail_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(target_roleid);
			os.marshal(uclient_sid);
			os.marshal(mail_ids);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref target_roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(mail_ids);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
