using System.Collections;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgStrengthPoint : DlgPanel
{
	public struct StrengthData
	{
		public long Num;

		public short type;

		public int NumGet;
	}

	public struct ActiveSpriteData
	{
		public float time;

		public int index;
	}

	public enum CASHSTATE_TYPE
	{
		STAR = 0,
		FREE = 1,
		USINGITEM = 2,
		USINGCASH = 3,
		USINGBINDCASH = 4,
		OFF = 5
	}

	public UILabel DiamondLabel1;

	public UILabel DiamondLabel2;

	public UILabel GoldLabel;

	public UILabel StrengthLabel;

	public UILabel DailyTaskLabel;

	public UISprite Sprite;

	public DlgButton DiamondBtn;

	public DlgButton BindDimandBtn;

	public DlgButton GoldBtn;

	public DlgButton StrengthBtn;

	public DlgButton DailyTaskBtn;

	public DlgScrollView ScrollView;

	public DlgStrengthPointCell[] Cells;

	public UILabel VitalLabel;

	public UISprite VitalCenterSprite;

	public UILabel VitalLabel1;

	public UILabel Label1;

	public DlgButton FreeBtn;

	public DlgButton ItemBtn;

	public DlgButton MiddleDiamondBtn;

	public GameObject ItemObj;

	public UILabel ItemNumLabel;

	public GameObject DiamondObj;

	public UISprite DiamondIcon;

	public UILabel DiamondNumLabel;

	public GameObject FreeTip;

	public GameObject ItemTip;

	public GameObject DiamondTip;

	public List<StrengthData> CellData = new List<StrengthData>();

	public GameObject cutline1;

	public GameObject cutline2;

	public GameObject EffectNode;

	public GameObject FreeObj;

	public GameObject NotFreeObj;

	public UISprite TweenSprite1;

	public UISprite TweenSprite2;

	public GameObject TouchTipObj;

	public UISprite TipsGoldDownSprite;

	public const float COOLDOWN_TIME = 0.5f;

	public const int CONF_TIMES_MAX = 20;

	private int mTimesUsed;

	public const int SpritesMaxNum = 80;

	private UEHostVip mInfo;

	private float mLastClick;

	private GameObject mSpritesRoot;

	private List<GameObject> mSpritesLst = new List<GameObject>();

	private List<ActiveSpriteData> mSpritesActiveTimeLst = new List<ActiveSpriteData>();

	private long mNowMoney;

	private long mCostGold;

	private int mCostItemNum;

	private const string mEffectPath1 = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private const string mEffectPath2 = "Effect&UI&Prefabs&UI_DianJin_Jin_XunHuan";

	private const string mEffectPath3 = "Effect&UI&Prefabs&UI_DianJin_Lan_BaoGuang";

	private const string mEffectPath4 = "Effect&UI&Prefabs&UI_DianJin_Lan_XunHuan";

	private const string DiamondIconG = "common_ico_diamond_gold";

	private const string DiamondIconBl = "common_ico_diamond_blue";

	private const string ItemDiamondIconG = "Item_Diamond_Gold";

	private const string ItemDiamondIconBl = "Item_Diamond_Blue";

	private Vector3 mCritStartPosition = Vector3.zero;

	private const int ITEMID = 1655;

	private StrengthData mData = default(StrengthData);

	private int mNowClick;

	private long mStrenthNum;

	private bool mInOpt;

	private UECounter mCntFreshInfo;

	private int mConfTimes;

	private int mTouchCount;

	private long mCashCost;

	public long StrengthNum;

	public CASHSTATE_TYPE cashState;

	public bool Free { get; set; }

	public DlgStrengthPoint()
	{
		Free = false;
	}

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 10000u;
		mCntFreshInfo.Reset();
		if (UEGlobal.GetVipInfo() != null)
		{
			mInfo = UEGlobal.GetVipInfo();
		}
		if (MiddleDiamondBtn != null)
		{
			MiddleDiamondBtn.SetOnClickCallback(OnDiamondClick);
		}
		if (ItemBtn != null)
		{
			ItemBtn.SetOnClickCallback(OnItemBtnClick);
		}
		if (FreeBtn != null)
		{
			FreeBtn.SetOnClickCallback(OnFreeBtnClick);
		}
		if (GoldBtn != null)
		{
			GoldBtn.SetOnClickCallback(OnGoldClick);
		}
		if (StrengthBtn != null)
		{
			StrengthBtn.SetOnClickCallback(OnVitalClick);
		}
		if (DailyTaskBtn != null)
		{
			DailyTaskBtn.SetOnClickCallback(OnDailyTaskClick);
		}
		if (DiamondBtn != null)
		{
			DiamondBtn.SetOnClickCallback(OnGetDiamondClick);
		}
		if (BindDimandBtn != null)
		{
			BindDimandBtn.SetOnClickCallback(OnHelpClick);
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			if (DiamondLabel1 != null)
			{
				DiamondLabel1.text = hostTreasure.GetCashStr();
			}
			if (DiamondLabel2 != null)
			{
				DiamondLabel2.text = hostTreasure.GetBindCashStr();
			}
			if (GoldLabel != null)
			{
				GoldLabel.text = hostTreasure.GetMoneyStr();
			}
			if (StrengthLabel != null)
			{
				StrengthLabel.text = hostTreasure.GetVitalStr();
			}
		}
		RefreshDailyTaskState();
		if (VitalLabel1 != null)
		{
			VitalLabel1.text = string.Empty;
		}
		if (Label1 != null)
		{
			Label1.gameObject.SetActive(false);
		}
		mSpritesRoot = UEMonoTools.NewGameObject("SpritesRoot");
		mSpritesRoot.transform.parent = base.transform;
		mSpritesRoot.transform.position = MiddleDiamondBtn.gameObject.transform.position;
		mSpritesRoot.transform.localScale = new Vector3(1f, 1f, 1f);
		if (ScrollView != null)
		{
			ScrollView.Init(CellData.Count, OnCreateScrollCell);
			ScrollView.UpdateView();
		}
		for (int i = 0; i < 80; i++)
		{
			UISprite uISprite = UEMonoTools.Instantiate(VitalCenterSprite) as UISprite;
			uISprite.transform.parent = mSpritesRoot.transform;
			uISprite.transform.localPosition = Vector3.zero;
			uISprite.transform.localScale = new Vector3(1f, 1f, 1f);
			mSpritesLst.Add(uISprite.gameObject);
			uISprite.gameObject.AddComponent<BoxCollider>().size = new Vector3(uISprite.GetAtlasSprite().width, uISprite.GetAtlasSprite().height, 0f);
			uISprite.gameObject.AddComponent<DlgButton>();
			UIPara uIPara = uISprite.gameObject.AddComponent<UIPara>();
			uIPara.StartObj = MiddleDiamondBtn.gameObject;
			uIPara.EndObj = Sprite.gameObject;
			uIPara.Ground = cutline2.gameObject;
			uIPara.NumLabel = StrengthLabel;
			uIPara.Index = i;
			uIPara.MoneyLabel1 = Label1;
			uIPara.SpriteRoot = mSpritesRoot;
			ActiveSpriteData item = new ActiveSpriteData
			{
				index = i,
				time = 0f
			};
			mSpritesActiveTimeLst.Add(item);
			uISprite.gameObject.SetActive(false);
		}
		if (hostTreasure != null)
		{
			mTimesUsed = hostTreasure.VitalBuyTimes;
			if (mTimesUsed >= 20)
			{
				mConfTimes = 19;
			}
			else
			{
				mConfTimes = mTimesUsed;
			}
		}
		if (UEGlobal.GetHostTaskMan() == null)
		{
			return;
		}
		List<UIDataDailyTask> dailyTaskData = UEGlobal.GetHostTaskMan().GetDailyTaskData();
		if (dailyTaskData == null)
		{
			return;
		}
		if (UEGlobal.GetHostTaskMan().GetActiveTaskByID(185u) != null || UEGlobal.GetHostTaskMan().GetActiveTaskByID(186u) != null)
		{
			Free = true;
		}
		UpdateUI();
		UpUIForTick();
		int itemTotalNum = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum(1655u);
		VITAL_BUY_CONFIG vitalBuyConfig = UEDataUtil.GetVitalBuyConfig();
		if (vitalBuyConfig == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		if (Free)
		{
			FreeTip.SetActive(true);
			ItemTip.SetActive(false);
			DiamondTip.SetActive(false);
		}
		else if (itemTotalNum >= vitalBuyConfig.vital_item_num[mConfTimes])
		{
			FreeTip.SetActive(false);
			ItemTip.SetActive(true);
			DiamondTip.SetActive(false);
		}
		else
		{
			FreeTip.SetActive(false);
			ItemTip.SetActive(false);
			DiamondTip.SetActive(true);
			if (TipsGoldDownSprite != null)
			{
				if (hostTreasure.BindCash > 0)
				{
					TipsGoldDownSprite.spriteName = "Item_Diamond_Blue";
				}
				else
				{
					TipsGoldDownSprite.spriteName = "Item_Diamond_Gold";
				}
			}
		}
		StrengthNum = hostTreasure.CurVital;
	}

	public void RefreshDailyTaskState()
	{
		if (DailyTaskLabel != null)
		{
			string result = string.Empty;
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan != null)
			{
				hostTaskMan.GetDailyTaskCompleteResult(ref result);
			}
			DailyTaskLabel.text = result;
		}
	}

	public void OnFreeBtnClick()
	{
		mInOpt = true;
		mLastClick = UEEngineRoot.RealTime.RealTime;
		if (FreeBtn != null)
		{
			FreeBtn.SetEnable(false);
		}
		if (UEGlobal.GetHostTaskMan() != null && UEGlobal.GetHostTaskMan().GetActiveTaskByID(185u) != null)
		{
			UEC2SCmd.UEGSC2STaskNotify(1, 185u);
		}
		else if (UEGlobal.GetHostTaskMan() != null && UEGlobal.GetHostTaskMan().GetActiveTaskByID(186u) != null)
		{
			UEC2SCmd.UEGSC2STaskNotify(1, 186u);
		}
		if (TouchTipObj != null && TouchTipObj.activeSelf)
		{
			TouchTipObj.SetActive(false);
		}
		mTouchCount++;
		mNowClick = 0;
	}

	public void OnItemBtnClick()
	{
		mInOpt = true;
		if (UEEngineRoot.RealTime.RealTime - mLastClick > 0.5f)
		{
			UEMonoTools.DestroyAllChildren(EffectNode, false);
			UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Lan_BaoGuang", EffectNode.transform);
			UEC2SCmd.CmdBuyVital(true);
			mLastClick = UEEngineRoot.RealTime.RealTime;
			if (ItemBtn != null)
			{
				ItemBtn.SetEnable(false);
			}
			if (TouchTipObj != null && TouchTipObj.activeSelf)
			{
				TouchTipObj.SetActive(false);
			}
			mTouchCount++;
			mNowClick = 1;
		}
	}

	public void OnDiamondClick()
	{
		VITAL_BUY_CONFIG vitalBuyConfig = UEDataUtil.GetVitalBuyConfig();
		if (vitalBuyConfig == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		if (UEEngineRoot.RealTime.RealTime - mLastClick > 0.5f && mTimesUsed != vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times)
		{
			if (mTimesUsed >= 20)
			{
				mConfTimes = 19;
			}
			else
			{
				mConfTimes = mTimesUsed;
			}
			int num = vitalBuyConfig.vital_cash_price[mConfTimes];
			long unbindcost = 0L;
			if (!hostTreasure.CheckCash(mCashCost, ref unbindcost, true, true))
			{
				return;
			}
		}
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_STRENGPOINT"), mCashCost);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
			{
				if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					DoVitalBuy();
				}
			});
		}
		else
		{
			DoVitalBuy();
		}
	}

	private void DoVitalBuy()
	{
		mInOpt = true;
		if (!(UEEngineRoot.RealTime.RealTime - mLastClick > 0.5f))
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			if (hostTreasure.BindCash > 0 || hostTreasure.Cash == 0)
			{
				UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Lan_BaoGuang", EffectNode.transform);
			}
			else if (hostTreasure.Cash > 0)
			{
				UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang", EffectNode.transform);
			}
			UEC2SCmd.CmdBuyVital(false);
			mLastClick = UEEngineRoot.RealTime.RealTime;
			if (MiddleDiamondBtn != null)
			{
				MiddleDiamondBtn.SetEnable(false);
			}
			mNowClick = 2;
			if (TouchTipObj != null && TouchTipObj.activeSelf)
			{
				TouchTipObj.SetActive(false);
			}
			mTouchCount++;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		int cnt = (int)(Time.deltaTime * 1000f);
		mCntFreshInfo.IncCounter((uint)cnt);
		if (mCntFreshInfo.counter > 500)
		{
			UpUIForTick();
			mCntFreshInfo.Reset();
		}
		if (!(UEEngineRoot.RealTime.RealTime - mLastClick > 0.5f) || mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times)
		{
			return;
		}
		if (FreeBtn.gameObject.activeSelf)
		{
			FreeBtn.SetEnable(true);
		}
		else if (ItemBtn.gameObject.activeSelf)
		{
			ItemBtn.SetEnable(true);
		}
		else
		{
			if (!MiddleDiamondBtn.gameObject.activeSelf)
			{
				return;
			}
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			VITAL_BUY_CONFIG vitalBuyConfig = UEDataUtil.GetVitalBuyConfig();
			if (vitalBuyConfig != null)
			{
				if (mTimesUsed >= 20)
				{
					mConfTimes = 19;
				}
				else
				{
					mConfTimes = mTimesUsed;
				}
				long unbindcost = 0L;
				if (hostTreasure != null && hostTreasure.CheckCash(vitalBuyConfig.vital_cash_price[mConfTimes], ref unbindcost))
				{
					MiddleDiamondBtn.SetEnable(true);
				}
			}
		}
	}

	public void OnGoldClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	public void OnVitalClick()
	{
	}

	public void OnDailyTaskClick()
	{
		if (UEPlayerUtil.IsHostInInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_MAP"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgMap>();
		}
	}

	public void FreeSet()
	{
		ItemBtn.gameObject.SetActive(false);
		MiddleDiamondBtn.gameObject.SetActive(false);
		FreeBtn.gameObject.SetActive(true);
		NotFreeObj.SetActive(false);
		FreeObj.SetActive(true);
		UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_XunHuan", EffectNode.transform);
		VitalLabel.gameObject.SetActive(false);
	}

	public void UpdateUI()
	{
		mData = default(StrengthData);
		if (EffectNode != null)
		{
			UEMonoTools.DestroyAllChildren(EffectNode, false);
		}
		if (Free)
		{
			FreeSet();
			mData.type = 0;
			mData.Num = 0L;
			mData.NumGet = 10;
		}
		else
		{
			FreeBtn.gameObject.SetActive(false);
			FreeObj.SetActive(false);
			NotFreeObj.SetActive(true);
			VitalLabel.gameObject.SetActive(true);
			int itemTotalNum = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum(1655u);
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer == null)
			{
				return;
			}
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null)
			{
				return;
			}
			if (DiamondLabel1 != null)
			{
				DiamondLabel1.text = hostTreasure.GetCashStr();
			}
			if (DiamondLabel2 != null)
			{
				DiamondLabel2.text = hostTreasure.GetBindCashStr();
			}
			VITAL_BUY_CONFIG vitalBuyConfig = UEDataUtil.GetVitalBuyConfig();
			if (vitalBuyConfig == null)
			{
				return;
			}
			LEVEL_VITAL_MAX_CONFIG vitalMaxConfig = UEDataUtil.GetVitalMaxConfig();
			if (vitalBuyConfig == null)
			{
				return;
			}
			VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
			if (vipConfig == null)
			{
				return;
			}
			if (VitalLabel1 != null)
			{
				VitalLabel1.text = vitalBuyConfig.vital_add_each_time.ToString();
			}
			mData.NumGet = vitalBuyConfig.vital_add_each_time;
			if (mTimesUsed >= 20)
			{
				mConfTimes = 19;
			}
			else
			{
				mConfTimes = mTimesUsed;
			}
			if (itemTotalNum >= vitalBuyConfig.vital_item_num[mConfTimes])
			{
				mData.type = 1;
				mData.Num = vitalBuyConfig.vital_item_num[mConfTimes];
				ItemBtn.gameObject.SetActive(true);
				MiddleDiamondBtn.gameObject.SetActive(false);
				ItemObj.SetActive(true);
				DiamondObj.SetActive(false);
			}
			else
			{
				ItemBtn.gameObject.SetActive(false);
				MiddleDiamondBtn.gameObject.SetActive(true);
				ItemObj.SetActive(false);
				DiamondObj.SetActive(true);
			}
			if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times && MiddleDiamondBtn != null)
			{
				mCostGold = vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times;
				if (itemTotalNum >= vitalBuyConfig.vital_item_num[mConfTimes])
				{
					ItemBtn.SetEnable(false);
				}
				else
				{
					MiddleDiamondBtn.SetEnable(false);
				}
				if (VitalLabel != null)
				{
					string vipStr = string.Format(UEGlobal.GetString("STRENGTHPOINT_VIP"), mInfo.VipLevel + 1);
					if (mInfo.VipLevel == 20)
					{
						VitalLabel.text = UEGlobal.GetString("STRENGTHPOINT_VIP_MAX");
					}
					else
					{
						VitalLabel.text = UIUtility.FormatVipText(vipStr);
					}
				}
				if (DiamondNumLabel != null)
				{
					DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - 1].ToString();
				}
				if (hostTreasure.BindCash > 0 || (hostTreasure.Cash == 0 && MiddleDiamondBtn != null && DiamondIcon != null))
				{
					mData.type = 2;
					DiamondIcon.spriteName = "common_ico_diamond_blue";
					MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_blue";
				}
				else if (hostTreasure.Cash > 0 && MiddleDiamondBtn != null && DiamondIcon != null)
				{
					mData.type = 3;
					DiamondIcon.spriteName = "common_ico_diamond_gold";
					MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_gold";
				}
			}
			else
			{
				if (VitalLabel != null)
				{
					VitalLabel.text = string.Format(UEGlobal.GetString("STRENGTHPOINT_NORMAL"), vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - mTimesUsed);
				}
				if (itemTotalNum >= vitalBuyConfig.vital_item_num[mConfTimes])
				{
					UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_XunHuan", EffectNode.transform);
					if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times)
					{
						if (ItemNumLabel != null)
						{
							ItemNumLabel.text = vitalBuyConfig.vital_item_num[vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - 1].ToString();
						}
					}
					else if (ItemNumLabel != null)
					{
						ItemNumLabel.text = vitalBuyConfig.vital_item_num[mConfTimes].ToString();
					}
				}
				else
				{
					mData.Num = vitalBuyConfig.vital_cash_price[mConfTimes];
					if (hostTreasure.BindCash > 0 || (hostTreasure.Cash == 0 && MiddleDiamondBtn != null && DiamondIcon != null))
					{
						mData.type = 2;
						DiamondIcon.spriteName = "common_ico_diamond_blue";
						MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_blue";
					}
					else if (hostTreasure.Cash > 0 && MiddleDiamondBtn != null && DiamondIcon != null)
					{
						mData.type = 3;
						DiamondIcon.spriteName = "common_ico_diamond_gold";
						MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_gold";
					}
					if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times)
					{
						if (DiamondNumLabel != null)
						{
							DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - 1].ToString();
						}
					}
					else if (DiamondNumLabel != null)
					{
						DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[mConfTimes].ToString();
					}
					if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times)
					{
						if (DiamondNumLabel != null)
						{
							DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - 1].ToString();
						}
					}
					else if (DiamondNumLabel != null)
					{
						DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[mConfTimes].ToString();
					}
					long unbindcost = 0L;
					mCashCost = vitalBuyConfig.vital_cash_price[mConfTimes];
					if (hostTreasure.CheckCash(mCashCost, ref unbindcost))
					{
						if (hostTreasure.BindCash > 0 || hostTreasure.Cash == 0)
						{
							UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Lan_XunHuan", EffectNode.transform);
						}
						else if (hostTreasure.Cash > 0)
						{
							UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_XunHuan", EffectNode.transform);
						}
					}
				}
			}
		}
		if (((MiddleDiamondBtn.gameObject.activeSelf && MiddleDiamondBtn.IsEnable()) || (ItemBtn.gameObject.activeSelf && ItemBtn.IsEnable()) || (FreeBtn.gameObject.activeSelf && FreeBtn.IsEnable())) && mTouchCount == 0)
		{
			TouchTipObj.SetActive(true);
		}
		else
		{
			TouchTipObj.SetActive(false);
		}
	}

	public void UpUIForTick()
	{
		mData = default(StrengthData);
		if (Free)
		{
			if (cashState != CASHSTATE_TYPE.FREE)
			{
				if (EffectNode != null)
				{
					UEMonoTools.DestroyAllChildren(EffectNode, false);
				}
				FreeSet();
				mData.type = 0;
				mData.Num = 0L;
				mData.NumGet = 10;
				cashState = CASHSTATE_TYPE.FREE;
			}
			return;
		}
		FreeBtn.gameObject.SetActive(false);
		FreeObj.SetActive(false);
		NotFreeObj.SetActive(true);
		VitalLabel.gameObject.SetActive(true);
		int itemTotalNum = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum(1655u);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		if (DiamondLabel1 != null)
		{
			DiamondLabel1.text = hostTreasure.GetCashStr();
		}
		if (DiamondLabel2 != null)
		{
			DiamondLabel2.text = hostTreasure.GetBindCashStr();
		}
		VITAL_BUY_CONFIG vitalBuyConfig = UEDataUtil.GetVitalBuyConfig();
		if (vitalBuyConfig == null)
		{
			return;
		}
		LEVEL_VITAL_MAX_CONFIG vitalMaxConfig = UEDataUtil.GetVitalMaxConfig();
		if (vitalBuyConfig == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		if (VitalLabel1 != null)
		{
			VitalLabel1.text = vitalBuyConfig.vital_add_each_time.ToString();
		}
		mData.NumGet = vitalBuyConfig.vital_add_each_time;
		if (mTimesUsed >= 20)
		{
			mConfTimes = 19;
		}
		else
		{
			mConfTimes = mTimesUsed;
		}
		if (itemTotalNum >= vitalBuyConfig.vital_item_num[mConfTimes])
		{
			mData.type = 1;
			mData.Num = vitalBuyConfig.vital_item_num[mConfTimes];
			ItemBtn.gameObject.SetActive(true);
			MiddleDiamondBtn.gameObject.SetActive(false);
			ItemObj.SetActive(true);
			DiamondObj.SetActive(false);
		}
		else
		{
			ItemBtn.gameObject.SetActive(false);
			MiddleDiamondBtn.gameObject.SetActive(true);
			ItemObj.SetActive(false);
			DiamondObj.SetActive(true);
		}
		if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times && MiddleDiamondBtn != null)
		{
			if (cashState == CASHSTATE_TYPE.OFF)
			{
				return;
			}
			mCostGold = vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times;
			if (itemTotalNum >= vitalBuyConfig.vital_item_num[mConfTimes])
			{
				ItemBtn.SetEnable(false);
			}
			else
			{
				MiddleDiamondBtn.SetEnable(false);
			}
			if (VitalLabel != null)
			{
				string vipStr = string.Format(UEGlobal.GetString("STRENGTHPOINT_VIP"), mInfo.VipLevel + 1);
				if (mInfo.VipLevel == 20)
				{
					VitalLabel.text = UEGlobal.GetString("STRENGTHPOINT_VIP_MAX");
				}
				else
				{
					VitalLabel.text = UIUtility.FormatVipText(vipStr);
				}
			}
			if (DiamondNumLabel != null)
			{
				DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - 1].ToString();
			}
			if (hostTreasure.BindCash > 0 || (hostTreasure.Cash == 0 && MiddleDiamondBtn != null && DiamondIcon != null))
			{
				mData.type = 2;
				DiamondIcon.spriteName = "common_ico_diamond_blue";
				MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_blue";
			}
			else if (hostTreasure.Cash > 0 && MiddleDiamondBtn != null && DiamondIcon != null)
			{
				mData.type = 3;
				DiamondIcon.spriteName = "common_ico_diamond_gold";
				MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_gold";
			}
			cashState = CASHSTATE_TYPE.OFF;
			return;
		}
		if (VitalLabel != null)
		{
			VitalLabel.text = string.Format(UEGlobal.GetString("STRENGTHPOINT_NORMAL"), vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - mTimesUsed);
		}
		if (itemTotalNum >= vitalBuyConfig.vital_item_num[mConfTimes])
		{
			if (cashState == CASHSTATE_TYPE.USINGITEM)
			{
				return;
			}
			if (EffectNode != null)
			{
				UEMonoTools.DestroyAllChildren(EffectNode, false);
			}
			UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_XunHuan", EffectNode.transform);
			if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times)
			{
				if (ItemNumLabel != null)
				{
					ItemNumLabel.text = vitalBuyConfig.vital_item_num[vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - 1].ToString();
				}
			}
			else if (ItemNumLabel != null)
			{
				ItemNumLabel.text = vitalBuyConfig.vital_item_num[mConfTimes].ToString();
			}
			cashState = CASHSTATE_TYPE.USINGITEM;
			return;
		}
		mData.Num = vitalBuyConfig.vital_cash_price[mConfTimes];
		if (hostTreasure.BindCash > 0 || (hostTreasure.Cash == 0 && MiddleDiamondBtn != null && DiamondIcon != null))
		{
			mData.type = 2;
			DiamondIcon.spriteName = "common_ico_diamond_blue";
			MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_blue";
		}
		else if (hostTreasure.Cash > 0 && MiddleDiamondBtn != null && DiamondIcon != null)
		{
			mData.type = 3;
			DiamondIcon.spriteName = "common_ico_diamond_gold";
			MiddleDiamondBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_gold";
		}
		if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times)
		{
			if (DiamondNumLabel != null)
			{
				DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[vipConfig.level_conf[mInfo.VipLevel].max_vital_buy_times - 1].ToString();
			}
		}
		else if (DiamondNumLabel != null)
		{
			DiamondNumLabel.text = vitalBuyConfig.vital_cash_price[mConfTimes].ToString();
		}
		long unbindcost = 0L;
		mCashCost = vitalBuyConfig.vital_cash_price[mConfTimes];
		if (hostTreasure.CheckCash(vitalBuyConfig.vital_cash_price[mConfTimes], ref unbindcost))
		{
			if (hostTreasure.BindCash > 0 || hostTreasure.Cash == 0)
			{
				if (cashState != CASHSTATE_TYPE.USINGBINDCASH)
				{
					if (EffectNode != null)
					{
						UEMonoTools.DestroyAllChildren(EffectNode, false);
					}
					UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Lan_XunHuan", EffectNode.transform);
					cashState = CASHSTATE_TYPE.USINGBINDCASH;
				}
			}
			else if (hostTreasure.Cash > 0 && cashState != CASHSTATE_TYPE.USINGCASH)
			{
				if (EffectNode != null)
				{
					UEMonoTools.DestroyAllChildren(EffectNode, false);
				}
				UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_XunHuan", EffectNode.transform);
				cashState = CASHSTATE_TYPE.USINGCASH;
			}
		}
		else if (cashState != CASHSTATE_TYPE.OFF && EffectNode != null)
		{
			UEMonoTools.DestroyAllChildren(EffectNode, false);
		}
	}

	public void SetVital(int vital, short times, int delta, byte reason)
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		if (reason != 5 && reason != 1 && reason != 2)
		{
			if (StrengthLabel != null)
			{
				StrengthLabel.text = hostTreasure.GetVitalStr();
			}
			return;
		}
		mTimesUsed = times;
		if (FreeTip.activeSelf)
		{
			FreeTip.SetActive(false);
		}
		if (ItemTip.activeSelf)
		{
			ItemTip.SetActive(false);
		}
		if (DiamondTip.activeSelf)
		{
			DiamondTip.SetActive(false);
		}
		StrengthData strengthData = mData;
		strengthData.NumGet = delta;
		CellData.Add(strengthData);
		if (ScrollView != null)
		{
			ScrollView.Init(CellData.Count, OnCreateScrollCell);
			ScrollView.UpdateView();
			ScrollView.ScrollToBottom();
		}
		StartCoroutine(SimulateVitalDrop(hostTreasure.CurVital - strengthData.NumGet, strengthData, reason));
		Free = false;
		UpdateUI();
		mInOpt = false;
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgStrengthPointCell component = item.GetComponent<DlgStrengthPointCell>();
		if (component != null)
		{
			component.Init(index, CellData[index]);
		}
	}

	public IEnumerator SimulateVitalDrop(int vitalBase, StrengthData data, byte reason)
	{
		List<int> indexList = new List<int>();
		int nActiveNum = 0;
		for (int i = 0; i < 80; i++)
		{
			if (mSpritesLst[i].activeSelf)
			{
				indexList.Add(i);
				nActiveNum++;
			}
		}
		if (reason == 5)
		{
			if (TweenSprite1 != null && TweenSprite2 != null)
			{
				TweenSprite1.gameObject.SetActive(true);
				TweenSprite2.gameObject.SetActive(true);
			}
			UEUITools.PlayTween(base.gameObject, 4);
		}
		if (nActiveNum > 50)
		{
			FreeSprites(indexList);
		}
		mStrenthNum = vitalBase;
		int curSpriteNum = 0;
		curSpriteNum = ((reason != 5) ? 5 : 25);
		int num = 0;
		while (num < curSpriteNum)
		{
			for (int j = 0; j < 80; j++)
			{
				if (!mSpritesLst[j].activeSelf)
				{
					mSpritesLst[j].SetActive(true);
					ActiveSpriteData value = new ActiveSpriteData
					{
						index = j,
						time = Time.realtimeSinceStartup
					};
					mSpritesActiveTimeLst[j] = value;
					UIPara component = mSpritesLst[j].GetComponent<UIPara>();
					if (component != null)
					{
						component.SpritesLst = mSpritesLst;
						component.MoneyEachTime = (int)((long)data.NumGet / (long)curSpriteNum);
						component.MoneyGet = data.NumGet / curSpriteNum;
						component.SwitchSecondDrop = false;
						component.TipType = 1;
						component.MoneyBase = vitalBase;
					}
					num++;
					break;
				}
			}
		}
		yield return null;
	}

	public void FreeSprites(List<int> lst)
	{
		for (int i = 0; i < lst.Count; i++)
		{
			UIPara component = mSpritesLst[lst[i]].GetComponent<UIPara>();
			if (component != null)
			{
				component.ReduceWaitTime();
			}
		}
	}

	public void SetStrengthNum(long num)
	{
		StrengthNum += num;
		if (!(StrengthLabel != null))
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			LEVEL_VITAL_MAX_CONFIG vitalMaxConfig = UEDataUtil.GetVitalMaxConfig();
			if (vitalMaxConfig != null)
			{
				int num2 = ((hostPlayer.Level - 1 >= 0 && hostPlayer.Level - 1 < vitalMaxConfig.max_vital.Length) ? vitalMaxConfig.max_vital[hostPlayer.Level - 1] : 0);
				StrengthLabel.text = string.Format("{0}/{1}", StrengthNum, num2.ToString());
			}
			else
			{
				StrengthLabel.text = "-/-";
			}
		}
	}

	public void DisplayMoney()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			GoldLabel.text = UEGlobal.GetHostTreasure().GetMoneyStr();
		}
	}

	private void OnHelpClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCashHelp>();
	}

	public void OnGetDiamondClick()
	{
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE))
		{
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSpritesLst = null;
		mSpritesActiveTimeLst = null;
	}
}
