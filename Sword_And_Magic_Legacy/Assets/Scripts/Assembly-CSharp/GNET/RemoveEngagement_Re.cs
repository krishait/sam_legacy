using GNET.Common;

namespace GNET
{
	public class RemoveEngagement_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 878;

		public RemoveEngagement_Re()
			: base(878)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			RemoveEngagement_Re removeEngagement_Re = new RemoveEngagement_Re();
			removeEngagement_Re.retcode = retcode;
			removeEngagement_Re.roleid = roleid;
			removeEngagement_Re.uclient_sid = uclient_sid;
			return removeEngagement_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
