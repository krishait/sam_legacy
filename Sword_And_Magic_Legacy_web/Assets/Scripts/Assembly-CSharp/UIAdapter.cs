using UEPlatform;
using UnityEngine;

public class UIAdapter
{
	private const float PAD_PHONE_SCREEN_SIZE = 6.5f;

	private const float PAD_PHONE_WH_RATIO = 1.6f;

	private const float PAD_PHONE_WH_RATIO_DIFF_MIN = 0.01f;

	private static float msWidthHeightRatio;

	private static bool msIsPhone;

	private static float msScreenSize;

	private static bool msIsScaleByHeight;

	private static bool msIsInited;

	private static void InitUIAdapter()
	{
		msIsInited = true;
		msWidthHeightRatio = (float)Screen.width / (float)Screen.height;
		if (Platform.ForcePhone)
		{
			msIsPhone = true;
		}
		else if (Platform.ForcePad)
		{
			msIsPhone = false;
		}
		else if (IsOnMobileDevice())
		{
			msScreenSize = UEUITools.GetScreenSize();
			if (msScreenSize >= 6.5f)
			{
				msIsPhone = false;
			}
			else
			{
				msIsPhone = msWidthHeightRatio >= 1.59f;
			}
		}
		else if (Platform.EnableUIAdapterOnPC)
		{
			msIsPhone = msWidthHeightRatio >= 1.59f;
		}
		else
		{
			msIsPhone = false;
		}
		msIsScaleByHeight = msWidthHeightRatio >= 1.7677778f;
	}

	public static bool IsPhone()
	{
		if (!msIsInited)
		{
			InitUIAdapter();
		}
		return msIsPhone;
	}

	public static bool IsScaleByHeight()
	{
		if (!msIsInited)
		{
			InitUIAdapter();
		}
		return msIsScaleByHeight;
	}

	public static bool IsOnMobileDevice()
	{
		return true;
	}
}
