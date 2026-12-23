using System;
using UEPlatform;

namespace UEEngine
{
	public struct UELoadParam
	{
		public string Name;

		public LOADPRIORITY Priority;

		public bool SaveBundle;

		public Action<string, UEDownLoading> CallAction;

		public bool FromStreamingAssets;

		public float LoadTime;

		public void AddCallBack(Action<string, UEDownLoading> callback)
		{
			if (callback != null)
			{
				CallAction = (Action<string, UEDownLoading>)Delegate.Combine(CallAction, callback);
			}
		}

		public void CallBack(UEDownLoading loading)
		{
			if (Platform.ShowLoadDebugLog)
			{
				LoadTimeLog();
			}
			if (Priority == LOADPRIORITY.HIGHEST)
			{
				UELogMan.LogMsg("load www callback " + Name + " use time: " + LoadTime + " acton: " + CallAction);
			}
			if (CallAction != null)
			{
				CallAction(Name, loading);
				loading.State = LoadState.Delete;
				CallAction = null;
			}
		}

		public void ReleaseReferenceLoading()
		{
			CallAction = null;
		}

		public void LoadTimeLog()
		{
			UELogMan.LogMsg("load www " + Name + " use time: " + LoadTime);
		}
	}
}
