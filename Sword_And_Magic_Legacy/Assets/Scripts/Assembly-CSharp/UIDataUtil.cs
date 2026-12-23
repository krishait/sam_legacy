using System.Collections.Generic;

public class UIDataUtil
{
	private static List<UIDataFPHelper> msLstFPHelper;

	private static List<UIDataCompose> msLstCompose;

	private static List<UIDataSpecialDialog> msLstDontDestoryOnLoad;

	private static List<string> msDlgsSaveOnLoad;

	private static List<string> msDlgsSaveOnCommonBtnClose;

	private static List<UIDataSkin> msLstSkin;

	private static List<UIDataChatSkin> msLstChatSkin;

	private static List<UIDataMount> msLstMount;

	private static List<UIDataAdventure> msLstAdventure;

	private static List<UIDataRedPointLevel> msLstRedPointLevel;

	private static List<UIDataDailyTask> msLstDailyTask;

	private static List<UIDataWing> msLstWing;

	private static List<UIDataServantItem> msLstServantItem;

	private static List<UIDataServantShape> msLstServantShape;

	private static List<UIDataServantSkill> msLstServantSkill;

	private static List<UIDataSkill> msLstSkill;

	private static List<UIDataActivityInfo> msLstActivityInfo;

	private static List<UIDataDailyTaskConf> msLstDailyTaskConf;

	private static List<UIDataBountyTaskFake> msLstBountyTaskFake;

	private static List<UIDataTitle> msLstTitle;

	private static List<UIDataLevelInterval> msLstLevelInterval;

	private static List<UIDataBountyTask> msLstBountyTask;

	private static List<UIDataArena3v3Title> msLstArena3v3Title;

	private static List<UIDataAward3v3Main> msLstAward3v3Main;

	private static List<UIDataAuctionType> msLstAuctionType;

	private static List<UIDataDungeonPrize> msLstDungeonPrize;

	private static List<UIDataIvtrItem> msLstIvtrItem;

	private static List<UIDataExchange> msLstExchange;

	private static List<UIDataLeaguePower> msLstLeaguePower;

	private static List<UIDataGradeUp> msLstGradeUp;

	private static List<UIDataLoading> msLstLoading;

	private static List<UIDataLoadingWeight> msLstLoadingWeight;

	private static Dictionary<int, List<string>> msLstLoadingTip;

	private static List<UIDataRank> msLstRank;

	private static List<UIDataSwitchProf> msLstSwitchProf;

	private static List<UIDataUnLock> msLstUnLock;

	private static List<UIDataWelfare> msLstWelfare;

	private static List<UIDataBatchAward> msLstBatchAward;

	private static List<UIDataActivityAwardTempl> msLstActivityAwardTempl;

	private static List<UIDataGeneralLimit> msLstGeneralLimit;

	private static List<UIDataVip> msLstVip;

	private static List<List<UIDataDungeon>> LstsDungeon;

	private static List<UIDataFeederTask> LstsFeederTask;

	private static List<UIDataChaosWar> msLstChaosWar;

	private static List<UIDataWhatsNew> msLstWhatsNew;

	private static List<UIDataEquipRefinePreview> msLstEquipRefinePreview;

	private static List<UIDataMarriageInfo> msLstMarriageInfo;

	private static List<UIDataAutoMatch> msLstAutoMatch;

	private static List<UIDataCampBattleMapPoint> msLstCampBattleMapPoint;

	private static List<UIDataAutoReBornForbid> msLstAutoReborn;

	private static List<UIDataHomeLandObj> msLstHomeObj;

	private static List<UIDataHomeFurniture> msLstHomeFurniture;

	private static List<UIDataBuyBack> msLstBuyBackTempl;

	private static List<UIDataHorcrux> msLstHorcrux;

	private static List<UIDataHomeFurnitureSuit> msLstHomeFurnitureSuit;

	private static List<UIDataHomeFurnitureUpgrade> msLstHomeFurnitureUpgrade;

	private static List<UIDataFightPointConf> msLstFightPointConf;

	private static List<UIDataHundredTowerMap> msLstHundredTowerMap;

	private static List<UIDataWelfareTask> msLstWelfareTask;

