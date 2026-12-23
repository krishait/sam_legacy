using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetExtraInfo_Re : Protocol
	{
		public int retcode;

		public uint uclient_sid;

		public ExtraInfo extrainfo;

		public const int PROTOCOL_TYPE = 826;

		public GetExtraInfo_Re()
			: base(826)
		{
			retcode = 0;
			uclient_sid = 0u;
			extrainfo = new ExtraInfo();
		}

		public override object Clone()
		{
			GetExtraInfo_Re getExtraInfo_Re = new GetExtraInfo_Re();
			getExtraInfo_Re.retcode = retcode;
			getExtraInfo_Re.uclient_sid = uclient_sid;
			getExtraInfo_Re.extrainfo = (ExtraInfo)extrainfo.Clone();
			return getExtraInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(uclient_sid);
			os.marshal(extrainfo);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(extrainfo);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
