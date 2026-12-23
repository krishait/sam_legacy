using UnityEngine;

namespace YunvaDirFlow
{
	public class AndroidInterface : MonoBehaviour
	{
		private AndroidJavaObject _plugin;

		public AndroidInterface()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				_plugin = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			}
#endif
		}

		public void YvDirFlowInitWithAppId(string appid, string gameObjectName)
		{
			if (_plugin != null)
			{
				_plugin.Call("YvDirFlowInitWithAppId", appid, gameObjectName);
			}
		}

		public void startWeb()
		{
			if (_plugin != null)
			{
				_plugin.Call("startWeb");
			}
		}

		public void queryNotification()
		{
			if (_plugin != null)
			{
				_plugin.Call("queryNotification");
			}
		}
	}
}
