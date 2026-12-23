using GNET.Common;

namespace GNET
{
	public class PingCounter : Protocol
	{
		public float counter;

		public const int PROTOCOL_TYPE = 116;

		public PingCounter()
			: base(116)
		{
			counter = 0f;
		}

		public override object Clone()
		{
			PingCounter pingCounter = new PingCounter();
			pingCounter.counter = counter;
			return pingCounter;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(counter);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref counter);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 64;
		}
	}
}
