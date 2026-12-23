using UnityEngine;

// Small FPS / ping counter in the top-left corner (setting in DlgExtraSetting).
public class SamStatsOverlay : MonoBehaviour
{
	private static SamStatsOverlay sInstance;

	private float mAccumTime;

	private int mAccumFrames;

	private int mFps;

	private string mText = string.Empty;

	private GUIStyle mStyle;

	private GUIStyle mShadowStyle;

	public static void Sync(bool show)
	{
		if (show)
		{
			if (sInstance == null)
			{
				GameObject gameObject = new GameObject("SamStatsOverlay");
				Object.DontDestroyOnLoad(gameObject);
				sInstance = gameObject.AddComponent<SamStatsOverlay>();
			}
		}
		else if (sInstance != null)
		{
			Object.Destroy(sInstance.gameObject);
			sInstance = null;
		}
	}

	private void Update()
	{
		mAccumTime += Time.unscaledDeltaTime;
		mAccumFrames++;
		if (mAccumTime >= 0.5f)
		{
			mFps = Mathf.RoundToInt((float)mAccumFrames / mAccumTime);
			mAccumTime = 0f;
			mAccumFrames = 0;
			int num = -1;
			UEGame game = UEGlobal.GetGame();
			if (game != null && game.LocalInfo != null)
			{
				num = Mathf.RoundToInt(game.LocalInfo.Ping);
			}
			mText = (num > 0) ? string.Format("FPS {0}   Ping {1} ms", mFps, num) : string.Format("FPS {0}", mFps);
		}
	}

	// Same offset as the right-anchored HUD gets for a screen cutout (see UIAnchor.IsUseSafeArea, notch setting).
	private static float GetRightInset()
	{
		int notchMode = SamClientSettings.NotchMode;
		if (notchMode == SamClientSettings.NOTCH_OFF)
		{
			return 0f;
		}
		if (notchMode == SamClientSettings.NOTCH_SIDE && UEPlatform.UEPlatformUtil.GetDeviceOrientation())
		{
			// Cutout on the left: the game only moves the left side.
			return 0f;
		}
		return Mathf.Max(0f, ((float)Screen.width - (float)UEUITools.GetScreenSafeWidth()) * 0.5f);
	}

	private void OnGUI()
	{
		if (string.IsNullOrEmpty(mText) || SamPcHotkeys.UiHidden)
		{
			return;
		}
		int fontSize = Mathf.Max(12, Mathf.RoundToInt((float)Screen.height / 768f * 15f));
		if (mStyle == null || mStyle.fontSize != fontSize)
		{
			mStyle = new GUIStyle(GUI.skin.label);
			mStyle.fontSize = fontSize;
			mStyle.fontStyle = FontStyle.Bold;
			mStyle.normal.textColor = new Color(0.4f, 1f, 0.4f, 1f);
			mStyle.alignment = TextAnchor.LowerRight;
			mShadowStyle = new GUIStyle(mStyle);
			mShadowStyle.normal.textColor = new Color(0f, 0f, 0f, 0.85f);
		}
		float num = (float)fontSize * 18f;
		float num2 = (float)fontSize * 2f;
		Rect position = new Rect((float)Screen.width - num - 8f - GetRightInset(), (float)Screen.height - num2 - 2f, num, num2);
		GUI.Label(new Rect(position.x + 1f, position.y + 1f, position.width, position.height), mText, mShadowStyle);
		GUI.Label(position, mText, mStyle);
	}

	private void OnDestroy()
	{
		if (sInstance == this)
		{
			sInstance = null;
		}
	}
}
