using System;
using System.Collections.Generic;
using System.Threading;
using UEEngine;

namespace GNET.Common
{
	public class ThreadPool
	{
		private static LinkedList<Runnable> tasks = new LinkedList<Runnable>();

		private static int count = 0;

		private static int task_count = 0;

		private static object task_count_locker = new object();

		private static object thread_count_locker = new object();

		private static long time_lastadd = 0L;

		private static long task_total = 0L;

		private static object remove_count_locker = new object();

		private static int remove_count = 0;

		private ThreadPool()
		{
			lock (thread_count_locker)
			{
				count++;
			}
		}

		public void run()
		{
			while (true)
			{
				try
				{
					Runnable runnable = null;
					lock (tasks)
					{
						while (tasks.Count == 0)
						{
							Monitor.Wait(tasks);
						}
						runnable = tasks.Last.Value;
						tasks.RemoveLast();
						lock (task_count_locker)
						{
							task_count--;
						}
					}
					runnable.run();
					lock (thread_count_locker)
					{
						if (remove_count > 0)
						{
							remove_count--;
							count--;
							break;
						}
					}
				}
				catch (Exception ex)
				{
					UELogMan.LogError(ex.Message);
					UELogMan.LogError(ex.StackTrace);
				}
			}
		}

		public static void AddTask(Runnable r)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#else
			lock (tasks)
			{
				tasks.AddFirst(r);
				lock (task_count_locker)
				{
					task_count++;
					task_total++;
				}
				time_lastadd = WatchDog.GetTime();
				Monitor.Pulse(tasks);
			}
#endif
		}

		public static long TaskTotal()
		{
			lock (task_count_locker)
			{
				return task_total;
			}
		}

		public static long TimeLastAdd()
		{
			return time_lastadd;
		}

		public static void AddThread()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#else
			UELogMan.LogMsg(string.Format("Start thread{0}", count + 1));
			new Thread(() =>
			{
				new ThreadPool().run();
			}).Start();
#endif
		}

		public static int ThreadCount()
		{
			lock (thread_count_locker)
			{
				return count;
			}
		}

		public static void RemoveThread()
		{
			lock (thread_count_locker)
			{
				if (count - remove_count > 0)
				{
					remove_count++;
				}
			}
		}

		public static void ShutDown()
		{
			lock (thread_count_locker)
			{
				remove_count = count;
			}
		}
	}
}
