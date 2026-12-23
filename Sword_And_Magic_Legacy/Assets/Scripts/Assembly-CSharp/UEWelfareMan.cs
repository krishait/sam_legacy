using System.Collections.Generic;
using GNET.Rpcdata;
using UEEngine;
using UEWelfare;
using UnityEngine;

public class UEWelfareMan
{
	private List<UIDataWelfare> mUIDataWelfares;

	private List<UIDataActivityAwardTempl> mActivityAwardTempl;

	private List<UIDataBatchAward> mBatchAward;

	private Dictionary<int, Dictionary<int, UEWelfareBase>> mWelfareDic = new Dictionary<int, Dictionary<int, UEWelfareBase>>();

	private List<UEWelfareBase> mWelfareLst;

	private UEWelfareBase mLastPushWelfare;

	private UEWelfareBase mLastExtraPushWelfare;

	private List<UEWelfareBase> mAllPushWelfares = new List<UEWelfareBase>();

	private List<UEWelfareBase> mAllExtraPushWelfares = new List<UEWelfareBase>();

	private UECounter mSlowTickCounter;

	private const int SLOW_TICK_FRAME_INTERNAL = 600000;

	public Dictionary<int, UEGSS2CReturnHonorInfo.HonorInfo> mRetrunHonorDic = new Dictionary<int, UEGSS2CReturnHonorInfo.HonorInfo>();

	public List<RoleBindDetail> RoleBindInfo;

	public List<RoleBindDetail> RoleBoundInfo;

	public bool IsPoppedWelPackThisLogin { get; set; }

	public bool Init()
	{
		mUIDataWelfares = UIDataUtil.GetLstWelfare();
		mBatchAward = UIDataUtil.GetLstBatchAward();
		mActivityAwardTempl = UIDataUtil.GetLstActivityAwardTempl();
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = 600000u;
		InitActivitys();
		return true;
	}

