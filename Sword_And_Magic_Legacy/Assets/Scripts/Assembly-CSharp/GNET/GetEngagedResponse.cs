using GNET.Common;

namespace GNET
{
	public class GetEngagedResponse : Protocol
	{
		public int retcode;

		public long requestor;

		public long target;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 873;

		public GetEngagedResponse()
			: base(873)
		{
			retcode = 0;
			requestor = 0L;
			target = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetEngagedResponse getEngagedResponse = new GetEngagedResponse();
			getEngagedResponse.retcode = retcode;
			getEngagedResponse.requestor = requestor;
			getEngagedResponse.target = target;
			getEngagedResponse.uclient_sid = uclient_sid;
			return getEngagedResponse;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(requestor);
			os.marshal(target);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref requestor);
			os.unmarshal(ref target);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
