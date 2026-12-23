using UnityEngine;

// Keeps the game in sticky immersive fullscreen on Android.
// Some older devices (Android 8-10 and OEM skins) bring the navigation bar back
// after resume, focus change, the soft keyboard, SDK dialogs or Screen.SetResolution,
// and Unity does not hide it again. This re-applies the flags whenever that can happen.
public class AndroidImmersiveMode : MonoBehaviour
{
#if UNITY_ANDROID && !UNITY_EDITOR
	// View.SYSTEM_UI_FLAG_* (API 19+)
	private const int FLAG_LAYOUT_STABLE = 0x100;
	private const int FLAG_LAYOUT_HIDE_NAVIGATION = 0x200;
	private const int FLAG_LAYOUT_FULLSCREEN = 0x400;
	private const int FLAG_HIDE_NAVIGATION = 0x2;
	private const int FLAG_FULLSCREEN = 0x4;
	private const int FLAG_IMMERSIVE_STICKY = 0x1000;
	private const int IMMERSIVE_FLAGS = FLAG_LAYOUT_STABLE | FLAG_LAYOUT_HIDE_NAVIGATION | FLAG_LAYOUT_FULLSCREEN | FLAG_HIDE_NAVIGATION | FLAG_FULLSCREEN | FLAG_IMMERSIVE_STICKY;

	// WindowManager.LayoutParams.FLAG_FULLSCREEN
	private const int WINDOW_FLAG_FULLSCREEN = 0x400;

	// WindowInsetsController.BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE (API 30+)
	private const int BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE = 2;

	private static AndroidImmersiveMode sInstance;

	private int mSdkInt;
	private float mApplyAt = -1f;
	private int mPendingRepeats;
	private bool mKeyboardWasVisible;
	private volatile bool mBarsShown;
	private bool mListenerSet;

	private class VisibilityListener : AndroidJavaProxy
	{
		private readonly AndroidImmersiveMode mOwner;

		public VisibilityListener(AndroidImmersiveMode owner)
			: base("android.view.View$OnSystemUiVisibilityChangeListener")
		{
			mOwner = owner;
		}

		// Called on the Android UI thread: only set a flag, Update() does the work.
		public void onSystemUiVisibilityChange(int visibility)
		{
			if ((visibility & FLAG_HIDE_NAVIGATION) == 0)
			{
				mOwner.mBarsShown = true;
			}
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		if (sInstance != null)
		{
			return;
		}
		GameObject go = new GameObject("AndroidImmersiveMode");
		Object.DontDestroyOnLoad(go);
		sInstance = go.AddComponent<AndroidImmersiveMode>();
	}

	private void Awake()
	{
		try
		{
			using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
			{
				mSdkInt = version.GetStatic<int>("SDK_INT");
			}
		}
		catch (System.Exception e)
		{
			Debug.LogWarning("AndroidImmersiveMode: " + e.Message);
		}
		Schedule(0f, 3);
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			Schedule(0f, 3);
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (!paused)
		{
			Schedule(0f, 3);
		}
	}

	// Apply now, then repeat a few times: some devices reset the flags shortly after resume.
	private void Schedule(float delay, int repeats)
	{
		float at = Time.realtimeSinceStartup + delay;
		if (mApplyAt < 0f || at < mApplyAt)
		{
			mApplyAt = at;
		}
		if (repeats > mPendingRepeats)
		{
			mPendingRepeats = repeats;
		}
	}

	private void Update()
	{
		bool keyboardVisible = TouchScreenKeyboard.visible;
		if (mKeyboardWasVisible && !keyboardVisible)
		{
			Schedule(0.3f, 2);
		}
		mKeyboardWasVisible = keyboardVisible;

		if (mBarsShown)
		{
			mBarsShown = false;
			if (!keyboardVisible)
			{
				Schedule(1f, 1);
			}
		}

		if (mApplyAt >= 0f && Time.realtimeSinceStartup >= mApplyAt)
		{
			Apply();
			if (mPendingRepeats > 0)
			{
				mPendingRepeats--;
				mApplyAt = Time.realtimeSinceStartup + 1f;
			}
			else
			{
				mApplyAt = -1f;
			}
		}
	}

	private void Apply()
	{
		try
		{
			using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
				if (activity == null)
				{
					return;
				}
				activity.Call("runOnUiThread", new AndroidJavaRunnable(delegate
				{
					ApplyOnUiThread(activity);
				}));
			}
		}
		catch (System.Exception e)
		{
			Debug.LogWarning("AndroidImmersiveMode: " + e.Message);
		}
	}

	private void ApplyOnUiThread(AndroidJavaObject activity)
	{
		try
		{
			using (AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow"))
			{
				if (window == null)
				{
					return;
				}
				window.Call("addFlags", WINDOW_FLAG_FULLSCREEN);
				using (AndroidJavaObject decorView = window.Call<AndroidJavaObject>("getDecorView"))
				{
					if (decorView == null)
					{
						return;
					}
					// Works on every API level we support; on 30+ it is the legacy path, kept as a fallback.
					decorView.Call("setSystemUiVisibility", IMMERSIVE_FLAGS);
					if (!mListenerSet)
					{
						decorView.Call("setOnSystemUiVisibilityChangeListener", new VisibilityListener(this));
						mListenerSet = true;
					}
				}
				if (mSdkInt >= 30)
				{
					using (AndroidJavaObject controller = window.Call<AndroidJavaObject>("getInsetsController"))
					using (AndroidJavaClass insetsType = new AndroidJavaClass("android.view.WindowInsets$Type"))
					{
						if (controller != null)
						{
							controller.Call("setSystemBarsBehavior", BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE);
							controller.Call("hide", insetsType.CallStatic<int>("systemBars"));
						}
					}
				}
			}
		}
		catch (System.Exception e)
		{
			Debug.LogWarning("AndroidImmersiveMode: " + e.Message);
		}
	}
#endif
}
