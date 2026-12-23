using GNET.Common;

namespace GNET
{
	public class FunctionSwitchNotify : Protocol
	{
		public long func_mask;

		public const int PROTOCOL_TYPE = 34;

		public FunctionSwitchNotify()
			: base(34)
		{
			func_mask = 0L;
		}

		public override object Clone()
		{
			FunctionSwitchNotify functionSwitchNotify = new FunctionSwitchNotify();
			functionSwitchNotify.func_mask = func_mask;
			return functionSwitchNotify;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(func_mask);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref func_mask);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 512;
		}
	}
}
