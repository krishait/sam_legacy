using System.Collections.Generic;
using System.Xml;

public class UESystemSettingConfig : UEXmlConfigBase
{
	private Dictionary<int, DetailSetting> mDictSettings = new Dictionary<int, DetailSetting>();

	public LowLevelSetting mLowLevelSetting = new LowLevelSetting();

	public DetailSetting GetDetailSetting(int level)
	{
		DetailSetting value = null;
		mDictSettings.TryGetValue(level, out value);
		return value;
	}

	protected override void ParseData(XmlDocument document)
	{
		mDictSettings.Clear();
		XmlElement xmlElement = document["SystemSettingList"];
		foreach (XmlElement item in xmlElement)
		{
			if (item.Name.Equals("Setting"))
			{
				int key = UEXmlTools.GetInt(item, "level");
				DetailSetting detailSetting = new DetailSetting();
				detailSetting.EffectLevel = UEXmlTools.GetInt(item, "effect");
				detailSetting.ShadowLevel = UEXmlTools.GetInt(item, "shadow");
				detailSetting.PlayerMaxShowNum = UEXmlTools.GetInt(item, "playernum");
				detailSetting.NPCMaxShowNum = UEXmlTools.GetInt(item, "npcnum");
				detailSetting.MatterViewRadius = UEXmlTools.GetFloat(item, "matterradius");
				detailSetting.GrassViewRadius = UEXmlTools.GetFloat(item, "grassradius");
				detailSetting.NameShowRadius = UEXmlTools.GetFloat(item, "nameradius");
				detailSetting.NpcNameMaxNum = UEXmlTools.GetInt(item, "npcnamemax");
				detailSetting.HomeLandObjViewRadius = UEXmlTools.GetFloat(item, "homeObjradius");
				string str = UEXmlTools.GetStr(item, "chatMsgMaxNum");
				detailSetting.ChatMsgMaxNums = new int[0];
				if (!string.IsNullOrEmpty(str))
				{
					string[] array = str.Split(',');
					if (array != null && array.Length > 0)
					{
						detailSetting.ChatMsgMaxNums = new int[array.Length];
						for (int i = 0; i < array.Length; i++)
						{
							int result;
							if (int.TryParse(array[i], out result))
							{
								detailSetting.ChatMsgMaxNums[i] = result;
							}
						}
					}
				}
				detailSetting.IsLoadUITexture = UEXmlTools.GetInt(item, "isLoadUITexture") == 1;
				detailSetting.IsCacheDemoPlayer = UEXmlTools.GetInt(item, "isCacheDemoPlayer") == 1;
				str = UEXmlTools.GetStr(item, "isLoadUIModels");
				detailSetting.IsLoadUIModels = new bool[0];
				if (!string.IsNullOrEmpty(str))
				{
					string[] array2 = str.Split(',');
					if (array2 != null && array2.Length > 0)
					{
						detailSetting.IsLoadUIModels = new bool[array2.Length];
						for (int j = 0; j < array2.Length; j++)
						{
							int result2;
							if (int.TryParse(array2[j], out result2))
							{
								detailSetting.IsLoadUIModels[j] = result2 == 1;
							}
						}
					}
				}
				str = UEXmlTools.GetStr(item, "isLoadEffects");
				if (!string.IsNullOrEmpty(str))
				{
					string[] array3 = str.Split(',');
					if (array3 != null && array3.Length > 0)
					{
						detailSetting.IsLoadEffects = new bool[array3.Length];
						for (int k = 0; k < array3.Length; k++)
						{
							int result3;
							if (int.TryParse(array3[k], out result3))
							{
								detailSetting.IsLoadEffects[k] = result3 == 1;
							}
						}
					}
				}
				detailSetting.IsMusicOn = UEXmlTools.GetInt(item, "isMusicOn") == 1;
				detailSetting.IsSoundOn = UEXmlTools.GetInt(item, "isSoundOn") == 1;
				mDictSettings.Add(key, detailSetting);
			}
			else if (item.Name.Equals("LowLevelSetting"))
			{
				mLowLevelSetting.maxShowEffectPlayerNum = UEXmlTools.GetInt(item, "maxShowEffectPlayerNum");
				mLowLevelSetting.maxShowSubObjPlayerNum = UEXmlTools.GetInt(item, "maxShowSubObjPlayerNum");
				mLowLevelSetting.playerEffectCheckPeriod = UEXmlTools.GetInt(item, "playerEffectCheckPeriod");
			}
		}
		DetailSetting.ConstTextures = new List<string>();
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("ConstTextureList");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode = elementsByTagName[0];
			foreach (XmlElement item2 in xmlNode)
			{
				string str2 = UEXmlTools.GetStr(item2, "texturePath");
				if (!string.IsNullOrEmpty(str2))
				{
					DetailSetting.ConstTextures.Add(str2.Replace('\\', '&'));
				}
			}
		}
		DetailSetting.EffectList = new List<string>();
		elementsByTagName = xmlElement.GetElementsByTagName("EffectList");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		XmlNode xmlNode2 = elementsByTagName[0];
		foreach (XmlElement item3 in xmlNode2)
		{
			string str3 = UEXmlTools.GetStr(item3, "effectPath");
			if (!string.IsNullOrEmpty(str3))
			{
				DetailSetting.EffectList.Add(str3.Replace('\\', '&'));
			}
		}
	}
}
