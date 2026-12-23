using System;

namespace UEEngine
{
	public struct UEBundleLoadParam
	{
		public string Name;

		public LOADPRIORITY Priority;

		public bool SaveBundle;

		public Action<string, UEBundleLoading> CallAction;

		public bool FromStreamingAssets;

		public LOAD_ASYNC AsyncType;

		public float LoadTime;

		public void AddCallBack(Action<string, UEBundleLoading> callback)
		{
			if (callback != null)
			{
				CallAction = (Action<string, UEBundleLoading>)Delegate.Combine(CallAction, callback);
			}
		}

		public void CallBack(UEBundleLoading loading)
		{
			if (CallAction != null)
			{
				CallAction(Name, loading);
				loading.State = LoadState.Delete;
				CallAction = null;
			}
		}

		public void LoadTimeLog()
		{
			UELogMan.LogMsg("load www " + Name + " use time: " + LoadTime);
		}
	}
}
