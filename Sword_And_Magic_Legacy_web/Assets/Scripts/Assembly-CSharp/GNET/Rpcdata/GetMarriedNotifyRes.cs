using GNET.Common;

namespace GNET.Rpcdata
{
	public class GetMarriedNotifyRes : MarshalData
	{
		public int retcode;

		public GetMarriedNotifyRes()
		{
			retcode = 0;
		}

		public override object Clone()
		{
			GetMarriedNotifyRes getMarriedNotifyRes = new GetMarriedNotifyRes();
			getMarriedNotifyRes.retcode = retcode;
			return getMarriedNotifyRes;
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
