using System.Collections;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgMidas : DlgPanel
{
	public struct MidasData
	{
		public int diamondNum;

		public long goldNum;

		public int critNum;

		public bool bind;

		public long getMoney;

		public long critFactor;
	}

	public struct ActiveSpriteData
	{
		public float time;

		public int index;
	}

	public enum CASHSTATE_TYPE
	{
		STAR = 0,
		USINGCASH = 1,
		USINGBINDCASH = 2,
		OFF = 3
	}

	public UILabel DiamondLabel1;

	public UILabel DiamondLabel2;

	public UILabel GoldLabel;

	public UILabel StrengthLabel;

	public UILabel DailyTaskLabel;

	public UISprite GoldSprite;

	public DlgButton DiamondBtn;

	public DlgButton BindDimandBtn;

	public DlgButton GoldBtn;

	public DlgButton StrengthBtn;

	public DlgButton DailyTaskBtn;

	public DlgScrollView ScrollView;

	public DlgMidasCell[] Cells;

	public DlgButton GetMoneyBtn;

	public UILabel GetMoneyLabel;

	public UISprite DiamondIcon;

	public UILabel DiamondLabel;

	public UILabel GoldLabel1;

	public UILabel Label1;

	public UILabel CritLabel;

	public UILabel CritLabel1;

	public UISprite GoldCenterSprite;

	public const float COOLDOWN_TIME = 0.5f;

	public List<MidasData> CellData = new List<MidasData>();

	public GameObject cutline1;

	public GameObject cutline2;

	public GameObject EffectNode;

	private short mTimesUsed;

	private bool mCrit;

	public const int CritNoNum = 5;

	public const int CritNum2 = 10;

	public const int CritNum3 = 15;

	public const int CritNum4 = 20;

	public const int SpritesMaxNum = 80;

	public UISprite TweenSprite1;

	public UISprite TweenSprite2;

	public GameObject LogObj;

	public GameObject TouchTipObj;

	private UEHostVip mInfo;

	private float mLastClick;

	private GameObject mSpritesRoot;

	private List<GameObject> mSpritesLst = new List<GameObject>();

	private List<ActiveSpriteData> mSpritesActiveTimeLst = new List<ActiveSpriteData>();

	private long mNowMoney;

	public const float ScaleFactor = 3f;

	private List<UILabel> mCritLabels = new List<UILabel>();

	private List<UILabel> mCritLabels1 = new List<UILabel>();

	private long mCost;

	private const string mEffectPath1 = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private const string mEffectPath2 = "Effect&UI&Prefabs&UI_DianJin_Jin_XunHuan";

	private const string mEffectPath3 = "Effect&UI&Prefabs&UI_DianJin_Lan_BaoGuang";

	private const string mEffectPath4 = "Effect&UI&Prefabs&UI_DianJin_Lan_XunHuan";

	private const string DiamondIconG = "common_ico_diamond_gold";

	private const string DiamondIconBl = "common_ico_diamond_blue";

	private Vector3 mCritStartPosition = Vector3.zero;

	private UECounter mCntFreshInfo;

	private int touchCount;

	public long GoldNum;

	public CASHSTATE_TYPE cashState;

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
		if (GetMoneyBtn != null)
		{
			GetMoneyBtn.SetOnClickCallback(OnGetMoneyClick);
		}
		if (DiamondBtn != null)
		{
			DiamondBtn.SetOnClickCallback(OnGetDiamondClick);
		}
		if (StrengthBtn != null)
		{
			StrengthBtn.SetOnClickCallback(OnVitalClick);
		}
		if (DailyTaskBtn != null)
		{
			DailyTaskBtn.SetOnClickCallback(OnDailyTaskClick);
		}
		if (BindDimandBtn != null)
		{
			BindDimandBtn.SetOnClickCallback(OnHelpClick);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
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
			RefreshDailyTaskState();
			if (DiamondLabel != null)
			{
				DiamondLabel.text = string.Empty;
			}
			if (GoldLabel1 != null)
			{
				GoldLabel1.text = string.Empty;
			}
			if (Label1 != null)
			{
				Label1.gameObject.SetActive(false);
			}
			UEC2SCmd.CmdMidasGetMidasInfo();
			mSpritesRoot = UEMonoTools.NewGameObject("SpritesRoot");
			mSpritesRoot.transform.parent = base.transform;
			mSpritesRoot.transform.position = GetMoneyBtn.gameObject.transform.position;
			mSpritesRoot.transform.localScale = new Vector3(1f, 1f, 1f);
			if (ScrollView != null)
			{
				ScrollView.Init(CellData.Count, OnCreateScrollCell);
				ScrollView.UpdateView();
			}
			for (int i = 0; i < 80; i++)
			{
				UISprite uISprite = UEMonoTools.Instantiate(GoldCenterSprite) as UISprite;
				uISprite.transform.parent = mSpritesRoot.transform;
				uISprite.transform.localPosition = Vector3.zero;
				uISprite.transform.localScale = new Vector3(1f, 1f, 1f);
				mSpritesLst.Add(uISprite.gameObject);
				uISprite.gameObject.AddComponent<BoxCollider>().size = new Vector3(uISprite.GetAtlasSprite().width, uISprite.GetAtlasSprite().height, 0f);
				uISprite.gameObject.AddComponent<DlgButton>();
				UIPara uIPara = uISprite.gameObject.AddComponent<UIPara>();
				uIPara.StartObj = GetMoneyBtn.gameObject;
				uIPara.EndObj = GoldSprite.gameObject;
				uIPara.Ground = cutline2.gameObject;
				uIPara.NumLabel = GoldLabel;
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
			for (int j = 0; j < 10; j++)
			{
				UILabel uILabel = UEMonoTools.Instantiate(CritLabel) as UILabel;
				uILabel.transform.parent = base.transform;
				uILabel.transform.localPosition = Vector3.zero;
				uILabel.transform.localScale = new Vector3(1f, 1f, 1f);
				uILabel.gameObject.SetActive(false);
				mCritLabels.Add(uILabel);
				UILabel uILabel2 = UEMonoTools.Instantiate(CritLabel1) as UILabel;
				uILabel2.transform.parent = base.transform;
				uILabel2.transform.localPosition = Vector3.zero;
				uILabel2.transform.localScale = new Vector3(1f, 1f, 1f);
				uILabel2.gameObject.SetActive(false);
				mCritLabels1.Add(uILabel2);
			}
			GoldNum = hostTreasure.Money;
		}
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

	public void OnGetMoneyClick()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(mCost, ref unbindcost, true, true))
		{
			return;
		}
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_MIDAS"), mCost);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
			{
				if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					DoGetMoney();
				}
			});
		}
		else
		{
			DoGetMoney();
		}
	}

	private void DoGetMoney()
	{
		if (!(UEEngineRoot.RealTime.RealTime - mLastClick > 0.5f))
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < mSpritesLst.Count; i++)
		{
			if (mSpritesLst[i].activeSelf)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			GoldNum = hostTreasure.Money;
		}
		UEMonoTools.DestroyAllChildren(EffectNode, false);
		if (hostTreasure.BindCash > 0 || hostTreasure.Cash == 0)
		{
			UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Lan_BaoGuang", EffectNode.transform);
		}
		else if (hostTreasure.Cash > 0)
		{
			UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang", EffectNode.transform);
		}
		UEC2SCmd.CmdMidasGetMoney();
		mLastClick = UEEngineRoot.RealTime.RealTime;
		if (GetMoneyBtn != null)
		{
			GetMoneyBtn.SetEnable(false);
		}
		if (TouchTipObj != null && TouchTipObj.activeSelf)
		{
			TouchTipObj.SetActive(false);
		}
		touchCount++;
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		if (UEEngineRoot.RealTime.RealTime - mLastClick > 0.5f && mTimesUsed != vipConfig.level_conf[mInfo.VipLevel].max_midas_times && GetMoneyBtn != null)
		{
			GetMoneyBtn.SetEnable(true);
		}
		bool flag = false;
		for (int i = 0; i < mSpritesLst.Count; i++)
		{
			if (mSpritesLst[i].activeSelf)
			{
				flag = true;
			}
		}
		if (!flag && GoldLabel != null)
		{
			GoldLabel.text = hostTreasure.GetMoneyStr();
		}
		int cnt = (int)(Time.deltaTime * 1000f);
		mCntFreshInfo.IncCounter((uint)cnt);
		if (mCntFreshInfo.counter > 500)
		{
			UpUIForTick();
			mCntFreshInfo.Reset();
		}
	}

	public void OnVitalClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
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

	public void UpUIForTick()
	{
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
		MIDAS_CONFIG midasConfig = UEDataUtil.GetMidasConfig();
		if (midasConfig == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		if (hostTreasure.BindCash > 0 || (hostTreasure.Cash == 0 && GetMoneyBtn != null && DiamondIcon != null))
		{
			if (cashState != CASHSTATE_TYPE.USINGBINDCASH)
			{
				DiamondIcon.spriteName = "common_ico_diamond_blue";
				GetMoneyBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_blue";
			}
		}
		else if (hostTreasure.Cash > 0 && GetMoneyBtn != null && DiamondIcon != null && cashState != CASHSTATE_TYPE.USINGCASH)
		{
			DiamondIcon.spriteName = "common_ico_diamond_gold";
			GetMoneyBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_gold";
		}
		long num = (long)((float)UEGlobal.GetHostPlayer().Level * midasConfig.goldfactor);
		if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_midas_times)
		{
			if (cashState == CASHSTATE_TYPE.OFF)
			{
				return;
			}
			if (GetMoneyBtn != null)
			{
				mCost = vipConfig.level_conf[mInfo.VipLevel].max_midas_times;
				GetMoneyBtn.SetEnable(false);
			}
			if (DiamondLabel != null)
			{
				DiamondLabel.text = midasConfig.midas_cost_cash[vipConfig.level_conf[mInfo.VipLevel].max_midas_times - 1].ToString();
			}
			if (GoldLabel1 != null)
			{
				GoldLabel1.text = (midasConfig.midas_get_money[vipConfig.level_conf[mInfo.VipLevel].max_midas_times - 1] + num).ToString();
			}
			if (GetMoneyLabel != null)
			{
				string vipStr = string.Format(UEGlobal.GetString("MIDAS_VIP"), mInfo.VipLevel + 1);
				if (mInfo.VipLevel == 20)
				{
					GetMoneyLabel.text = UEGlobal.GetString("MIDAS_VIP_MAX");
				}
				else
				{
					GetMoneyLabel.text = UIUtility.FormatVipText(vipStr);
				}
			}
			if (EffectNode != null)
			{
				UEMonoTools.DestroyAllChildren(EffectNode, false);
			}
			cashState = CASHSTATE_TYPE.OFF;
			return;
		}
		mCost = midasConfig.midas_cost_cash[mTimesUsed];
		long unbindcost = 0L;
		if (hostTreasure.CheckCash(midasConfig.midas_cost_cash[mTimesUsed], ref unbindcost))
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
		else
		{
			if (EffectNode != null)
			{
				UEMonoTools.DestroyAllChildren(EffectNode, false);
			}
			cashState = CASHSTATE_TYPE.OFF;
		}
		if (DiamondLabel != null)
		{
			DiamondLabel.text = midasConfig.midas_cost_cash[mTimesUsed].ToString();
		}
		if (GoldLabel1 != null)
		{
			GoldLabel1.text = (midasConfig.midas_get_money[mTimesUsed] + num).ToString();
		}
		if (GetMoneyLabel != null)
		{
			GetMoneyLabel.text = string.Format(UEGlobal.GetString("MIDAS_NORMAL"), vipConfig.level_conf[mInfo.VipLevel].max_midas_times - mTimesUsed);
		}
	}

	public void UpdateUI()
	{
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
		MIDAS_CONFIG midasConfig = UEDataUtil.GetMidasConfig();
		if (midasConfig == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		if (EffectNode != null)
		{
			UEMonoTools.DestroyAllChildren(EffectNode, false);
		}
		if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_midas_times && GetMoneyBtn != null)
		{
			mCost = vipConfig.level_conf[mInfo.VipLevel].max_midas_times;
			GetMoneyBtn.SetEnable(false);
		}
		else
		{
			mCost = midasConfig.midas_cost_cash[mTimesUsed];
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(midasConfig.midas_cost_cash[mTimesUsed], ref unbindcost))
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
			else if (GetMoneyBtn != null)
			{
				GetMoneyBtn.SetEnable(false);
			}
		}
		if (hostTreasure.BindCash > 0 || (hostTreasure.Cash == 0 && GetMoneyBtn != null && DiamondIcon != null))
		{
			DiamondIcon.spriteName = "common_ico_diamond_blue";
			GetMoneyBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_blue";
		}
		else if (hostTreasure.Cash > 0 && GetMoneyBtn != null && DiamondIcon != null)
		{
			DiamondIcon.spriteName = "common_ico_diamond_gold";
			GetMoneyBtn.gameObject.GetComponent<UISprite>().spriteName = "common_ico_diamond_gold";
		}
		long num = (long)((float)UEGlobal.GetHostPlayer().Level * midasConfig.goldfactor);
		if (mTimesUsed == vipConfig.level_conf[mInfo.VipLevel].max_midas_times)
		{
			if (DiamondLabel != null)
			{
				DiamondLabel.text = midasConfig.midas_cost_cash[vipConfig.level_conf[mInfo.VipLevel].max_midas_times - 1].ToString();
			}
			if (GoldLabel1 != null)
			{
				GoldLabel1.text = (midasConfig.midas_get_money[vipConfig.level_conf[mInfo.VipLevel].max_midas_times - 1] + num).ToString();
			}
			if (GetMoneyLabel != null)
			{
				string vipStr = string.Format(UEGlobal.GetString("MIDAS_VIP"), mInfo.VipLevel + 1);
				if (mInfo.VipLevel == 20)
				{
					GetMoneyLabel.text = UEGlobal.GetString("MIDAS_VIP_MAX");
				}
				else
				{
					GetMoneyLabel.text = UIUtility.FormatVipText(vipStr);
				}
			}
		}
		else
		{
			if (DiamondLabel != null)
			{
				DiamondLabel.text = midasConfig.midas_cost_cash[mTimesUsed].ToString();
			}
			if (GoldLabel1 != null)
			{
				GoldLabel1.text = (midasConfig.midas_get_money[mTimesUsed] + num).ToString();
			}
			if (GetMoneyLabel != null)
			{
				GetMoneyLabel.text = string.Format(UEGlobal.GetString("MIDAS_NORMAL"), vipConfig.level_conf[mInfo.VipLevel].max_midas_times - mTimesUsed);
			}
		}
		if (GetMoneyBtn.IsEnable() && touchCount == 0)
		{
			TouchTipObj.SetActive(true);
		}
		else
		{
			TouchTipObj.SetActive(false);
		}
	}

	public void SetTimes(short times)
	{
		mTimesUsed = times;
		UpdateUI();
	}

	public void SetGetMoney(int useCash, int useBindCash, long getMoney, short times)
	{
		mTimesUsed = times;
		UpdateUI();
		MIDAS_CONFIG midasConfig = UEDataUtil.GetMidasConfig();
		if (midasConfig == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		long num = (long)((float)UEGlobal.GetHostPlayer().Level * midasConfig.goldfactor);
		MidasData midasData = default(MidasData);
		if (useBindCash > 0 && useCash > 0)
		{
			midasData.diamondNum = useBindCash + useCash;
			midasData.goldNum = midasConfig.midas_get_money[times - 1];
			midasData.critNum = (int)(getMoney / (midasConfig.midas_get_money[times - 1] + num));
			midasData.bind = true;
			midasData.getMoney = getMoney;
			midasData.critFactor = num;
		}
		else if (useCash > 0)
		{
			midasData.diamondNum = useCash;
			midasData.goldNum = midasConfig.midas_get_money[times - 1];
			midasData.critNum = (int)(getMoney / (midasConfig.midas_get_money[times - 1] + num));
			midasData.bind = false;
			midasData.getMoney = getMoney;
			midasData.critFactor = num;
		}
		else if (useBindCash > 0)
		{
			midasData.diamondNum = useBindCash;
			midasData.goldNum = midasConfig.midas_get_money[times - 1];
			midasData.critNum = (int)(getMoney / (midasConfig.midas_get_money[times - 1] + num));
			midasData.bind = true;
			midasData.getMoney = getMoney;
			midasData.critFactor = num;
		}
		if (midasData.critNum > 1)
		{
			mCrit = true;
		}
		else
		{
			mCrit = false;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		LogObj.SetActive(false);
		CellData.Add(midasData);
		if (ScrollView != null)
		{
			ScrollView.Init(CellData.Count, OnCreateScrollCell);
			ScrollView.UpdateView();
			ScrollView.ScrollToBottom();
		}
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i < 10; i++)
		{
			if (!mCritLabels[i].gameObject.activeSelf)
			{
				flag = false;
				break;
			}
			if (!mCritLabels1[i].gameObject.activeSelf)
			{
				flag2 = false;
				break;
			}
		}
		if (flag)
		{
			for (int j = 0; j < 10; j++)
			{
				mCritLabels[j].gameObject.SetActive(false);
				mCritLabels[j].transform.localPosition = Vector3.zero;
			}
		}
		if (flag2)
		{
			for (int k = 0; k < 10; k++)
			{
				mCritLabels1[k].gameObject.SetActive(false);
				mCritLabels1[k].transform.localPosition = Vector3.zero;
			}
		}
		for (int l = 0; l < 10; l++)
		{
			if (!mCritLabels[l].gameObject.activeSelf && midasData.critNum > 1)
			{
				mCritLabels[l].gameObject.SetActive(true);
				mCritLabels[l].text = string.Format(UEGlobal.GetString("MIDAS_CRIT"), midasData.critNum);
				UEUITools.PlayTween(mCritLabels[l].gameObject, 0);
				break;
			}
		}
		for (int m = 0; m < 10; m++)
		{
			if (!mCritLabels1[m].gameObject.activeSelf && midasData.critNum > 1)
			{
				mCritLabels1[m].gameObject.SetActive(true);
				mCritLabels1[m].text = string.Format(UEGlobal.GetString("MIDAS_CRIT"), midasData.critNum);
				UEUITools.PlayTween(mCritLabels1[m].gameObject, 0);
				break;
			}
		}
		StartCoroutine(SimulateGoldDrop(getMoney, midasData));
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgMidasCell component = item.GetComponent<DlgMidasCell>();
		if (component != null)
		{
			component.Init(index, CellData[index]);
		}
	}

	public IEnumerator SimulateGoldDrop(long money, MidasData data)
	{
		int SpriteNum = 0;
		if (data.critNum == 1)
		{
			SpriteNum = 5;
		}
		else if (data.critNum < 5)
		{
			UEUITools.PlayTween(base.gameObject, -2);
			UEUITools.PlayTween(base.gameObject, 2);
			SpriteNum = 10;
		}
		else if (data.critNum == 5)
		{
			if (TweenSprite1 != null && TweenSprite2 != null)
			{
				TweenSprite1.gameObject.SetActive(true);
				TweenSprite2.gameObject.SetActive(true);
			}
			UEUITools.PlayTween(base.gameObject, -2);
			UEUITools.PlayTween(base.gameObject, 3);
			SpriteNum = 15;
		}
		else if (data.critNum > 5)
		{
			if (TweenSprite1 != null && TweenSprite2 != null)
			{
				TweenSprite1.gameObject.SetActive(true);
				TweenSprite2.gameObject.SetActive(true);
			}
			UEUITools.PlayTween(base.gameObject, -2);
			UEUITools.PlayTween(base.gameObject, 4);
			SpriteNum = 20;
		}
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
		if (nActiveNum > 50)
		{
			FreeSprites(indexList);
		}
		int num = 0;
		while (num < SpriteNum)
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
						component.MoneyEachTime = (int)(money / SpriteNum);
						component.MoneyGet = (int)(money / SpriteNum);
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

	public void SetGoldNum(long num)
	{
		GoldNum += num;
		if (GoldLabel != null)
		{
			if (GoldNum > 999999)
			{
				GoldLabel.text = string.Format(UEGlobal.GetString("MATH_MILLION"), GoldNum / 10000);
			}
			else
			{
				GoldLabel.text = GoldNum.ToString();
			}
		}
	}

	public void DisplayVital()
	{
		if (!(StrengthLabel != null))
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			LEVEL_VITAL_MAX_CONFIG vitalMaxConfig = UEDataUtil.GetVitalMaxConfig();
			if (vitalMaxConfig != null)
			{
				int num = ((hostPlayer.Level - 1 >= 0 && hostPlayer.Level - 1 < vitalMaxConfig.max_vital.Length) ? vitalMaxConfig.max_vital[hostPlayer.Level - 1] : 0);
				StrengthLabel.text = string.Format("{0}/{1}", hostTreasure.CurVital, num);
			}
			else
			{
				StrengthLabel.text = "-/-";
			}
		}
	}

	public void OnHelpClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCashHelp>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSpritesLst = null;
		mSpritesActiveTimeLst = null;
		mCritLabels = null;
		mCritLabels1 = null;
	}
}
