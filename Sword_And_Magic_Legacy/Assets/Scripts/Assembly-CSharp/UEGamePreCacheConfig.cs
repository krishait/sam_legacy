using System;
using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UEGamePreCacheConfig : UEXmlConfigBase
{
	protected Dictionary<int, PreCacheInfo> mCacheMap = new Dictionary<int, PreCacheInfo>();

	public PreCacheInfo GetPreCacheInfo(int instanceId)
	{
		PreCacheInfo value = null;
		mCacheMap.TryGetValue(instanceId, out value);
		if (value == null)
		{
			UELogMan.LogError("couldn't get the PreCacheInfo info, id = " + instanceId);
		}
		return value;
	}

	protected override void ParseData(XmlDocument document)
	{
		mCacheMap.Clear();
		XmlElement xmlElement = document["GamePreCacheList"];
		foreach (XmlElement item in xmlElement)
		{
			PreCacheInfo preCacheInfo = new PreCacheInfo();
			preCacheInfo.InstID = UEXmlTools.GetInt(item, "id");
			preCacheInfo.Name = UEXmlTools.GetStr(item, "name");
			foreach (XmlElement item2 in item)
			{
				string pathname = string.Empty;
				XmlElement xmlElement4 = item2.SelectSingleNode("Path") as XmlElement;
				if (xmlElement4 != null)
				{
					pathname = xmlElement4.InnerText;
				}
				int priority = UEXmlTools.GetInt(item2, "Priority");
				int stype = UEXmlTools.GetInt(item2, "StayType");
				UEPreCacheItem uEPreCacheItem = new UEPreCacheItem(pathname, PRECACHETYPE.UNBLOCK, (ASSET_STAY_TYPE)stype, (LOADPRIORITY)priority);
				XmlElement xmlElement5 = item2.SelectSingleNode("NpcID") as XmlElement;
				if (xmlElement5 != null)
				{
					uEPreCacheItem.NpcTid = GetNpcTid(UEXmlTools.GetStr(xmlElement5, "tid"));
				}
				preCacheInfo.LstCache.Add(uEPreCacheItem);
			}
			if (!mCacheMap.ContainsKey(preCacheInfo.InstID))
			{
				mCacheMap.Add(preCacheInfo.InstID, preCacheInfo);
			}
			else
			{
				UELogMan.LogError("Load game PreCacheInfo data error :\u3000PreCacheInfo.ContainsKey, instanceInfo.InstID == " + preCacheInfo.InstID);
			}
		}
		UEPreCacheMan.GamePreCacheMan.DicCacheInfo = mCacheMap;
	}

	private List<int> GetNpcTid(string idstr)
	{
		if (string.IsNullOrEmpty(idstr))
		{
			return null;
		}
		string[] array = idstr.Split(new string[1] { "|" }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			if (int.TryParse(array[i], out result))
			{
				list.Add(result);
			}
		}
		return list;
	}
}
