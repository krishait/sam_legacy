using GNET.Common;

namespace GNET
{
	public class ErrorInfo : Protocol
	{
		public int errcode;

		public Octets info;

		public const int PROTOCOL_TYPE = 95;

		public ErrorInfo()
			: base(95)
		{
			errcode = 0;
			info = new Octets();
		}

		public override object Clone()
		{
			ErrorInfo errorInfo = new ErrorInfo();
			errorInfo.errcode = errcode;
			errorInfo.info = (Octets)info.Clone();
			return errorInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(errcode);
			os.marshal(info);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref errcode);
			os.unmarshal(info);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
