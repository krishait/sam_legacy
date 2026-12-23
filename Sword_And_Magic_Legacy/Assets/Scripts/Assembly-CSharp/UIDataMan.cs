using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using UEEngine;
using UnityEngine;

public class UIDataMan
{
	private const string CUSTOM_TEXT_FILE_PRDFIX = "uidata_text_";

	public const bool USE_REFLECTION = false;

	public const bool LOAD_XML = false;

	private static IDStringMap msGlobalTextMap;

	private static Dictionary<UIDataType, IDStringMap> msCustomTextMap = new Dictionary<UIDataType, IDStringMap>();

	private UIExcel[] mArrExcel = new UIExcel[68];

	private bool mIsLoaded;

	private string mRootPath;

	private bool mIsGlobalDataLoaded;

	private List<string> lines = new List<string>();

	public bool IsGlobalDataLoaded
	{
		get
		{
			return mIsGlobalDataLoaded;
		}
	}

	public UIDataBase GetData(UIDataType dataType, int id, int sheetIndex = 0)
	{
		UIExcel excel = GetExcel(dataType);
		if (excel != null)
		{
			return excel.GetData(id, sheetIndex);
		}
		return null;
	}

	public List<T> GetDataList<T>(UIDataType dataType, int sheetIndex = 0) where T : UIDataBase
	{
		UIExcel excel = GetExcel(dataType);
		if (excel != null)
		{
			return excel.GetDataList<T>();
		}
		return null;
	}

	public List<List<T>> GetDataLists<T>(UIDataType dataType) where T : UIDataBase
	{
		UIExcel excel = GetExcel(dataType);
		if (excel != null)
		{
			return excel.GetDataLists<T>();
		}
		return null;
	}

	public Dictionary<int, UIDataBase> GetDataDic(UIDataType dataType, int sheetIndex = 0)
	{
		UIExcel excel = GetExcel(dataType);
		if (excel != null)
		{
			return excel.GetDataDic(sheetIndex);
		}
		return null;
	}

	public UIExcel GetExcel(UIDataType dataType)
	{
		if (mArrExcel != null && mArrExcel.Length > (int)dataType)
		{
			if (mArrExcel[(int)dataType] == null)
			{
				LoadData(dataType);
			}
			return mArrExcel[(int)dataType];
		}
		UELogMan.LogError("cannot find dataType : " + dataType);
		return null;
	}

	public bool Init(string rootPath, string textRootPath, string globalTextFileName)
	{
		if (string.IsNullOrEmpty(rootPath))
		{
			return false;
		}
		mRootPath = rootPath;
		LoadCustomUIDataText(textRootPath);
		LoadGlobalUIDataText(textRootPath + globalTextFileName);
		LoadAll(rootPath);
		mIsGlobalDataLoaded = true;
		return true;
	}

	private static void LoadGlobalUIDataText(string textPath)
	{
		if (msGlobalTextMap == null)
		{
			msGlobalTextMap = new IDStringMap();
		}
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(textPath);
		try
		{
			msGlobalTextMap.LoadTextFile(localizeFilePath);
		}
		catch (Exception ex)
		{
			UELogMan.LogError("LoadUIDataText error, textPath == " + localizeFilePath + "\n" + ex.ToString());
		}
	}

	private static void LoadCustomUIDataText(string textRootPath)
	{
		if (msCustomTextMap == null)
		{
			return;
		}
		msCustomTextMap.Clear();
		for (UIDataType uIDataType = UIDataType.Skill; uIDataType < UIDataType.Count; uIDataType++)
		{
			IDStringMap iDStringMap = new IDStringMap();
			string localizeFilePath = UELanguage.Get().GetLocalizeFilePath(textRootPath + "uidata_text_" + uIDataType);
			if (iDStringMap.LoadTextFile(localizeFilePath))
			{
				msCustomTextMap.Add(uIDataType, iDStringMap);
			}
		}
	}

	public static string GetTextByID(UIDataType dataType, uint stringID)
	{
		IDStringMap value;
		if (msCustomTextMap != null && msCustomTextMap.TryGetValue(dataType, out value) && value != null && value.Count > 0)
		{
			return value.GetStringByID(stringID);
		}
		if (msGlobalTextMap != null)
		{
			return msGlobalTextMap.GetStringByID(stringID);
		}
		return string.Empty;
	}

	private bool LoadAll(string rootPath)
	{
		if (string.IsNullOrEmpty(rootPath))
		{
			return false;
		}
		if (!mIsLoaded)
		{
			for (UIDataType uIDataType = UIDataType.Skill; uIDataType < UIDataType.Count; uIDataType++)
			{
				LoadData(uIDataType);
			}
			mIsLoaded = true;
			return true;
		}
		return true;
	}

	private bool LoadData(UIDataType type)
	{
		if (!LoadTxtData(type))
		{
			return false;
		}
		return true;
	}

