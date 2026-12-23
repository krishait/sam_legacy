using System;
using System.Collections.Generic;
using UnityEngine;

namespace YunvaDirFlow
{
	public static class YvEventListenerManager
	{
		private static Dictionary<YvListenerEven, Delegate> mProtocolEventTable = new Dictionary<YvListenerEven, Delegate>();

		public static void AddListener(YvListenerEven protocolEnum, Callback<object> kHandler)
		{
			lock (mProtocolEventTable)
			{
				if (!mProtocolEventTable.ContainsKey(protocolEnum))
				{
					mProtocolEventTable.Add(protocolEnum, null);
				}
				mProtocolEventTable[protocolEnum] = (Callback<object>)Delegate.Combine((Callback<object>)mProtocolEventTable[protocolEnum], kHandler);
			}
		}

		public static void RemoveListener(YvListenerEven protocolEnum, Callback<object> kHandler)
		{
			lock (mProtocolEventTable)
			{
				if (mProtocolEventTable.ContainsKey(protocolEnum))
				{
					mProtocolEventTable[protocolEnum] = (Callback<object>)Delegate.Remove((Callback<object>)mProtocolEventTable[protocolEnum], kHandler);
					if ((object)mProtocolEventTable[protocolEnum] == null)
					{
						mProtocolEventTable.Remove(protocolEnum);
					}
				}
			}
		}

		public static void Invoke(YvListenerEven protocolEnum, object arg1)
		{
			try
			{
				Delegate value;
				if (mProtocolEventTable.TryGetValue(protocolEnum, out value))
				{
					Callback<object> callback = (Callback<object>)value;
					if (callback != null)
					{
						callback(arg1);
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		public static void UnInit()
		{
			mProtocolEventTable.Clear();
		}
	}
}
