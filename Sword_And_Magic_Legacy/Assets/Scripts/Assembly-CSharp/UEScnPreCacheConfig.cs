using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UEScnPreCacheConfig : UEXmlConfigBase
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
		XmlElement xmlElement = document["ScnPreCacheList"];
		foreach (XmlElement item2 in xmlElement)
		{
			PreCacheInfo preCacheInfo = new PreCacheInfo();
			preCacheInfo.InstID = UEXmlTools.GetInt(item2, "id");
			preCacheInfo.Name = UEXmlTools.GetStr(item2, "name");
			foreach (XmlElement item3 in item2)
			{
				string innerText = item3.InnerText;
				int ctype = UEXmlTools.GetInt(item3, "PreCacheType");
				int stype = UEXmlTools.GetInt(item3, "StayType");
				int priority = UEXmlTools.GetInt(item3, "Priority");
				UEPreCacheItem item = new UEPreCacheItem(innerText, (PRECACHETYPE)ctype, (ASSET_STAY_TYPE)stype, (LOADPRIORITY)priority);
				preCacheInfo.LstCache.Add(item);
			}
			if (!mCacheMap.ContainsKey(preCacheInfo.InstID))
			{
				mCacheMap.Add(preCacheInfo.InstID, preCacheInfo);
			}
			else
			{
				UELogMan.LogError("Load scn PreCacheInfo data error :\u3000PreCacheInfo.ContainsKey, instanceInfo.InstID == " + preCacheInfo.InstID);
			}
		}
	}
}
