using System.Collections.Generic;
using System.Xml;
using UEEngine;

public class UEBackGroundMusic : UEXmlConfigBase
{
	public Dictionary<int, UEBackGroundMusicConf> mDicBackMusic = new Dictionary<int, UEBackGroundMusicConf>();

	public UEBackGroundMusicConf GetInstanceInfo(int instanceId)
	{
		UEBackGroundMusicConf value = null;
		mDicBackMusic.TryGetValue(instanceId, out value);
		if (value == null)
		{
			UELogMan.LogError("couldn't get the UEBackGroundMusicConf info, id = " + instanceId);
		}
		return value;
	}

	protected override void ParseData(XmlDocument document)
	{
		mDicBackMusic.Clear();
		XmlElement xmlElement = document["MusicList"];
		foreach (XmlElement item in xmlElement)
		{
			UEBackGroundMusicConf uEBackGroundMusicConf = new UEBackGroundMusicConf();
			uEBackGroundMusicConf.InstID = UEXmlTools.GetInt(item, "id");
			uEBackGroundMusicConf.Name = UEXmlTools.GetStr(item, "name");
			uEBackGroundMusicConf.Path = item.SelectSingleNode("path").InnerText;
			foreach (XmlElement item2 in item)
			{
				if (item2.Name == "info")
				{
					uEBackGroundMusicConf.TransSecond = UEXmlTools.GetFloat(item2, "transSecond");
					uEBackGroundMusicConf.EndTime = UEXmlTools.GetFloat(item2, "LastTime");
				}
			}
			if (!mDicBackMusic.ContainsKey(uEBackGroundMusicConf.InstID))
			{
				mDicBackMusic.Add(uEBackGroundMusicConf.InstID, uEBackGroundMusicConf);
			}
			else
			{
				UELogMan.LogError("Load UEBackGroundMusic data error :\u3000instanceContainer.ContainsKey, instanceInfo.InstID == " + uEBackGroundMusicConf.InstID);
			}
		}
	}
}
