using GNET.Common;

namespace GNET
{
	public class HelpSacrifice_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public long target_rid;

		public uint uclient_sid;

		public int token;

		public byte altar_id;

		public int sacrifice_tid;

		public const int PROTOCOL_TYPE = 990;

		public HelpSacrifice_Re()
			: base(990)
		{
			retcode = 0;
			roleid = 0L;
			target_rid = 0L;
			uclient_sid = 0u;
			token = 0;
			altar_id = 0;
			sacrifice_tid = 0;
		}

		public override object Clone()
		{
			HelpSacrifice_Re helpSacrifice_Re = new HelpSacrifice_Re();
			helpSacrifice_Re.retcode = retcode;
			helpSacrifice_Re.roleid = roleid;
			helpSacrifice_Re.target_rid = target_rid;
			helpSacrifice_Re.uclient_sid = uclient_sid;
			helpSacrifice_Re.token = token;
			helpSacrifice_Re.altar_id = altar_id;
			helpSacrifice_Re.sacrifice_tid = sacrifice_tid;
			return helpSacrifice_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(target_rid);
			os.marshal(uclient_sid);
			os.marshal(token);
			os.marshal(altar_id);
			os.marshal(sacrifice_tid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref target_rid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref token);
			os.unmarshal(ref altar_id);
			os.unmarshal(ref sacrifice_tid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
