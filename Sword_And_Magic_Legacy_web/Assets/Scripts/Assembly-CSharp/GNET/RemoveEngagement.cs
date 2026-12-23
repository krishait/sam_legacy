using GNET.Common;

namespace GNET
{
	public class RemoveEngagement : Protocol
	{
		public long roleid;

		public int flag;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 877;

		public RemoveEngagement()
			: base(877)
		{
			roleid = 0L;
			flag = 0;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			RemoveEngagement removeEngagement = new RemoveEngagement();
			removeEngagement.roleid = roleid;
			removeEngagement.flag = flag;
			removeEngagement.uclient_sid = uclient_sid;
			return removeEngagement;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(flag);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref flag);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