	private static List<UIDataPreviewPush> msLstPreviewPush;

	private static List<UIDataWelfareTaskActivity> msLstWelfareTaskActivity;

	private static List<UIDataWonderfulActivity> msLstWelfareWonderfulActivity;

	private static List<UIDataReturnHonor> msLstReturnHonor;

	private static List<UIDataMilitaryTitle> msLstMilitaryTitle;

	private static List<UIDataMilitaryMedalQualityFilter> msLstMilitaryMedalQualityFilter;

	private static List<UIDataCommonCultivateStorage> msLstCommonCultivateStorage;

	private static List<UIDataCommonCultivatePackage> msLstCommonCultivatePackage;

	private static List<UIDataFightPowerCompare> msLstFightPowerCompare;

	private static List<UIDataPropValueToFightPower> msLstPropValueToFightPower;

	public static List<UIDataFPHelper> GetLstFPHelper()
	{
		if (msLstFPHelper == null)
		{
			msLstFPHelper = UEGlobal.GetUIDataMan().GetDataList<UIDataFPHelper>(UIDataType.FightPowerHelper);
		}
		return msLstFPHelper;
	}

	public static List<UIDataCompose> GetLstCompose()
	{
		if (msLstCompose == null)
		{
			msLstCompose = UEGlobal.GetUIDataMan().GetDataList<UIDataCompose>(UIDataType.Compose);
		}
		return msLstCompose;
	}

	public static List<UIDataSpecialDialog> GetLstSpecialDialog()
	{
		if (msLstDontDestoryOnLoad == null)
		{
			msLstDontDestoryOnLoad = UEGlobal.GetUIDataMan().GetDataList<UIDataSpecialDialog>(UIDataType.SpecialDialog);
		}
		return msLstDontDestoryOnLoad;
	}

	public static List<string> GetDlgsSavedOnLoad(int playerLevel)
	{
		if (msDlgsSaveOnLoad == null)
		{
			msDlgsSaveOnLoad = new List<string>();
			List<UIDataSpecialDialog> lstSpecialDialog = GetLstSpecialDialog();
			if (lstSpecialDialog != null)
			{
				for (int i = 0; i < lstSpecialDialog.Count; i++)
				{
					if (lstSpecialDialog[i].IsSaveOnLoad(playerLevel))
					{
						msDlgsSaveOnLoad.Add(lstSpecialDialog[i].name);
					}
				}
			}
		}
		return msDlgsSaveOnLoad;
	}

	public static List<string> GetDlgsSavedOnBtnClose()
	{
		if (msDlgsSaveOnCommonBtnClose == null)
		{
			msDlgsSaveOnCommonBtnClose = new List<string>();
			List<UIDataSpecialDialog> lstSpecialDialog = GetLstSpecialDialog();
			if (lstSpecialDialog != null)
			{
				for (int i = 0; i < lstSpecialDialog.Count; i++)
				{
					if (lstSpecialDialog[i].saveOnBtnClose > 0)
					{
						msDlgsSaveOnCommonBtnClose.Add(lstSpecialDialog[i].name);
					}
				}
			}
		}
		return msDlgsSaveOnCommonBtnClose;
	}

	public static List<UIDataSkin> GetLstSkin()
	{
		if (msLstSkin == null)
		{
			msLstSkin = UEGlobal.GetUIDataMan().GetDataList<UIDataSkin>(UIDataType.Skin);
		}
		return msLstSkin;
	}

	public static List<UIDataChatSkin> GetLstChatSkin()
	{
		if (msLstChatSkin == null)
		{
			msLstChatSkin = UEGlobal.GetUIDataMan().GetDataList<UIDataChatSkin>(UIDataType.ChatSkin);
		}
		return msLstChatSkin;
	}

	public static List<UIDataMount> GetLstMount()
	{
		if (msLstMount == null)
		{
			msLstMount = UEGlobal.GetUIDataMan().GetDataList<UIDataMount>(UIDataType.Mount);
		}
		return msLstMount;
	}

	public static List<UIDataAdventure> GetLstAdventure()
	{
		if (msLstAdventure == null)
		{
			msLstAdventure = UEGlobal.GetUIDataMan().GetDataList<UIDataAdventure>(UIDataType.Adventure);
		}
		return msLstAdventure;
	}

