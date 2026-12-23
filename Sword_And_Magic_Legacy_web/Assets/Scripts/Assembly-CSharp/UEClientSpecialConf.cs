using System.Collections.Generic;
using System.Xml;

public class UEClientSpecialConf : UEXmlConfigBase
{
	public int ServantLevelDiff;

	public int SpecialLeagueWarMapid;

	public int CamRotateDegree;

	public int OpenArenaOffLinelevel;

	public bool CleanUpMemeryOnRleaseUIAsset;

	public int EquipRefinceLevel;

	public List<string> LeagueNameClrs;

	public List<string> ObjNameClrs;

	public int FightPowerHelpLvLimit;

	public uint FightPowerHelpLowLvTime;

	public uint FightPowerHelpHighLvTime;

	public int FightPowerDecShowLvLimit;

	public int PlayerMaxLevel;

	public int MountRedPointLvLimit;

	public int SysMsgNewWorld;

	public int SysMsgNewLeague;

	public int SysMsgNewTeam;

	public int SysMsgNewSystem;

	public int SysMsgNewCross;

	public int LoginWorldChatCdTime;

	public int LoginCrossChatCdTime;

	public int ChatCDPlayerLevelMin;

	public int ChatCDPlayerLevelMax;

	public int ChatMaxCharCountWorld;

	public int ChatMaxCharCountCross;

	public int ChatMaxCharCountLeague;

	public int ChatMaxCharCountTeam;

	public int ChatMaxCharCountSystem;

	public int ChatMaxCharCountFriend;

	public int LockDownloadMemMB;

	public int FreeDownloadMemMB;

	public bool CloseSkinDlgOnPause;

	public float lowLevelPVEDungeonNpcNumFactor;

	public float middleLevelPVEDungeonNpcNumFactor;

	public float highLevelPVEDungeonNpcNumFactor;

	public int RandomStoreID;

	public int[] QuickGotoForbidFromInstIDs;

	public int[] QuickGotoForbidToInstIDs;

	public int[] QuickGotoForbidInInstIDs;

	public int[] QuickGotoForbidBuffIDs;

	public int QuickGotoGeneralLimitID;

	public int LeagueMaxLevel;

	public int LeagueActivityID;

	public int LimitTimeActivityID;

	public string LuaTableKeyMark;

	public string LuaTableParamMark;

	public string SoutheastLineMessageTemplateId;

	public int ThirdPartyFriendInvitePerDayLimitNum;

	public int Welfare6YuanConfID;

	public string Welfare6YuanConfChargeID;

	public int Arean3v3HintTime;

	public List<uint> RandomDungeonTaskId;

	public int NoneFriendMaxMailContent;

	public int MaxMailContent;

	public int HanGuoMailVipLimit;

	public int SacrificeRemainTime;

	public string CampAColor;

	public string CampBColor;

	public string NoCampColor;

	public string TowerCampAIcon;

	public string TowerCampADestoryIcon;

	public string TowerCampBIcon;

	public string TowerCampBDestoryIcon;

	public string StrongPointCampAIcon;

	public string StrongPointCampBIcon;

	public string StrongPointNeutralIcon;

	public string WorkShopCampAIcon;

	public string WorkShopCampBIcon;

	public string WorkShopNeutralIcon;

	public string BossCampAIcon;

	public string BossCampBIcon;

	public int CampSceneId;

	public int BloodArenaSceneId;

	public string[] BloodArenaTitles;

	public int[] homeLandInstanceIds;

	public int[] houseInstanceIds;

	public int[] indoorTypeTids;

	public float OnSelectUpHeight;

	public float GiftHeight;

	public int NeedMinimumLevelPopWelPack;

	public bool IsDefaultAlwaysPopWelPack;

	public float LockCamSpeed;

	public float LockCamDrgee;

	public float LockLimitCircular;

	public float LockTransMax;

	public float IosScreenScale = 1f;

	public int RobotLimitID;

	public int TowerDisPlayLimit;

	public bool CanIOSShare;

	public bool CanAOSShare;

	public bool OpenIosSpecialLog;

	public bool OpenAosSpecialLog = true;

