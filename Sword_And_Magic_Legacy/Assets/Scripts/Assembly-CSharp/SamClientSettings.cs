using System;
using System.Collections.Generic;
using UnityEngine;

// Client-only settings for the "Sound & FPS" tab (DlgExtraSetting).
// Stored in PlayerPrefs. Music / sound volumes live in UEConfig.SysSet.
public static class SamClientSettings
{
	private const string KEY_FPS = "SamFpsIndex";

	private const string KEY_VOICE_VOLUME = "SamVoiceVolume";

	private const string KEY_DISABLE_ROSES = "SamDisableRoseEffect";

	private const string KEY_UI_SCALE = "SamUiScaleIndex";

	private const string KEY_SHOW_STATS = "SamShowStats";

	private const string KEY_PLAYER_SHOW = "SamPlayerShowIndex";

	private const string KEY_HIDE_OTHER_EFFECTS = "SamHideOtherEffects";

	private const string KEY_HIDE_OTHER_NAMES = "SamHideOtherNames";

	private const string KEY_ANTI_ALIASING = "SamAntiAliasing";

	private const string KEY_HIDE_OWN_NAMES = "SamHideOwnNames";

	private const string KEY_NO_CAMERA_SHAKE = "SamNoCameraShake";

	private const string KEY_MUTE_BACKGROUND = "SamMuteInBackground";

	private const string KEY_BG_FPS = "SamBgFpsIndex";

	private const string KEY_NOTCH_MODE = "SamNotchMode";

	// Interface offset for screen cutouts: original (only the cutout side), both sides, off.
	public const int NOTCH_SIDE = 0;

	public const int NOTCH_BOTH = 1;

	public const int NOTCH_OFF = 2;

	// 0 = unlimited
	public static readonly int[] FpsValues = new int[5] { 30, 60, 90, 120, 0 };

	public const int DEFAULT_FPS_INDEX = 1;

	// percent
	public static readonly int[] UiScaleValues = new int[5] { 80, 90, 100, 110, 120 };

	public const int DEFAULT_UI_SCALE_INDEX = 2;

	// 0 = "auto" (taken from graphics quality)
	public static readonly int[] PlayerShowValues = new int[6] { 0, 5, 10, 20, 30, 50 };

	// 0 = no limit
	public static readonly int[] BgFpsValues = new int[4] { 0, 10, 15, 30 };

	private const int BASE_UI_HEIGHT = 768;

	private static bool sLoaded;

	private static int sFpsIndex = DEFAULT_FPS_INDEX;

	private static float sVoiceVolume = 1f;

	private static bool sDisableRoseEffect;

	private static int sUiScaleIndex = DEFAULT_UI_SCALE_INDEX;

	private static bool sShowStats;

	private static int sPlayerShowIndex;

	private static bool sHideOtherEffects;

	private static bool sHideOtherNames;

	private static bool sHideOwnNames;

	private static int sAntiAliasing;

	private static bool sNoCameraShake;

	private static bool sMuteInBackground;

	private static int sBgFpsIndex;

	private static int sNotchMode;

	private static bool sFocused = true;

	private static float sNextEnforceTime;

	private static int sCachedRefreshRate;

