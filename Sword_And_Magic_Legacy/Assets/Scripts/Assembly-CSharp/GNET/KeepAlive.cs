using GNET.Common;

namespace GNET
{
	public class KeepAlive : Protocol
	{
		public sbyte code;

		public const int PROTOCOL_TYPE = 97;

		public KeepAlive()
			: base(97)
		{
			code = 0;
		}

		public override object Clone()
		{
			KeepAlive keepAlive = new KeepAlive();
			keepAlive.code = code;
			return keepAlive;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(code);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref code);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 16;
		}
	}
}
