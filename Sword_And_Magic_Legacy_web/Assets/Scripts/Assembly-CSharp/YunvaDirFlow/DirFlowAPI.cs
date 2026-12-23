using System;
using UnityEngine;

namespace YunvaDirFlow
{
	public class DirFlowAPI : YvMonoSingleton<DirFlowAPI>
	{
		private static AndroidInterface androidInterface;

		private Action<string> InitResp;

		public override void Init()
		{
			base.Init();
			UnityEngine.Object.DontDestroyOnLoad(this);
			androidInterface = new AndroidInterface();
		}

		public void YvDirFlowInitWithAppId(string appId)
		{
			YunvaLogPrint.YvDebugLog("YvDirFlowInitWithAppId", string.Format("appId:{0},gameObjectName:{1}", appId, base.gameObject.name));
			androidInterface.YvDirFlowInitWithAppId(appId, base.gameObject.name);
		}

		public void YvDirFlowPresentOrderPage()
		{
			YunvaLogPrint.YvDebugLog("YvDirFlowPresentOrderPage", string.Format(string.Empty));
			androidInterface.startWeb();
		}

		public void YvDirFlowQueryNotification()
		{
			YunvaLogPrint.YvDebugLog("YvDirFlowQueryNotification", string.Format(string.Empty));
			androidInterface.queryNotification();
		}

		public void onYvTimeFlowBalanceResp(string msg)
		{
			YunvaLogPrint.YvDebugLog("onYvTimeFlowBalanceResp", string.Format("JsonMsg:{0}", msg));
			YvEventListenerManager.Invoke(YvListenerEven.onYvTimeFlowBalanceResp, msg);
		}

		public void onYvFlowStatusWarningResp(string msg)
		{
			YunvaLogPrint.YvDebugLog("onYvFlowStatusWarningResp", string.Format("JsonMsg:{0}", msg));
			YvEventListenerManager.Invoke(YvListenerEven.onYvFlowStatusWarningResp, msg);
		}

		public void onYvDirFlowStatus(string data)
		{
			YunvaLogPrint.YvDebugLog("onYvDirFlowStatus", string.Format("JsonMsg:{0}", data));
			YvEventListenerManager.Invoke(YvListenerEven.onYvDirFlowStatus, data);
		}
	}
}
