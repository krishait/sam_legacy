using GNET.Common;
using GNET.Rpcdata;

namespace GNET.IO
{
	internal class TeamApplyRqst : Rpc
	{
		public const int PROTOCOL_TYPE = 605;

		public TeamApplyRqst()
		{
			type = 605;
			argument = new TeamApplyRqstReq();
			result = new TeamApplyRqstRes();
		}

		public override object Clone()
		{
			TeamApplyRqst teamApplyRqst = new TeamApplyRqst();
			teamApplyRqst.argument = (MarshalData)argument.Clone();
			teamApplyRqst.result = (MarshalData)result.Clone();
			return teamApplyRqst;
		}
	}
}
