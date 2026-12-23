using GNET.Common;

namespace GNET.Rpcdata
{
	public class TeamInviteNotifyRes : MarshalData
	{
		public int retcode;

		public TeamInviteNotifyRes()
		{
			retcode = 0;
		}

		public override object Clone()
		{
			TeamInviteNotifyRes teamInviteNotifyRes = new TeamInviteNotifyRes();
			teamInviteNotifyRes.retcode = retcode;
			return teamInviteNotifyRes;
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
