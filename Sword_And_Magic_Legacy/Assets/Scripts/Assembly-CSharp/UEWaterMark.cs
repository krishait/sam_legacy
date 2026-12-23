using UEEngine;
using UnityEngine;

public class UEWaterMark
{
	public static string ScreenShotPath = UEEngineRoot.PersistentDataPath + "/ScreenShot";

	public const string SCREEN_SHOT_FULL_NAME = "ScreenShotFull.jpg";

	public const string SCREEN_SHOT_CAMERA_NAME = "ScreenShotCamera.jpg";

	public const string SCREEN_SHOT_WATERMARK_NAME = "ScreenShotOnlyWaterMark.jpg";

	public const string SCREEN_SHOT_SHARE_NAME = "ScreenShotShare.jpg";

	private const string WATER_MARK_PATH_FLEX = "Interface&Dialog&WaterMark&UEWaterMarkFlex";

	private const string WATER_MARK_PATH_FIXED = "Interface&Dialog&WaterMark&UEWaterMarkFixed";

	private const string WATER_MARK_PATH_SHARE = "Interface&Dialog&WaterMark&UEScreenshotUI";

	private static GameObject mInstanceFlex;

	private static GameObject mInstanceFixed;

	private static UEScreenshotUI mShareUI;

	private static UECounter mShareCounter;

	public static Camera GetCamera(UEWaterMarkType type)
	{
		switch (type)
		{
		case UEWaterMarkType.WMT_FIXED:
			if (null == mInstanceFixed)
			{
				return null;
			}
			return mInstanceFixed.GetComponentInChildren<Camera>();
		case UEWaterMarkType.WMT_SHARE:
			if (null == mShareUI)
			{
				CreateWaterMarkShare();
			}
			if (mShareUI != null)
			{
				return mShareUI.CurCamera;
			}
			return null;
		case UEWaterMarkType.WMT_FLEX:
			if (null == mInstanceFlex)
			{
				return null;
			}
			return mInstanceFlex.GetComponentInChildren<Camera>();
		default:
			return null;
		}
	}

	public static string GetScreenShotPathName(UEConfig.ScreenShotType type)
	{
		string text = string.Empty;
		switch (type)
		{
		case UEConfig.ScreenShotType.SST_FULL:
			text = "ScreenShotFull.jpg";
			break;
		case UEConfig.ScreenShotType.SST_MAINCAMERA:
			text = "ScreenShotCamera.jpg";
			break;
		case UEConfig.ScreenShotType.SST_WATERMARK:
			text = "ScreenShotOnlyWaterMark.jpg";
			break;
		}
		return ScreenShotPath + "/" + text;
	}

	public static GameObject CreateWaterMarkFixed()
	{
		GameObject prefab = UEUITools.GetPrefab("Interface&Dialog&WaterMark&UEWaterMarkFixed");
		if (prefab == null)
		{
			UELogMan.LogError("cannot find ui path : UEWaterMark");
			return null;
		}
		if (null != mInstanceFixed)
		{
			Object.Destroy(mInstanceFixed);
			mInstanceFixed = null;
		}
		mInstanceFixed = UEMonoTools.Instantiate(prefab) as GameObject;
		if (mInstanceFixed == null)
		{
			return null;
		}
		NGUITools.SetLayer(mInstanceFixed, 22);
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		Transform transform = mInstanceFixed.transform.Find("Offset/SvrName");
		if (transform != null)
		{
			UILabel component = transform.GetComponent<UILabel>();
			if (component != null)
			{
				component.text = UEGlobal.GetCurServerName();
			}
		}
		Transform transform2 = mInstanceFixed.transform.Find("Offset/Mycode");
		if (transform2 != null)
		{
			UILabel component2 = transform2.GetComponent<UILabel>();
			if (component2 != null)
			{
				component2.text = UEGlobal.GetHostPlayerID().ToString();
			}
		}
		return mInstanceFixed;
	}

	public static GameObject CreateWaterMarkFlex(string contents)
	{
		GameObject prefab = UEUITools.GetPrefab("Interface&Dialog&WaterMark&UEWaterMarkFlex");
		if (prefab == null)
		{
			UELogMan.LogError("cannot find ui path : UEWaterMark");
			return null;
		}
		if (null != mInstanceFlex)
		{
			Object.Destroy(mInstanceFlex);
			mInstanceFlex = null;
		}
		mInstanceFlex = UEMonoTools.Instantiate(prefab) as GameObject;
		if (mInstanceFlex == null)
		{
			return null;
		}
		NGUITools.SetLayer(mInstanceFlex, 15);
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		Transform transform = mInstanceFlex.transform.Find("Offset/SvrName");
		if (transform != null)
		{
			UILabel component = transform.GetComponent<UILabel>();
			if (component != null)
			{
				component.text = UEGlobal.GetCurServerName();
			}
		}
		Transform transform2 = mInstanceFlex.transform.Find("Offset/Mycode");
		if (transform2 != null)
		{
			UILabel component2 = transform2.GetComponent<UILabel>();
			if (component2 != null)
			{
				component2.text = UEGlobal.GetHostPlayerID().ToString();
			}
		}
		return mInstanceFlex;
	}

	public static void CreateWaterMarkShare()
	{
		if (mShareUI != null)
		{
			return;
		}
		GameObject prefab = UEUITools.GetPrefab("Interface&Dialog&WaterMark&UEScreenshotUI");
		if (prefab == null)
		{
			UELogMan.LogError("cannot find ui path : UEWaterMark");
		}
		GameObject gameObject = UEMonoTools.Instantiate(prefab) as GameObject;
		if (gameObject != null)
		{
			NGUITools.SetLayer(gameObject, 22);
			mShareUI = gameObject.GetComponent<UEScreenshotUI>();
			if (mShareUI != null)
			{
				Object.DontDestroyOnLoad(gameObject);
			}
		}
	}

	public static UEScreenshotUI GetShareUI()
	{
		if (mShareUI == null)
		{
			CreateWaterMarkShare();
		}
		return mShareUI;
	}

	public static void CheckScreenShot(uint deltime)
	{
		if (mShareCounter == null)
		{
			mShareCounter = new UECounter();
			mShareCounter.period = 500u;
		}
		else
		{
			if (!mShareCounter.IncCounter(deltime))
			{
				return;
			}
			mShareCounter.Reset();
			SDKMan instance = SDKMan.GetInstance();
			if (!(instance != null) || string.IsNullOrEmpty(instance.ScreenShotUrl))
			{
				return;
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer == null)
			{
				instance.ScreenShotUrl = null;
				return;
			}
			if (UEGlobal.GetUIMan() == null)
			{
				instance.ScreenShotUrl = null;
				return;
			}
			DlgLoading dialog = UEGlobal.GetUIMan().GetDialog<DlgLoading>();
			if (!(dialog != null) || !dialog.IsShow())
			{
				DlgSharePictures dlgSharePictures = UEGlobal.GetUIMan().OpenDialog<DlgSharePictures>();
				if (dlgSharePictures != null)
				{
					dlgSharePictures.CaptureByPath(instance.ScreenShotUrl);
				}
				instance.ScreenShotUrl = null;
			}
		}
	}
}