	public string FaceBook37Game_Url = string.Empty;

	public int ProfessionChangeTaskId;

	public int ProfessionChangeMapId;

	public float[] ProfessionChangePosition;

	public uint EquipSoulDefaultId;

	public int[] ProfessionTempPassiveSkillId1;

	public int[] ProfessionTempPassiveSkillId2;

	public int[] Local_CoolTime_Period;

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["Root"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("ConstNumList");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode = elementsByTagName[0];
			ServantLevelDiff = UEXmlTools.GetInt((XmlElement)xmlNode, "ServantLevelDiff");
			SpecialLeagueWarMapid = UEXmlTools.GetInt((XmlElement)xmlNode, "SpecialLeagueWarMapid");
			CamRotateDegree = UEXmlTools.GetInt((XmlElement)xmlNode, "CamRotateDegree");
			OpenArenaOffLinelevel = UEXmlTools.GetInt((XmlElement)xmlNode, "OpenArenaOffLinelevel");
			CleanUpMemeryOnRleaseUIAsset = UEXmlTools.GetInt((XmlElement)xmlNode, "CleanUpMemeryOnRleaseUIAsset") == 1;
			EquipRefinceLevel = UEXmlTools.GetInt((XmlElement)xmlNode, "EquipRefinceLevel");
			LockDownloadMemMB = UEXmlTools.GetInt((XmlElement)xmlNode, "LockDownloadMemMB");
			FreeDownloadMemMB = UEXmlTools.GetInt((XmlElement)xmlNode, "FreeDownloadMemMB");
			CloseSkinDlgOnPause = UEXmlTools.GetInt((XmlElement)xmlNode, "CloseSkinDlgOnPause") == 1;
			lowLevelPVEDungeonNpcNumFactor = UEXmlTools.GetFloat((XmlElement)xmlNode, "lowLevelPVEDungeonNpcNumFactor");
			middleLevelPVEDungeonNpcNumFactor = UEXmlTools.GetFloat((XmlElement)xmlNode, "middleLevelPVEDungeonNpcNumFactor");
			highLevelPVEDungeonNpcNumFactor = UEXmlTools.GetFloat((XmlElement)xmlNode, "highLevelPVEDungeonNpcNumFactor");
			RandomStoreID = UEXmlTools.GetInt((XmlElement)xmlNode, "RandomStoreID");
			QuickGotoForbidFromInstIDs = UEXmlTools.GetIntArray((XmlElement)xmlNode, "QuickGotoForbidFromInstIDs");
			QuickGotoForbidToInstIDs = UEXmlTools.GetIntArray((XmlElement)xmlNode, "QuickGotoForbidToInstIDs");
			QuickGotoForbidInInstIDs = UEXmlTools.GetIntArray((XmlElement)xmlNode, "QuickGotoForbidInInstIDs");
			QuickGotoForbidBuffIDs = UEXmlTools.GetIntArray((XmlElement)xmlNode, "QuickGotoForbidBuffIDs");
			QuickGotoGeneralLimitID = UEXmlTools.GetInt((XmlElement)xmlNode, "QuickGotoGeneralLimitID");
			LeagueMaxLevel = UEXmlTools.GetInt((XmlElement)xmlNode, "LeagueMaxLevel");
			LeagueActivityID = UEXmlTools.GetInt((XmlElement)xmlNode, "LeagueActivityID");
			LimitTimeActivityID = UEXmlTools.GetInt((XmlElement)xmlNode, "LimitTimeActivityID");
			LuaTableKeyMark = UEXmlTools.GetStr((XmlElement)xmlNode, "LuaTableKeyMark");
			LuaTableParamMark = UEXmlTools.GetStr((XmlElement)xmlNode, "LuaTableParamMark");
			SoutheastLineMessageTemplateId = UEXmlTools.GetStr((XmlElement)xmlNode, "SoutheastLineMessageTemplateId");
			ThirdPartyFriendInvitePerDayLimitNum = UEXmlTools.GetInt((XmlElement)xmlNode, "ThirdPartyFriendInvitePerDayLimitNum");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("LeagueNameColor");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode2 = elementsByTagName[0];
			LeagueNameClrs = new List<string>();
			LeagueNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode2, "LEAGUE_NAME_CLR_DEFAULT"));
			LeagueNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode2, "LEAGUE_NAME_CLR_PURGATORY_OWNER"));
			LeagueNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode2, "LEAGUE_NAME_CLR_OTHER_MAP_OWNER"));
		}
		elementsByTagName = xmlElement.GetElementsByTagName("ObjNameColor");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode3 = elementsByTagName[0];
			ObjNameClrs = new List<string>();
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_DEFAULT"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_MONSTER_LV_LOW"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_MONSTER_LV_EQUAL"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_MONSTER_LV_HIGH"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_MONSTER_DEADTH"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_HOST_PLAYER_NORMAL"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_ELSE_PLAYER_NORMAL"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_PLAYER_DEADTH"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_ENEMY_CAMP"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_NEUTRAL_CAMP"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_PROVOKE"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_HOST_PLAYER_LEAGUE_WAR"));
			ObjNameClrs.Add(UEXmlTools.GetStr((XmlElement)xmlNode3, "OBJ_NAME_CLR_ELSE_PLAYER_LEAGUE_WAR"));
		}
		elementsByTagName = xmlElement.GetElementsByTagName("FightPowerHelp");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode4 = elementsByTagName[0];
			FightPowerHelpLvLimit = UEXmlTools.GetInt((XmlElement)xmlNode4, "FightPowerHelpLvLimit");
			FightPowerHelpLowLvTime = UEXmlTools.GetUInt((XmlElement)xmlNode4, "FightPowerHelpLowLvTime");
			FightPowerHelpHighLvTime = UEXmlTools.GetUInt((XmlElement)xmlNode4, "FightPowerHelpHighLvTime");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("FightPowerChange");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode5 = elementsByTagName[0];
			FightPowerDecShowLvLimit = UEXmlTools.GetInt((XmlElement)xmlNode5, "FightPowerDecShowLvLimit");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("PlayerMaxLevel");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode6 = elementsByTagName[0];
			PlayerMaxLevel = UEXmlTools.GetInt((XmlElement)xmlNode6, "PlayerLevelMaxLimit");
			if (PlayerMaxLevel <= 0)
			{
				PlayerMaxLevel = 100;
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("MountRedPoint");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode7 = elementsByTagName[0];
			MountRedPointLvLimit = UEXmlTools.GetInt((XmlElement)xmlNode7, "MountRedPointLvLimit");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("ChatSystemNewMsgSetting");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode8 = elementsByTagName[0];
			SysMsgNewWorld = UEXmlTools.GetInt((XmlElement)xmlNode8, "SysMsgNewWorld");
			SysMsgNewLeague = UEXmlTools.GetInt((XmlElement)xmlNode8, "SysMsgNewLeague");
			SysMsgNewTeam = UEXmlTools.GetInt((XmlElement)xmlNode8, "SysMsgNewTeam");
			SysMsgNewSystem = UEXmlTools.GetInt((XmlElement)xmlNode8, "SysMsgNewSystem");
			SysMsgNewCross = UEXmlTools.GetInt((XmlElement)xmlNode8, "SysMsgNewCross");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("ChatCDTimeSetting");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode9 = elementsByTagName[0];
			LoginWorldChatCdTime = UEXmlTools.GetInt((XmlElement)xmlNode9, "LoginWorldChatCdTime");
			LoginCrossChatCdTime = UEXmlTools.GetInt((XmlElement)xmlNode9, "LoginCrossChatCdTime");
			ChatCDPlayerLevelMin = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatCDPlayerLevelMin");
			ChatCDPlayerLevelMax = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatCDPlayerLevelMax");
			ChatMaxCharCountWorld = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatMaxCharCountWorld");
			ChatMaxCharCountCross = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatMaxCharCountCross");
			ChatMaxCharCountLeague = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatMaxCharCountLeague");
			ChatMaxCharCountTeam = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatMaxCharCountTeam");
			ChatMaxCharCountSystem = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatMaxCharCountSystem");
			ChatMaxCharCountFriend = UEXmlTools.GetInt((XmlElement)xmlNode9, "ChatMaxCharCountFriend");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("Welfare6YuanConf");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode10 = elementsByTagName[0];
			Welfare6YuanConfID = UEXmlTools.GetInt((XmlElement)xmlNode10, "Welfare6YuanConfID");
			Welfare6YuanConfChargeID = UEXmlTools.GetStr((XmlElement)xmlNode10, "Welfare6YuanConfChargeID");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("Arean3v3");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode11 = elementsByTagName[0];
			Arean3v3HintTime = UEXmlTools.GetInt((XmlElement)xmlNode11, "HintTime");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("RandomDungeon");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode12 = elementsByTagName[0];
			string str = UEXmlTools.GetStr((XmlElement)xmlNode12, "TaskIDs");
			RandomDungeonTaskId = new List<uint>();
			string[] array = str.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				uint result = 0u;
				if (uint.TryParse(array[i], out result))
				{
					RandomDungeonTaskId.Add(result);
				}
			}
		}
		elementsByTagName = xmlElement.GetElementsByTagName("Mail");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode13 = elementsByTagName[0];
			NoneFriendMaxMailContent = UEXmlTools.GetInt((XmlElement)xmlNode13, "NoneFriendMaxContent");
			MaxMailContent = UEXmlTools.GetInt((XmlElement)xmlNode13, "MaxContent");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("HanGuoMailVip");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode14 = elementsByTagName[0];
			HanGuoMailVipLimit = UEXmlTools.GetInt((XmlElement)xmlNode14, "HanGuoMailVipLimit");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("Sacrifice");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode15 = elementsByTagName[0];
			SacrificeRemainTime = UEXmlTools.GetInt((XmlElement)xmlNode15, "SacrificeRemainTime");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("CampBattle");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode16 = elementsByTagName[0];
			CampAColor = UEXmlTools.GetStr((XmlElement)xmlNode16, "CampAColor");
			CampBColor = UEXmlTools.GetStr((XmlElement)xmlNode16, "CampBColor");
			NoCampColor = UEXmlTools.GetStr((XmlElement)xmlNode16, "NoCampColor");
			TowerCampAIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "TowerCampAIcon");
			TowerCampADestoryIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "TowerCampADestoryIcon");
			TowerCampBIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "TowerCampBIcon");
			TowerCampBDestoryIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "TowerCampBDestoryIcon");
			StrongPointCampAIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "StrongPointCampAIcon");
			StrongPointCampBIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "StrongPointCampBIcon");
			StrongPointNeutralIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "StrongPointNeutralIcon");
			WorkShopCampAIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "WorkShopCampAIcon");
			WorkShopCampBIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "WorkShopCampBIcon");
			WorkShopNeutralIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "WorkShopNeutralIcon");
			BossCampAIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "BossCampAIcon");
			BossCampBIcon = UEXmlTools.GetStr((XmlElement)xmlNode16, "BossCampBIcon");
			CampSceneId = UEXmlTools.GetInt((XmlElement)xmlNode16, "CampSceneId");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("BloodArean3v3");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode17 = elementsByTagName[0];
			BloodArenaSceneId = UEXmlTools.GetInt((XmlElement)xmlNode17, "BloodMapId");
			BloodArenaTitles = new string[3];
			BloodArenaTitles[0] = UEXmlTools.GetStr((XmlElement)xmlNode17, "Title1");
			BloodArenaTitles[1] = UEXmlTools.GetStr((XmlElement)xmlNode17, "Title2");
			BloodArenaTitles[2] = UEXmlTools.GetStr((XmlElement)xmlNode17, "Title3");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("HomelandInstanceId");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode18 = elementsByTagName[0];
			homeLandInstanceIds = UEXmlTools.GetIntArray((XmlElement)xmlNode18, "homeLandInstanceIds");
			houseInstanceIds = UEXmlTools.GetIntArray((XmlElement)xmlNode18, "houseInstanceIds");
			indoorTypeTids = UEXmlTools.GetIntArray((XmlElement)xmlNode18, "IndoorTypeTid");
			OnSelectUpHeight = UEXmlTools.GetFloat((XmlElement)xmlNode18, "OnSelectUpHeight");
			GiftHeight = UEXmlTools.GetFloat((XmlElement)xmlNode18, "GiftHeight");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("DefaultPopWelfarePackage");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode19 = elementsByTagName[0];
			NeedMinimumLevelPopWelPack = UEXmlTools.GetInt((XmlElement)xmlNode19, "NeedMinimumLevel");
			IsDefaultAlwaysPopWelPack = UEXmlTools.GetInt((XmlElement)xmlNode19, "IsDefaultAlwaysPop") == 1;
		}
		elementsByTagName = xmlElement.GetElementsByTagName("LockCamForFight");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode20 = elementsByTagName[0];
			LockCamSpeed = UEXmlTools.GetFloat((XmlElement)xmlNode20, "LockCamSpeed");
			LockCamDrgee = UEXmlTools.GetFloat((XmlElement)xmlNode20, "LockCamDrgee");
			LockLimitCircular = UEXmlTools.GetFloat((XmlElement)xmlNode20, "LockLimitCircular");
			LockTransMax = UEXmlTools.GetFloat((XmlElement)xmlNode20, "LockTransMax");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("UniwebViewIos");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode21 = elementsByTagName[0];
			IosScreenScale = UEXmlTools.GetFloat((XmlElement)xmlNode21, "ScreenScale");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("Robot");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode22 = elementsByTagName[0];
			RobotLimitID = UEXmlTools.GetInt((XmlElement)xmlNode22, "limitId");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("HundredTower");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode23 = elementsByTagName[0];
			TowerDisPlayLimit = UEXmlTools.GetInt((XmlElement)xmlNode23, "TowerDisPlayLimit");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("ProfessionChange");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode24 = elementsByTagName[0];
			ProfessionChangeTaskId = UEXmlTools.GetInt((XmlElement)xmlNode24, "ProfessionChangeTaskId");
			ProfessionChangeMapId = UEXmlTools.GetInt((XmlElement)xmlNode24, "ProfessionChangeMapId");
			ProfessionChangePosition = UEXmlTools.GetFloatArray((XmlElement)xmlNode24, "ProfessionChangePosition");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("CanSDKShare");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode25 = elementsByTagName[0];
			CanIOSShare = UEXmlTools.GetInt((XmlElement)xmlNode25, "canShareIOS") == 1;
			CanAOSShare = UEXmlTools.GetInt((XmlElement)xmlNode25, "canShareAOS") == 1;
		}
		elementsByTagName = xmlElement.GetElementsByTagName("OpenSpecialLog");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode26 = elementsByTagName[0];
			OpenIosSpecialLog = UEXmlTools.GetInt((XmlElement)xmlNode26, "OpenIosSpecialLog") == 1;
			OpenAosSpecialLog = UEXmlTools.GetInt((XmlElement)xmlNode26, "OpenAosSpecialLog") == 1;
		}
		elementsByTagName = xmlElement.GetElementsByTagName("FB37GameUrl");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode27 = elementsByTagName[0];
			FaceBook37Game_Url = UEXmlTools.GetStr((XmlElement)xmlNode27, "FaceBook37Game_Url");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("EquipSoulDefault");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode28 = elementsByTagName[0];
			EquipSoulDefaultId = UEXmlTools.GetUInt((XmlElement)xmlNode28, "itemId");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("ProfessionTempPassiveSkill");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode29 = elementsByTagName[0];
			ProfessionTempPassiveSkillId1 = UEXmlTools.GetIntArray((XmlElement)xmlNode29, "ProfPassiveTempSkillId1");
			ProfessionTempPassiveSkillId2 = UEXmlTools.GetIntArray((XmlElement)xmlNode29, "ProfPassiveTempSkillId2");
		}
		elementsByTagName = xmlElement.GetElementsByTagName("Local_CoolTime_Period");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlNode xmlNode30 = elementsByTagName[0];
			Local_CoolTime_Period = UEXmlTools.GetIntArray((XmlElement)xmlNode30, "Period");
		}
	}
}
