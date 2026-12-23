using GNET.Common;

namespace GNET
{
	public class HelpSacrifice : Protocol
	{
		public long roleid;

		public long target_rid;

		public int token;

		public byte altar_id;

		public byte only_query;

		public const int PROTOCOL_TYPE = 989;

		public HelpSacrifice()
			: base(989)
		{
			roleid = 0L;
			target_rid = 0L;
			token = 0;
			altar_id = 0;
			only_query = 0;
		}

		public override object Clone()
		{
			HelpSacrifice helpSacrifice = new HelpSacrifice();
			helpSacrifice.roleid = roleid;
			helpSacrifice.target_rid = target_rid;
			helpSacrifice.token = token;
			helpSacrifice.altar_id = altar_id;
			helpSacrifice.only_query = only_query;
			return helpSacrifice;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(target_rid);
			os.marshal(token);
			os.marshal(altar_id);
			os.marshal(only_query);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref target_rid);
			os.unmarshal(ref token);
			os.unmarshal(ref altar_id);
			os.unmarshal(ref only_query);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
