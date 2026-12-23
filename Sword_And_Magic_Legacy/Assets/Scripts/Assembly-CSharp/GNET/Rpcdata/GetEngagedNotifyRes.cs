using GNET.Common;

namespace GNET.Rpcdata
{
	public class GetEngagedNotifyRes : MarshalData
	{
		public int retcode;

		public GetEngagedNotifyRes()
		{
			retcode = 0;
		}

		public override object Clone()
		{
			GetEngagedNotifyRes getEngagedNotifyRes = new GetEngagedNotifyRes();
			getEngagedNotifyRes.retcode = retcode;
			return getEngagedNotifyRes;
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