	private bool LoadXmlData(UIDataType type)
	{
		if (mArrExcel[(int)type] != null)
		{
			return true;
		}
		string assetname = mRootPath + "&" + type;
		TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(assetname) as TextAsset;
		if (textAsset == null)
		{
			return false;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(textAsset.text);
		}
		catch (Exception ex)
		{
			UELogMan.LogError(string.Concat("Load Xml error : type == ", type, "\n", ex.ToString()));
			return false;
		}
		try
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("ns", "urn:schemas-microsoft-com:office:spreadsheet");
			UIExcel uIExcel = new UIExcel(type);
			XmlNodeList sheets = xmlDocument.SelectNodes("/ns:Workbook/ns:Worksheet", xmlNamespaceManager);
			if (uIExcel.LoadData(sheets, xmlNamespaceManager))
			{
				UEEngineRoot.ResMgr.ReleaseAsset(assetname, true);
				mArrExcel[(int)type] = uIExcel;
				return true;
			}
			return false;
		}
		catch (Exception ex2)
		{
			UELogMan.LogError(string.Concat("Parse Xml error : type == ", type, "\n", ex2.ToString()));
			return false;
		}
	}

	private bool LoadTxtData(UIDataType type)
	{
		if (mArrExcel[(int)type] != null)
		{
			return true;
		}
		lines.Clear();
		try
		{
			string assetname = mRootPath + "&" + type;
			string text = null;
			TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(assetname) as TextAsset;
			if (textAsset != null)
			{
				UETextFile uETextFile = new UETextFile(Encoding.UTF8);
				if (uETextFile.OpenRead(textAsset.bytes))
				{
					do
					{
						if (!string.IsNullOrEmpty(text))
						{
							lines.Add(text);
						}
						text = uETextFile.Reader.ReadLine();
					}
					while (text != null);
				}
				uETextFile.Close();
				uETextFile = null;
			}
			textAsset = null;
			UEEngineRoot.ResMgr.ReleaseAsset(assetname, true);
		}
		catch (Exception ex)
		{
			UELogMan.LogError(string.Concat("Load UIData error : type == ", type, "\n", ex.ToString()));
			return false;
		}
		try
		{
			UIExcel uIExcel = new UIExcel(type);
			if (uIExcel.LoadData(lines))
			{
				mArrExcel[(int)type] = uIExcel;
				return true;
			}
			return false;
		}
		catch (Exception ex2)
		{
			UELogMan.LogError(string.Concat("Parse UIData error : type == ", type, "\n", ex2.ToString()));
			return false;
		}
	}

	public static UIDataBase CreateTypeData(UIDataType dt)
	{
		UIDataBase uIDataBase = null;
		switch (dt)
		{
		case UIDataType.FightPowerHelper:
			uIDataBase = new UIDataFPHelper();
			break;
		case UIDataType.Award3v3Main:
			uIDataBase = new UIDataAward3v3Main();
			break;
		case UIDataType.Title:
			uIDataBase = new UIDataTitle();
			break;
		case UIDataType.Dungeon:
			uIDataBase = new UIDataDungeon();
			break;
		case UIDataType.Skin:
			uIDataBase = new UIDataSkin();
			break;
		case UIDataType.Skill:
			uIDataBase = new UIDataSkill();
			break;
		case UIDataType.GradeUp:
			uIDataBase = new UIDataGradeUp();
			break;
		case UIDataType.DungeonPrize:
			uIDataBase = new UIDataDungeonPrize();
			break;
		case UIDataType.Adventure:
			uIDataBase = new UIDataAdventure();
			break;
		case UIDataType.Achievement:
			uIDataBase = new UIDataAchievement();
			break;
		case UIDataType.DailyTask:
			uIDataBase = new UIDataDailyTask();
			break;
		case UIDataType.UnLock:
			uIDataBase = new UIDataUnLock();
			break;
		case UIDataType.BountyTask:
			uIDataBase = new UIDataBountyTask();
			break;
		case UIDataType.ServantItem:
			uIDataBase = new UIDataServantItem();
			break;
		case UIDataType.ServantShape:
			uIDataBase = new UIDataServantShape();
			break;
		case UIDataType.Compose:
			uIDataBase = new UIDataCompose();
			break;
		case UIDataType.DailyTaskConf:
			uIDataBase = new UIDataDailyTaskConf();
			break;
		case UIDataType.IvtrItem:
			uIDataBase = new UIDataIvtrItem();
			break;
		case UIDataType.BountyTaskFake:
			uIDataBase = new UIDataBountyTaskFake();
			break;
		case UIDataType.Mount:
			uIDataBase = new UIDataMount();
			break;
		case UIDataType.ServantSkill:
			uIDataBase = new UIDataServantSkill();
			break;
		case UIDataType.ActivityInfo:
			uIDataBase = new UIDataActivityInfo();
			break;
		case UIDataType.SwitchProf:
			uIDataBase = new UIDataSwitchProf();
			break;
		case UIDataType.BountyTaskTarget:
			uIDataBase = new UIDataBountyTaskTarget();
			break;
		case UIDataType.SpecialDialog:
			uIDataBase = new UIDataSpecialDialog();
			break;
		case UIDataType.AuctionType:
			uIDataBase = new UIDataAuctionType();
			break;
		case UIDataType.LevelInterval:
			uIDataBase = new UIDataLevelInterval();
			break;
		case UIDataType.Wing:
			uIDataBase = new UIDataWing();
			break;
		case UIDataType.Welfare:
			uIDataBase = new UIDataWelfare();
			break;
		case UIDataType.ActivityAwardTempl:
			uIDataBase = new UIDataActivityAwardTempl();
			break;
		case UIDataType.BatchAward:
			uIDataBase = new UIDataBatchAward();
			break;
		case UIDataType.Exchange:
			uIDataBase = new UIDataExchange();
			break;
		case UIDataType.Rank:
			uIDataBase = new UIDataRank();
			break;
		case UIDataType.Arena3v3Title:
			uIDataBase = new UIDataArena3v3Title();
			break;
		case UIDataType.RedPointLevel:
			uIDataBase = new UIDataRedPointLevel();
			break;
		case UIDataType.LeaguePower:
			uIDataBase = new UIDataLeaguePower();
			break;
		case UIDataType.Loading:
			uIDataBase = new UIDataLoading();
			break;
		case UIDataType.LoadingWeight:
			uIDataBase = new UIDataLoadingWeight();
			break;
		case UIDataType.LoadingTip:
			uIDataBase = new UIDataLoadingTip();
			break;
		case UIDataType.GeneralLimit:
			uIDataBase = new UIDataGeneralLimit();
			break;
		case UIDataType.VIP:
			uIDataBase = new UIDataVip();
			break;
		case UIDataType.FeederTask:
			uIDataBase = new UIDataFeederTask();
			break;
		case UIDataType.ChaosWar:
			uIDataBase = new UIDataChaosWar();
			break;
		case UIDataType.EquipRefinePreview:
			uIDataBase = new UIDataEquipRefinePreview();
			break;
		case UIDataType.WhatsNew:
			uIDataBase = new UIDataWhatsNew();
			break;
		case UIDataType.MarriageInfo:
			uIDataBase = new UIDataMarriageInfo();
			break;
		case UIDataType.OneKeyAutoMatch:
			uIDataBase = new UIDataAutoMatch();
			break;
		case UIDataType.CampBattleMapPoint:
			uIDataBase = new UIDataCampBattleMapPoint();
			break;
		case UIDataType.AutoReBornForbid:
			uIDataBase = new UIDataAutoReBornForbid();
			break;
		case UIDataType.HomeLandObj:
			uIDataBase = new UIDataHomeLandObj();
			break;
		case UIDataType.HomeFurniture:
			uIDataBase = new UIDataHomeFurniture();
			break;
		case UIDataType.BuyBack:
			uIDataBase = new UIDataBuyBack();
			break;
		case UIDataType.Horcrux:
			uIDataBase = new UIDataHorcrux();
			break;
		case UIDataType.HomeFurnitureSuit:
			uIDataBase = new UIDataHomeFurnitureSuit();
			break;
		case UIDataType.HomeFurnitureUpgrade:
			uIDataBase = new UIDataHomeFurnitureUpgrade();
			break;
		case UIDataType.FightPointConf:
			uIDataBase = new UIDataFightPointConf();
			break;
		case UIDataType.HundredTowerMap:
			uIDataBase = new UIDataHundredTowerMap();
			break;
		case UIDataType.WelfareTask:
			uIDataBase = new UIDataWelfareTask();
			break;
		case UIDataType.PreviewPush:
			uIDataBase = new UIDataPreviewPush();
			break;
		case UIDataType.WelfareTaskActivity:
			uIDataBase = new UIDataWelfareTaskActivity();
			break;
		case UIDataType.WonderfulActivity:
			uIDataBase = new UIDataWonderfulActivity();
			break;
		case UIDataType.ChatSkin:
			uIDataBase = new UIDataChatSkin();
			break;
		case UIDataType.ReturnHonor:
			uIDataBase = new UIDataReturnHonor();
			break;
		case UIDataType.MilitaryTitle:
			uIDataBase = new UIDataMilitaryTitle();
			break;
		case UIDataType.MilitaryMedalQualityFilter:
			uIDataBase = new UIDataMilitaryMedalQualityFilter();
			break;
		case UIDataType.CommonCultivateStorage:
			uIDataBase = new UIDataCommonCultivateStorage();
			break;
		case UIDataType.CommonCultivatePackage:
			uIDataBase = new UIDataCommonCultivatePackage();
			break;
		case UIDataType.FightPowerCompare:
			uIDataBase = new UIDataFightPowerCompare();
			break;
		case UIDataType.PropValueToFightPower:
			uIDataBase = new UIDataPropValueToFightPower();
			break;
		default:
			UELogMan.LogError("CreateTypeData Error : " + dt);
			break;
		}
		if (uIDataBase != null)
		{
			uIDataBase.dataType = dt;
		}
		return uIDataBase;
	}
}
