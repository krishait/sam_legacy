using System;

using System.Net.Sockets;

using HttpProc;

using UEEngine;

using UnityEngine;



namespace UEPlatform

{

	public class UEPlatformUtil : MonoBehaviour

	{

		public DownloadCallBack downloadProgressCallback;



		public Action<bool> downloadCompleteCallback;



		private int mStatusBarHeight;



		private static UEPlatformUtil mInstance;



		private static GameObject mUtilObj;



		public StringsMap mLocalDevice;



		private static bool msIsInitedCurDeviceOrientation;



		private static bool msIsCurDeviceOrientationLandscapeLeft = true;



		private static Action msOnDeviceOrientationChangedCallback;



		public static UEPlatformUtil Get()

		{

			if (object.ReferenceEquals(mInstance, null))

			{

				if (mUtilObj == null)

				{

					mUtilObj = UEMonoTools.NewGameObject("PlatformUtil");

				}

				UnityEngine.Object.DontDestroyOnLoad(mUtilObj);

				mInstance = mUtilObj.AddComponent<UEPlatformUtil>();

			}

			return mInstance;

		}



		public static AndroidJavaObject GetJavaObject()

		{

			return SDKMan.GetInstance().GetJavaObject();

		}



#if UNITY_EDITOR || UNITY_WEBGL

		// Claude: stable fake MAC for the Editor, derived from this machine's device id.

		private static string EditorPseudoMac()

		{

			using (System.Security.Cryptography.MD5 md = System.Security.Cryptography.MD5.Create())

			{

				byte[] hash = md.ComputeHash(System.Text.Encoding.UTF8.GetBytes(SystemInfo.deviceUniqueIdentifier));

				return BitConverter.ToString(hash, 0, 6).Replace("-", string.Empty).ToLower();

			}

		}

#endif



		public static void Clear()

		{

			if (mUtilObj != null)

			{

				UEMonoTools.Destroy(mUtilObj, true);

				mUtilObj = null;

				mInstance = null;

			}

		}



		public void GetIpv6Address(string host, ref AddressFamily addressFamily, out string v6Address)

		{

			UELogMan.LogMsg("GetIpv6Address");

			addressFamily = AddressFamily.InterNetwork;

			v6Address = string.Empty;

		}



		private void DownloadProgressCallBack(string msg)

		{

			int result = 0;

			int.TryParse(msg, out result);

			UELogMan.LogMsg("DownloadProgressCallBack, msg = " + msg);

			if (downloadProgressCallback != null)

			{

				DownloadArgs e = new DownloadArgs

				{

					state = WORK_STATE.WORKING,

					curReceivedBytes = result

				};

				downloadProgressCallback(e);

				UELogMan.LogMsg("DownloadProgressCallBack finish");

			}

		}



		private void DownloadCompleteCallBack(string msg)

		{

			int result = 0;

			int.TryParse(msg, out result);

			if (downloadCompleteCallback != null)

			{

				downloadCompleteCallback(result == 1);

				downloadCompleteCallback = null;

			}

			downloadProgressCallback = null;

		}



		public bool DownloadSyn(string url, string fileName)

		{

			UELogMan.LogMsg("DownloadSyn, url = " + url + " filename = " + fileName);

			try

			{

			}

			catch (Exception ex)

			{

				UELogMan.LogError("DownloadSyn, e = " + ex.ToString());

			}

			return false;

		}



		public void DownloadAsyn(string url, string fileName, DownloadCallBack progressCallBack, Action<bool> completeCallBack)

		{

			UELogMan.LogMsg("DownloadAsyn, url = " + url + " filename = " + fileName);

			downloadProgressCallback = progressCallBack;

			downloadCompleteCallback = completeCallBack;

			try

			{

			}

			catch (Exception ex)

			{

				UELogMan.LogError("DownloadAsyn, e = " + ex.ToString());

			}

		}



		public void CancelDownloadAsyn()

		{

			UELogMan.LogMsg("CancelDownloadAsyn");

			try

			{

				downloadProgressCallback = null;

				downloadCompleteCallback = null;

			}

			catch (Exception ex)

			{

				UELogMan.LogError("CancelDownloadAsyn, e = " + ex.ToString());

			}

		}



		public void StopOrResumeJPush(bool stop)