	public static List<UIDataRedPointLevel> GetLstRedPointLevel()
	{
		if (msLstRedPointLevel == null)
		{
			msLstRedPointLevel = UEGlobal.GetUIDataMan().GetDataList<UIDataRedPointLevel>(UIDataType.RedPointLevel);
		}
		return msLstRedPointLevel;
	}

	public static List<UIDataDailyTask> GetLstDailyTask()
	{
		if (msLstDailyTask == null)
		{
			msLstDailyTask = UEGlobal.GetUIDataMan().GetDataList<UIDataDailyTask>(UIDataType.DailyTask);
		}
		return msLstDailyTask;
	}

	public static List<UIDataWing> GetLstWing()
	{
		if (msLstWing == null)
		{
			msLstWing = UEGlobal.GetUIDataMan().GetDataList<UIDataWing>(UIDataType.Wing);
		}
		return msLstWing;
	}

	public static List<UIDataServantItem> GetLstServantItem()
	{
		if (msLstServantItem == null)
		{
			msLstServantItem = UEGlobal.GetUIDataMan().GetDataList<UIDataServantItem>(UIDataType.ServantItem);
		}
		return msLstServantItem;
	}

	public static List<UIDataServantShape> GetLstServantShape()
	{
		if (msLstServantShape == null)
		{
			msLstServantShape = UEGlobal.GetUIDataMan().GetDataList<UIDataServantShape>(UIDataType.ServantShape);
		}
		return msLstServantShape;
	}

	public static List<UIDataServantSkill> GetLstServantSkill()
	{
		if (msLstServantSkill == null)
		{
			msLstServantSkill = UEGlobal.GetUIDataMan().GetDataList<UIDataServantSkill>(UIDataType.ServantSkill);
		}
		return msLstServantSkill;
	}

	public static List<UIDataSkill> GetLstSkill()
	{
		if (msLstSkill == null)
		{
			msLstSkill = UEGlobal.GetUIDataMan().GetDataList<UIDataSkill>(UIDataType.Skill);
		}
		return msLstSkill;
	}

	public static List<UIDataActivityInfo> GetLstActivityInfo()
	{
		if (msLstActivityInfo == null)
		{
			msLstActivityInfo = UEGlobal.GetUIDataMan().GetDataList<UIDataActivityInfo>(UIDataType.ActivityInfo);
		}
		return msLstActivityInfo;
	}

	public static List<UIDataDailyTaskConf> GetLstDailyTaskConf()
	{
		if (msLstDailyTaskConf == null)
		{
			msLstDailyTaskConf = UEGlobal.GetUIDataMan().GetDataList<UIDataDailyTaskConf>(UIDataType.DailyTaskConf);
		}
		return msLstDailyTaskConf;
	}

	public static List<UIDataBountyTaskFake> GetLstBountyTaskFake()
	{
		if (msLstBountyTaskFake == null)
		{
			msLstBountyTaskFake = UEGlobal.GetUIDataMan().GetDataList<UIDataBountyTaskFake>(UIDataType.BountyTaskFake);
		}
		return msLstBountyTaskFake;
	}

	public static List<UIDataTitle> GetLstTitle()
	{
		if (msLstTitle == null)
		{
			msLstTitle = UEGlobal.GetUIDataMan().GetDataList<UIDataTitle>(UIDataType.Title);
		}
		return msLstTitle;
	}

	public static List<UIDataLevelInterval> GetLstLevelInterval()
	{
		if (msLstLevelInterval == null)
		{
			msLstLevelInterval = UEGlobal.GetUIDataMan().GetDataList<UIDataLevelInterval>(UIDataType.LevelInterval);
		}
		return msLstLevelInterval;
	}

	public static List<UIDataBountyTask> GetLstBountyTask()
	{
		if (msLstBountyTask == null)
		{
			msLstBountyTask = UEGlobal.GetUIDataMan().GetDataList<UIDataBountyTask>(UIDataType.BountyTask);
		}
		return msLstBountyTask;
	}

