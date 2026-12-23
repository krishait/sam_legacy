using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class VirtualScreen : MonoSingleton<VirtualScreen>
{
	public delegate void On_ScreenResizeHandler();

	public enum ScreenResolution
	{
		IPhoneTall = 0,
		IPhoneWide = 1,
		IPhone4GTall = 2,
		IPhone4GWide = 3,
		IPadTall = 4,
		IPadWide = 5
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static On_ScreenResizeHandler On_ScreenResize__BackingField;

	public float virtualWidth = 1024f;

	public float virtualHeight = 768f;

	public static float width = 1024f;

	public static float height = 768f;

	public static float xRatio = 1f;

	public static float yRatio = 1f;

	private float realWidth;

	private float realHeight;

	private float oldRealWidth;

	private float oldRealHeight;

	public static event On_ScreenResizeHandler On_ScreenResize
	{
		add
		{
			On_ScreenResizeHandler on_ScreenResizeHandler = On_ScreenResize__BackingField;
			On_ScreenResizeHandler on_ScreenResizeHandler2;
			do
			{
				on_ScreenResizeHandler2 = on_ScreenResizeHandler;
				on_ScreenResizeHandler = Interlocked.CompareExchange(ref On_ScreenResize__BackingField, (On_ScreenResizeHandler)Delegate.Combine(on_ScreenResizeHandler2, value), on_ScreenResizeHandler);
			}
			while ((object)on_ScreenResizeHandler != on_ScreenResizeHandler2);
		}
		remove
		{
			On_ScreenResizeHandler on_ScreenResizeHandler = On_ScreenResize__BackingField;
			On_ScreenResizeHandler on_ScreenResizeHandler2;
			do
			{
				on_ScreenResizeHandler2 = on_ScreenResizeHandler;
				on_ScreenResizeHandler = Interlocked.CompareExchange(ref On_ScreenResize__BackingField, (On_ScreenResizeHandler)Delegate.Remove(on_ScreenResizeHandler2, value), on_ScreenResizeHandler);
			}
			while ((object)on_ScreenResizeHandler != on_ScreenResizeHandler2);
		}
	}

	private void Awake()
	{
		virtualWidth = (realWidth = (oldRealWidth = Screen.width));
		virtualHeight = (realHeight = (oldRealHeight = Screen.height));
		ComputeScreen();
		UnityEngine.Object.DontDestroyOnLoad(this);
	}

	private void Update()
	{
		realWidth = Screen.width;
		realHeight = Screen.height;
		if (realWidth != oldRealWidth || realHeight != oldRealHeight)
		{
			virtualWidth = realWidth;
			virtualHeight = realHeight;
			ComputeScreen();
			if (On_ScreenResize__BackingField != null)
			{
				On_ScreenResize__BackingField();
			}
		}
		oldRealWidth = realWidth;
		oldRealHeight = realHeight;
	}

	public void ComputeScreen()
	{
		width = virtualWidth;
		height = virtualHeight;
		xRatio = 1f;
		yRatio = 1f;
		float num = 0f;
		float num2 = 0f;
		if (Screen.width > Screen.height)
		{
			num = (float)Screen.width / (float)Screen.height;
			num2 = width;
		}
		else
		{
			num = (float)Screen.height / (float)Screen.width;
			num2 = height;
		}
		float num3 = 0f;
		num3 = num2 / num;
		if (Screen.width > Screen.height)
		{
			height = num3;
			xRatio = (float)Screen.width / width;
			yRatio = (float)Screen.height / height;
		}
		else
		{
			width = num3;
			xRatio = (float)Screen.width / width;
			yRatio = (float)Screen.height / height;
		}
	}

	public static void ComputeVirtualScreen()
	{
		MonoSingleton<VirtualScreen>.instance.ComputeScreen();
	}

	public static void SetGuiScaleMatrix()
	{
		GUI.matrix = Matrix4x4.Scale(new Vector3(xRatio, yRatio, 1f));
	}

	public static Rect GetRealRect(Rect rect)
	{
		return new Rect(rect.x * xRatio, rect.y * yRatio, rect.width * xRatio, rect.height * yRatio);
	}
}
