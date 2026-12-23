using System;
using System.Collections;
using System.Collections.Generic;
using UEEngine;

namespace GNET.IO
{
	public sealed class State
	{
		private HashSet<int> prtclSet = new HashSet<int>();

		private long timeoutSeconds;

		public State(int timeSec, Array collection)
		{
			timeoutSeconds = timeSec;
			IEnumerator enumerator = collection.GetEnumerator();
			while (enumerator.MoveNext())
			{
				prtclSet.Add((int)enumerator.Current);
			}
		}

		internal State(State _s)
		{
			try
			{
				prtclSet = new HashSet<int>(_s.prtclSet);
			}
			catch (Exception ex)
			{
				UELogMan.LogError(ex.StackTrace);
				UELogMan.LogError(ex.Message);
				Environment.Exit(0);
			}
			timeoutSeconds = _s.timeoutSeconds;
		}

		internal bool TypePolicy(int type)
		{
			return prtclSet.Contains(type);
		}

		internal bool TimePolicy(long elapsSeconds)
		{
			return timeoutSeconds < 0 || elapsSeconds < timeoutSeconds;
		}
	}
}
