using GNET.Common;
using GNET.Rpcdata;

namespace GNET.IO
{
	internal class TeamInviteNotify : Rpc
	{
		public const int PROTOCOL_TYPE = 607;

		public TeamInviteNotify()
		{
			type = 607;
			argument = new TeamInviteNotifyReq();
			result = new TeamInviteNotifyRes();
		}

		public override object Clone()
		{
			TeamInviteNotify teamInviteNotify = new TeamInviteNotify();
			teamInviteNotify.argument = (MarshalData)argument.Clone();
			teamInviteNotify.result = (MarshalData)result.Clone();
			return teamInviteNotify;
		}
	}
}