	public static List<UIDataArena3v3Title> GetLstArena3v3Title()
	{
		if (msLstArena3v3Title == null)
		{
			msLstArena3v3Title = UEGlobal.GetUIDataMan().GetDataList<UIDataArena3v3Title>(UIDataType.Arena3v3Title);
		}
		return msLstArena3v3Title;
	}

	public static List<UIDataAward3v3Main> GetLstAward3v3Main()
	{
		if (msLstAward3v3Main == null)
		{
			msLstAward3v3Main = UEGlobal.GetUIDataMan().GetDataList<UIDataAward3v3Main>(UIDataType.Award3v3Main);
		}
		return msLstAward3v3Main;
	}

	public static List<UIDataAuctionType> GetLstAuctionType()
	{
		if (msLstAuctionType == null)
		{
			msLstAuctionType = UEGlobal.GetUIDataMan().GetDataList<UIDataAuctionType>(UIDataType.AuctionType);
		}
		return msLstAuctionType;
	}

	public static List<UIDataDungeonPrize> GetLstDungeonPrize()
	{
		if (msLstDungeonPrize == null)
		{
			msLstDungeonPrize = UEGlobal.GetUIDataMan().GetDataList<UIDataDungeonPrize>(UIDataType.DungeonPrize);
		}
		return msLstDungeonPrize;
	}

	public static List<UIDataIvtrItem> GetLstIvtrItem()
	{
		if (msLstIvtrItem == null)
		{
			msLstIvtrItem = UEGlobal.GetUIDataMan().GetDataList<UIDataIvtrItem>(UIDataType.IvtrItem);
		}
		return msLstIvtrItem;
	}

	public static List<UIDataExchange> GetLstExchange()
	{
		if (msLstExchange == null)
		{
			msLstExchange = UEGlobal.GetUIDataMan().GetDataList<UIDataExchange>(UIDataType.Exchange);
		}
		return msLstExchange;
	}

	public static List<UIDataLeaguePower> GetLstLeaguePower()
	{
		if (msLstLeaguePower == null)
		{
			msLstLeaguePower = UEGlobal.GetUIDataMan().GetDataList<UIDataLeaguePower>(UIDataType.LeaguePower);
		}
		return msLstLeaguePower;
	}

	public static List<UIDataGradeUp> GetLstGradeUp()
	{
		if (msLstGradeUp == null)
		{
			msLstGradeUp = UEGlobal.GetUIDataMan().GetDataList<UIDataGradeUp>(UIDataType.GradeUp);
		}
		return msLstGradeUp;
	}

	public static List<UIDataLoading> GetLstLoading()
	{
		if (msLstLoading == null)
		{
			msLstLoading = UEGlobal.GetUIDataMan().GetDataList<UIDataLoading>(UIDataType.Loading);
		}
		return msLstLoading;
	}

	public static List<UIDataLoadingWeight> GetLstLoadingWeight()
	{
		if (msLstLoadingWeight == null)
		{
			msLstLoadingWeight = UEGlobal.GetUIDataMan().GetDataList<UIDataLoadingWeight>(UIDataType.LoadingWeight);
		}
		return msLstLoadingWeight;
	}

	public static Dictionary<int, List<string>> GetLstLoadingTip()
	{
		if (msLstLoadingTip == null)
		{
			msLstLoadingTip = new Dictionary<int, List<string>>();
			List<UIDataLoadingTip> dataList = UEGlobal.GetUIDataMan().GetDataList<UIDataLoadingTip>(UIDataType.LoadingTip);
			if (dataList != null)
			{
				for (int i = 0; i < dataList.Count; i++)
				{
					int img = dataList[i].img;
					string tip = dataList[i].Tip;
					if (msLstLoadingTip.ContainsKey(img))
					{
						msLstLoadingTip[img].Add(tip);
						continue;
					}
					List<string> list = new List<string>();
					list.Add(tip);
					msLstLoadingTip.Add(img, list);
				}
			}
		}
		return msLstLoadingTip;
	}

	public static List<UIDataRank> GetLstRank()
	{
		if (msLstRank == null)
		{
			msLstRank = UEGlobal.GetUIDataMan().GetDataList<UIDataRank>(UIDataType.Rank);
		}
		return msLstRank;
	}

