using System;
using System.Collections.Generic;

namespace GNET.Common
{
	public class WatchDog
	{
		public abstract class Observer
		{
			public abstract void Update();
		}

		private long t;

		private static readonly DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		private static long now = (long)(DateTime.UtcNow - epoch).TotalSeconds;

		private static long lastObserverUpdate = now;

		private static List<Observer> _observers = new List<Observer>();

		public WatchDog()
		{
			Reset();
		}

		public static void Attach(Observer obs)
		{
			_observers.Add(obs);
		}

		public static void Update(bool updateobservers)
		{
			long num = (long)(DateTime.UtcNow - epoch).TotalSeconds;
			if (num > now)
			{
				now = num;
			}
			if (!updateobservers || num <= lastObserverUpdate)
			{
				return;
			}
			lastObserverUpdate = num;
			for (int i = 0; i < _observers.Count; i++)
			{
				if (_observers[i] != null)
				{
					_observers[i].Update();
				}
			}
		}

		public static long GetTime()
		{
			Update(false);
			return now;
		}

		public void Reset()
		{
			Update(false);
			t = now;
		}

		public long Elapse()
		{
			Update(false);
			return now - t;
		}
	}
}
