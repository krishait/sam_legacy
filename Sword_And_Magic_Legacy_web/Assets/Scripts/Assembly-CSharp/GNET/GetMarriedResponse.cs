using GNET.Common;

namespace GNET
{
	public class GetMarriedResponse : Protocol
	{
		public int retcode;

		public long requestor;

		public long target;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 887;

		public GetMarriedResponse()
			: base(887)
		{
			retcode = 0;
			requestor = 0L;
			target = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetMarriedResponse getMarriedResponse = new GetMarriedResponse();
			getMarriedResponse.retcode = retcode;
			getMarriedResponse.requestor = requestor;
			getMarriedResponse.target = target;
			getMarriedResponse.uclient_sid = uclient_sid;
			return getMarriedResponse;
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
