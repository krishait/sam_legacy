using System;
using System.Collections.Generic;
using UEEngine;

public class DlgPanelMapping
{
	private static Dictionary<string, Type> mNameDic = new Dictionary<string, Type>();

	private static Dictionary<Type, List<string>> mTypeDic = new Dictionary<Type, List<string>>();

	public static void Register<T>(string name) where T : DlgPanel
	{
		Type typeFromHandle = typeof(T);
		AddNameDic(name, typeFromHandle);
		AddTypeDic(typeFromHandle, name);
	}

	private static void AddNameDic(string key, Type value)
	{
		mNameDic.Add(key, value);
	}

	private static void AddTypeDic(Type key, string value)
	{
		List<string> value2;
		if (mTypeDic.TryGetValue(key, out value2))
		{
			value2.Add(value);
			return;
		}
		value2 = new List<string>();
		value2.Add(value);
		mTypeDic.Add(key, value2);
	}

	public static string GetNameByType<T>()
	{
		string result = null;
		Type typeFromHandle = typeof(T);
		List<string> namesByType = GetNamesByType<T>();
		if (namesByType != null && namesByType.Count != 0)
		{
			if (namesByType.Count == 1)
			{
				result = namesByType[0];
			}
			else
			{
				UELogMan.LogError("Multi UI use Type " + typeFromHandle.Name + " : " + CommonUtility.ConvertListToString(namesByType));
			}
		}
		return result;
	}

	private static List<string> GetNamesByType<T>()
	{
		List<string> value;
		mTypeDic.TryGetValue(typeof(T), out value);
		return value;
	}

	public static Type GetTypeByName(string uiName)
	{
		if (string.IsNullOrEmpty(uiName.Trim()))
		{
			UELogMan.LogError("uiName is null or empty !");
			return null;
		}
		Type value;
		mNameDic.TryGetValue(uiName, out value);
		return value;
	}
}
