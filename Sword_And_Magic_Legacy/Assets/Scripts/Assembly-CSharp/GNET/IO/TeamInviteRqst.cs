using GNET.Common;
using GNET.Rpcdata;

namespace GNET.IO
{
	internal class TeamInviteRqst : Rpc
	{
		public const int PROTOCOL_TYPE = 606;

		public TeamInviteRqst()
		{
			type = 606;
			argument = new TeamInviteRqstReq();
			result = new TeamInviteRqstRes();
		}

		public override object Clone()
		{
			TeamInviteRqst teamInviteRqst = new TeamInviteRqst();
			teamInviteRqst.argument = (MarshalData)argument.Clone();
			teamInviteRqst.result = (MarshalData)result.Clone();
			return teamInviteRqst;
		}
	}
}
