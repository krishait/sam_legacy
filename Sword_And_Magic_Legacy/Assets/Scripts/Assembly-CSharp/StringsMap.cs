using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class StringsMap
{
	private Dictionary<string, string> mDictStrings;

	public int Count
	{
		get
		{
			return mDictStrings.Count;
		}
	}

	public StringsMap()
	{
		mDictStrings = new Dictionary<string, string>();
	}

	public bool LoadData(string path)
	{
		Clear();
		TextAsset textAsset = CommonUtility.GetAsset(path) as TextAsset;
		if (null != textAsset)
		{
			mDictStrings = new StringsMapReader(textAsset).ReadStr2StrDict();
		}
		textAsset = null;
		CommonUtility.ReleaseAsset(path, true);
		return true;
	}

	public bool LoadFromResource(string path)
	{
		Clear();
		UnityEngine.Object obj = Resources.Load(path);
		TextAsset textAsset = obj as TextAsset;
		if (null != textAsset && null != textAsset)
		{
			mDictStrings = new StringsMapReader(textAsset).ReadStr2StrDict();
		}
		textAsset = null;
		if (obj != null)
		{
			Resources.UnloadAsset(obj);
		}
		return true;
	}

	public void Clear()
	{
		mDictStrings.Clear();
	}

	public void Add(string key, string value)
	{
		try
		{
			mDictStrings.Add(key, value);
		}
		catch (Exception ex)
		{
			UELogMan.LogError(ex.ToString() + "\n key == " + key + ", value == " + value);
		}
	}

	public string GetString(string key)
	{
		string value;
		if (!mDictStrings.TryGetValue(key, out value))
		{
			return null;
		}
		return value;
	}

	public Dictionary<string, string>.KeyCollection GetKeys()
	{
		return mDictStrings.Keys;
	}
}
