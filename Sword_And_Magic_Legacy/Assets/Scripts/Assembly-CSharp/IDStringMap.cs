using System;
using System.Collections.Generic;
using System.IO;
using UEEngine;
using UnityEngine;

public class IDStringMap
{
	public enum StringFormat
	{
		UNICODE = 0,
		ASCII = 1
	}

	private Dictionary<uint, string> mIdStringDic;

	public int Count
	{
		get
		{
			return mIdStringDic.Count;
		}
	}

	public IDStringMap()
	{
		mIdStringDic = new Dictionary<uint, string>();
	}

	public bool LoadData(string path, StringFormat format = StringFormat.UNICODE)
	{
		try
		{
			Clear();
			TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(path) as TextAsset;
			if (textAsset == null)
			{
				return false;
			}
			using (MemoryStream memoryStream = new MemoryStream(textAsset.bytes))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					int num = binaryReader.ReadInt32();
					for (int i = 0; i < num; i++)
					{
						uint id = binaryReader.ReadUInt32();
						int len = binaryReader.ReadInt32();
						string str = string.Empty;
						switch (format)
						{
						case StringFormat.ASCII:
							str = CommonUtility.ReadASCIIString(binaryReader, len);
							break;
						case StringFormat.UNICODE:
							str = CommonUtility.ReadUnicodeString(binaryReader, len);
							break;
						}
						Add(id, str);
					}
					memoryStream.Close();
					binaryReader.Close();
				}
			}
			textAsset = null;
			UEEngineRoot.ResMgr.ReleaseAsset(path, true);
			return true;
		}
		catch (Exception ex)
		{
			UELogMan.LogError("LoadData Error, path == " + path + "\n" + ex.ToString());
		}
		return false;
	}

	public bool LoadTextFile(string path)
	{
		Clear();
		TextAsset textAsset = CommonUtility.GetAsset(path) as TextAsset;
		if (null != textAsset)
		{
			mIdStringDic = new StringsMapReader(textAsset).ReadID2StrDict(path);
			textAsset = null;
			CommonUtility.ReleaseAsset(path, true);
			return true;
		}
		return false;
	}

	public void Clear()
	{
		mIdStringDic.Clear();
	}

	public void Add(uint id, string str)
	{
		try
		{
			mIdStringDic.Add(id, str);
		}
		catch (Exception)
		{
			UELogMan.LogError("String id conflict :" + id);
		}
	}

	public string GetStringByID(uint id)
	{
		string value;
		mIdStringDic.TryGetValue(id, out value);
		if (value == null)
		{
			return string.Empty;
		}
		return value;
	}
}
