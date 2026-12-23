using System;

namespace UEEngine
{
	public class AssetCallBack
	{
		public string AssetName;

		public Action<string, object> Callback;

		public Action SceneCallBack;

		public LOADPRIORITY Priority = LOADPRIORITY.NORMAL;

		public ASSET_STAY_TYPE StayType;

		public LOAD_ASYNC AsyncType;

		public void ReleaseCallBack(Action<string, object> callback)
		{
			if (callback != null)
			{
				Callback = (Action<string, object>)Delegate.Remove(Callback, callback);
			}
		}
	}
}
