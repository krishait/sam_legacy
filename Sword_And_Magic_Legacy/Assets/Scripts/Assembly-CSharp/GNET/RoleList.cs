using GNET.Common;

namespace GNET
{
	public class RoleList : Protocol
	{
		public Octets accountid;

		public uint uclient_sid;

		public int handle;

		public const int PROTOCOL_TYPE = 6;

		public RoleList()
			: base(6)
		{
			accountid = new Octets();
			uclient_sid = 0u;
			handle = 0;
		}

		public override object Clone()
		{
			RoleList roleList = new RoleList();
			roleList.accountid = (Octets)accountid.Clone();
			roleList.uclient_sid = uclient_sid;
			roleList.handle = handle;
			return roleList;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(accountid);
			os.marshal(uclient_sid);
			os.marshal(handle);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(accountid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(ref handle);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
