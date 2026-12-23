using GNET.Common;

namespace GNET
{
	public class TeamApply_Re : Protocol
	{
		public int retcode;

		public long applyer_id;

		public long dest_role_id;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 602;

		public TeamApply_Re()
			: base(602)
		{
			retcode = 0;
			applyer_id = 0L;
			dest_role_id = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			TeamApply_Re teamApply_Re = new TeamApply_Re();
			teamApply_Re.retcode = retcode;
			teamApply_Re.applyer_id = applyer_id;
			teamApply_Re.dest_role_id = dest_role_id;
			teamApply_Re.uclient_sid = uclient_sid;
			return teamApply_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(applyer_id);
			os.marshal(dest_role_id);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref applyer_id);
			os.unmarshal(ref dest_role_id);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