	public static List<UIDataSwitchProf> GetLstSwitchProf()
	{
		if (msLstSwitchProf == null)
		{
			msLstSwitchProf = UEGlobal.GetUIDataMan().GetDataList<UIDataSwitchProf>(UIDataType.SwitchProf);
		}
		return msLstSwitchProf;
	}

	public static List<UIDataUnLock> GetLstUnLock()
	{
		if (msLstUnLock == null)
		{
			msLstUnLock = UEGlobal.GetUIDataMan().GetDataList<UIDataUnLock>(UIDataType.UnLock);
		}
		return msLstUnLock;
	}

	public static List<UIDataWelfare> GetLstWelfare()
	{
		if (msLstWelfare == null)
		{
			msLstWelfare = UEGlobal.GetUIDataMan().GetDataList<UIDataWelfare>(UIDataType.Welfare);
		}
		return msLstWelfare;
	}

	public static List<UIDataBatchAward> GetLstBatchAward()
	{
		if (msLstBatchAward == null)
		{
			msLstBatchAward = UEGlobal.GetUIDataMan().GetDataList<UIDataBatchAward>(UIDataType.BatchAward);
		}
		return msLstBatchAward;
	}

	public static List<UIDataActivityAwardTempl> GetLstActivityAwardTempl()
	{
		if (msLstActivityAwardTempl == null)
		{
			msLstActivityAwardTempl = UEGlobal.GetUIDataMan().GetDataList<UIDataActivityAwardTempl>(UIDataType.ActivityAwardTempl);
		}
		return msLstActivityAwardTempl;
	}

	public static List<UIDataGeneralLimit> GetLstGeneralLimit()
	{
		if (msLstGeneralLimit == null)
		{
			msLstGeneralLimit = UEGlobal.GetUIDataMan().GetDataList<UIDataGeneralLimit>(UIDataType.GeneralLimit);
		}
		return msLstGeneralLimit;
	}

	public static UIDataGeneralLimit GetGeneralLimit(int id)
	{
		if (UEGlobal.GetUIDataMan() != null)
		{
			return UEGlobal.GetUIDataMan().GetData(UIDataType.GeneralLimit, id) as UIDataGeneralLimit;
		}
		return null;
	}

	public static List<UIDataVip> GetLstVip()
	{
		if (msLstVip == null)
		{
			msLstVip = UEGlobal.GetUIDataMan().GetDataList<UIDataVip>(UIDataType.VIP);
		}
		return msLstVip;
	}

	public static List<List<UIDataDungeon>> GetLstDungeons()
	{
		if (LstsDungeon == null)
		{
			LstsDungeon = UEGlobal.GetUIDataMan().GetDataLists<UIDataDungeon>(UIDataType.Dungeon);
		}
		return LstsDungeon;
	}

	public static List<UIDataFeederTask> GetLstFeederTask()
	{
		if (LstsFeederTask == null)
		{
			LstsFeederTask = UEGlobal.GetUIDataMan().GetDataList<UIDataFeederTask>(UIDataType.FeederTask);
		}
		return LstsFeederTask;
	}

	public static List<UIDataChaosWar> GetLstChaosWar()
	{
		if (msLstChaosWar == null)
		{
			msLstChaosWar = UEGlobal.GetUIDataMan().GetDataList<UIDataChaosWar>(UIDataType.ChaosWar);
		}
		return msLstChaosWar;
	}

	public static List<UIDataWhatsNew> GetLstWhatsNew()
	{
		if (msLstWhatsNew == null)
		{
			msLstWhatsNew = UEGlobal.GetUIDataMan().GetDataList<UIDataWhatsNew>(UIDataType.WhatsNew);
		}
		return msLstWhatsNew;
	}

	public static List<UIDataEquipRefinePreview> GetLstEquipRefinePreview()
	{
		if (msLstEquipRefinePreview == null)
		{
			msLstEquipRefinePreview = UEGlobal.GetUIDataMan().GetDataList<UIDataEquipRefinePreview>(UIDataType.EquipRefinePreview);
		}
		return msLstEquipRefinePreview;
	}