		{

#if UNITY_EDITOR

			return; // Claude: Editor stub (no Android plugin)

#endif

			UELogMan.LogMsg("JPush stop ?: " + stop);

			if (stop)

			{

				try

				{

					GetJavaObject().CallStatic("StopPush");

					return;

				}

				catch (Exception ex)

				{

					UELogMan.LogError("StopJPush Exception: exception:" + ex.ToString());

					return;

				}

			}

			try

			{

				GetJavaObject().CallStatic("ResumePush");

			}

			catch (Exception ex2)

			{

				UELogMan.LogError("ResumeJPush Exception: exception:" + ex2.ToString());

			}

		}



		public double GetBatterLevel()

		{

			try

			{

			}

			catch (Exception ex)

			{

				UELogMan.LogError("GetBatterLevel, e = " + ex.ToString());

			}

			return 1.0;

		}



		public string GetDeviceName()

		{

#if UNITY_EDITOR || UNITY_WEBGL

			return SystemInfo.deviceModel; // Claude: Editor stub (no Android plugin)

#endif

			string text = string.Empty;

			try

			{

				text = GetJavaObject().CallStatic<string>("GetDeviceName", new object[0]);

				if (string.IsNullOrEmpty(text))

				{

					text = string.Empty;

				}

				UELogMan.LogWarning("SDK GET deviceName = " + text);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("GetDeviceName, e = " + ex.ToString());

			}

			return text;

		}



		public string GetOS()

		{

#if UNITY_EDITOR || UNITY_WEBGL

			return SystemInfo.operatingSystem; // Claude: Editor stub (no Android plugin)

#endif

			string text = string.Empty;

			try

			{

				text = GetJavaObject().CallStatic<string>("GetSystemVersion", new object[0]);

				if (string.IsNullOrEmpty(text))

				{

					text = string.Empty;

				}

				text = "Android OS " + text;

				UELogMan.LogWarning("SDK GET os = " + text);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("GetOS, e = " + ex.ToString());

			}

			return text;

		}



		public void RecoverBrightness()

		{

#if UNITY_EDITOR

			return; // Claude: Editor stub (no Android plugin)

#endif

			try

			{

				GetJavaObject().CallStatic("RecoverBrightness");

			}

			catch (Exception ex)

			{

				UELogMan.LogError("RecoverBrightness, e = " + ex.ToString());

			}

		}



		public void SetLowBrightness()

		{

#if UNITY_EDITOR

			return; // Claude: Editor stub (no Android plugin)

#endif

			try

			{

				GetJavaObject().CallStatic("SetLowBrightness", 10);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("SetLowBrightness, e = " + ex.ToString());

			}

		}



		public ulong GetCurResidentMemory()

		{

			ulong result = 0uL;

			try

			{

			}

			catch (Exception ex)

			{

				UELogMan.LogError("GetCurResidentMemory, e = " + ex.ToString());

			}

			return result;

		}



		public void CopyTextToSystemClipboard(string text)

		{

#if UNITY_EDITOR

			GUIUtility.systemCopyBuffer = text;

			return; // Claude: Editor stub (no Android plugin)

#endif

			try

			{

				GetJavaObject().CallStatic("CopyTextToClipboard", text);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("CopyTextToSystemClipboard, e = " + ex.ToString());

			}

		}



		public long GetTotalMemery()

		{

#if UNITY_EDITOR

			return (long)SystemInfo.systemMemorySize * 1024L * 1024L; // Claude: Editor stub (no Android plugin)

#endif

			long result = 0L;

			try

			{

				result = GetJavaObject().CallStatic<long>("GetTotalMemery", new object[0]);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("GetTotalMemery, e = " + ex.ToString());

			}

			return result;

		}



		public long GetUnUsedMemery()

		{

#if UNITY_EDITOR

			return (long)SystemInfo.systemMemorySize * 1024L * 1024L / 2L; // Claude: Editor stub (no Android plugin)

#endif

			long result = 0L;

			try

			{

				result = GetJavaObject().CallStatic<long>("GetUnUsedMemery", new object[0]);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("GetUnUsedMemery, e = " + ex.ToString());

			}

			return result;

		}



		public void LocalNotify(string message, DateTime dtutc, bool dayrepeat = false)

