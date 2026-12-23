using GNET.Common;

namespace GNET.Rpcdata
{
	public class GetEngagedNotifyReq : MarshalData
	{
		public long requestor;

		public long target;

		public uint uclient_sid;

		public GetEngagedNotifyReq()
		{
			requestor = 0L;
			target = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetEngagedNotifyReq getEngagedNotifyReq = new GetEngagedNotifyReq();
			getEngagedNotifyReq.requestor = requestor;
			getEngagedNotifyReq.target = target;
			getEngagedNotifyReq.uclient_sid = uclient_sid;
			return getEngagedNotifyReq;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(requestor);
			os.marshal(target);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref requestor);
			os.unmarshal(ref target);
			os.unmarshal(ref uclient_sid);
			return os;
		}
	}
}
