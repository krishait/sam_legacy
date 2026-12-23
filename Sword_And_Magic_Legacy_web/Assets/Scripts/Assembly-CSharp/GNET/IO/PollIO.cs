using System.Collections.Generic;
using System.Net.Sockets;
using GNET.Common;

namespace GNET.IO
{
	public class PollIO
	{
		protected class PollEvent
		{
			public const uint POLLIN = 1u;

			public const uint POLLOUT = 2u;

			public const uint POLLCLOSE = 4u;

			public const uint POLLERR = 8u;

			public static bool CheckEvent(uint mask, uint evt)
			{
				return (mask & evt) != 0;
			}

			public static void AddEvent(ref uint mask, uint evt)
			{
				mask |= evt;
			}

			public static void DelEvent(ref uint mask, uint evt)
			{
				mask &= ~evt;
			}
		}

		private class Task : Runnable
		{
			internal Task()
			{
			}

			public override void run()
			{
				Poll(1000);
				WatchDog.Update(true);
				ThreadPool.AddTask(this);
			}
		}

		public static bool isInitOver = false;

		private static List<Socket> rlist = new List<Socket>();

		private static List<Socket> wlist = new List<Socket>();

		private static List<Socket> elist = new List<Socket>();

		private static Dictionary<Socket, PollIO> iomap = new Dictionary<Socket, PollIO>();

		private static Dictionary<Socket, PollIO> ionew = new Dictionary<Socket, PollIO>();

		private static HashSet<PollIO> eventset = new HashSet<PollIO>();

		private static HashSet<PollIO> eventsetcopy = new HashSet<PollIO>();

		private static readonly Runnable task = new Task();

		private static object ionew_locker = new object();

		private static object poll_locker = new object();

		private static HashSet<Socket> channelset = new HashSet<Socket>();

		private object ilock = new object();

		protected Socket channel;

		private static List<PollIO> webglChannels = new List<PollIO>();

		private static List<PollIO> webglPending = new List<PollIO>();

		internal PollIO(Socket sc)
		{
			channel = sc;
			if (channel != null)
			{
				channel.Blocking = false;
			}
		}

		protected virtual uint UpdateEvent()
		{
			return 0u;
		}

		internal virtual void PollIn()
		{
		}

		internal virtual void PollOut()
		{
		}

		internal virtual void PollErr()
		{
		}

		internal virtual bool Close()
		{
			return true;
		}

		public static PollIO register(PollIO io)
		{
			lock (ionew_locker)
			{
#if UNITY_WEBGL && !UNITY_EDITOR
				if (io != null)
				{
					webglPending.Add(io);
				}
				return io;
#else
				ionew[io.channel] = io;
				return io;
#endif
			}
		}

		private static void UpdateEvent(PollIO io)
		{
			uint mask = io.UpdateEvent();
			if (PollEvent.CheckEvent(mask, 4u))
			{
				if (io.Close())
				{
					lock (poll_locker)
					{
						iomap.Remove(io.channel);
						return;
					}
				}
				return;
			}
			if (PollEvent.CheckEvent(mask, 1u))
			{
				rlist.Add(io.channel);
			}
			if (PollEvent.CheckEvent(mask, 2u))
			{
				wlist.Add(io.channel);
			}
			if (PollEvent.CheckEvent(mask, 8u))
			{
				elist.Add(io.channel);
			}
			channelset.Add(io.channel);
		}

		private static void TriggerEvent(Socket channel)
		{
			lock (poll_locker)
			{
				if (iomap.ContainsKey(channel))
				{
					PollIO pollIO = iomap[channel];
					if (rlist.Contains(channel))
					{
						pollIO.PollIn();
					}
					if (wlist.Contains(channel))
					{
						pollIO.PollOut();
					}
					if (elist.Contains(channel))
					{
						pollIO.PollErr();
					}
				}
			}
		}

		public static void Init()
		{
			rlist.Clear();
			wlist.Clear();
			elist.Clear();
			if (!isInitOver)
			{
#if !UNITY_WEBGL || UNITY_EDITOR
				ThreadPool.AddThread();
				ThreadPool.AddTask(GetTask());
#endif
				isInitOver = true;
			}
		}

		public static void ShutDown()
		{
			lock (poll_locker)
			{
				iomap.Clear();
				webglChannels.Clear();
				webglPending.Clear();
			}
		}

		public static void CloseIO()
		{
			isInitOver = false;
			ThreadPool.ShutDown();
			ShutDown();
		}

		public static void TickWebGL()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (!isInitOver)
			{
				return;
			}
			if (webglPending.Count > 0)
			{
				for (int i = 0; i < webglPending.Count; i++)
				{
					webglChannels.Add(webglPending[i]);
				}
				webglPending.Clear();
			}
			for (int i = webglChannels.Count - 1; i >= 0; i--)
			{
				PollIO io = webglChannels[i];
				if (io == null)
				{
					webglChannels.RemoveAt(i);
					continue;
				}
				uint mask = io.UpdateEvent();
				if (PollEvent.CheckEvent(mask, 4u))
				{
					if (io.Close())
					{
						webglChannels.RemoveAt(i);
					}
				}
			}
			GNET.Common.WatchDog.Update(true);
#endif
		}

		internal static void Poll(int timeout)
		{
			if (timeout < 0)
			{
				timeout = 1000;
			}
			List<PollIO> list = new List<PollIO>();
			lock (poll_locker)
			{
				lock (ionew_locker)
				{
					Dictionary<Socket, PollIO>.Enumerator enumerator = ionew.GetEnumerator();
					while (enumerator.MoveNext())
					{
						iomap[enumerator.Current.Key] = enumerator.Current.Value;
					}
					ionew.Clear();
				}
				Dictionary<Socket, PollIO>.Enumerator enumerator2 = iomap.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.Value != null)
					{
						list.Add(enumerator2.Current.Value);
					}
				}
			}
			channelset.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				UpdateEvent(list[i]);
			}
			list.Clear();
			list = null;
			if (channelset.Count > 0)
			{
				Socket.Select(rlist, wlist, elist, timeout);
				HashSet<Socket>.Enumerator enumerator3 = channelset.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					TriggerEvent(enumerator3.Current);
				}
				rlist.Clear();
				wlist.Clear();
				elist.Clear();
			}
		}

		public static Runnable GetTask()
		{
			return task;
		}
	}
}
