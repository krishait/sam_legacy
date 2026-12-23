using GNET.Common;

namespace GNET
{
	public class TeamInstanceReset_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 614;

		public TeamInstanceReset_Re()
			: base(614)
		{
			retcode = 0;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamInstanceReset_Re teamInstanceReset_Re = new TeamInstanceReset_Re();
			teamInstanceReset_Re.retcode = retcode;
			teamInstanceReset_Re.roleid = roleid;
			teamInstanceReset_Re.uclient_sid = uclient_sid;
			return teamInstanceReset_Re;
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
			return size < 0 || size <= 128;
		}
	}
}