	private static void EnsureLoaded()
	{
		if (sLoaded)
		{
			return;
		}
		sLoaded = true;
		try
		{
			sFpsIndex = Mathf.Clamp(PlayerPrefs.GetInt(KEY_FPS, DEFAULT_FPS_INDEX), 0, FpsValues.Length - 1);
			sVoiceVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KEY_VOICE_VOLUME, 1f));
			sDisableRoseEffect = PlayerPrefs.GetInt(KEY_DISABLE_ROSES, 0) != 0;
			sUiScaleIndex = Mathf.Clamp(PlayerPrefs.GetInt(KEY_UI_SCALE, DEFAULT_UI_SCALE_INDEX), 0, UiScaleValues.Length - 1);
			sShowStats = PlayerPrefs.GetInt(KEY_SHOW_STATS, 0) != 0;
			sPlayerShowIndex = Mathf.Clamp(PlayerPrefs.GetInt(KEY_PLAYER_SHOW, 0), 0, PlayerShowValues.Length - 1);
			sHideOtherEffects = PlayerPrefs.GetInt(KEY_HIDE_OTHER_EFFECTS, 0) != 0;
			sHideOtherNames = PlayerPrefs.GetInt(KEY_HIDE_OTHER_NAMES, 0) != 0;
			sHideOwnNames = PlayerPrefs.GetInt(KEY_HIDE_OWN_NAMES, 0) != 0;
			sAntiAliasing = Mathf.Clamp(PlayerPrefs.GetInt(KEY_ANTI_ALIASING, 0), 0, 3);
			sNoCameraShake = PlayerPrefs.GetInt(KEY_NO_CAMERA_SHAKE, 0) != 0;
			sMuteInBackground = PlayerPrefs.GetInt(KEY_MUTE_BACKGROUND, 0) != 0;
			sBgFpsIndex = Mathf.Clamp(PlayerPrefs.GetInt(KEY_BG_FPS, 0), 0, BgFpsValues.Length - 1);
			sNotchMode = Mathf.Clamp(PlayerPrefs.GetInt(KEY_NOTCH_MODE, NOTCH_SIDE), NOTCH_SIDE, NOTCH_OFF);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SamClientSettings] load error: " + ex.Message);
		}
	}

	private static void Save()
	{
		try
		{
			PlayerPrefs.SetInt(KEY_FPS, sFpsIndex);
			PlayerPrefs.SetFloat(KEY_VOICE_VOLUME, sVoiceVolume);
			PlayerPrefs.SetInt(KEY_DISABLE_ROSES, sDisableRoseEffect ? 1 : 0);
			PlayerPrefs.SetInt(KEY_UI_SCALE, sUiScaleIndex);
			PlayerPrefs.SetInt(KEY_SHOW_STATS, sShowStats ? 1 : 0);
			PlayerPrefs.SetInt(KEY_PLAYER_SHOW, sPlayerShowIndex);
			PlayerPrefs.SetInt(KEY_HIDE_OTHER_EFFECTS, sHideOtherEffects ? 1 : 0);
			PlayerPrefs.SetInt(KEY_HIDE_OTHER_NAMES, sHideOtherNames ? 1 : 0);
			PlayerPrefs.SetInt(KEY_HIDE_OWN_NAMES, sHideOwnNames ? 1 : 0);
			PlayerPrefs.SetInt(KEY_ANTI_ALIASING, sAntiAliasing);
			PlayerPrefs.SetInt(KEY_NO_CAMERA_SHAKE, sNoCameraShake ? 1 : 0);
			PlayerPrefs.SetInt(KEY_MUTE_BACKGROUND, sMuteInBackground ? 1 : 0);
			PlayerPrefs.SetInt(KEY_BG_FPS, sBgFpsIndex);
			PlayerPrefs.SetInt(KEY_NOTCH_MODE, sNotchMode);
			PlayerPrefs.Save();
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SamClientSettings] save error: " + ex.Message);
		}
	}

	// ---------------- FPS ----------------

	public static int FpsIndex
	{
		get
		{
			EnsureLoaded();
			return sFpsIndex;
		}
		set
		{
			EnsureLoaded();
			sFpsIndex = Mathf.Clamp(value, 0, FpsValues.Length - 1);
			Save();
			ApplyFps();
		}
	}

	public static int BgFpsIndex
	{
		get
		{
			EnsureLoaded();
			return sBgFpsIndex;
		}
		set
		{
			EnsureLoaded();
			sBgFpsIndex = Mathf.Clamp(value, 0, BgFpsValues.Length - 1);
			Save();
			ApplyFps();
		}
	}

	private static int GetDisplayRefreshRate()
	{
		if (sCachedRefreshRate <= 0)
		{
			try
			{
				sCachedRefreshRate = (int)Math.Round(Screen.currentResolution.refreshRateRatio.value);
			}
			catch (Exception)
			{
			}
			if (sCachedRefreshRate < 60)
			{
				sCachedRefreshRate = 120;
			}
		}
		return sCachedRefreshRate;
	}

	public static int GetTargetFrameRate()
	{
		if (!sFocused)
		{
			int num = BgFpsValues[BgFpsIndex];
			if (num > 0)
			{
				return num;
			}
		}
		int num2 = FpsValues[FpsIndex];
		if (num2 > 0)
		{
			return num2;
		}
		if (Application.isMobilePlatform)
		{
			// On mobile -1 means "platform default" (usually 30), so use the display refresh rate.
			return GetDisplayRefreshRate();
		}
		return -1;
	}

	public static void ApplyFps()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = GetTargetFrameRate();
	}

	// Called from UEConfig.Tick: re-applies the chosen FPS if something else changed it.
	public static void EnforceFps()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup < sNextEnforceTime)
		{
			return;
		}
		sNextEnforceTime = realtimeSinceStartup + 2f;
		// OnApplicationFocus can be missed (alt-tab during loading, editor), resync with the real focus state.
		if (sFocused != Application.isFocused)
		{
			OnFocusChanged(Application.isFocused);
		}
		SamPerfDump.Ensure();
		if (Application.targetFrameRate != GetTargetFrameRate() || QualitySettings.vSyncCount != 0)
		{
			ApplyFps();
		}
		SamStatsOverlay.Sync(ShowStats);
		ApplyAntiAliasing();
	}

	// ---------------- Focus / background ----------------

	public static bool MuteInBackground
	{
		get
		{
			EnsureLoaded();
			return sMuteInBackground;
		}
		set
		{
			EnsureLoaded();
			sMuteInBackground = value;
			Save();
			ApplyBackgroundAudio();
		}
	}

	// Called from UEMainFrame.OnApplicationFocus
	public static void OnFocusChanged(bool focus)
	{
		sFocused = focus;
		ApplyFps();
		ApplyBackgroundAudio();
	}

	private static void ApplyBackgroundAudio()
	{
		AudioListener.pause = !sFocused && MuteInBackground;
	}

	// ---------------- Volumes / roses ----------------

	public static float VoiceVolume
	{
		get
		{
			EnsureLoaded();
			return sVoiceVolume;
		}
		set
		{
			EnsureLoaded();
			sVoiceVolume = Mathf.Clamp01(value);
			if (YunvaMan._instance != null)
			{
				YunvaMan._instance.ApplyVoiceVolume();
			}
		}
	}

	public static void SaveVoiceVolume()
	{
		EnsureLoaded();
		Save();
	}

	public static bool DisableRoseEffect
	{
		get
		{
			EnsureLoaded();
			return sDisableRoseEffect;
		}
		set
		{
			EnsureLoaded();
			sDisableRoseEffect = value;
			Save();
		}
	}

	// ---------------- Interface / graphics ----------------

	public static int UiScaleIndex
	{
		get
		{
			EnsureLoaded();
			return sUiScaleIndex;
		}
		set
		{
			EnsureLoaded();
			sUiScaleIndex = Mathf.Clamp(value, 0, UiScaleValues.Length - 1);
			Save();
		}
	}

	// Used by DlgRoot.CreateRoot (applied on game start).
	// The UI scale option was removed (2026-11-04): the game layout only works at 100%,
	// so a value saved earlier is ignored and the original height is always used.
	public static int GetUiManualHeight()
	{
		return BASE_UI_HEIGHT;
	}

	public static bool ShowStats
	{
		get
		{
			EnsureLoaded();
			return sShowStats;
		}
		set
		{
			EnsureLoaded();
			sShowStats = value;
			Save();
			SamStatsOverlay.Sync(sShowStats);
		}
	}

	public static int PlayerShowIndex
	{
		get
		{
			EnsureLoaded();
			return sPlayerShowIndex;
		}
		set
		{
			EnsureLoaded();
			sPlayerShowIndex = Mathf.Clamp(value, 0, PlayerShowValues.Length - 1);
			Save();
		}
	}

	// Used by UEPlayerMan.UpdatePlayerInRange; qualityValue comes from the graphics level.
	public static int GetPlayerMaxShowNum(int qualityValue)
	{
		int num = PlayerShowValues[PlayerShowIndex];
		return (num > 0) ? num : qualityValue;
	}

	public static bool HideOtherEffects
	{
		get
		{
			EnsureLoaded();
			return sHideOtherEffects;
		}
		set
		{
			EnsureLoaded();
			sHideOtherEffects = value;
			Save();
		}
	}

	public static bool HideOtherNames
	{
		get
		{
			EnsureLoaded();
			return sHideOtherNames;
		}
		set
		{
			EnsureLoaded();
			sHideOtherNames = value;
			Save();
		}
	}

	public static int NotchMode
	{
		get
		{
			EnsureLoaded();
			return sNotchMode;
		}
		set
		{
			EnsureLoaded();
			int num = Mathf.Clamp(value, NOTCH_SIDE, NOTCH_OFF);
			if (num != sNotchMode)
			{
				sNotchMode = num;
				Save();
				ApplyNotchMode();
			}
		}
	}

	// Re-anchors the interface right away: resizes the safe-area anchor widgets and re-runs every UIAnchor.
	public static void ApplyNotchMode()
	{
		try
		{
			UEUITools.ResetScreenSafeWidthHeight();
			DlgRoot root = UnityEngine.Object.FindAnyObjectByType<DlgRoot>();
			if (root != null)
			{
				root.ResetAnchorWidgetSize();
			}
			UIAnchor[] anchors = UnityEngine.Object.FindObjectsByType<UIAnchor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int i = 0; i < anchors.Length; i++)
			{
				if (anchors[i] != null && anchors[i].Adapt_Type != UIAnchor.AdaptType.Screen)
				{
					anchors[i].Update();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[SamClientSettings] notch apply error: " + ex.Message);
		}
	}

	// 0 = off, 1 = FXAA, 2 = MSAA 2x, 3 = MSAA 4x
	public static int AntiAliasing
	{
		get
		{
			EnsureLoaded();
			return sAntiAliasing;
		}
		set
		{
			EnsureLoaded();
			sAntiAliasing = Mathf.Clamp(value, 0, 3);
			Save();
			ApplyAntiAliasing();
		}
	}

	public static void ApplyAntiAliasing()
	{
		int antiAliasing = AntiAliasing;
		int num = (antiAliasing == 2) ? 2 : ((antiAliasing == 3) ? 4 : 0);
		if (QualitySettings.antiAliasing != num)
		{
			QualitySettings.antiAliasing = num;
		}
		Camera camera = null;
		try
		{
			if (UEEngine.UEEngineRoot.UECamera != null)
			{
				camera = UEEngine.UEEngineRoot.UECamera.Camera;
			}
		}
		catch (Exception)
		{
		}
		if (camera == null)
		{
			return;
		}
		if (num > 0)
		{
			camera.allowMSAA = true;
		}
		SamFXAA samFXAA = camera.GetComponent<SamFXAA>();
		bool flag = antiAliasing == 1 && SamFXAA.GetShader() != null;
		if (flag && samFXAA == null)
		{
			samFXAA = camera.gameObject.AddComponent<SamFXAA>();
		}
		if (samFXAA != null && samFXAA.enabled != flag)
		{
			samFXAA.enabled = flag;
		}
	}

	public static bool HideOwnNames
	{
		get
		{
			EnsureLoaded();
			return sHideOwnNames;
		}
		set
		{
			EnsureLoaded();
			sHideOwnNames = value;
			Save();
		}
	}

	public static bool NoCameraShake
	{
		get
		{
			EnsureLoaded();
			return sNoCameraShake;
		}
		set
		{
			EnsureLoaded();
			sNoCameraShake = value;
			Save();
		}
	}

	// ---------------- Screen (PC) ----------------

	public static bool IsDesktop()
	{
		return !Application.isMobilePlatform;
	}

	// 0 = windowed, 1 = borderless window, 2 = exclusive full screen
	public static int GetScreenModeIndex()
	{
		switch (Screen.fullScreenMode)
		{
		case FullScreenMode.Windowed:
			return 0;
		case FullScreenMode.ExclusiveFullScreen:
			return 2;
		default:
			return 1;
		}
	}

	public static void SetScreenModeIndex(int index)
	{
		FullScreenMode fullScreenMode;
		switch (index)
		{
		case 0:
			fullScreenMode = FullScreenMode.Windowed;
			break;
		case 2:
			fullScreenMode = FullScreenMode.ExclusiveFullScreen;
			break;
		default:
			fullScreenMode = FullScreenMode.FullScreenWindow;
			break;
		}
		int width = Screen.width;
		int height = Screen.height;
		if (fullScreenMode != FullScreenMode.Windowed)
		{
			// Full screen modes use the monitor resolution by default.
			width = Screen.currentResolution.width;
			height = Screen.currentResolution.height;
		}
		Screen.SetResolution(width, height, fullScreenMode);
	}

	public static List<Vector2Int> GetResolutions()
	{
		List<Vector2Int> list = new List<Vector2Int>();
		Resolution[] resolutions = Screen.resolutions;
		for (int i = 0; i < resolutions.Length; i++)
		{
			Vector2Int item = new Vector2Int(resolutions[i].width, resolutions[i].height);
			if (item.x >= 800 && item.y >= 600 && !list.Contains(item))
			{
				list.Add(item);
			}
		}
		list.Sort((Vector2Int a, Vector2Int b) => (a.x != b.x) ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
		return list;
	}

	public static void StepResolution(int dir)
	{
		List<Vector2Int> resolutions = GetResolutions();
		if (resolutions.Count == 0)
		{
			return;
		}
		Vector2Int item = new Vector2Int(Screen.width, Screen.height);
		int num = resolutions.IndexOf(item);
		if (num < 0)
		{
			// Not in the list: find the nearest by width.
			num = 0;
			for (int i = 0; i < resolutions.Count; i++)
			{
				if (resolutions[i].x <= Screen.width)
				{
					num = i;
				}
			}
			if (dir < 0)
			{
				dir = 0;
			}
		}
		num = Mathf.Clamp(num + dir, 0, resolutions.Count - 1);
		Screen.SetResolution(resolutions[num].x, resolutions[num].y, Screen.fullScreenMode);
	}
}
