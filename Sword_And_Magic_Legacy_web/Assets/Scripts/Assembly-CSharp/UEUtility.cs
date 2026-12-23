using System;
using UnityEngine;

public class UEUtility
{
	public const float STANDARD_DPI = 96f;

	public const int PRE_DEF_COL_NUM = 10;

	public const int COLOR_IDX_GRAY = 0;

	public const int COLOR_IDX_WHITE = 1;

	public const int COLOR_IDX_GREEN = 2;

	public const int COLOR_IDX_BLUE = 3;

	public const int COLOR_IDX_PURPLE = 4;

	public const int COLOR_IDX_ORANGE = 5;

	public const int COLOR_IDX_RED = 6;

	public const int COLOR_IDX_PINK = 7;

	public const int COLOR_IDX_YELLOW = 8;

	public const int COLOR_IDX_LIGHTBLUE = 9;

	public const int MAX_ROLE_NUM = 4;

	private static readonly Color32[] mPreDefineColor = new Color32[10]
	{
		new Color32(128, 128, 128, byte.MaxValue),
		new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
		new Color32(20, 200, 20, byte.MaxValue),
		new Color32(54, 140, 253, byte.MaxValue),
		new Color32(170, 85, byte.MaxValue, byte.MaxValue),
		new Color32(234, 138, 9, byte.MaxValue),
		new Color32(250, 68, 14, byte.MaxValue),
		new Color32(250, 14, 197, byte.MaxValue),
		new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue),
		new Color32(170, 206, byte.MaxValue, byte.MaxValue)
	};

	private static readonly int[] mQualityColIdx = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };

	private static readonly string[] mPreDefineColorStr = new string[10] { "[808080]", "[ffffff]", "[14c814]", "[368cfd]", "[aa55ff]", "[ea8a09]", "[fa440e]", "[fa0ec5]", "[ffff00]", "[aaceff]" };

	private static readonly Color32 _defCol32 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private static readonly string _defColStr = "[-]";

	private static readonly float[] mProfUnSelectDist = new float[7] { 6f, 6f, 6f, 12f, 12f, 12f, 12f };

	public const int OBJ_NAME_CLR_DEFAULT = 0;

	public const int OBJ_NAME_CLR_MONSTER_LV_LOW = 1;

	public const int OBJ_NAME_CLR_MONSTER_LV_EQUAL = 2;

	public const int OBJ_NAME_CLR_MONSTER_LV_HIGH = 3;

	public const int OBJ_NAME_CLR_MONSTER_DEADTH = 4;

	public const int OBJ_NAME_CLR_HOST_PLAYER_NORMAL = 5;

	public const int OBJ_NAME_CLR_ELSE_PLAYER_NORMAL = 6;

	public const int OBJ_NAME_CLR_PLAYER_DEADTH = 7;

	public const int OBJ_NAME_CLR_ENEMY_CAMP = 8;

	public const int OBJ_NAME_CLR_NEUTRAL_CAMP = 9;

	public const int OBJ_NAME_CLR_PROVOKE = 10;

	public const int OBJ_NAME_CLR_HOST_PLAYER_LEAGUE_WAR = 11;

	public const int OBJ_NAME_CLR_ELSE_PLAYER_LEAGUE_WAR = 12;

	public const int OBJ_NAME_CLR_NUM = 13;

	public const int LEAGUE_NAME_CLR_DEFAULT = 0;

	public const int LEAGUE_NAME_CLR_PURGATORY_OWNER = 1;

	public const int LEAGUE_NAME_CLR_OTHER_MAP_OWNER = 2;

	public const int LEAGUE_NAME_CLR_NUM = 3;

	private const int NPC_TEMPLATE_NAME_COLOR_NUM = 8;

	private static readonly int[] mNPCTemplateColor = new int[8] { 0, 6, 9, 3, 10, 8, 0, 0 };

	public static Color32 GetColor32(int index)
	{
		if (index < 0 || index >= 10)
		{
			return _defCol32;
		}
		return mPreDefineColor[index];
	}

	public static string GetColorStr(int index)
	{
		if (index < 0 || index >= 10)
		{
			return _defColStr;
		}
		return mPreDefineColorStr[index];
	}

	public static Color32 GetQualityColor32(int quality)
	{
		if (quality < 0 || quality >= 8)
		{
			return _defCol32;
		}
		return mPreDefineColor[mQualityColIdx[quality]];
	}

	public static string GetQualityColorStr(int quality)
	{
		if (quality < 0 || quality >= 8)
		{
			return _defColStr;
		}
		return mPreDefineColorStr[mQualityColIdx[quality]];
	}

	public static string GetDefaultColorString()
	{
		return _defColStr;
	}

	public static string GetQualityName(int quality)
	{
		if (quality < 0 || quality >= 8)
		{
			return string.Empty;
		}
		string result = string.Empty;
		switch (quality)
		{
		case 0:
			result = UEGlobal.GetString("GRAY");
			break;
		case 1:
			result = UEGlobal.GetString("WHITE");
			break;
		case 2:
			result = UEGlobal.GetString("GREEN");
			break;
		case 3:
			result = UEGlobal.GetString("BLUE");
			break;
		case 4:
			result = UEGlobal.GetString("PURPLE");
			break;
		case 5:
			result = UEGlobal.GetString("ORANGE");
			break;
		case 6:
			result = UEGlobal.GetString("RED");
			break;
		case 7:
			result = UEGlobal.GetString("PINK");
			break;
		}
		return result;
	}

	public static float GetProfUnSelectDist(int prof)
	{
		if (prof <= 0 || prof >= 7)
		{
			return mProfUnSelectDist[0];
		}
		return mProfUnSelectDist[prof];
	}

	public static Color32 GetObjectNameColor(int idx)
	{
		int index = 0;
		if (idx >= 0 && idx < 13)
		{
			index = idx;
		}
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			return UEUITools.CovertStringToColor(UEGlobal.GetClientSpecialConf().ObjNameClrs[index]);
		}
		return Color.white;
	}

	public static Color32 GetLeagueNameColor(int idx)
	{
		int index = 0;
		if (idx >= 0 && idx < 3)
		{
			index = idx;
		}
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			return UEUITools.CovertStringToColor(UEGlobal.GetClientSpecialConf().LeagueNameClrs[index]);
		}
		return Color.white;
	}

	public static int GetNPCTemplateNameColorIndex(int namecolor)
	{
		if (namecolor < 0 || namecolor > 8)
		{
			return 0;
		}
		return mNPCTemplateColor[namecolor];
	}

	public static float Vector3ToYaw(Vector3 vec)
	{
		vec.y = 0f;
		vec.Normalize();
		return 57.29578f * Mathf.Atan2(vec.x, vec.z);
	}

	public static void ClampYaw(ref float fYaw)
	{
		if (!(fYaw >= -180f) || !(fYaw <= 180f))
		{
			float num = 0.0027777778f;
			fYaw += 180f;
			if (fYaw < 0f)
			{
				int num2 = (int)((0f - fYaw) * num) + 1;
				fYaw += 360f * (float)num2;
			}
			else
			{
				int num3 = (int)(fYaw * num);
				fYaw -= 360f * (float)num3;
			}
			fYaw -= 180f;
		}
	}

	public static Vector3 YawToVector(float fYaw)
	{
		float f = (float)Math.PI / 180f * fYaw;
		Vector3 result = default(Vector3);
		result.x = 10f * Mathf.Sin(f);
		result.z = 10f * Mathf.Cos(f);
		result.y = 0f;
		result.Normalize();
		return result;
	}

	public static float GetDPIScale()
	{
		return Screen.dpi / 96f;
	}

	public static void OpenUrl(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			Application.OpenURL(url);
		}
	}
}
