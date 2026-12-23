using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamInviteRqstRes : MarshalData
	{
		public int retcode;

		public TeamInviteRqstRes()
		{
			retcode = 0;
		}

		public override object Clone()
		{
			TeamInviteRqstRes teamInviteRqstRes = new TeamInviteRqstRes();
			teamInviteRqstRes.retcode = retcode;
			return teamInviteRqstRes;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			return os;
		}
	}
}
