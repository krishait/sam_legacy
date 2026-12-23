using GNET.Common;

namespace GNET
{
	public class SelectRole : Protocol
	{
		public long roleid;

		public int line_id;

		public byte flag;

		public const int PROTOCOL_TYPE = 8;

		public SelectRole()
			: base(8)
		{
			roleid = 0L;
			line_id = 0;
			flag = 0;
		}

		public override object Clone()
		{
			SelectRole selectRole = new SelectRole();
			selectRole.roleid = roleid;
			selectRole.line_id = line_id;
			selectRole.flag = flag;
			return selectRole;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(line_id);
			os.marshal(flag);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref line_id);
			os.unmarshal(ref flag);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
