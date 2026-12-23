using GNET.Common;

namespace GNET
{
	public class ReLogin : Protocol
	{
		public long roleid;

		public int line_id;

		public const int PROTOCOL_TYPE = 31;

		public ReLogin()
			: base(31)
		{
			roleid = 0L;
			line_id = 0;
		}

		public override object Clone()
		{
			ReLogin reLogin = new ReLogin();
			reLogin.roleid = roleid;
			reLogin.line_id = line_id;
			return reLogin;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(line_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref line_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