	private void InitActivitys()
	{
		mWelfareDic.Clear();
		InitCommonActivity();
		InitSpecialActivity();
		mWelfareLst = new List<UEWelfareBase>();
		Dictionary<int, Dictionary<int, UEWelfareBase>>.Enumerator enumerator = mWelfareDic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			mWelfareLst.AddRange(enumerator.Current.Value.Values);
		}
	}

	private void InitCommonActivity()
	{
		UEWelfareBase uEWelfareBase = null;
		if (mUIDataWelfares == null)
		{
			return;
		}
		for (int i = 0; i < mUIDataWelfares.Count; i++)
		{
			if (mUIDataWelfares[i] == null || !IsWelfareCurServerVisible(mUIDataWelfares[i]))
			{
				continue;
			}
			if (mUIDataWelfares[i].welfare_type > 0)
			{
				uEWelfareBase = UEWelfareUtil.CreateWelfare((WelfareType)mUIDataWelfares[i].welfare_type, mUIDataWelfares[i]);
				AddToWelfareDic(mUIDataWelfares[i].welfare_type, mUIDataWelfares[i].id, uEWelfareBase);
				continue;
			}
			// Claude: a WELFARE_ACTIVITY row with active_id 0 has no template (e.g. disabled sign-in row 1); skip it quietly.
			if (mUIDataWelfares[i].active_id == 0)
			{
				continue;
			}
			uEWelfareBase = UEWelfareUtil.CreateWelfare((WelfareType)mUIDataWelfares[i].welfare_type, mUIDataWelfares[i], GetActivityTemplByID(mUIDataWelfares[i].active_id));
			AddToWelfareDic(mUIDataWelfares[i].welfare_type, mUIDataWelfares[i].active_id, uEWelfareBase);
			if (uEWelfareBase == null)
			{
				continue;
			}
			if (uEWelfareBase.GetCondition() == WelfareCondition.COND_SIGN_IN && uEWelfareBase != null)
			{
				int param = uEWelfareBase.GetParam2();
				int param2 = uEWelfareBase.GetParam3();
				if (param > 0)
				{
					uEWelfareBase = UEWelfareUtil.CreateWelfare((WelfareType)mUIDataWelfares[i].welfare_type, null, GetActivityTemplByID(param));
					AddToWelfareDic(mUIDataWelfares[i].welfare_type, param, uEWelfareBase);
				}
				if (param2 > 0)
				{
					uEWelfareBase = UEWelfareUtil.CreateWelfare((WelfareType)mUIDataWelfares[i].welfare_type, null, GetActivityTemplByID(param2));
					AddToWelfareDic(mUIDataWelfares[i].welfare_type, param2, uEWelfareBase);
				}
			}
			if (uEWelfareBase.GetCondition() == WelfareCondition.COND_LEVEL && uEWelfareBase != null)
			{
				int param3 = uEWelfareBase.GetParam1();
				// Claude: param1 of a level gift is an optional follow-up template id; 0 means none (activity 3 in the original data).
				if (param3 > 0)
				{
					uEWelfareBase = UEWelfareUtil.CreateWelfare((WelfareType)mUIDataWelfares[i].welfare_type, null, GetActivityTemplByID(param3));
					AddToWelfareDic(mUIDataWelfares[i].welfare_type, param3, uEWelfareBase);
				}
			}
		}
	}

	private void InitSpecialActivity()
	{
		UEWelfareBase welfare = UEWelfareUtil.CreateWelfare(WelfareType.WELFARE_ACTIVITY, null, GetActivityTemplByID(6));
		AddToWelfareDic(0, 6, welfare);
		if (UEGlobal.GetXmlConfigMan() != null)
		{
			UEChargeConf config = UEGlobal.GetXmlConfigMan().GetConfig<UEChargeConf>(UEXmlConfigMan.ConfigType.Charge);
			if (config != null && config.data != null)
			{
				List<UEChargeConf.ItemConf>.Enumerator enumerator = config.data.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (enumerator.Current != null)
					{
						int activityID = enumerator.Current.activityID;
						if (activityID > 0)
						{
							welfare = UEWelfareUtil.CreateWelfare(WelfareType.WELFARE_ACTIVITY, null, GetActivityTemplByID(activityID));
							AddToWelfareDic(0, activityID, welfare);
						}
					}
				}
			}
		}
		welfare = UEWelfareUtil.CreateWelfare(WelfareType.WELFARE_LUCKYWHEEL, null, GetActivityTemplByID(UEWelfareDef.GetLuckyWheelActivityId()));
		AddToWelfareDic(6, UEWelfareDef.GetLuckyWheelActivityId(), welfare);
	}

	private void AddToWelfareDic(int type, int id, UEWelfareBase welfare)
	{
		if (welfare == null)
		{
			UELogMan.LogError(string.Concat("can't add welfare,welfare is null,type :\u3000", (WelfareType)type, " id : ", id));
			return;
		}
		Dictionary<int, UEWelfareBase> value;
		mWelfareDic.TryGetValue(type, out value);
		if (value != null)
		{
			if (!value.ContainsKey(id))
			{
				value.Add(id, welfare);
				return;
			}
			// Claude: several Charge.xml items (and sign-in/level params) point at the same activity on purpose;
			// the first instance is kept, so a repeat is expected and not an error.
		}
		else
		{
			value = new Dictionary<int, UEWelfareBase>();
			value.Add(id, welfare);
			mWelfareDic.Add(type, value);
		}
	}

	public UEWelfareActivity GetSignInActivity()
	{
		return GetActivityByCondition(WelfareCondition.COND_SIGN_IN);
	}

	public UEWelfareActivity GetAccSignInActivity()
	{
		return GetActivityByCondition(WelfareCondition.COND_ACC_SIGN_IN);
	}

	public UEWelfareActivity GetSevenDayActivity()
	{
		return GetActivityByID(6) as UEWelfareActivity;
	}

	public UEWelfareActivity GetContiLoginActivity()
	{
		return GetActivityByID(2) as UEWelfareActivity;
	}

	public UEWelfareActivity GetLevelGiftActivity()
	{
		return GetActivityByID(3) as UEWelfareActivity;
	}

	public UEWelfareActivityBuyBack GetBuyBackActivity()
	{
		return GetWelfareByType(WelfareType.WELFARE_BUYBACK) as UEWelfareActivityBuyBack;
	}

	public UEWelfareActivity GetOpenServerActivity()
	{
		return GetActivityByCondition(WelfareCondition.COND_OPEN_SERVER);
	}

	private UEWelfareActivity GetActivityByCondition(WelfareCondition condition)
	{
		if (mWelfareLst != null)
		{
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				if (mWelfareLst[i] != null && mWelfareLst[i].GetCondition() == condition && mWelfareLst[i].GetState() != UEWelfareBase.ActivityState.OutofDate)
				{
					return mWelfareLst[i] as UEWelfareActivity;
				}
			}
		}
		return null;
	}

	public bool CanSignInToday()
	{
		UEWelfareActivity signInActivity = GetSignInActivity();
		return signInActivity != null && signInActivity.GetAwardStateByIndex(UETimeUtil.GetServDay(true) - 1) == BatchAwardState.Ungeted;
	}

	public int GetNormalActivityCount()
	{
		if (mUIDataWelfares != null)
		{
			return mUIDataWelfares.Count;
		}
		return 0;
	}

	public List<UEWelfareBase> GetNormalActivitysInDate(WelfareShowType type)
	{
		List<UEWelfareBase> list = new List<UEWelfareBase>();
		if (list != null)
		{
			list.Clear();
			if (mUIDataWelfares != null)
			{
				int num = 0;
				Dictionary<int, UEWelfareBase> value;
				mWelfareDic.TryGetValue(0, out value);
				for (int i = 0; i < mUIDataWelfares.Count; i++)
				{
					Dictionary<int, UEWelfareBase> value2;
					mWelfareDic.TryGetValue(mUIDataWelfares[i].welfare_type, out value2);
					if (value2 == null)
					{
						continue;
					}
					int key = ((mUIDataWelfares[i].welfare_type <= 0) ? mUIDataWelfares[i].active_id : mUIDataWelfares[i].id);
					UEWelfareBase value3;
					value2.TryGetValue(key, out value3);
					if (value3 == null || value3 == null || value3.GetWelfareShowType() != type || value3.GetState() == UEWelfareBase.ActivityState.OutofDate)
					{
						continue;
					}
					num = value3.GetPreActiveId();
					UEWelfareBase value4;
					if (num > 0 && value.TryGetValue(num, out value4) && value4 != null)
					{
						UEWelfareActivity uEWelfareActivity = value4 as UEWelfareActivity;
						if (!uEWelfareActivity.HasServerData())
						{
							continue;
						}
					}
					if (value3.GetWelfareType() == WelfareType.WELFARE_BUYBACK)
					{
						value3.GetState();
					}
					list.Add(value3);
				}
			}
			return list;
		}
		return null;
	}

	public bool IsHaveNormalActivitysInDate(WelfareShowType type)
	{
		List<UEWelfareBase> normalActivitysInDate = GetNormalActivitysInDate(type);
		if (normalActivitysInDate == null)
		{
			return false;
		}
		if (normalActivitysInDate.Count == 0)
		{
			return false;
		}
		return true;
	}

	public List<UEWelfareBase> GetActivitys()
	{
		return mWelfareLst;
	}

	public UIDataActivityAwardTempl GetActivityTemplByID(int id)
	{
		if (id <= 0)
		{
			return null;
		}
		for (int i = 0; i < mActivityAwardTempl.Count; i++)
		{
			if (mActivityAwardTempl[i] != null && mActivityAwardTempl[i].id == id)
			{
				return mActivityAwardTempl[i];
			}
		}
		return null;
	}

	public UIDataBatchAward GetUIDataBatchAwardByID(int id)
	{
		for (int i = 0; i < mBatchAward.Count; i++)
		{
			if (mBatchAward[i] != null && mBatchAward[i].id == id)
			{
				return mBatchAward[i];
			}
		}
		return null;
	}

	public UEWelfareBase GetWelfareByType(WelfareType type, int id = -1)
	{
		UEWelfareBase value = null;
		Dictionary<int, UEWelfareBase> value2;
		mWelfareDic.TryGetValue((int)type, out value2);
		if (value2 != null)
		{
			if (id != -1)
			{
				value2.TryGetValue(id, out value);
			}
			else
			{
				Dictionary<int, UEWelfareBase>.Enumerator enumerator = value2.GetEnumerator();
				if (enumerator.MoveNext())
				{
					value = enumerator.Current.Value;
				}
			}
		}
		return value;
	}

	public UEWelfareBase GetActivityByID(int activityID)
	{
		if (activityID == UEWelfareDef.GetLuckyWheelActivityId())
		{
			return GetWelfareByType(WelfareType.WELFARE_LUCKYWHEEL);
		}
		UEWelfareBase value = null;
		Dictionary<int, UEWelfareBase> value2;
		mWelfareDic.TryGetValue(0, out value2);
		if (value2 != null)
		{
			value2.TryGetValue(activityID, out value);
		}
		return value;
	}

	public void OnReceiveServerData(bool loadAll, UEWelfareActivity.ServerDataInfo[] infos, bool isFromGS)
	{
		if (loadAll)
		{
			if (mWelfareLst == null)
			{
				return;
			}
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				if (mWelfareLst[i].IsServerDataFormGS() == isFromGS && mWelfareLst[i].GetWelfareType() == WelfareType.WELFARE_ACTIVITY)
				{
					UEWelfareActivity uEWelfareActivity = mWelfareLst[i] as UEWelfareActivity;
					bool flag = false;
					for (int j = 0; j < infos.Length; j++)
					{
						if (mWelfareLst[i] != null && infos[j] != null && mWelfareLst[i].GetID() == infos[j].tid)
						{
							flag = true;
							uEWelfareActivity.SetServerData(infos[j]);
							break;
						}
					}
					if (!flag)
					{
						uEWelfareActivity.SetServerData(null);
					}
				}
				else
				{
					if (mWelfareLst[i].IsServerDataFormGS() != isFromGS || mWelfareLst[i].GetWelfareType() != WelfareType.WELFARE_LUCKYWHEEL)
					{
						continue;
					}
					UEWelfareLuckyWheel uEWelfareLuckyWheel = mWelfareLst[i] as UEWelfareLuckyWheel;
					bool flag2 = false;
					for (int k = 0; k < infos.Length; k++)
					{
						if (mWelfareLst[i] != null && infos[k] != null && UEWelfareDef.GetLuckyWheelActivityId() == infos[k].tid)
						{
							flag2 = true;
							uEWelfareLuckyWheel.SetServerData(infos[k]);
							break;
						}
					}
					if (!flag2)
					{
						uEWelfareLuckyWheel.SetServerData(null);
					}
				}
			}
			return;
		}
		for (int l = 0; l < infos.Length; l++)
		{
			if (infos[l] != null && infos[l].tid != UEWelfareDef.GetLuckyWheelActivityId())
			{
				UEWelfareActivity uEWelfareActivity2 = GetActivityByID((int)infos[l].tid) as UEWelfareActivity;
				if (uEWelfareActivity2 != null)
				{
					if (uEWelfareActivity2.IsServerDataFormGS() == isFromGS)
					{
						uEWelfareActivity2.SetServerData(infos[l]);
					}
				}
				else
				{
					UELogMan.LogError("activity == null, id == " + infos[l].tid);
				}
			}
			else if (infos[l] != null && infos[l].tid == UEWelfareDef.GetLuckyWheelActivityId())
			{
				UEWelfareLuckyWheel uEWelfareLuckyWheel2 = GetWelfareByType(WelfareType.WELFARE_LUCKYWHEEL) as UEWelfareLuckyWheel;
				if (uEWelfareLuckyWheel2 != null && uEWelfareLuckyWheel2.IsServerDataFormGS() == isFromGS)
				{
					uEWelfareLuckyWheel2.SetServerData(infos[l]);
				}
			}
		}
	}

	public UEWelfareBase GetCurPushActivity()
	{
		UEWelfareBase result = null;
		Dictionary<int, UEWelfareBase> value;
		mWelfareDic.TryGetValue(0, out value);
		if (mUIDataWelfares != null)
		{
			int num = 0;
			if (mLastPushWelfare != null && mLastPushWelfare.MeetPushCondition())
			{
				num = mLastPushWelfare.GetPushPriority();
			}
			int num2 = -1;
			for (int i = 0; i < mUIDataWelfares.Count; i++)
			{
				UEWelfareBase value2;
				if (value != null && value.TryGetValue(mUIDataWelfares[i].active_id, out value2) && value2 != null && value2.GetPushPriority() > num && value2.MeetPushCondition())
				{
					if (value2.GetPushPriority() > num2)
					{
						mAllPushWelfares.Clear();
						mAllPushWelfares.Add(value2);
						num2 = value2.GetPushPriority();
					}
					else if (value2.GetPushPriority() == num2)
					{
						mAllPushWelfares.Add(value2);
					}
				}
			}
		}
		if (mAllPushWelfares != null && mAllPushWelfares.Count > 0)
		{
			if (mAllPushWelfares.Count == 1 && mAllPushWelfares[0] != null)
			{
				result = mAllPushWelfares[0];
			}
			else
			{
				int index = Random.Range(0, mAllPushWelfares.Count);
				if (mAllPushWelfares[index] != null)
				{
					result = mAllPushWelfares[index];
				}
			}
		}
		mLastPushWelfare = result;
		return result;
	}

	public UEWelfareBase GetCurPushActivity_negtive_priority()
	{
		UEWelfareBase result = null;
		Dictionary<int, UEWelfareBase> value;
		mWelfareDic.TryGetValue(0, out value);
		if (mUIDataWelfares != null)
		{
			int num = int.MinValue;
			if (mLastExtraPushWelfare != null && mLastExtraPushWelfare.MeetPushCondition())
			{
				num = mLastExtraPushWelfare.GetPushPriority();
			}
			int num2 = int.MinValue;
			for (int i = 0; i < mUIDataWelfares.Count; i++)
			{
				UEWelfareBase value2;
				if (value != null && value.TryGetValue(mUIDataWelfares[i].active_id, out value2) && value2 != null && value2.GetPushPriority() > num && value2.GetPushPriority() < 0 && value2.MeetPushCondition())
				{
					if (value2.GetPushPriority() > num2)
					{
						mAllExtraPushWelfares.Clear();
						mAllExtraPushWelfares.Add(value2);
						num2 = value2.GetPushPriority();
					}
					else if (value2.GetPushPriority() == num2)
					{
						mAllExtraPushWelfares.Add(value2);
					}
				}
			}
		}
		if (mAllExtraPushWelfares != null && mAllExtraPushWelfares.Count > 0)
		{
			if (mAllExtraPushWelfares.Count == 1 && mAllExtraPushWelfares[0] != null)
			{
				result = mAllExtraPushWelfares[0];
			}
			else
			{
				int index = Random.Range(0, mAllExtraPushWelfares.Count);
				if (mAllExtraPushWelfares[index] != null)
				{
					result = mAllExtraPushWelfares[index];
				}
			}
		}
		mLastExtraPushWelfare = result;
		return result;
	}

	public void Tick(uint delTime)
	{
		if (mSlowTickCounter == null)
		{
			return;
		}
		mSlowTickCounter.IncCounter(delTime);
		if (mSlowTickCounter.IsFull())
		{
			mSlowTickCounter.Reset();
			if (CheckNewActivity(WelfareShowType.WELFARE_NORMAL))
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.Welfare, true);
			}
			if (CheckNewActivity(WelfareShowType.WELFARE_RECHARGE))
			{
				UEGlobal.GetRedPointMan().ShowNewRedPoint(UERedPointMan.RedPointNewType.WelfareRecharge, true);
			}
		}
	}

	private bool CheckNewActivity(WelfareShowType type)
	{
		List<UEWelfareBase> normalActivitysInDate = GetNormalActivitysInDate(type);
		if (normalActivitysInDate != null)
		{
			for (int i = 0; i < normalActivitysInDate.Count; i++)
			{
				if (normalActivitysInDate[i] != null && normalActivitysInDate[i].CheckNewMark())
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckYellowActivity()
	{
		if (mWelfareLst != null)
		{
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				if (mWelfareLst[i] != null && mWelfareLst[i].GetID() != 6 && mWelfareLst[i].GetCondition() != WelfareCondition.COND_SIGN_IN && mWelfareLst[i].GetCondition() != WelfareCondition.COND_ACC_SIGN_IN && mWelfareLst[i].HasUngetedAward())
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckTimeLimitActivity()
	{
		if (mWelfareLst != null)
		{
			for (int i = 0; i < mWelfareLst.Count; i++)
			{
				if (mWelfareLst[i] != null && mWelfareLst[i].GetCondition() != WelfareCondition.COND_SIGN_IN && mWelfareLst[i].GetCondition() != WelfareCondition.COND_ACC_SIGN_IN && mWelfareLst[i].IsTimeLimit())
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckNormalActivitysInData(WelfareShowType type)
	{
		List<UEWelfareBase> normalActivitysInDate = GetNormalActivitysInDate(type);
		if (normalActivitysInDate != null)
		{
			for (int i = 0; i < normalActivitysInDate.Count; i++)
			{
				if (normalActivitysInDate[i] != null && normalActivitysInDate[i].GetID() != 6 && normalActivitysInDate[i].GetCondition() != WelfareCondition.COND_SIGN_IN && normalActivitysInDate[i].GetCondition() != WelfareCondition.COND_ACC_SIGN_IN && normalActivitysInDate[i].HasUngetedAward())
				{
					return true;
				}
			}
		}
		return false;
	}

	public UEWelfareBase[] GetWelfarePackage()
	{
		List<UEWelfareBase> list = new List<UEWelfareBase>();
		int count = mWelfareLst.Count;
		for (int i = 0; i < count; i++)
		{
			if (mWelfareLst[i].IsPopIfLogin() && mWelfareLst[i].GetState() != UEWelfareBase.ActivityState.OutofDate)
			{
				list.Add(mWelfareLst[i]);
			}
		}
		return list.ToArray();
	}

	public bool HasWelfareCard(WelfareCardType cardType)
	{
		int welfareCardId = UEWelfareDef.GetWelfareCardId(cardType);
		if (welfareCardId > 0)
		{
			UEWelfareActivity uEWelfareActivity = GetActivityByID(welfareCardId) as UEWelfareActivity;
			if (uEWelfareActivity != null && uEWelfareActivity.GetCardLeftDays() >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public UEWelfareActivity GetActivityByMonthCardType(WelfareCardType cardType)
	{
		return GetActivityByID(UEWelfareDef.GetWelfareCardId(cardType)) as UEWelfareActivity;
	}

	public WelfareCardType GetSpecialMonthCardOwned()
	{
		if (HasWelfareCard(WelfareCardType.DiamondMonthCard))
		{
			return WelfareCardType.DiamondMonthCard;
		}
		if (HasWelfareCard(WelfareCardType.GoldMonthCard))
		{
			return WelfareCardType.GoldMonthCard;
		}
		if (HasWelfareCard(WelfareCardType.SilverMonthCard))
		{
			return WelfareCardType.SilverMonthCard;
		}
		return WelfareCardType.Invalid;
	}

	public float getExtraAwardRatio(WelfareCardType cardType)
	{
		if (cardType != WelfareCardType.SilverMonthCard && cardType != WelfareCardType.GoldMonthCard && cardType != WelfareCardType.DiamondMonthCard)
		{
			return 1f;
		}
		UEWelfareActivity activityByMonthCardType = UEGlobal.GetWelfareMan().GetActivityByMonthCardType(cardType);
		if (activityByMonthCardType == null)
		{
			return 1f;
		}
		float num = activityByMonthCardType.GetParam3();
		return num / 100f;
	}

	public bool IsValidWelfarePackage()
	{
		UEWelfareBase[] welfarePackage = GetWelfarePackage();
		if (welfarePackage == null || welfarePackage.Length == 0)
		{
			return false;
		}
		return true;
	}

	public void SetPopWelfarePackage(bool isAlways)
	{
		UEGame game = UEGlobal.GetGame();
		UEConfig config = UEGlobal.GetConfig();
		if (game != null && config != null)
		{
			config.GameSet.isPopWelfarePackage = isAlways;
			config.GameSet.lastSetPopWelfarePackageTime = game.GetCurServStampTime();
			config.SaveGameConfigs(true);
		}
	}

	public bool IsPopWelfarePackage(out int servStamp)
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			servStamp = 0;
			return false;
		}
		servStamp = config.GameSet.lastSetPopWelfarePackageTime;
		return config.GameSet.isPopWelfarePackage;
	}

	public void RefreshReturnHonor(List<UEGSS2CReturnHonorInfo.HonorInfo> infoLst, bool refreshAll)
	{
		if (refreshAll)
		{
			mRetrunHonorDic.Clear();
		}
		if (infoLst != null)
		{
			for (int i = 0; i < infoLst.Count; i++)
			{
				mRetrunHonorDic[infoLst[i].tid] = infoLst[i];
			}
		}
	}

	public UEGSS2CReturnHonorInfo.HonorInfo GetReturnHonor(int tid)
	{
		UEGSS2CReturnHonorInfo.HonorInfo value;
		mRetrunHonorDic.TryGetValue(tid, out value);
		return value;
	}

	public int GetReturnHonorLeftBuyTimes(int tid)
	{
		UEGSS2CReturnHonorInfo.HonorInfo returnHonor = GetReturnHonor(tid);
		if (returnHonor != null)
		{
			return returnHonor.times;
		}
		List<UIDataReturnHonor> lstReturnHonor = UIDataUtil.GetLstReturnHonor();
		for (int i = 0; i < lstReturnHonor.Count; i++)
		{
			if (lstReturnHonor[i].id == tid)
			{
				return lstReturnHonor[i].times;
			}
		}
		return 0;
	}

	public bool IsWelfareCurServerVisible(UIDataWelfare mData)
	{
		if (mData == null)
		{
			return false;
		}
		UEWelfareBase.WelfareRestraintType welfare_restraint_type = (UEWelfareBase.WelfareRestraintType)mData.welfare_restraint_type;
		if (welfare_restraint_type < UEWelfareBase.WelfareRestraintType.AllServerVisible || welfare_restraint_type >= UEWelfareBase.WelfareRestraintType.Count)
		{
			return false;
		}
		int num = -1;
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan != null)
		{
			UEServerInfo selectServer = serverListMan.GetSelectServer();
			if (selectServer != null)
			{
				num = serverListMan.SelectInfo.ServerClusterId;
			}
		}
		if (num < 0)
		{
			return false;
		}
		if (welfare_restraint_type == UEWelfareBase.WelfareRestraintType.AllServerVisible)
		{
			return true;
		}
		if (mData.server_ids != null)
		{
			string[] array = mData.server_ids.Split(',');
			switch (welfare_restraint_type)
			{
			case UEWelfareBase.WelfareRestraintType.SelectServersVisible:
				if (array != null && array.Length > 0)
				{
					for (int j = 0; j < array.Length; j++)
					{
						int result2;
						if (int.TryParse(array[j], out result2) && result2 > 0 && result2 == num)
						{
							return true;
						}
					}
				}
				return false;
			case UEWelfareBase.WelfareRestraintType.SelectServersInVisible:
				if (array != null && array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						int result;
						if (int.TryParse(array[i], out result) && result > 0 && result == num)
						{
							return false;
						}
					}
				}
				return true;
			}
		}
		return false;
	}

	public UEWelfareBase GetNormalActivityByUIDataId(int dataId)
	{
		if (mUIDataWelfares != null)
		{
			for (int i = 0; i < mUIDataWelfares.Count; i++)
			{
				if (mUIDataWelfares[i].id == dataId)
				{
					Dictionary<int, UEWelfareBase> value;
					mWelfareDic.TryGetValue(mUIDataWelfares[i].welfare_type, out value);
					if (value == null)
					{
						break;
					}
					int key = ((mUIDataWelfares[i].welfare_type <= 0) ? mUIDataWelfares[i].active_id : mUIDataWelfares[i].id);
					UEWelfareBase value2;
					value.TryGetValue(key, out value2);
					return value2;
				}
			}
		}
		return null;
	}
}
