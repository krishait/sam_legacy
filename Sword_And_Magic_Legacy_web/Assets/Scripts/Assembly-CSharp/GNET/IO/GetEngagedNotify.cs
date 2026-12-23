using GNET.Common;
using GNET.Rpcdata;

namespace GNET.IO
{
	internal class GetEngagedNotify : Rpc
	{
		public const int PROTOCOL_TYPE = 872;

		public GetEngagedNotify()
		{
			type = 872;
			argument = new GetEngagedNotifyReq();
			result = new GetEngagedNotifyRes();
		}

		public override object Clone()
		{
			GetEngagedNotify getEngagedNotify = new GetEngagedNotify();
			getEngagedNotify.argument = (MarshalData)argument.Clone();
			getEngagedNotify.result = (MarshalData)result.Clone();
			return getEngagedNotify;
		}
	}
}
