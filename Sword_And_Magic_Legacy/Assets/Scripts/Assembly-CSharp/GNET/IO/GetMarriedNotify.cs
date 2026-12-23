using GNET.Common;
using GNET.Rpcdata;

namespace GNET.IO
{
	internal class GetMarriedNotify : Rpc
	{
		public const int PROTOCOL_TYPE = 884;

		public GetMarriedNotify()
		{
			type = 884;
			argument = new GetMarriedNotifyReq();
			result = new GetMarriedNotifyRes();
		}

		public override object Clone()
		{
			GetMarriedNotify getMarriedNotify = new GetMarriedNotify();
			getMarriedNotify.argument = (MarshalData)argument.Clone();
			getMarriedNotify.result = (MarshalData)result.Clone();
			return getMarriedNotify;
		}
	}
}
