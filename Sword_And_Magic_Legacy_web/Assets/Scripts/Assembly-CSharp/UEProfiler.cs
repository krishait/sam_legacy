using System.Collections.Generic;
using UEPlatform;
using UnityEngine;

public class UEProfiler : MonoBehaviour
{
	public const int DISP_FONT_SIZE = 16;

	public const int DISP_START_POS_X = 10;

	public const int DISP_START_POS_Y = 10;

	public const int DISP_COLUME_WIDTH = 300;

	public const int DISP_LINE_HEIGHT = 20;

	public static int mCurDispPosX;

	public static int mCurDispPosY;

	private static UEProfiler mInstance;

	private Dictionary<ProfilerType, UEProfilerBase> mDictProfiler = new Dictionary<ProfilerType, UEProfilerBase>();

	public static UEProfiler Get()
	{
		return mInstance;
	}

	public static int GetFontSize()
	{
		return 16;
	}

	public static int GetDispStartPosX()
	{
		return 10;
	}

	public static int GetDispStartPosY()
	{
		return 10;
	}

	public static int GetDispColumWidth()
	{
		return 300;
	}

	public static int GetDispLineHeight()
	{
		return 20;
	}

	private void Start()
	{
		mInstance = this;
		if (Platform.UseDebugSet)
		{
			base.enabled = true;
			InitProfiler();
		}
		else
		{
			base.enabled = false;
		}
	}

	private void InitProfiler()
	{
		mDictProfiler.Add(ProfilerType.FPS, new UEFPSProfiler());
		mDictProfiler.Add(ProfilerType.STAT, new UEStatProfiler());
		mDictProfiler.Add(ProfilerType.INFO, new UEInfoProfiler());
		mDictProfiler.Add(ProfilerType.GESTURE, new UEGestureProfiler());
		mDictProfiler.Add(ProfilerType.ASSET, new UEAssetProfiler());
		mDictProfiler.Add(ProfilerType.LOG, new UELogProfiler());
		mDictProfiler.Add(ProfilerType.SCNINFO, new UEScnInfoProfiler());
		mDictProfiler.Add(ProfilerType.ENTITY_STAT, new UEEntityStatProfiler());
	}

	private void Update()
	{
		Dictionary<ProfilerType, UEProfilerBase>.Enumerator enumerator = mDictProfiler.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.Show)
			{
				enumerator.Current.Value.Update();
			}
		}
	}

	public UEProfilerBase GetProfiler(ProfilerType type)
	{
		UEProfilerBase value = null;
		mDictProfiler.TryGetValue(type, out value);
		return value;
	}

	public void SwitchShowProfiler(ProfilerType type)
	{
		UEProfilerBase value = null;
		mDictProfiler.TryGetValue(type, out value);
		if (value != null)
		{
			value.Show = !value.Show;
		}
	}

	private void OnGUI()
	{
		mCurDispPosX = 10;
		mCurDispPosY = 10;
		Dictionary<ProfilerType, UEProfilerBase>.Enumerator enumerator = mDictProfiler.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null && enumerator.Current.Value.Show)
			{
				enumerator.Current.Value.OnGUI();
			}
		}
	}
}
