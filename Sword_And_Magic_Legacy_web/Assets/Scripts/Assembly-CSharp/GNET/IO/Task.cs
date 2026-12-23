using GNET.Common;
using UEEngine;

namespace GNET.IO
{
	public sealed class Task : Runnable
	{
		private Manager manager;

		private Session session;

		private Protocol protocol;

		private long time_start;

		private Task(Manager _manager, Session _session, Protocol _protocol)
		{
			manager = _manager;
			session = _session;
			protocol = _protocol;
			time_start = WatchDog.GetTime();
		}

		public override void run()
		{
			try
			{
				protocol.time_wait = WatchDog.GetTime() - time_start;
				protocol.Process(manager, session);
				if (Session.need_wakeup)
				{
					Session.need_wakeup = false;
				}
			}
			catch (ProtocolException ex)
			{
				UELogMan.LogError("TaskRun Exception!");
				UELogMan.LogError(ex.StackTrace);
				UELogMan.LogError(ex.Message);
				manager.CloseSession(session);
			}
		}

		internal static void Dispatch(Manager manager, Session session, Protocol protocol)
		{
			Task r = new Task(manager, session, protocol);
#if UNITY_WEBGL && !UNITY_EDITOR
			r.run();
#else
			ThreadPool.AddTask(r);
#endif
		}
	}
}