		{

#if UNITY_EDITOR

			return; // Claude: Editor stub (no Android plugin)

#endif

			if (UEGlobal.GetGame() == null || !UEGlobal.GetGame().SyncedServerTime || UEGlobal.GetConfig() == null || !UEGlobal.GetConfig().GameSet.isReceivePush)

			{

				return;

			}

			try

			{

				int num = (int)((dtutc.Ticks - DateTime.UtcNow.Ticks) / 10000000);

				if (num >= 0)

				{

					GetJavaObject().CallStatic("LocalNotify", "jymf", UEGlobal.GetString("NOTIFY_TITLE"), message, num, dayrepeat);

					UELogMan.LogMsg("AddedLocalNotify notify:" + message + " utc_date:" + dtutc.ToString() + " dayrepeat:" + dayrepeat);

				}

			}

			catch (Exception ex)

			{

				UELogMan.LogError("AddLocalNotify Exception, notify:" + message + " exception:" + ex.ToString());

			}

		}



		public void CancelLocalNotify()

		{

#if UNITY_EDITOR

			return; // Claude: Editor stub (no Android plugin)

#endif

			try

			{

				GetJavaObject().CallStatic("CancelLocalNotify");

			}

			catch (Exception ex)

			{

				UELogMan.LogError("CancelLocalNotify, e = " + ex.ToString());

			}

		}



		public string GetTextFromSystemClipboard()

		{

#if UNITY_EDITOR

			return GUIUtility.systemCopyBuffer; // Claude: Editor stub (no Android plugin)

#endif

			string result = string.Empty;

			try

			{

				result = GetJavaObject().CallStatic<string>("GetTextFromClipboard", new object[0]);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("CopyTextToSystemClipboard, e = " + ex.ToString());

			}

			return result;

		}



		public string GetMac()

		{

#if UNITY_EDITOR || UNITY_WEBGL

			return EditorPseudoMac(); // Claude: Editor stub (no Android plugin)

#endif

			string text = string.Empty;

			try

			{

				text = GetJavaObject().CallStatic<string>("GetMacAddress", new object[0]);

				if (!string.IsNullOrEmpty(text))

				{

					string text2 = text.Replace(":", string.Empty);

					text = text2.ToLower();

				}

				else

				{

					text = string.Empty;

				}

				UELogMan.LogWarning("SDK GET mac = " + text);

			}

			catch (Exception ex)

			{

				UELogMan.LogError("GetMac, e = " + ex.ToString());

			}

			return text;

		}



		public int GetScreenSafeWidth()

		{

			int deviceScreenHeight = GetDeviceScreenHeight();

			int reservedWidth = GetReservedWidth();

			return Screen.width - reservedWidth * 2;

		}



