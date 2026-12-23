using System;
using UEEngine;
using UnityEngine;

public class UEXmlConfigMan
{
	public enum ConfigType
	{
		ActionName = 0,
		BuffVisual = 1,
		BuffLevelShow = 2,
		Instance = 3,
		SkillShortcut = 4,
		LinkOperate = 5,
		LoginRole = 6,
		UIRejectConf = 7,
		HelpInfo = 8,
		HelpEvent = 9,
		WeaponEnhance = 10,
		Mount = 11,
		BackGroundMusic = 12,
		ScnPreCache = 13,
		GamePreCache = 14,
		SystemSetting = 15,
		ItemPrice = 16,
		Auction = 17,
		AuctionPrice = 18,
		GemCompose = 19,
		Charge = 20,
		UEClientSpecialConf = 21,
		UIMiscConf = 22,
		LocalNotify = 23,
		UEUIEventConf = 24,
		HomeInstanceConf = 25,
		Count = 26
	}

	public const string CLIENT_SPECIAL_CONF = "Config&ClientSpecialConf";

	public const string UI_MISC_CONF = "Config&UIMiscConf";

	public const string UI_REJECT_CONF = "Config&UIRejectConf";

	public const string LOGIN_ROLE_CONF = "Config&LoginRoleConf";

	public const string LINK_OPERATE_CONF = "Config&LinkOperate";

	public const string SERVER_INFO_CONF = "Config&ServerInfoConfig";

	public const string INST_INFO_CONF = "Config&InstanceInfoConfig";

	public const string BUFF_LEVEL_SHOW_CONF = "Config&UIBuffLevelShowConfig";

	public const string UI_STAGE_CONF = "Config&UIStageConfig";

	public const string BUFF_VISUAL_CONF = "Config&BuffVisualConfig";

	public const string ACTION_NAME_CONF = "Config&ActionNameConfig";

	public const string SKILL_SHORTCUT_INFO_CONF = "Config&SkillShortcutConfig";

	public const string HELP_HINT_CONF = "Config&HelpHintConfig";

	public const string HELP_EVENT_CONF = "Config&HelpEventConfig";

	public const string WEAPON_ENHANCE_CONF = "Config&WeaponEnhanceConf";

	public const string BACKGROUND_MUSIC_CONF = "Config&BackGroundMusicConfig";

	public const string SCN_PRECACHE_CONF = "Config&ScnPreLoadConfig";

	public const string Game_PRECACHE_CONF = "Config&GamePreLoadConfig";

	public const string SYSTEM_SETTING_CONF = "Config&SystemSettingConf";

	public const string ITME_PRICE_CONF = "Config&ItemPriceConfig";

	public const string AUCTION_CONF = "Config&AuctionConfig";

	public const string AUCTION_PRICE_CONF = "Config&AuctionPriceConfig";

	public const string LOCAL_NOTIRY = "Config&LocolNotifyConfig";

	public const string GEM_COMPOSE = "Config&GemCompose";

	public const string CHARGE = "Config&Charge";

	public const string UI_EVENT_CONF = "Config&UIEventConf";

	public const string HOME_INSTANCE_CONF = "Config&HomeInstanceConf";

	private static UEXmlConfigMan msInstance = new UEXmlConfigMan();

	private UEXmlConfigBase[] mXmlConfigs;

	private StringsMap mConfigTextMap = new StringsMap();

	public UEXmlConfigMan()
	{
		mXmlConfigs = new UEXmlConfigBase[26];
	}

	public static UEXmlConfigMan GetInstance()
	{
		return msInstance;
	}

	public string GetConfigText(string key)
	{
		return mConfigTextMap.GetString(key);
	}

