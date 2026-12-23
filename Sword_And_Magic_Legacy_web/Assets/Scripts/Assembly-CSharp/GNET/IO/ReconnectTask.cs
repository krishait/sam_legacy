using GNET.Common;

namespace GNET.IO
{
	public class ReconnectTask : Runnable
	{
		public Manager manager;

		public ReconnectTask(Manager m, int priority)
		{
			manager = m;
		}

		public override void run()
		{
			Protocol.Client(manager);
		}
	}
}