	public static List<UIDataMarriageInfo> GetLstMarriageInfo()
	{
		if (msLstMarriageInfo == null)
		{
			msLstMarriageInfo = UEGlobal.GetUIDataMan().GetDataList<UIDataMarriageInfo>(UIDataType.MarriageInfo);
		}
		return msLstMarriageInfo;
	}

	public static List<UIDataAutoMatch> GetLstAutoMatch()
	{
		if (msLstAutoMatch == null)
		{
			msLstAutoMatch = UEGlobal.GetUIDataMan().GetDataList<UIDataAutoMatch>(UIDataType.OneKeyAutoMatch);
		}
		return msLstAutoMatch;
	}

	public static List<UIDataCampBattleMapPoint> GetLstCampBattleMapPoint()
	{
		if (msLstCampBattleMapPoint == null)
		{
			msLstCampBattleMapPoint = UEGlobal.GetUIDataMan().GetDataList<UIDataCampBattleMapPoint>(UIDataType.CampBattleMapPoint);
		}
		return msLstCampBattleMapPoint;
	}

	public static List<UIDataAutoReBornForbid> GetLstAutoReborn()
	{
		if (msLstAutoReborn == null)
		{
			msLstAutoReborn = UEGlobal.GetUIDataMan().GetDataList<UIDataAutoReBornForbid>(UIDataType.AutoReBornForbid);
		}
		return msLstAutoReborn;
	}

	public static List<UIDataHomeLandObj> GetLstHomeObj()
	{
		if (msLstHomeObj == null)
		{
			msLstHomeObj = UEGlobal.GetUIDataMan().GetDataList<UIDataHomeLandObj>(UIDataType.HomeLandObj);
		}
		return msLstHomeObj;
	}

	public static List<UIDataHomeFurniture> GetLstHomeFurniture()
	{
		if (msLstHomeFurniture == null)
		{
			msLstHomeFurniture = UEGlobal.GetUIDataMan().GetDataList<UIDataHomeFurniture>(UIDataType.HomeFurniture);
		}
		return msLstHomeFurniture;
	}

	public static List<UIDataBuyBack> GetLstBuyBackTempl()
	{
		if (msLstBuyBackTempl == null)
		{
			msLstBuyBackTempl = UEGlobal.GetUIDataMan().GetDataList<UIDataBuyBack>(UIDataType.BuyBack);
		}
		return msLstBuyBackTempl;
	}

	public static List<UIDataHorcrux> GetLstHorcrux()
	{
		if (msLstHorcrux == null)
		{
			msLstHorcrux = UEGlobal.GetUIDataMan().GetDataList<UIDataHorcrux>(UIDataType.Horcrux);
		}
		return msLstHorcrux;
	}

	public static List<UIDataHomeFurnitureSuit> GetLstHomeFurnitureSuit()
	{
		if (msLstHomeFurnitureSuit == null)
		{
			msLstHomeFurnitureSuit = UEGlobal.GetUIDataMan().GetDataList<UIDataHomeFurnitureSuit>(UIDataType.HomeFurnitureSuit);
		}
		return msLstHomeFurnitureSuit;
	}

	public static List<UIDataHomeFurnitureUpgrade> GetLstHomeFurnitureUpgrade()
	{
		if (msLstHomeFurnitureUpgrade == null)
		{
			msLstHomeFurnitureUpgrade = UEGlobal.GetUIDataMan().GetDataList<UIDataHomeFurnitureUpgrade>(UIDataType.HomeFurnitureUpgrade);
		}
		return msLstHomeFurnitureUpgrade;
	}

	public static List<UIDataFightPointConf> GetLstFightPointConf()
	{
		if (msLstFightPointConf == null)
		{
			msLstFightPointConf = UEGlobal.GetUIDataMan().GetDataList<UIDataFightPointConf>(UIDataType.FightPointConf);
		}
		return msLstFightPointConf;
	}

	public static List<UIDataHundredTowerMap> GetLstHundredTowerMap()
	{
		if (msLstHundredTowerMap == null)
		{
			msLstHundredTowerMap = UEGlobal.GetUIDataMan().GetDataList<UIDataHundredTowerMap>(UIDataType.HundredTowerMap);
		}
		return msLstHundredTowerMap;
	}