		private int GetReservedWidth()
		{
			if (Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor)
			{
				return 0;
			}
			// Settings > Sound & Graphics > notch offset "Off": the interface uses the whole screen.
			if (SamClientSettings.NotchMode == SamClientSettings.NOTCH_OFF)
			{
				return 0;
			}

			// 1. Modern automatic safe area detection via Unity Screen.safeArea (works for ALL Android & iOS devices)
			Rect safeArea = Screen.safeArea;
			float leftMargin = safeArea.xMin;
			float rightMargin = (float)Screen.width - safeArea.xMax;
			int safeWidth = Mathf.RoundToInt(Mathf.Max(leftMargin, rightMargin));
			if (safeWidth > 0)
			{
				return safeWidth;
			}

			// 2. Legacy fallback for old 2018 devices
			string deviceName = GetDeviceName();
			string text = (deviceName.Contains(",") ? deviceName.Replace(",", "_") : ((!deviceName.Contains(" ")) ? deviceName : deviceName.Replace(" ", "_")));
			try
			{
				bool flag = IsLoadCutoutConfig();
				if (flag && mLocalDevice != null && mLocalDevice.GetString(text) != null)
				{
					int configNotchHight = GetConfigNotchHight(text);
					if (configNotchHight > 0)
					{
						return configNotchHight;
					}
					return GetStatusBarHeight();
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogError("GetDevice Exception: exception:" + ex.ToString());
			}

			return 0;
		}



		public int GetConfigNotchHight(string deviceName)

		{

			if (mLocalDevice == null)

			{

				return 0;

			}

			string text = mLocalDevice.GetString(deviceName);

			if (text == null || string.IsNullOrEmpty(text))

			{

				return 0;

			}

			string[] array = text.Split('_');

			if (array == null || array.Length < 3)

			{

				return 0;

			}

			string cutoutSize = array[0];

			string cutoutFullScreenHeight = array[2];

			return GetFtdCutoutSize(cutoutFullScreenHeight, cutoutSize);

		}



		public int GetFtdCutoutSize(string cutoutFullScreenHeight, string cutoutSize)

		{

			if (Convert.ToInt32(cutoutFullScreenHeight) - UEUITools.GetScreenOriHeight() > 100)

			{

				UELogMan.LogMsg("GetFtdCutoutSize:: " + Mathf.RoundToInt(Convert.ToInt32(cutoutSize) * UEUITools.GetScreenSafeHeight() / Convert.ToInt32(cutoutFullScreenHeight)));

				return Mathf.RoundToInt(Convert.ToInt32(cutoutSize) * UEUITools.GetScreenSafeHeight() / Convert.ToInt32(cutoutFullScreenHeight));

			}

			return Convert.ToInt32(cutoutSize);

		}



		private bool IsLoadCutoutConfig()

		{

			if (mLocalDevice == null)

			{

				mLocalDevice = new StringsMap();

			}

			if (mLocalDevice.LoadData("Assets&Resources&Config&Language&local_device_cutout.txt"))

			{

				UELogMan.LogMsg(":::::::::vivo X21A:::::::" + mLocalDevice.GetString("iPhone10_3"));

				return true;

			}

			return false;

		}



		public int GetScreenSafeHeight()

		{

			return Screen.height - GetReservedHeight();

		}



		private int GetReservedHeight()
		{
			if (Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor)
			{
				return 0;
			}
			if (SamClientSettings.NotchMode == SamClientSettings.NOTCH_OFF)
			{
				return 0;
			}

			Rect safeArea = Screen.safeArea;
			float bottomMargin = safeArea.yMin;
			float topMargin = (float)Screen.height - safeArea.yMax;
			int safeHeight = Mathf.RoundToInt(Mathf.Max(bottomMargin, topMargin));
			return safeHeight;
		}



		public static void ToggleDeviceOrientationChanged()

		{

			OnDeviceOrientationChanged(!msIsCurDeviceOrientationLandscapeLeft);

		}



		public static void OnDeviceOrientationChanged(bool isLandscapeLeft)

		{

			UELogMan.LogMsg("OnDeviceOrientationChanged::" + isLandscapeLeft);

			msIsCurDeviceOrientationLandscapeLeft = isLandscapeLeft;

			if (msOnDeviceOrientationChangedCallback != null)

			{

				msOnDeviceOrientationChangedCallback();

			}

		}



		public static void SetOnDeviceOrientationChangedCallback(Action callback)

		{

			msOnDeviceOrientationChangedCallback = callback;

		}



		public static bool GetDeviceOrientation()

		{

			if (!msIsInitedCurDeviceOrientation && SDKMan.GetInstance() != null)

			{

				msIsInitedCurDeviceOrientation = true;

				msIsCurDeviceOrientationLandscapeLeft = SDKMan.GetInstance().IsDeviceOrientationLandscapeLeft();

			}

			return msIsCurDeviceOrientationLandscapeLeft;

		}



		public int GetDeviceScreenWidth()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return Screen.width;
#else
			int result = 0;
			try
			{
				if (GetJavaObject() != null)
				{
					result = GetJavaObject().CallStatic<int>("SDKGetScreenWidth", new object[0]);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
			if (result <= 0)
			{
				result = Screen.width;
			}
			return result;
#endif
		}
		public int GetDeviceScreenHeight()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return Screen.height;
#else
			int result = 0;
			try
			{
				if (GetJavaObject() != null)
				{
					result = GetJavaObject().CallStatic<int>("SDKGetScreenHeight", new object[0]);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
			}
			if (result <= 0)
			{
				result = Screen.height;
			}
			return result;
#endif
		}
		public int GetStatusBarHeight()

		{

#if UNITY_EDITOR

			return 0; // Claude: Editor stub (no Android plugin)

#endif

			if (mStatusBarHeight <= 0)

			{

				try

				{

					mStatusBarHeight = GetJavaObject().CallStatic<int>("getStatusBarHeight", new object[0]);

				}

				catch (Exception ex)

				{

					UELogMan.LogException(ex);

				}

			}

			return mStatusBarHeight;

		}

	}

}