	public bool LoadAll()
	{
		string localizeFilePath = UELanguage.Get().GetLocalizeFilePath("Config&Language&xmlconf_text");
		if (!mConfigTextMap.LoadData(localizeFilePath))
		{
			UELogMan.LogError("load file error! path=" + localizeFilePath);
			return false;
		}
		for (ConfigType configType = ConfigType.ActionName; configType < ConfigType.Count; configType++)
		{
			try
			{
				string assetPath;
				UEXmlConfigBase uEXmlConfigBase = CreateConfig(configType, out assetPath);
				if (uEXmlConfigBase != null)
				{
					TextAsset textAsset = UEEngineRoot.ResMgr.GetAsset(assetPath) as TextAsset;
					if (!uEXmlConfigBase.LoadData(textAsset))
					{
						UELogMan.LogError("Load xml config error : " + configType);
						return false;
					}
					mXmlConfigs[(int)configType] = uEXmlConfigBase;
					textAsset = null;
					UEEngineRoot.ResMgr.ReleaseAsset(assetPath, true);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogError(string.Concat("Load xml config error : ", configType, "\n", ex.ToString()));
			}
		}
		return true;
	}

	private UEXmlConfigBase CreateConfig(ConfigType type, out string assetPath)
	{
		assetPath = string.Empty;
		UEXmlConfigBase result = null;
		switch (type)
		{
		case ConfigType.ActionName:
			result = new UEActionNameConf();
			assetPath = "Config&ActionNameConfig";
			break;
		case ConfigType.BuffVisual:
			result = new UEBuffVisualConfig();
			assetPath = "Config&BuffVisualConfig";
			break;
		case ConfigType.BuffLevelShow:
			result = new UEBuffLevelShowConfig();
			assetPath = "Config&UIBuffLevelShowConfig";
			break;
		case ConfigType.Instance:
			result = new UEInstance();
			assetPath = "Config&InstanceInfoConfig";
			break;
		case ConfigType.SkillShortcut:
			result = new UESkillShortcutConfig();
			assetPath = "Config&SkillShortcutConfig";
			break;
		case ConfigType.LinkOperate:
			result = new UELinkOperateConfig();
			assetPath = "Config&LinkOperate";
			break;
		case ConfigType.LoginRole:
			result = new UELoginRoleConf();
			assetPath = "Config&LoginRoleConf";
			break;
		case ConfigType.UIRejectConf:
			result = new UIRejectConf();
			assetPath = "Config&UIRejectConf";
			break;
		case ConfigType.UEClientSpecialConf:
			result = new UEClientSpecialConf();
			assetPath = "Config&ClientSpecialConf";
			break;
		case ConfigType.UIMiscConf:
			result = new UEUIMiscConf();
			assetPath = "Config&UIMiscConf";
			break;
		case ConfigType.HelpInfo:
			result = new UEHelpInfoConf();
			assetPath = "Config&HelpHintConfig";
			break;
		case ConfigType.HelpEvent:
			result = new UEHelpEventConf();
			assetPath = "Config&HelpEventConfig";
			break;
		case ConfigType.WeaponEnhance:
			result = new UEWeaponEnhanceConf();
			assetPath = "Config&WeaponEnhanceConf";
			break;
		case ConfigType.BackGroundMusic:
			result = new UEBackGroundMusic();
			assetPath = "Config&BackGroundMusicConfig";
			break;
		case ConfigType.ScnPreCache:
			result = new UEScnPreCacheConfig();
			assetPath = "Config&ScnPreLoadConfig";
			break;
		case ConfigType.GamePreCache:
			result = new UEGamePreCacheConfig();
			assetPath = "Config&GamePreLoadConfig";
			break;
		case ConfigType.SystemSetting:
			result = new UESystemSettingConfig();
			assetPath = "Config&SystemSettingConf";
			break;
		case ConfigType.ItemPrice:
			result = new UEItemPriceConf();
			assetPath = "Config&ItemPriceConfig";
			break;
		case ConfigType.Auction:
			result = new UEAuctionConf();
			assetPath = "Config&AuctionConfig";
			break;
		case ConfigType.AuctionPrice:
			result = new UEAuctionPriceConf();
			assetPath = "Config&AuctionPriceConfig";
			break;
		case ConfigType.LocalNotify:
			result = new UELocalNotifyConf();
			assetPath = "Config&LocolNotifyConfig";
			break;
		case ConfigType.GemCompose:
			result = new UEGemComposeConf();
			assetPath = "Config&GemCompose";
			break;
		case ConfigType.Charge:
			result = new UEChargeConf();
			assetPath = "Config&Charge";
			break;
		case ConfigType.UEUIEventConf:
			result = new UEUIEventConf();
			assetPath = "Config&UIEventConf";
			break;
		case ConfigType.HomeInstanceConf:
			result = new UEHomeInstanceConf();
			assetPath = "Config&HomeInstanceConf";
			break;
		}
		return result;
	}

	public T GetConfig<T>(ConfigType type) where T : UEXmlConfigBase
	{
		UEXmlConfigBase uEXmlConfigBase = mXmlConfigs[(int)type];
		return (T)uEXmlConfigBase;
	}
}
