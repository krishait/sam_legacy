using System;
using UnityEngine;

namespace UniLua.Tools
{
	public class ULDebug
	{
		public static Action<object> Log;

		public static Action<object> LogError;

		static ULDebug()
		{
			Log = NoAction;
			LogError = NoAction;
			Log = Debug.Log;
			LogError = Debug.LogError;
		}

		private static void NoAction(object msg)
		{
		}
	}
}