	public static List<UIDataWelfareTask> GetLstWelfareTask()
	{
		if (msLstWelfareTask == null)
		{
			msLstWelfareTask = UEGlobal.GetUIDataMan().GetDataList<UIDataWelfareTask>(UIDataType.WelfareTask);
		}
		return msLstWelfareTask;
	}

	public static List<UIDataPreviewPush> GetLstPreviewPush()
	{
		if (msLstPreviewPush == null)
		{
			msLstPreviewPush = UEGlobal.GetUIDataMan().GetDataList<UIDataPreviewPush>(UIDataType.PreviewPush);
		}
		return msLstPreviewPush;
	}

	public static List<UIDataWelfareTaskActivity> GetLstWelfareTaskActivity()
	{
		if (msLstWelfareTaskActivity == null)
		{
			msLstWelfareTaskActivity = UEGlobal.GetUIDataMan().GetDataList<UIDataWelfareTaskActivity>(UIDataType.WelfareTaskActivity);
		}
		return msLstWelfareTaskActivity;
	}

	public static List<UIDataWonderfulActivity> GetLstWelfareWonderfulActivity()
	{
		if (msLstWelfareWonderfulActivity == null)
		{
			msLstWelfareWonderfulActivity = UEGlobal.GetUIDataMan().GetDataList<UIDataWonderfulActivity>(UIDataType.WonderfulActivity);
		}
		return msLstWelfareWonderfulActivity;
	}

	public static List<UIDataReturnHonor> GetLstReturnHonor()
	{
		if (msLstReturnHonor == null)
		{
			msLstReturnHonor = UEGlobal.GetUIDataMan().GetDataList<UIDataReturnHonor>(UIDataType.ReturnHonor);
		}
		return msLstReturnHonor;
	}

	public static List<UIDataMilitaryTitle> GetLstMilitaryTitle()
	{
		if (msLstMilitaryTitle == null)
		{
			msLstMilitaryTitle = UEGlobal.GetUIDataMan().GetDataList<UIDataMilitaryTitle>(UIDataType.MilitaryTitle);
		}
		return msLstMilitaryTitle;
	}

	public static List<UIDataMilitaryMedalQualityFilter> GetLstMilitaryMedalQualityFilter()
	{
		if (msLstMilitaryMedalQualityFilter == null)
		{
			msLstMilitaryMedalQualityFilter = UEGlobal.GetUIDataMan().GetDataList<UIDataMilitaryMedalQualityFilter>(UIDataType.MilitaryMedalQualityFilter);
		}
		return msLstMilitaryMedalQualityFilter;
	}

	public static List<UIDataCommonCultivateStorage> GetLstCommonCultivateStorage()
	{
		if (msLstCommonCultivateStorage == null)
		{
			msLstCommonCultivateStorage = UEGlobal.GetUIDataMan().GetDataList<UIDataCommonCultivateStorage>(UIDataType.CommonCultivateStorage);
		}
		return msLstCommonCultivateStorage;
	}

	public static List<UIDataCommonCultivatePackage> GetLstCommonCultivatePackage()
	{
		if (msLstCommonCultivatePackage == null)
		{
			msLstCommonCultivatePackage = UEGlobal.GetUIDataMan().GetDataList<UIDataCommonCultivatePackage>(UIDataType.CommonCultivatePackage);
		}
		return msLstCommonCultivatePackage;
	}

	public static List<UIDataFightPowerCompare> GetLstFightPowerCompare()
	{
		if (msLstFightPowerCompare == null)
		{
			msLstFightPowerCompare = UEGlobal.GetUIDataMan().GetDataList<UIDataFightPowerCompare>(UIDataType.FightPowerCompare);
		}
		return msLstFightPowerCompare;
	}

	public static List<UIDataPropValueToFightPower> GetLstPropValueToFightPower()
	{
		if (msLstPropValueToFightPower == null)
		{
			msLstPropValueToFightPower = UEGlobal.GetUIDataMan().GetDataList<UIDataPropValueToFightPower>(UIDataType.PropValueToFightPower);
		}
		return msLstPropValueToFightPower;
	}
}
