using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgDungeonCell : DlgFoldingScrollCell
{
	public struct WipeOutResult
	{
		public UEIvtrItem Item;

		public int Num;
	}

	public const int WIPEOUT_TICKET_TID = 22;

	public int _tweenGroup10 = 10;

	public int _tweenGroup11 = 11;

	public int _tweenGroup12 = 12;

	public UILabel _timesLabel;

	public UILabel _lv;

	public GameObject NormalDifficulty;

	public GameObject HeroDifficulty;

	public GameObject HellDifficulty;

	public GameObject InfernoDifficulty;

	public GameObject TipForTeamObj;

	public GameObject TipForFirstGet3StarObj;

	public UILabel Get3StarCashLabel;

	public UILabel Get3StarMoneyLabel;

	public GameObject OperateFlag;

	public GameObject[] _stars;

	public UITexture _bg;

	public UILabel NameLabelCn;

	public UILabel NameLabelEn;

	public DlgGridView _prizeView;

	public DlgGridView _monsterView;

	public GameObject _matchFlag;

	public Transform _effectLoad;

	public string _killMonsterEffect;

	public GameObject NormalOrHeroTitle;

	public GameObject HellOrInfernoTitle;

	public GameObject TimeNotEnoughTitle;

	public GameObject NormalOrHeroOper;

	public GameObject HellOrInfernoOper;

	public GameObject HaveOccupied;

	public GameObject NoOccupant;

	public UILabel _leagueNameLabel;

	public DlgButton NormalEnterBtn;

	public DlgButton NormalTeamEnterBtn;

	public DlgButton NormalTeamCancelBtn;

	public DlgButton NormalWipeoutBtn;

	public DlgButton HellEnterBtn;

	public DlgButton HellTeamEnterBtn;

	public DlgButton HellTeamCancelBtn;

	public UILabel NeedEnergy;

	public UILabel NeedTicket;

	public DlgButton TicketBtn;

	public DlgButton BuyTicketBtn;

	public UISprite PremiseIcon;

	public UILabel PremiseName;

	public UILabel PremiseNum;

	public DlgButton PremiseBtn;

	public UILabel DifficultReset;

	public UILabel ResetCost;

	public UILabel ResetTime;

	public DlgButton VipBtn;

	public GameObject[] TitleTweens;

	public GameObject[] purgatoryMode_Nodes;

	public GameObject[] purgatoryMode_Show_Nodes;

	public GameObject purgatoryMode_Tip_Before_3Star;

	public GameObject purgatoryMode_Tip_3Star;

	private UIDataDungeon _data;

	private DYNAMIC_INSTANCE_CONFIG config_sp;

	private DYNAMIC_INSTANCE_CONFIG config_mp;

	private List<int> tidList = new List<int>();

	private List<MONSTER_CONFIG> monsterList = new List<MONSTER_CONFIG>();

	private List<WipeOutResult> CellData;

	private const int MAXMONSTER = 6;

	private int mCostTicket;

	private VIP_CONFIG VipConfig;

	private UEDungeon dungeon;

	private bool mIsFirstWipeout;

	private SPECIAL_ID_CONFIG specialCof;

	private long mMoneyAward;

	private int mPreDailyCount;

	private int mPreVital;

	private UEHostPlayer mHostPlayer;

	private int mStarCount;

	private UEIvtrItem mPremiseItem;

	private UECounter mTickCount;

	private UEDungeon.DUNGEON_UI_TYPE ui_type;

	public GameObject awardsParentNode;

	public DlgGridView[] StarAwards;

	public DlgContainer PowerLimitRoot;

	public UILabel PowerLimitLable;

	private List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item> OneStarAwardItems = new List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item>();

	private List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item> TwoStarAwardItems = new List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item>();

	private List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item> ThreeStarAwardItems = new List<DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate.eva_item>();

	private uint configid;

	public void Init(int index, UIDataDungeon data)
	{
		mTickCount = new UECounter();
		mTickCount.period = 1000u;
		mTickCount.pause = false;
		mHostPlayer = UEGlobal.GetHostPlayer();
		if (mHostPlayer == null)
		{
			return;
		}
		base.Index = index;
		_data = data;
		if (_data == null)
		{
			return;
		}
		ui_type = (UEDungeon.DUNGEON_UI_TYPE)data.dungeonType;
		mMoneyAward = 0L;
		CellData = new List<WipeOutResult>();
		dungeon = UEGlobal.GetDungeon();
		if (dungeon != null)
		{
			config_sp = UEDataUtil.GetDungeonConfig((uint)_data.sp_id);
			config_mp = UEDataUtil.GetDungeonConfig((uint)_data.mp_id);
			VipConfig = UEDataUtil.GetVipConfig();
			specialCof = UEDataUtil.GetSpecialIDConfig();
			if (config_sp == null || config_mp == null)
			{
				return;
			}
			int num = (mStarCount = dungeon.GetStarByInstanceID(_data.sp_id));
			if (NameLabelCn != null)
			{
				NameLabelCn.text = _data.name;
			}
			if (NameLabelEn != null)
			{
				NameLabelEn.text = _data.name_en;
			}
			for (int i = 0; i < _stars.Length; i++)
			{
				_stars[i].SetActive(false);
			}
			for (int j = 0; j < num; j++)
			{
				_stars[j].SetActive(true);
			}
			if (PowerLimitRoot != null)
			{
				PowerLimitRoot.Show(config_mp.min_fight_value > 0);
			}
			if (PowerLimitLable != null)
			{
				PowerLimitLable.text = config_mp.min_fight_value.ToString();
			}
			_lv.text = config_sp.level.ToString();
			UEDungeon.DungeonCounter dailyCounter = dungeon.GetDailyCounter((uint)_data.sp_id);
			if (_timesLabel != null)
			{
				if (ui_type == UEDungeon.DUNGEON_UI_TYPE.Purgatory)
				{
					if (mStarCount >= 3)
					{
						_timesLabel.text = UEGlobal.GetString("DUNGEON_PURGATORY_PASS");
					}
					else
					{
						_timesLabel.text = UEGlobal.GetString("DUNGEON_PURGATORY_NOTPASS");
					}
				}
				else
				{
					_timesLabel.text = dailyCounter.dailyCounter + "/" + dailyCounter.dailyMaxCounter;
				}
			}
			COPY_WIPEOUT_CONFIG dungeonWipeoutConfig = UEDataUtil.GetDungeonWipeoutConfig(config_sp.copy_wipeout_id);
			if (dungeonWipeoutConfig != null && NeedEnergy != null)
			{
				NeedEnergy.text = dungeonWipeoutConfig.require_vital.ToString();
			}
			if ((config_sp.difficulty == 3 || config_sp.difficulty == 4) && config_sp.premise_item != null)
			{
				mPremiseItem = UEIvtrItem.CreateItem((uint)config_sp.premise_item.id, 0u, 1);
				int num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)config_sp.premise_item.id) : 0);
				if (mPremiseItem != null && PremiseIcon != null)
				{
					UEUITools.SetSpriteName(PremiseIcon, mPremiseItem.GetIconName());
				}
				if (mPremiseItem != null && PremiseName != null)
				{
					PremiseName.text = mPremiseItem.Name;
				}
				if (mPremiseItem != null && PremiseNum != null)
				{
					PremiseNum.text = num2 + "/" + config_sp.premise_item.cost;
				}
			}
			if (config_sp != null && config_sp.difficulty == 1)
			{
				if (NormalDifficulty != null)
				{
					NormalDifficulty.SetActive(true);
				}
				if (HeroDifficulty != null)
				{
					HeroDifficulty.SetActive(false);
				}
				if (HellDifficulty != null)
				{
					HellDifficulty.SetActive(false);
				}
				if (InfernoDifficulty != null)
				{
					InfernoDifficulty.SetActive(false);
				}
				if (NormalOrHeroOper != null)
				{
					NormalOrHeroOper.SetActive(true);
				}
				if (HellOrInfernoOper != null)
				{
					HellOrInfernoOper.SetActive(false);
				}
			}
			else if (config_sp != null && config_sp.difficulty == 2)
			{
				if (NormalDifficulty != null)
				{
					NormalDifficulty.SetActive(false);
				}
				if (HeroDifficulty != null)
				{
					HeroDifficulty.SetActive(true);
				}
				if (HellDifficulty != null)
				{
					HellDifficulty.SetActive(false);
				}
				if (InfernoDifficulty != null)
				{
					InfernoDifficulty.SetActive(false);
				}
				if (NormalOrHeroOper != null)
				{
					NormalOrHeroOper.SetActive(true);
				}
				if (HellOrInfernoOper != null)
				{
					HellOrInfernoOper.SetActive(false);
				}
			}
			else if (config_sp != null && config_sp.difficulty == 3)
			{
				if (NormalDifficulty != null)
				{
					NormalDifficulty.SetActive(false);
				}
				if (HeroDifficulty != null)
				{
					HeroDifficulty.SetActive(false);
				}
				if (HellDifficulty != null)
				{
					HellDifficulty.SetActive(true);
				}
				if (InfernoDifficulty != null)
				{
					InfernoDifficulty.SetActive(false);
				}
				if (NormalOrHeroOper != null)
				{
					NormalOrHeroOper.SetActive(false);
				}
				if (HellOrInfernoOper != null)
				{
					HellOrInfernoOper.SetActive(true);
				}
			}
			else if (config_sp != null && config_sp.difficulty == 4)
			{
				if (NormalDifficulty != null)
				{
					NormalDifficulty.SetActive(false);
				}
				if (HeroDifficulty != null)
				{
					HeroDifficulty.SetActive(false);
				}
				if (HellDifficulty != null)
				{
					HellDifficulty.SetActive(false);
				}
				if (InfernoDifficulty != null)
				{
					InfernoDifficulty.SetActive(true);
				}
				if (NormalOrHeroOper != null)
				{
					NormalOrHeroOper.SetActive(false);
				}
				if (HellOrInfernoOper != null)
				{
					HellOrInfernoOper.SetActive(true);
				}
			}
			else
			{
				if (NormalDifficulty != null)
				{
					NormalDifficulty.SetActive(false);
				}
				if (HeroDifficulty != null)
				{
					HeroDifficulty.SetActive(false);
				}
				if (HellDifficulty != null)
				{
					HellDifficulty.SetActive(false);
				}
				if (InfernoDifficulty != null)
				{
					InfernoDifficulty.SetActive(false);
				}
				if (NormalOrHeroOper != null)
				{
					NormalOrHeroOper.SetActive(false);
				}
				if (HellOrInfernoOper != null)
				{
					HellOrInfernoOper.SetActive(false);
				}
			}
		}
		if (OperateFlag != null)
		{
			OperateFlag.SetActive(false);
		}
		if (_bg != null)
		{
			_bg.mainTexture = UIUtility.LoadDungeonSprite(data.img_bg);
		}
		RefreshTeamRegisterInfo();
		CheckDungeonOpen();
		UpdateUI();
	}

	private int GetRestNum()
	{
		int result = 0;
		if (dungeon != null)
		{
			if (dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.TEAM)
			{
				if (config_sp != null)
				{
					result = dungeon.GetDifficultyResetTime(config_sp.difficulty);
				}
			}
			else if (config_mp != null)
			{
				result = dungeon.GetDifficultyResetTime(config_mp.difficulty);
			}
		}
		return result;
	}

	private int GetMaxRestNum()
	{
		int result = 0;
		if (VipConfig != null && config_sp != null)
		{
			int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
			if (num < VipConfig.level_conf.Length)
			{
				if (config_sp.difficulty == 1 || config_sp.difficulty == 2)
				{
					result = VipConfig.level_conf[num].max_dungeon_buy_times;
				}
				else if (config_sp.difficulty == 3)
				{
					result = VipConfig.level_conf[num].hell_instance_reset_time;
				}
				else if (config_sp.difficulty == 4)
				{
					result = VipConfig.level_conf[num].inferno_instance_reset_time;
				}
			}
		}
		return result;
	}

	private void OnClickTicket()
	{
		UIUtility.ShowIvtrItemHover(22u);
	}

	private void OnClickBuyTicket()
	{
		if (specialCof != null && specialCof.wipeout_cost_item != 0)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData(specialCof.wipeout_cost_item);
			}
		}
	}

	private void OnClickVip()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
	}

	private void OnClickPremise()
	{
		if (config_sp != null && config_sp.premise_item != null && config_sp.premise_item.id > 0)
		{
			UIUtility.ShowIvtrItemHover((uint)config_sp.premise_item.id);
		}
	}

	public void RefreshTeamRegisterInfo()
	{
		DlgButton dlgButton = null;
		DlgButton dlgButton2 = null;
		if (config_sp != null)
		{
			if (config_sp.difficulty == 1 || config_sp.difficulty == 2)
			{
				dlgButton = NormalTeamEnterBtn;
				dlgButton2 = NormalTeamCancelBtn;
			}
			else
			{
				dlgButton = HellTeamEnterBtn;
				dlgButton2 = HellTeamCancelBtn;
			}
		}
		if (UEGlobal.GetTeamDungeonMan() != null && UEGlobal.GetTeamDungeonMan().IsRegisteDungeon(_data.mp_id, UETeamPlatformBaseMan.ClientPlatformType.TEAM_INSTANCE))
		{
			if (dlgButton != null)
			{
				dlgButton.Show(false);
			}
			if (dlgButton2 != null)
			{
				dlgButton2.Show(true);
				if (_matchFlag != null)
				{
					_matchFlag.SetActive(true);
				}
				if ((mHostPlayer.Team != null && mHostPlayer.Team.GetLeaderId() == mHostPlayer.CID) || mHostPlayer.Team == null)
				{
					dlgButton2.SetGray(false);
					dlgButton2.SetEnable(true, false);
				}
				else
				{
					dlgButton2.SetEnable(false);
				}
			}
		}
		else
		{
			if (dlgButton != null)
			{
				dlgButton.Show(true);
			}
			if (dlgButton2 != null)
			{
				dlgButton2.Show(false);
			}
			if (_matchFlag != null)
			{
				_matchFlag.SetActive(false);
			}
		}
	}

	private void InitExtend()
	{
		InitPrize();
		InitMonster();
		InitStarAward(config_mp);
		if (config_sp != null && config_sp.difficulty == 1)
		{
			if (DifficultReset != null)
			{
				DifficultReset.text = UEGlobal.GetString("COMMON_RESET_TIME");
			}
		}
		else if (config_sp != null && config_sp.difficulty == 2)
		{
			if (DifficultReset != null)
			{
				DifficultReset.text = UEGlobal.GetString("HERO_RESET_TIME");
			}
		}
		else if (config_sp != null && config_sp.difficulty == 3)
		{
			if (DifficultReset != null)
			{
				DifficultReset.text = UEGlobal.GetString("HELL_RESET_TIME");
			}
		}
		else if (config_sp != null && config_sp.difficulty == 4 && DifficultReset != null)
		{
			DifficultReset.text = UEGlobal.GetString("INFERNO_RESET_TIME");
		}
		if (NormalEnterBtn != null)
		{
			NormalEnterBtn.SetOnClickCallback(EnterBtnOnClick);
		}
		if (HellEnterBtn != null)
		{
			HellEnterBtn.SetOnClickCallback(EnterBtnOnClick);
		}
		if (NormalWipeoutBtn != null)
		{
			NormalWipeoutBtn.SetOnClickCallback(WipeoutBtnOnClick);
		}
		if (NormalTeamEnterBtn != null)
		{
			NormalTeamEnterBtn.SetOnClickCallback(TeamBtnOnClick);
		}
		if (HellTeamEnterBtn != null)
		{
			HellTeamEnterBtn.SetOnClickCallback(TeamBtnOnClick);
		}
		if ((bool)NormalTeamCancelBtn)
		{
			NormalTeamCancelBtn.SetOnClickCallback(TeamCancelOnClick);
		}
		if ((bool)HellTeamCancelBtn)
		{
			HellTeamCancelBtn.SetOnClickCallback(TeamCancelOnClick);
		}
		if (TicketBtn != null)
		{
			TicketBtn.SetOnClickCallback(OnClickTicket);
		}
		if (BuyTicketBtn != null)
		{
			BuyTicketBtn.SetOnClickCallback(OnClickBuyTicket);
		}
		if (VipBtn != null)
		{
			VipBtn.SetOnClickCallback(OnClickVip);
		}
		if (PremiseBtn != null)
		{
			PremiseBtn.SetOnClickCallback(OnClickPremise);
		}
		if (specialCof != null)
		{
			mCostTicket = specialCof.wipeout_cost_item_num;
		}
		if (_data == null)
		{
			return;
		}
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)_data.sp_id);
		if (dungeonConfig == null)
		{
			return;
		}
		if (mStarCount >= 3)
		{
			if (TipForTeamObj != null)
			{
				TipForTeamObj.SetActive(true);
			}
			if (TipForFirstGet3StarObj != null)
			{
				TipForFirstGet3StarObj.SetActive(false);
			}
		}
		else
		{
			if (TipForTeamObj != null)
			{
				TipForTeamObj.SetActive(false);
			}
			if (TipForFirstGet3StarObj != null)
			{
				TipForFirstGet3StarObj.SetActive(true);
			}
			if (Get3StarCashLabel != null)
			{
				Get3StarCashLabel.text = dungeonConfig.first_3star_reward_bind_cash.ToString();
			}
			if (Get3StarMoneyLabel != null)
			{
				Get3StarMoneyLabel.text = dungeonConfig.first_3star_reward_bind_money.ToString();
			}
			UEUITools.PlayTween(base.gameObject, 0);
		}
		if (TitleTweens == null)
		{
			return;
		}
		for (int i = 0; i < TitleTweens.Length; i++)
		{
			if (TitleTweens[i] != null)
			{
				UEUITools.ResetTween(TitleTweens[i], _tweenGroup10, true);
			}
		}
	}

	public override void OnExtend(bool isExtend)
	{
		base.OnExtend(isExtend);
		if (isExtend)
		{
			InitExtend();
			UpdateUI();
			mIsFirstWipeout = true;
		}
	}

	private void EnterBtnOnClick()
	{
		if (mHostPlayer == null || dungeon == null || _data == null)
		{
			return;
		}
		switch (dungeon.CheckRegister((uint)_data.sp_id, true))
		{
		case UEDungeon.DUNGEON_REGISTE_RESULT.DAILY_COUNTER_NOT_ENOUGH:
			if (ui_type != UEDungeon.DUNGEON_UI_TYPE.Purgatory)
			{
				ResetDungeon();
			}
			break;
		case UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK:
			if (dungeon.CheckDungeonEnterState(_data.sp_id, true))
			{
				if (UEGlobal.isAnyTeamDungeonRegistered())
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("IN_TEAM_PLAY_SINGGLE_HINT"), string.Empty, CallbackEnterDungeon, _data);
				}
				else
				{
					UEC2SCmd.CmdCreateInstance((uint)_data.sp_id, 0L, 0L);
				}
			}
			break;
		}
	}

	public void CallbackEnterDungeon(DlgMsgBox.MB_BUTTON btn, object uiDataDungeon = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UIDataDungeon data = _data;
			if (dungeon.CheckRegister((uint)data.sp_id, true) == UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK && dungeon.CheckDungeonEnterState(data.sp_id, true))
			{
				UEC2SCmd.CmdCreateInstance((uint)data.sp_id, 0L, 0L);
			}
		}
	}

	private bool CheckDungeonOpen()
	{
		bool flag = true;
		if (_data == null || dungeon == null)
		{
			return false;
		}
		flag = dungeon.CheckDungeonOpen(_data.sp_id, false);
		_bg.SetGray(!flag);
		return flag;
	}

	private void TeamBtnOnClick()
	{
		if (_data != null && dungeon != null && CheckTeamRegister() && UEGlobal.GetTeamDungeonMan() != null)
		{
			if (UEGlobal.GetTeamDungeonMan().IsHaveRegistType(UETeamPlatformBaseMan.ClientPlatformType.RANDOM_INSTANCE))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("DUNGEON_CANCEL_RANDOM_TIP"), UEGlobal.GetString("DUNGEON_REGISTER"), RejectCallback);
			}
			else
			{
				UEGlobal.GetTeamDungeonMan().DoRegister((uint)_data.mp_id);
			}
		}
	}

	private void RejectCallback(DlgMsgBox.MB_BUTTON btn, object tid = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK && CheckTeamRegister())
		{
			UEGlobal.GetTeamDungeonMan().DoRegister((uint)_data.mp_id);
		}
	}

	private bool CheckTeamRegister()
	{
		UEDungeon uEDungeon = UEGlobal.GetDungeon();
		if (uEDungeon == null || _data == null)
		{
			return false;
		}
		switch (uEDungeon.CheckRegister((uint)_data.mp_id, true))
		{
		case UEDungeon.DUNGEON_REGISTE_RESULT.REGISTE_OK:
			return true;
		case UEDungeon.DUNGEON_REGISTE_RESULT.DAILY_COUNTER_NOT_ENOUGH:
			if (ui_type != UEDungeon.DUNGEON_UI_TYPE.Purgatory)
			{
				ResetDungeon();
			}
			return false;
		default:
			return false;
		}
	}

	private void TeamCancelOnClick()
	{
		UETeamDungeonMan teamDungeonMan = UEGlobal.GetTeamDungeonMan();
		if (teamDungeonMan != null)
		{
			teamDungeonMan.DoRegisterCancel((uint)_data.mp_id);
		}
	}

	public void WipeoutBtnOnClick()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null || config_sp == null || dungeon == null)
		{
			return;
		}
		COPY_WIPEOUT_CONFIG dungeonWipeoutConfig = UEDataUtil.GetDungeonWipeoutConfig(config_sp.copy_wipeout_id);
		if (dungeonWipeoutConfig == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("NO_CORRECT_WIPEOUT_ID"));
			return;
		}
		if (dungeonWipeoutConfig.require_level > mHostPlayer.Level)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_LEVEL"));
			return;
		}
		int starByInstanceID = dungeon.GetStarByInstanceID(_data.sp_id);
		if (starByInstanceID < 3)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("NOT_ENOUGH_STAR"));
		}
		else
		{
			if (!dungeon.CheckDungeonVital((uint)_data.sp_id, true) || !dungeon.CheckDungeonTicket((uint)_data.sp_id, true))
			{
				return;
			}
			if (UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK) != null && mCostTicket > UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum(specialCof.wipeout_cost_item))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("BUY_TICKET"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackTicket);
				return;
			}
			UEDungeon.DungeonCounter dailyCounter = dungeon.GetDailyCounter((uint)_data.sp_id);
			if (dailyCounter.dailyCounter >= dailyCounter.dailyMaxCounter)
			{
				ResetDungeon();
			}
			else if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(dungeonWipeoutConfig.require_normal_slot_num))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("WIPEOUT_FAILED_NORMAL"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackWipeoutFailNormal);
			}
			else if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(0, 0, dungeonWipeoutConfig.require_servant_slot_num))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("WIPEOUT_FAILED_SERVANT"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackWipeoutFailServant);
			}
			else if (UEGlobal.GetHostPackSet() == null || !UEGlobal.GetHostPackSet().CheckPackRoom(0, dungeonWipeoutConfig.require_equip_slot_num))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("WIPEOUT_FAILED_EQUIP"), UEGlobal.GetString("WIPEOUT_FAILED"), CallbackWipeoutFailEquip);
			}
			else if (UEGlobal.GetHostPackSet() != null && UEGlobal.GetHostPackSet().CheckPackRoom(dungeonWipeoutConfig.require_normal_slot_num, dungeonWipeoutConfig.require_equip_slot_num, dungeonWipeoutConfig.require_servant_slot_num, true))
			{
				UEC2SCmd.CmdWipeOut(config_sp.copy_wipeout_id, 1);
			}
		}
	}

	public void ResultOfWipeout(UEGSS2CInstanceWipeoutRe cmd)
	{
		if (cmd.wipeout_tid != config_sp.copy_wipeout_id && cmd.wipeout_tid != config_mp.copy_wipeout_id)
		{
			return;
		}
		if (mIsFirstWipeout)
		{
			UEUITools.PlayTween(base.gameObject, _tweenGroup10);
			mIsFirstWipeout = false;
		}
		UEUITools.PlayTween(base.gameObject, _tweenGroup11);
		UEUITools.PlayTween(base.gameObject, _tweenGroup12);
		CellData.Clear();
		for (int i = 0; i < cmd.result.item_count; i++)
		{
			UEIvtrItem packItem = UEGlobal.GetPackItem((IVTR_TYPE)cmd.result.items[i].pack, (int)cmd.result.items[i].slot);
			if (packItem != null)
			{
				WipeOutResult item = new WipeOutResult
				{
					Item = packItem,
					Num = cmd.result.items[i].count
				};
				CellData.Add(item);
			}
		}
		mMoneyAward = cmd.result.battle_money + cmd.result.evaluate_money;
		_prizeView.Init(CellData.Count + 1, OnCreateAwardCell, OnSelectAwardCell);
		_prizeView.UpdateView();
		UEGlobal.AddUIEffect(_killMonsterEffect, _effectLoad);
		UpdateUI();
	}

	private void OnCreateAwardCell(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (index < CellData.Count && dlgDungeonPrizeCell._ivtrItem != null)
		{
			dlgDungeonPrizeCell._ivtrItem.gameObject.SetActive(true);
			dlgDungeonPrizeCell._otherItem.gameObject.SetActive(false);
			dlgDungeonPrizeCell._ivtrItem.SetItem(CellData[index].Item, CellData[index].Num);
		}
		if (index == CellData.Count)
		{
			dlgDungeonPrizeCell._ivtrItem.gameObject.SetActive(false);
			if (mMoneyAward > 0)
			{
				dlgDungeonPrizeCell._otherItem.gameObject.SetActive(true);
				dlgDungeonPrizeCell._label.text = mMoneyAward.ToString();
			}
			else
			{
				dlgDungeonPrizeCell._otherItem.gameObject.SetActive(false);
			}
		}
		UpdateUI();
	}

	private void OnSelectAwardCell(DlgGridCell cell, int index)
	{
		if (index < CellData.Count)
		{
			DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
			if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null)
			{
				UIUtility.ShowIvtrItemHover(dlgDungeonPrizeCell._ivtrItem.IvtrItem);
			}
		}
	}

	public void OnClickReset()
	{
	}

	private void ResetDungeon()
	{
		if (dungeon != null && config_sp != null && _data != null)
		{
			long num = dungeon.GetResetPrice((UEDungeon.DUNGEON_GRADE)config_sp.difficulty, dungeon.GetDifficultyResetTime(config_sp.difficulty) + 1);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("DUNGEON_RESET_HINT"), num), string.Empty, CallbackReset, _data.sp_id);
		}
	}

	private void CallbackReset(DlgMsgBox.MB_BUTTON btn, object tid = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)tid;
			if (dungeon.CheckDungeonReset((uint)num, true))
			{
				UEC2SCmd.CmdResetInstanceTimes((uint)num);
			}
		}
	}

	public void CallbackTicket(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			OnClickBuyTicket();
		}
	}

	public void CallbackWipeoutFailNormal(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			DlgInventory dlgInventory = UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
			if (dlgInventory != null)
			{
				dlgInventory._tabView.UpdateView(2);
			}
		}
	}

	public void CallbackWipeoutFailServant(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			DlgInventory dlgInventory = UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
			if (dlgInventory != null)
			{
				dlgInventory._tabView.UpdateView(1);
			}
		}
	}

	public void CallbackWipeoutFailEquip(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
		if (dlgEquipMain != null)
		{
			dlgEquipMain._gridViewTab.UpdateView(2);
			DlgEquipForge dlgEquipForge = UEGlobal.GetUIMan().OpenDialog<DlgEquipForge>();
			if (dlgEquipForge != null)
			{
				dlgEquipForge._tab.UpdateView(1);
			}
		}
	}

	public void CallbackVital(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
		}
	}

	private void InitPrize()
	{
		if (mHostPlayer != null && tidList != null)
		{
			tidList.Clear();
			int profession = mHostPlayer.Profession;
			int num = -1;
			switch (profession)
			{
			case 1:
				num = _data.prizeId1;
				break;
			case 2:
				num = _data.prizeId2;
				break;
			case 3:
				num = _data.prizeId3;
				break;
			case 4:
				num = _data.prizeId4;
				break;
			case 5:
				num = _data.prizeId5;
				break;
			case 6:
				num = _data.prizeId6;
				break;
			}
			List<UIDataDungeonPrize> lstDungeonPrize = UIDataUtil.GetLstDungeonPrize();
			UIDataDungeonPrize uIDataDungeonPrize = lstDungeonPrize[num - 1];
			tidList.Clear();
			if (uIDataDungeonPrize.prize_1 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_1);
			}
			if (uIDataDungeonPrize.prize_2 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_2);
			}
			if (uIDataDungeonPrize.prize_3 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_3);
			}
			if (uIDataDungeonPrize.prize_4 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_4);
			}
			if (uIDataDungeonPrize.prize_5 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_5);
			}
			if (uIDataDungeonPrize.prize_6 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_6);
			}
			if (uIDataDungeonPrize.prize_7 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_7);
			}
			if (uIDataDungeonPrize.prize_8 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_8);
			}
			if (uIDataDungeonPrize.prize_9 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_9);
			}
			if (uIDataDungeonPrize.prize_10 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_10);
			}
			if (uIDataDungeonPrize.prize_11 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_11);
			}
			if (uIDataDungeonPrize.prize_12 > 0)
			{
				tidList.Add(uIDataDungeonPrize.prize_12);
			}
			_prizeView.Clear();
			_prizeView.Init(tidList.Count, CreatePrize, SelectPrize);
			_prizeView.UpdateView();
		}
	}

	private void CreatePrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null && tidList[index] != 0)
		{
			UEIvtrItem item = UEIvtrItem.CreateItem((uint)tidList[index], 0u, 1);
			dlgDungeonPrizeCell._ivtrItem.SetItem(item);
		}
	}

	private void SelectPrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null)
		{
			UIUtility.ShowIvtrItemHover(dlgDungeonPrizeCell._ivtrItem.IvtrItem);
		}
	}

	private void InitMonster()
	{
		UEDungeon uEDungeon = UEGlobal.GetDungeon();
		if (uEDungeon == null || config_sp == null)
		{
			return;
		}
		COPY_WIPEOUT_CONFIG dungeonWipeoutConfig = UEDataUtil.GetDungeonWipeoutConfig(config_sp.copy_wipeout_id);
		if (dungeonWipeoutConfig == null)
		{
			return;
		}
		COPY_WIPEOUT_CONFIG.WIPEOUT_MONSTER[] monsters = dungeonWipeoutConfig.monsters;
		monsterList.Clear();
		DATA_TYPE dt = DATA_TYPE.DT_INVALID;
		int num = 0;
		for (int i = 0; i < monsters.Length; i++)
		{
			if (num >= 6)
			{
				break;
			}
			if (monsters[i].monster_id != 0)
			{
				MONSTER_CONFIG item = UEGlobal.GetDataMan().GetData((uint)monsters[i].monster_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
				monsterList.Add(item);
				num++;
			}
		}
		_monsterView.Init(monsterList.Count, monsterCreate);
		_monsterView.UpdateView();
	}

	private void monsterCreate(DlgGridCell cell, int index)
	{
		if (monsterList != null && index >= 0 && index < monsterList.Count)
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = monsterList[index].name;
			}
			UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
			if (cellComponent2 != null)
			{
				UEUITools.SetSpriteName(cellComponent2, UIUtility.GetIconName((uint)monsterList[index].file_icon));
			}
		}
	}

	public void UpdateUI()
	{
		if (_data == null || dungeon == null || config_sp == null)
		{
			return;
		}
		UEDungeon.DungeonCounter dailyCounter = dungeon.GetDailyCounter((uint)_data.sp_id);
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (dailyCounter == null || hostTreasure == null)
		{
			return;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		StringBuilder stringBuilder = new StringBuilder();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (hostPack == null)
		{
			return;
		}
		stringBuilder.Append(hostPack.GetItemTotalNum(specialIDConfig.wipeout_cost_item).ToString());
		stringBuilder.Append("/");
		stringBuilder.Append(mCostTicket.ToString());
		if (NeedTicket != null)
		{
			NeedTicket.text = stringBuilder.ToString();
		}
		if (_timesLabel != null)
		{
			if (ui_type == UEDungeon.DUNGEON_UI_TYPE.Purgatory)
			{
				if (mStarCount >= 3)
				{
					_timesLabel.text = UEGlobal.GetString("DUNGEON_PURGATORY_PASS");
				}
				else
				{
					_timesLabel.text = UEGlobal.GetString("DUNGEON_PURGATORY_NOTPASS");
				}
			}
			else
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(dailyCounter.dailyCounter.ToString());
				stringBuilder2.Append("/");
				stringBuilder2.Append(dailyCounter.dailyMaxCounter.ToString());
				_timesLabel.text = stringBuilder2.ToString();
			}
		}
		if (dailyCounter.dailyCounter >= dailyCounter.dailyMaxCounter)
		{
			if (TimeNotEnoughTitle != null)
			{
				TimeNotEnoughTitle.SetActive(true);
			}
			if (NormalOrHeroTitle != null)
			{
				NormalOrHeroTitle.SetActive(false);
			}
			if (HellOrInfernoTitle != null)
			{
				HellOrInfernoTitle.SetActive(false);
			}
		}
		else
		{
			if (TimeNotEnoughTitle != null)
			{
				TimeNotEnoughTitle.SetActive(false);
			}
			if (config_sp.difficulty == 1 || config_sp.difficulty == 2)
			{
				if (NormalOrHeroTitle != null)
				{
					NormalOrHeroTitle.SetActive(true);
				}
				if (HellOrInfernoTitle != null)
				{
					HellOrInfernoTitle.SetActive(false);
				}
			}
			else if (config_sp.difficulty == 3 || config_sp.difficulty == 4)
			{
				if (NormalOrHeroTitle != null)
				{
					NormalOrHeroTitle.SetActive(false);
				}
				if (HellOrInfernoTitle != null)
				{
					HellOrInfernoTitle.SetActive(true);
				}
			}
		}
		if (mPreDailyCount != dailyCounter.dailyCounter || mPreVital != hostTreasure.CurVital)
		{
			mPreDailyCount = dailyCounter.dailyCounter;
			mPreVital = hostTreasure.CurVital;
			CheckDungeonOpen();
		}
		if (ResetCost != null)
		{
			ResetCost.text = dungeon.GetResetPrice((UEDungeon.DUNGEON_GRADE)config_sp.difficulty, GetRestNum() + 1).ToString();
		}
		if (ResetTime != null)
		{
			ResetTime.text = GetRestNum() + "/" + GetMaxRestNum();
		}
		if (mPremiseItem != null)
		{
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)config_sp.premise_item.id) : 0);
			PremiseNum.text = num + "/" + config_sp.premise_item.cost;
		}
		RefreshUIBasedOnDungeonUIType();
	}

	private void RefreshUIBasedOnDungeonUIType()
	{
		if (ui_type == UEDungeon.DUNGEON_UI_TYPE.Hell)
		{
			if (awardsParentNode != null)
			{
				awardsParentNode.SetActive(true);
			}
		}
		else if (awardsParentNode != null)
		{
			awardsParentNode.SetActive(false);
		}
		if (ui_type == UEDungeon.DUNGEON_UI_TYPE.Purgatory)
		{
			if (purgatoryMode_Show_Nodes != null)
			{
				int i = 0;
				for (int num = purgatoryMode_Show_Nodes.Length; i < num; i++)
				{
					if (purgatoryMode_Show_Nodes[i] != null && !purgatoryMode_Show_Nodes[i].activeSelf)
					{
						purgatoryMode_Show_Nodes[i].SetActive(true);
					}
				}
			}
			if (purgatoryMode_Nodes != null)
			{
				int j = 0;
				for (int num2 = purgatoryMode_Nodes.Length; j < num2; j++)
				{
					if (purgatoryMode_Nodes[j] != null && purgatoryMode_Nodes[j].activeSelf)
					{
						purgatoryMode_Nodes[j].SetActive(false);
					}
				}
			}
			if (TipForFirstGet3StarObj != null && TipForFirstGet3StarObj.activeSelf)
			{
				TipForFirstGet3StarObj.gameObject.SetActive(false);
			}
			if (TipForTeamObj != null && TipForTeamObj.activeSelf)
			{
				TipForTeamObj.gameObject.SetActive(false);
			}
			if (NormalDifficulty != null && NormalDifficulty.activeSelf)
			{
				NormalDifficulty.SetActive(false);
			}
			if (HeroDifficulty != null && HeroDifficulty.activeSelf)
			{
				HeroDifficulty.SetActive(false);
			}
			if (HellDifficulty != null && HellDifficulty.activeSelf)
			{
				HellDifficulty.SetActive(false);
			}
			if (InfernoDifficulty != null && !InfernoDifficulty.activeSelf)
			{
				InfernoDifficulty.SetActive(true);
			}
			if (_prizeView != null && purgatoryMode_Tip_3Star != null && purgatoryMode_Tip_Before_3Star != null)
			{
				if (mStarCount >= 3)
				{
					if (_prizeView.gameObject.activeSelf)
					{
						_prizeView.gameObject.SetActive(false);
					}
					if (purgatoryMode_Tip_Before_3Star.gameObject.activeSelf)
					{
						purgatoryMode_Tip_Before_3Star.gameObject.SetActive(false);
					}
					if (!purgatoryMode_Tip_3Star.activeSelf)
					{
						purgatoryMode_Tip_3Star.gameObject.SetActive(true);
					}
				}
				else
				{
					if (!_prizeView.gameObject.activeSelf)
					{
						_prizeView.gameObject.SetActive(true);
					}
					if (!purgatoryMode_Tip_Before_3Star.activeSelf)
					{
						purgatoryMode_Tip_Before_3Star.gameObject.SetActive(true);
					}
					if (purgatoryMode_Tip_3Star.gameObject.activeSelf)
					{
						purgatoryMode_Tip_3Star.gameObject.SetActive(false);
					}
				}
			}
			if (HaveOccupied != null)
			{
				HaveOccupied.SetActive(false);
			}
			if (NoOccupant != null)
			{
				NoOccupant.SetActive(false);
			}
			return;
		}
		if (purgatoryMode_Show_Nodes != null)
		{
			int k = 0;
			for (int num3 = purgatoryMode_Show_Nodes.Length; k < num3; k++)
			{
				if (purgatoryMode_Show_Nodes[k] != null && purgatoryMode_Show_Nodes[k].activeSelf)
				{
					purgatoryMode_Show_Nodes[k].SetActive(false);
				}
			}
		}
		if (purgatoryMode_Nodes != null)
		{
			int l = 0;
			for (int num4 = purgatoryMode_Nodes.Length; l < num4; l++)
			{
				if (purgatoryMode_Nodes[l] != null && !purgatoryMode_Nodes[l].activeSelf)
				{
					purgatoryMode_Nodes[l].SetActive(true);
				}
			}
		}
		if (_prizeView != null && !_prizeView.gameObject.activeSelf)
		{
			_prizeView.gameObject.SetActive(true);
		}
		if (purgatoryMode_Tip_Before_3Star != null && purgatoryMode_Tip_Before_3Star.gameObject.activeSelf)
		{
			purgatoryMode_Tip_Before_3Star.gameObject.SetActive(false);
		}
		if (purgatoryMode_Tip_3Star != null && purgatoryMode_Tip_3Star.gameObject.activeSelf)
		{
			purgatoryMode_Tip_3Star.gameObject.SetActive(false);
		}
		if (!(NoOccupant != null) || !(HaveOccupied != null))
		{
			return;
		}
		string occupationLeagueName = UEGlobal.GetOccupationLeagueName(config_sp.league_occupy_inst_id);
		if (!string.IsNullOrEmpty(occupationLeagueName) && !string.IsNullOrEmpty(occupationLeagueName))
		{
			NoOccupant.SetActive(false);
			HaveOccupied.SetActive(true);
			if (_leagueNameLabel != null)
			{
				_leagueNameLabel.text = occupationLeagueName;
			}
		}
		else
		{
			NoOccupant.SetActive(true);
			HaveOccupied.SetActive(false);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mTickCount != null && mTickCount.IncCounter(cnt))
		{
			UpdateUI();
			mTickCount.Reset();
		}
	}

	public void ShowOperateFlag()
	{
		if (OperateFlag != null)
		{
			OperateFlag.SetActive(true);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		tidList = null;
		monsterList = null;
		CellData = null;
	}

	public void InitStarAward(DYNAMIC_INSTANCE_CONFIG config)
	{
		if (config == null)
		{
			if (StarAwards == null)
			{
				return;
			}
			for (int i = 0; i < StarAwards.Length; i++)
			{
				if (StarAwards[i] != null)
				{
					StarAwards[i].gameObject.SetActive(false);
				}
			}
			return;
		}
		if (config.id != configid)
		{
			configid = config.id;
			OneStarAwardItems.Clear();
			TwoStarAwardItems.Clear();
			ThreeStarAwardItems.Clear();
			if (config.instance_evaluate[0] != null && config.instance_evaluate[0].evaItems != null)
			{
				for (int j = 0; j < config.instance_evaluate[0].evaItems.Length; j++)
				{
					if (config.instance_evaluate[0].evaItems[j].eva_item_count != 0 && config.instance_evaluate[0].evaItems[j].eva_item_tid != 0)
					{
						OneStarAwardItems.Add(config.instance_evaluate[0].evaItems[j]);
					}
				}
			}
			if (config.instance_evaluate[1] != null && config.instance_evaluate[1].evaItems != null)
			{
				for (int k = 0; k < config.instance_evaluate[1].evaItems.Length; k++)
				{
					if (config.instance_evaluate[1].evaItems[k].eva_item_count != 0 && config.instance_evaluate[1].evaItems[k].eva_item_tid != 0)
					{
						TwoStarAwardItems.Add(config.instance_evaluate[1].evaItems[k]);
					}
				}
			}
			if (config.instance_evaluate[2] != null && config.instance_evaluate[2].evaItems != null)
			{
				for (int l = 0; l < config.instance_evaluate[2].evaItems.Length; l++)
				{
					if (config.instance_evaluate[2].evaItems[l].eva_item_count != 0 && config.instance_evaluate[2].evaItems[l].eva_item_tid != 0)
					{
						ThreeStarAwardItems.Add(config.instance_evaluate[2].evaItems[l]);
					}
				}
			}
		}
		if (StarAwards == null)
		{
			return;
		}
		if (StarAwards.Length >= 1 && StarAwards[0] != null)
		{
			if (OneStarAwardItems.Count > 0)
			{
				StarAwards[0].gameObject.SetActive(true);
				StarAwards[0].Clear();
				StarAwards[0].Init(OneStarAwardItems.Count, CreateOneStarPrize, SelectStarPrize);
				StarAwards[0].UpdateView();
			}
			else
			{
				StarAwards[0].gameObject.SetActive(false);
			}
		}
		if (StarAwards.Length >= 2 && StarAwards[1] != null)
		{
			if (TwoStarAwardItems.Count > 0)
			{
				StarAwards[1].gameObject.SetActive(true);
				StarAwards[1].Clear();
				StarAwards[1].Init(TwoStarAwardItems.Count, CreateTwoStarPrize, SelectStarPrize);
				StarAwards[1].UpdateView();
			}
			else
			{
				StarAwards[1].gameObject.SetActive(false);
			}
		}
		if (StarAwards.Length >= 3 && StarAwards[2] != null)
		{
			if (ThreeStarAwardItems.Count != 0)
			{
				StarAwards[2].gameObject.SetActive(true);
				StarAwards[2].Clear();
				StarAwards[2].Init(ThreeStarAwardItems.Count, CreateThreeStarPrize, SelectStarPrize);
				StarAwards[2].UpdateView();
			}
			else
			{
				StarAwards[2].gameObject.SetActive(false);
			}
		}
	}

	private void CreateOneStarPrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null && OneStarAwardItems != null && OneStarAwardItems.Count > index && OneStarAwardItems[index].eva_item_tid != 0)
		{
			UEIvtrItem item = UEIvtrItem.CreateItem((uint)OneStarAwardItems[index].eva_item_tid, 0u, OneStarAwardItems[index].eva_item_count);
			dlgDungeonPrizeCell._ivtrItem.SetItem(item);
		}
	}

	private void CreateTwoStarPrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null && TwoStarAwardItems != null && TwoStarAwardItems.Count > index && TwoStarAwardItems[index].eva_item_tid != 0)
		{
			UEIvtrItem item = UEIvtrItem.CreateItem((uint)TwoStarAwardItems[index].eva_item_tid, 0u, TwoStarAwardItems[index].eva_item_count);
			dlgDungeonPrizeCell._ivtrItem.SetItem(item);
		}
	}

	private void CreateThreeStarPrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null && ThreeStarAwardItems != null && ThreeStarAwardItems.Count > index && ThreeStarAwardItems[index].eva_item_tid != 0)
		{
			UEIvtrItem item = UEIvtrItem.CreateItem((uint)ThreeStarAwardItems[index].eva_item_tid, 0u, ThreeStarAwardItems[index].eva_item_count);
			dlgDungeonPrizeCell._ivtrItem.SetItem(item);
		}
	}

	private void SelectStarPrize(DlgGridCell cell, int index)
	{
		DlgDungeonPrizeCell dlgDungeonPrizeCell = cell as DlgDungeonPrizeCell;
		if (dlgDungeonPrizeCell != null && dlgDungeonPrizeCell._ivtrItem != null)
		{
			UIUtility.ShowIvtrItemHover(dlgDungeonPrizeCell._ivtrItem.IvtrItem);
		}
	}
}
