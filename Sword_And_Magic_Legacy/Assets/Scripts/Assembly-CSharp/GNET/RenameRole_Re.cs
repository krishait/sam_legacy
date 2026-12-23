using GNET.Common;

namespace GNET
{
	public class RenameRole_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public Octets new_name;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 148;

		public RenameRole_Re()
			: base(148)
		{
			retcode = 0;
			roleid = 0L;
			new_name = new Octets();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			RenameRole_Re renameRole_Re = new RenameRole_Re();
			renameRole_Re.retcode = retcode;
			renameRole_Re.roleid = roleid;
			renameRole_Re.new_name = (Octets)new_name.Clone();
			renameRole_Re.uclient_sid = uclient_sid;
			return renameRole_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(new_name);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(new_name);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
