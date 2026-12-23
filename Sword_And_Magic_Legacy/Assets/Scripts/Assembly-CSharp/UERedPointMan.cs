using System.Collections.Generic;

public class UERedPointMan
{
	public class BtnState
	{
		public bool isShow;

		public DlgButton.RedPointType redPointType;
	}

	public enum RedPointNewType
	{
		Title = 0,
		LeagueApply = 1,
		Activity = 2,
		PVPActivity = 3,
		FeederTask = 4,
		Welfare = 5,
		WelfareRecharge = 6,
		Battle = 7,
		ChaosWar = 8,
		Sacrifice = 9,
		RandomShop = 10,
		FullExpExchange = 11,
		ServerLevel = 12,
		CampBattle = 13,
		HomeMainTain = 14,
		Horcrux = 15,
		ChatSkin = 16
	}

	public const uint TICK_INTERVAL = 800u;

	private List<UERedPointBase> mPoints;

	private Dictionary<DlgButton, BtnState> mBtnDic;

	private uint mLastTickTime;

	private Dictionary<RedPointNewType, UERedPointNewBase> mNewPointDic;

	public UERedPointMan()
	{
		mBtnDic = new Dictionary<DlgButton, BtnState>();
		mPoints = new List<UERedPointBase>();
		mNewPointDic = new Dictionary<RedPointNewType, UERedPointNewBase>();
		AddNewRedPoints();
		Dictionary<RedPointNewType, UERedPointNewBase>.Enumerator enumerator = mNewPointDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			mPoints.Add(enumerator.Current.Value);
		}
		AddOtherRedPoints();
	}

	private void AddNewRedPoints()
	{
		mNewPointDic.Add(RedPointNewType.Title, new UERedPointTitle());
		mNewPointDic.Add(RedPointNewType.LeagueApply, new UERedPointNewLeagueApply());
		mNewPointDic.Add(RedPointNewType.Activity, new UERedPointNewActivity());
		mNewPointDic.Add(RedPointNewType.PVPActivity, new UERedPointNewPVPActivity());
		mNewPointDic.Add(RedPointNewType.FeederTask, new UERedPointNewFeederTask());
		mNewPointDic.Add(RedPointNewType.Welfare, new UERedPointNewWelfare());
		mNewPointDic.Add(RedPointNewType.WelfareRecharge, new UERedPointNewWelfareRecharge());
		mNewPointDic.Add(RedPointNewType.Battle, new UERedPointNewBattle());
		mNewPointDic.Add(RedPointNewType.ChaosWar, new UERedPointNewChaosWar());
		mNewPointDic.Add(RedPointNewType.Sacrifice, new UERedPointNewSacrifice());
		mNewPointDic.Add(RedPointNewType.RandomShop, new UERedPointNewRandomShop());
		mNewPointDic.Add(RedPointNewType.FullExpExchange, new UERedPointNewFullExp());
		mNewPointDic.Add(RedPointNewType.ServerLevel, new UERedPointNewServerLevel());
		mNewPointDic.Add(RedPointNewType.CampBattle, new UERedPointNewCampBattle());
		mNewPointDic.Add(RedPointNewType.Horcrux, new UERedPointNewHorcrux());
		mNewPointDic.Add(RedPointNewType.ChatSkin, new UERedPointNewChatSkin());
	}

	private void AddOtherRedPoints()
	{
		if (mPoints != null)
		{
			mPoints.Add(new UERedPointFreeLottery());
			mPoints.Add(new UERedPointSkillRune());
			mPoints.Add(new UERedPointActiveServant());
			mPoints.Add(new UERedPointUnlockSkin());
			mPoints.Add(new UERedPointUnlockFashion());
			mPoints.Add(new UERedPointUnlockFlash());
			mPoints.Add(new UERedPointFinishedAchievement());
			mPoints.Add(new UERedPointSkillPassive());
			mPoints.Add(new UERedPointEquipCompose());
			mPoints.Add(new UERedPointReinforce());
			mPoints.Add(new UERedPointServantSkillActive());
			mPoints.Add(new UERedPointSignIn());
			mPoints.Add(new UeRedPointMount());
			mPoints.Add(new UERedPointFeederTaskGetAward());
			mPoints.Add(new UERedPointArena3V3());
			mPoints.Add(new UERedPointAreanOffLineSettlement());
			mPoints.Add(new UERedPointLeagueActivity());
			mPoints.Add(new UERedPointSevenDays());
			mPoints.Add(new UERedPointWelfareOther());
			mPoints.Add(new UERedPointWelfareRecharge());
			mPoints.Add(new UERedPointAuctionSell());
			mPoints.Add(new UERedPointUpgradeAdventrueGold());
			mPoints.Add(new UERedPointUpgradeAdventrueNormal());
			mPoints.Add(new UERedPointMountUpgrade());
			mPoints.Add(new UERedPointWingUpgrade());
			mPoints.Add(new UERedPointWing());
			mPoints.Add(new UERedPointWingQuenching());
			mPoints.Add(new UERedPointTimeLimtiActivity());
			mPoints.Add(new UERedPointDailyTask());
			mPoints.Add(new UERedPointVipGift());
			mPoints.Add(new UERedPointServantSummonSlot());
			mPoints.Add(new UERedPointGemInlay());
			mPoints.Add(new UERedPointServantUpgradeLevel());
			mPoints.Add(new UERedPointSkillBlood());
			mPoints.Add(new UERedPointSacrifice());
			mPoints.Add(new UERedPointWeeklyTask());
			mPoints.Add(new UERedPointSkillLeague());
			mPoints.Add(new UERedPointSkillPerfusion());
			mPoints.Add(new UERedPointLeagueWelfare());
			mPoints.Add(new UERedPointMountEquip());
			mPoints.Add(new UERedPointMountEquipUpgrade());
			mPoints.Add(new UERedPointFreeMountLottery());
			mPoints.Add(new UERedPointCampBattle());
			mPoints.Add(new UERedPointNewHomeMainTain());
			mPoints.Add(new UERedPointHorcrux());
			mPoints.Add(new UERedPointHorcruxLattice());
			mPoints.Add(new UERedPointHorcruxYellow());
			mPoints.Add(new UERedPointHomeCompose());
			mPoints.Add(new UERedPointHomeGift());
			mPoints.Add(new UERedPointHomeUpgrade());
			mPoints.Add(new UERedPointRedPacket());
			mPoints.Add(new UERedPointChatSkin());
			mPoints.Add(new UERedPointEquipSoulInlay());
			mPoints.Add(new UERedPointMedalUpgrade());
			mPoints.Add(new UERedPointMilitaryTitleLevel());
			mPoints.Add(new UERedPointServantEquip());
			mPoints.Add(new UERedPointCommonCultivateSkin());
			mPoints.Add(new UERedPointCommonCultivateHorcrux());
			mPoints.Add(new UERedPointCommonCultivateHorcrux1());
			mPoints.Add(new UERedPointCommonCultivateFlash());
			mPoints.Add(new UERedPointCommonCultivateMount());
			mPoints.Add(new UERedPointCommonCultivateMount1());
			mPoints.Add(new UERedPointCommonCultivateMount2());
			mPoints.Add(new UERedPointCommonCultivateWing());
			mPoints.Add(new UERedPointCommonCultivateWing1());
			mPoints.Add(new UERedPointCommonCultivateWing2());
			mPoints.Add(new UERedPointCommonCultivateTitle());
		}
	}

	public void Tick(uint deltime)
	{
		if (UETimeUtil.GetMilliSecond() - mLastTickTime <= 800)
		{
			return;
		}
		mLastTickTime = UETimeUtil.GetMilliSecond();
		if (mPoints == null)
		{
			return;
		}
		mBtnDic.Clear();
		for (int i = 0; i < mPoints.Count; i++)
		{
			if (mPoints[i] != null)
			{
				List<DlgButton> redPointBtns = mPoints[i].GetRedPointBtns();
				if (redPointBtns != null && redPointBtns.Count > 0)
				{
					SetBtns(redPointBtns, mPoints[i].CanShow(), mPoints[i].GetRedPointType());
				}
			}
		}
		Dictionary<DlgButton, BtnState>.Enumerator enumerator = mBtnDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Key != null)
			{
				enumerator.Current.Key.ShowRedPoint(enumerator.Current.Value.isShow, enumerator.Current.Value.redPointType);
			}
		}
	}

	private void SetBtns(List<DlgButton> btns, bool isShow, DlgButton.RedPointType type)
	{
		for (int i = 0; i < btns.Count; i++)
		{
			if (!(btns[i] != null))
			{
				continue;
			}
			BtnState value;
			if (mBtnDic.TryGetValue(btns[i], out value))
			{
				if (!isShow)
				{
					continue;
				}
				if (value.isShow)
				{
					if (type > value.redPointType)
					{
						value.redPointType = type;
					}
				}
				else
				{
					value.redPointType = type;
				}
				value.isShow = true;
			}
			else
			{
				value = new BtnState();
				value.isShow = isShow;
				value.redPointType = type;
				mBtnDic.Add(btns[i], value);
			}
		}
	}

	public void ShowNewRedPoint(RedPointNewType type, bool isShow)
	{
		UERedPointNewBase value;
		if (mNewPointDic != null && mNewPointDic.TryGetValue(type, out value))
		{
			value.ShowRedPoint(isShow);
		}
	}
}
