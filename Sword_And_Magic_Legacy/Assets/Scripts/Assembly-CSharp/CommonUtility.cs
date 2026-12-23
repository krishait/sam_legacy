using System;
using System.Collections;
using System.IO;
using System.Text;
using UEEngine;
using UnityEngine;

public class CommonUtility
{
	public static string ReadASCIIString(BinaryReader br, int len)
	{
		byte[] bytes = br.ReadBytes(len);
		return Encoding.ASCII.GetString(bytes).TrimEnd(default(char));
	}

	public static string ReadUnicodeString(BinaryReader br, int len)
	{
		byte[] bytes = br.ReadBytes(2 * len);
		return Encoding.Unicode.GetString(bytes).TrimEnd(default(char));
	}

	public static string ConvertListToString(IList list)
	{
		string text = list.Count + " : [" + Environment.NewLine;
		for (int i = 0; i < list.Count; i++)
		{
			object obj = list[i];
			text = text + obj.ToString() + Environment.NewLine;
		}
		return text + "]";
	}

	public static bool ContainsAnyChar(string str, string chars)
	{
		char[] array = chars.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (str.Contains(array[i].ToString()))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsAnyString(string str, string[] strs)
	{
		for (int i = 0; i < strs.Length; i++)
		{
			if (str.Contains(strs[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static string TrimExtension(string fileName)
	{
		if (!fileName.Contains("."))
		{
			return fileName;
		}
		return fileName.Substring(0, fileName.LastIndexOf("."));
	}

	public static string GetFileName(string fullPath, bool withExtension = true)
	{
		if (!fullPath.Contains("&"))
		{
			return fullPath;
		}
		string text = fullPath.Substring(fullPath.LastIndexOf("&") + 1);
		if (!withExtension)
		{
			text = TrimExtension(text);
		}
		return text;
	}

	public static bool IsLetterOrNum(char ch)
	{
		if (ch >= 'a' && ch <= 'z')
		{
			return true;
		}
		if (ch >= 'A' && ch <= 'Z')
		{
			return true;
		}
		if (ch >= '0' && ch <= '9')
		{
			return true;
		}
		return false;
	}

	public static bool IsNum(string str)
	{
		char[] array = str.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] < '0' || array[i] > '9')
			{
				return false;
			}
		}
		return true;
	}

	public static object GetAsset(string resPath)
	{
		if (UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
		{
			return GetAsset(resPath, true);
		}
		return GetAsset(resPath, false);
	}

	public static object GetAsset(string resPath, bool fromBundle)
	{
		if (!string.IsNullOrEmpty(resPath))
		{
			if (!fromBundle)
			{
				if (resPath.Contains("&"))
				{
					resPath = resPath.Replace("&", "/");
				}
				return Resources.Load(resPath);
			}
			if (UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
			{
				if (!UEEngineRoot.ResMgr.HasAsset(resPath))
				{
					return null;
				}
				return UEEngineRoot.ResMgr.GetAsset(resPath);
			}
		}
		return null;
	}

	public static void ReleaseAsset(string resPath, bool removeindic = false)
	{
		if (UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
		{
			UEEngineRoot.ResMgr.ReleaseAsset(resPath, removeindic);
		}
	}

	public static bool GetBool(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		return str.Equals("TRUE", StringComparison.CurrentCultureIgnoreCase);
	}

	public static int GetInt(string str, bool showErrorLog = false)
	{
		if (string.IsNullOrEmpty(str))
		{
			return -1;
		}
		int result;
		if (int.TryParse(str, out result))
		{
			return result;
		}
		if (showErrorLog)
		{
			UELogMan.LogError("GetInt x Parse error " + str);
		}
		return -1;
	}

	public static Vector3 GetVector(string str, bool showErrorLog = false)
	{
		str = str.Trim();
		if (str.StartsWith("(") && str.EndsWith(")"))
		{
			str = str.Substring(1, str.Length - 2);
		}
		string[] array = str.Split(',');
		if (array != null)
		{
			float result = 0f;
			float result2 = 0f;
			float result3 = 0f;
			if (array.Length == 2 || array.Length == 3)
			{
				if (!float.TryParse(array[0].Trim(), out result) && showErrorLog)
				{
					UELogMan.LogError("Xml error : x Parse error " + array[0]);
				}
				if (!float.TryParse(array[1].Trim(), out result2) && showErrorLog)
				{
					UELogMan.LogError("Xml error : y Parse error " + array[1]);
				}
				if (array.Length == 3 && !float.TryParse(array[2].Trim(), out result3) && showErrorLog)
				{
					UELogMan.LogError("Xml error : z Parse error " + array[2]);
				}
				return new Vector3(result, result2, result3);
			}
		}
		if (showErrorLog)
		{
			UELogMan.LogError("Xml error : format error " + str);
		}
		return Vector3.zero;
	}

	public static DateTime ConverStringToDateTime(string timeStr, bool showErrorLog = false)
	{
		int result = 0;
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		int result5 = 0;
		int result6 = 0;
		bool flag = true;
		if (!string.IsNullOrEmpty(timeStr))
		{
			string[] array = timeStr.Split('-');
			if (array != null && array.Length == 2)
			{
				string[] array2 = array[0].Split('/');
				if (array2 != null && array2.Length == 3)
				{
					int.TryParse(array2[0], out result);
					int.TryParse(array2[1], out result2);
					int.TryParse(array2[2], out result3);
				}
				else
				{
					flag = false;
				}
				string[] array3 = array[1].Split(':');
				if (array3 != null && array3.Length == 3)
				{
					int.TryParse(array3[0], out result4);
					int.TryParse(array3[1], out result5);
					int.TryParse(array3[2], out result6);
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			flag = false;
		}
		if (flag)
		{
			return new DateTime(result, result2, result3, result4, result5, result6);
		}
		if (showErrorLog)
		{
			UELogMan.LogError("ConverStringToDateTime error, timeStr == " + timeStr);
		}
		return DateTime.MinValue;
	}

	public static int CompareDateTime(DateTime time1, DateTime time2)
	{
		if (time1 > time2)
		{
			return 1;
		}
		if (time1 < time2)
		{
			return -1;
		}
		return 0;
	}

	public static object ChangeType(string value, Type conversionType)
	{
		if (conversionType.IsEnum)
		{
			return Enum.Parse(conversionType, value);
		}
		return Convert.ChangeType(value, conversionType);
	}

	public static string RemoveSubString(string fullString, string subString, bool fromStart)
	{
		if (string.IsNullOrEmpty(fullString) || string.IsNullOrEmpty(subString) || fullString.Length < subString.Length)
		{
			return fullString;
		}
		if (fullString.Equals(subString))
		{
			return string.Empty;
		}
		if (fromStart)
		{
			if (fullString.StartsWith(subString))
			{
				fullString = fullString.Substring(subString.Length, fullString.Length - subString.Length);
			}
		}
		else if (fullString.EndsWith(subString))
		{
			fullString = fullString.Substring(0, fullString.Length - subString.Length);
		}
		return fullString;
	}
}
