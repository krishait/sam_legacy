using System.Collections.Generic;
using System.Text;
using UEEngine;
using UnityEngine;

public class DlgWing : DlgPanel
{
	public class LockedAttr
	{
		public GameObject root;

		public UILabel name;

		public UILabel value;
	}

	public class UpgradeAttr
	{
		public GameObject root;

		public UILabel name;

		public UILabel value;

		public UIProgressBar progressBar;
	}

	public List<GameObject> AttrRootLocked;

	public List<UILabel> AttrNameLocked;

	public List<UILabel> AttrValueLocked;

	public UILabel UnlockCondition1;

	public UILabel UnlockCondition2;

	public DlgButton UnlockBtn;

	public UILabel UnlockStageLabel;

	public List<GameObject> AttrRootUpgrade;

	public List<UILabel> AttrNameUpgrade;

	public List<UILabel> AttrBaseUpgrade;

	public List<UILabel> AttrValueUpgrade;

	public List<UIProgressBar> AttrProgressBarUpgrade;

	public List<GameObject> ProgressBarEffectNodeUpgrade;

	public DlgButton UpgradeBtn;

	public DlgCheckBox AutoUpgradeCheckBox;

	public List<DlgInventoryItem> IvtrItemLst;

	public List<DlgInventoryItem> IvtrItemLstTween;

	public List<DlgButton> BuyItemBtns;

	public List<UILabel> ItemNumLst;

	public List<GameObject> ItemChooseLst;

	public GameObject UpgradeEffectNode;

	public UILabel GoldLabelUpgrade;

	public GameObject MateriaRoot;

	public List<GameObject> ItemEffectNodeLst;

	public UILabel UpgradeStageLabel;

	public DlgSimpleGridView ItemGridView;

	public GameObject AutoBuyNode;

	public DlgCheckBox AutoBuyCheckBox;

	public DlgSimpleTreasure SimpleTreasure;

	public DlgCheckBox SubstituteItemCheckBox;

	public DlgButton BreakBtn;

	public UILabel BreakStone;

	public UILabel Gold;

	public DlgButton BuyBreakStone;

	public UILabel BreakGoldLabel;

	public GameObject BlessObj;

	public UISprite BreakItemIcon;

	public DlgButton BreakItemBtn;

	public UILabel Bless;

	public GameObject EffectNode;

	public UIProgressBar BlessBar;

	public GameObject EffectNodeBar;

	public List<GameObject> AttrRootOK;

	public List<UILabel> AttrNameOK;

	public List<UILabel> AttrValueOK;

	public UILabel OKStageLabel;

	public DlgScrollView ScrollView;

	public DlgWingViewPort WingViewPort;

	public DlgButton SwitchShapeBtn;

	public GameObject LockedRoot;

	public GameObject ReinforceRoot;

	public GameObject BreakRoot;

	public GameObject OkRoot;

	public GameObject ModelRoot;

	public UILabel SwitchLabel;

	public GameObject PropertyRoot;

	public GameObject SkinRoot;

	public GameObject RuneRoot;

	public GameObject BgRoot;

	public DlgButton HelpBtn;

	public DlgButton LimitTimeActiveBtn;

	public GameObject LimitTimeObj;

	public UILabel LimitActiveTitleLabel;

	public UILabel LimitActiveContentLabel;

	public List<WingCell> cellData = new List<WingCell>();

	public Vector3 EffectBreakPos = new Vector3(0f, 300f, -150f);

	public Vector3 EffectUpgradePos = new Vector3(0f, 300f, 0f);

	public string BREAKLOOPEFFECT = string.Empty;

	public float WINGAUTOUPGRADETIME = 0.2f;

	private UEHostWing mWing;

	public int mCurSelWingID;

	public int mNowPage;

	private List<UIDataWing> mWingXml;

	private int mCurSelectCell;

	private GameObject mUpragdeEffectNode;

	private const string UPGRADEEFFECT = "Effect&UI&Prefabs&UI_ZuoQiShengJi";

	private string JINGYANEFFECT = "Effect&UI&Prefabs&UI_JingYanHuoDe";

	private GameObject mBreakEffectNodeBegin;

	private GameObject mBreakEffectNodeEnd;

	private GameObject mBreakEffectNodeEndSecond;

	private float mFlyBegin;

	private bool mProgressInrc;

	private float mBlessDelta;

	private Vector3 mDeltaEffectPos = Vector3.zero;

	private bool mFireSecond;

	private GameObject mBreakLoopEffectNode;

	private string PROGRESSEFFECT_VALUE = "Effect&UI&Prefabs&UI_JinDuTiao_Kuang_Tou";

	private string RANDEFFECT = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private string PROGRESSEFFECT_NODE = "Effect&UI&Prefabs&UI_JinDuTiao_Kuang";

	private string BLESSEFFECT = "Effect&UI&Prefabs&UI_JingDuTiao";

	private bool mFireBreak;

	private float mFireBreakTime;

	private UECounter mCounter;

	private int mCurItemIndex;

	private float mLastAutoUpgrade;

	private int mScrollToIndex;

	private float mLastBless;

	private bool mWaitForUpgrade;

	private float mUpgradeTime;

	private bool mWaitForBuyItem;

	private float mBuyItemTime;

	private float mBuyItemTimeOut = 3f;

	private WING_UI_TYPE cachedDisPlayType = WING_UI_TYPE.All;

	public bool FireEffect { get; set; }

	public DlgWing()
	{
		FireEffect = false;
		mLastBless = 0f;
	}

	public override void OnInit()
	{
		base.OnInit();
		mWing = ((UEGlobal.GetHostUser() == null) ? null : UEGlobal.GetHostUser().HostWing);
		mWingXml = UIDataUtil.GetLstWing();
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(OnUnlockClick);
		}
		if (BuyBreakStone != null)
		{
			BuyBreakStone.SetOnClickCallback(FastBuyCallBack);
		}
		if (BreakBtn != null)
		{
			BreakBtn.SetOnClickCallback(OnBreakClick);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(OnUpgradeClick);
		}
		if (BreakItemBtn != null)
		{
			BreakItemBtn.SetOnClickCallback(BreakHover);
		}
		if (AutoUpgradeCheckBox != null)
		{
			AutoUpgradeCheckBox.SetOnCheckCallback(UpgradeChecked);
		}
		if (SubstituteItemCheckBox != null)
		{
			SubstituteItemCheckBox.SetOnCheckCallback(OnSubstituteItemChecked);
		}
		if (LimitTimeActiveBtn != null)
		{
			LimitTimeActiveBtn.SetOnClickCallback(LimitTimeActive);
		}
		if (SwitchShapeBtn != null)
		{
			SwitchShapeBtn.SetOnClickCallback(OnSwitchShapeClick);
		}
		if (ItemGridView != null)
		{
			ItemGridView.Init(null, OnItemCallBack);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(OnHelpBtnClicked);
		}
		if (AutoBuyCheckBox != null)
		{
			AutoBuyCheckBox.SetOnCheckCallback(OnAutoBuyChecked);
		}
		InitAutoBuyAndSubstituteItem();
		BuyItemBtns[0].SetOnClickCallback(FastBuyCallBackItem1);
		BuyItemBtns[1].SetOnClickCallback(FastBuyCallBackItem2);
		BuyItemBtns[2].SetOnClickCallback(FastBuyCallBackItem3);
		BuyItemBtns[3].SetOnClickCallback(FastBuyCallBackItem4);
		BuyItemBtns[4].SetOnClickCallback(FastBuyCallBackItem5);
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && EffectNode != null && JINGYANEFFECT != null)
		{
			mBreakEffectNodeBegin = UEMonoTools.NewGameObject();
			mBreakEffectNodeBegin.transform.parent = EffectNode.transform;
			mBreakEffectNodeBegin.transform.localPosition = Vector3.zero;
			mBreakEffectNodeBegin.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeBegin.layer = 16;
			mBreakEffectNodeEnd = UEMonoTools.NewGameObject();
			mBreakEffectNodeEnd.transform.parent = BlessBar.transform;
			mBreakEffectNodeEnd.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEnd.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEnd.layer = 16;
			mBreakEffectNodeEndSecond = UEMonoTools.NewGameObject();
			mBreakEffectNodeEndSecond.transform.parent = BlessBar.transform;
			mBreakEffectNodeEndSecond.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEndSecond.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEndSecond.layer = 16;
			uIMan.AddEffect(JINGYANEFFECT, mBreakEffectNodeBegin.transform);
			mBreakLoopEffectNode = UEMonoTools.NewGameObject();
			mBreakLoopEffectNode.transform.parent = UpgradeEffectNode.transform;
			mBreakLoopEffectNode.transform.localPosition = Vector3.zero;
			mBreakLoopEffectNode.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakLoopEffectNode.layer = 16;
			uIMan.AddEffect(BREAKLOOPEFFECT, mBreakLoopEffectNode.transform);
			mBreakEffectNodeBegin.SetActive(false);
			mBreakLoopEffectNode.SetActive(false);
		}
	}

	public void InitWingDisPlayType(WING_UI_TYPE type = WING_UI_TYPE.All)
	{
		InitDisplayData(type);
		if (cellData == null)
		{
			return;
		}
		int count = cellData.Count;
		int firstCanDo = GetFirstCanDo();
		if (ScrollView != null)
		{
			ScrollView.Init(count, OnCreateScrollCell, OnSelectCell);
			if (firstCanDo >= count && count > 0)
			{
				ScrollView.UpdateView();
			}
			else if (firstCanDo >= 0)
			{
				ScrollView.UpdateView(firstCanDo);
			}
			else
			{
				ScrollView.UpdateView();
			}
		}
		if (firstCanDo >= count && count > 0)
		{
			int num = firstCanDo - 1;
			if (cellData != null && num >= 0 && num < cellData.Count && cellData.Count > 0)
			{
				UIInit(cellData[num].wingID);
				ScrollView.ScrollToCell(num);
			}
		}
		else if (cellData != null && firstCanDo >= 0 && firstCanDo < cellData.Count && cellData.Count > 0)
		{
			UIInit(cellData[firstCanDo].wingID);
			ScrollView.ScrollToCell(firstCanDo);
		}
		else
		{
			UIInit(0);
			ScrollView.ScrollToCell(firstCanDo);
		}
	}

	private void InitDisplayData(WING_UI_TYPE type = WING_UI_TYPE.All)
	{
		List<WingCell> wingCellData = mWing.GetWingCellData();
		if (mWingXml == null || wingCellData == null)
		{
			return;
		}
		cachedDisPlayType = type;
		cellData.Clear();
		if (type == WING_UI_TYPE.All)
		{
			cellData = wingCellData;
			return;
		}
		int i = 0;
		for (int count = wingCellData.Count; i < count; i++)
		{
			int j = 0;
			for (int count2 = mWingXml.Count; j < count2; j++)
			{
				if (mWingXml[j] != null && wingCellData != null && wingCellData[i].wingID == mWingXml[j].tid)
				{
					wingCellData[i].uiData = mWingXml[j];
					if (mWingXml[j].disPlayType == (int)type)
					{
						cellData.Add(wingCellData[i]);
					}
				}
			}
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgWingCell component = item.GetComponent<DlgWingCell>();
		if (cellData == null || cellData.Count <= 0 || cellData.Count <= index || index < 0 || cellData[index] == null || !(component != null))
		{
			return;
		}
		for (int i = 0; i < mWingXml.Count; i++)
		{
			if (cellData[index].wingID == mWingXml[i].tid)
			{
				cellData[index].name = mWingXml[i].name;
				break;
			}
		}
		for (int j = 0; j < cellData.Count; j++)
		{
			uint activeTimeStamp = mWing.GetActiveTimeStamp((uint)cellData[j].wingID);
			if (cellData[j].wingID == UEGlobal.GetHostPlayer().WingID && (mWing.CanCurWingBeCalled(cellData[j].wingID) || activeTimeStamp != 0))
			{
				cellData[j].isActive = true;
			}
			else
			{
				cellData[j].isActive = false;
			}
			if (activeTimeStamp != 0)
			{
				cellData[j].isTimeActive = true;
			}
		}
		component.Init(index, cellData[index]);
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (cellData == null || cellData.Count <= 0 || cellData.Count <= index || index < 0 || cellData[index] == null)
		{
			return;
		}
		int num = mCurSelWingID;
		FireEffect = false;
		mCurSelWingID = cellData[index].wingID;
		if (AutoUpgradeCheckBox != null && AutoUpgradeCheckBox.IsChecked())
		{
			AutoUpgradeCheckBox.SetChecked(false, false);
		}
		RefreshAutoBuyAndSubstituteItemState();
		RefreshData(cellData[index]);
		if (num != mCurSelWingID)
		{
			UpdateViewPort();
		}
		UITweenPlay(mCurSelWingID, num);
		if (SwitchShapeBtn.gameObject.activeSelf && cellData[index].wingID != UEGlobal.GetHostPlayer().WingID)
		{
			SwitchShapeBtn.SetEnable(true);
			SwitchLabel.text = UEGlobal.GetString("WING_SWITCH_NOTACTIVE");
		}
		else if (SwitchShapeBtn.gameObject.activeSelf && cellData[index].wingID == UEGlobal.GetHostPlayer().WingID)
		{
			SwitchShapeBtn.SetEnable(false);
			SwitchLabel.text = UEGlobal.GetString("WING_SWITCH_ACTIVE");
			for (int i = 0; i < cellData.Count; i++)
			{
				uint activeTimeStamp = mWing.GetActiveTimeStamp((uint)cellData[i].wingID);
				if (cellData[i].wingID == UEGlobal.GetHostPlayer().WingID && (mWing.CanCurWingBeCalled(cellData[i].wingID) || activeTimeStamp != 0))
				{
					cellData[i].isActive = true;
					cellData[i].isTimeActive = true;
				}
				else
				{
					cellData[i].isActive = false;
				}
				if (activeTimeStamp != 0)
				{
					cellData[i].isTimeActive = true;
				}
			}
		}
		mCurSelectCell = index;
		ResetAutoSign();
		SetLimitActiveShow(mCurSelWingID);
		UpdateTimeStamp((uint)mCurSelWingID);
	}

	public void UIInit(int id)
	{
		if (mWing.mInfo == null)
		{
			return;
		}
		if (mWing.mInfo.lstUnlock.Count > 0 && mWing.GetUnlockInfo(id) != null)
		{
			UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(id);
			if (unlockInfo.state == WING_STATE.WING_STATE_BREAK)
			{
				BreakSet(unlockInfo);
			}
			else if (unlockInfo.state == WING_STATE.WING_STATE_UPGRADE)
			{
				UpgradeSet(unlockInfo);
			}
			else if (unlockInfo.state == WING_STATE.WING_STATE_OK)
			{
				OKSet(unlockInfo);
			}
			SetLimitActiveShow(unlockInfo.id);
			UpdateTimeLimitBtn((uint)unlockInfo.id);
		}
		else
		{
			LockedSet(id);
			SetLimitActiveShow(id);
			UpdateTimeLimitBtn((uint)id);
		}
	}

	public void LockedSet(int id)
	{
		LockedRoot.SetActive(true);
		ReinforceRoot.SetActive(false);
		BreakRoot.SetActive(false);
		OkRoot.SetActive(false);
		if (SwitchShapeBtn != null)
		{
			SwitchShapeBtn.gameObject.SetActive(false);
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)id);
		if (wingConfig == null)
		{
			return;
		}
		WING_UPGRADE_CONFIG wingUpgradeConfig = UEDataUtil.GetWingUpgradeConfig(wingConfig.upgrade_tid);
		if (wingUpgradeConfig == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < wingUpgradeConfig.attr_item.Length; i++)
		{
			if (wingUpgradeConfig.attr_item[i].is_open_attr > 0 && num < AttrRootLocked.Count)
			{
				AttrRootLocked[num].SetActive(true);
				AttrNameLocked[num].text = UEGlobal.GetString(string.Format("WING_ATTR{0}", i + 1));
				if (i < 8)
				{
					AttrValueLocked[num].text = (wingUpgradeConfig.attr_item[i].attr_base + wingUpgradeConfig.attr_item[i].attr_max_num).ToString();
				}
				else
				{
					float num2 = (float)(wingUpgradeConfig.attr_item[i].attr_base + wingUpgradeConfig.attr_item[i].attr_max_num) / 20f;
					AttrValueLocked[num].text = string.Format("{0}%", num2.ToString("0.##"));
				}
				num++;
			}
		}
		if (num < AttrRootLocked.Count)
		{
			for (int j = num; j < AttrRootLocked.Count; j++)
			{
				AttrRootLocked[j].SetActive(false);
			}
		}
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (wingConfig.unlock_front_id != 0 && !mWing.IsFrontOK(wingConfig.unlock_front_id))
		{
			UnlockCondition1.gameObject.SetActive(true);
			UnlockBtn.gameObject.SetActive(false);
			UnlockCondition1.text = UEGlobal.GetString("WING_UNLOCK_FRONT_OK");
			if (hostPlayer != null && hostPlayer.Level < wingConfig.unlock_level)
			{
				UnlockCondition2.gameObject.SetActive(true);
				UnlockBtn.gameObject.SetActive(false);
				UnlockCondition2.text = string.Format(UEGlobal.GetString("WING_UNLOCK_LEVEL"), wingConfig.unlock_level);
			}
			else if (wingConfig.unlock_task_id != 0 && hostTaskMan != null && hostTaskMan.GetTaskCompleteCount(wingConfig.unlock_task_id) < wingConfig.unlock_task_cnt)
			{
				UnlockCondition2.gameObject.SetActive(true);
				UnlockBtn.gameObject.SetActive(false);
				UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(wingConfig.unlock_task_id);
				if (taskTempByID != null)
				{
					UnlockCondition2.text = string.Format(UEGlobal.GetString("WING_UNLOCK_TASK"), UEGlobal.GetTaskMan().GetTaskNameStringByID(taskTempByID.taskName, wingConfig.unlock_task_id));
				}
			}
			else
			{
				UnlockCondition2.gameObject.SetActive(false);
			}
		}
		else
		{
			UnlockCondition2.gameObject.SetActive(false);
			if (hostPlayer != null && hostPlayer.Level < wingConfig.unlock_level)
			{
				UnlockCondition1.gameObject.SetActive(true);
				UnlockBtn.gameObject.SetActive(false);
				UnlockCondition1.text = string.Format(UEGlobal.GetString("WING_UNLOCK_LEVEL"), wingConfig.unlock_level);
			}
			else if (wingConfig.unlock_task_id != 0 && hostTaskMan != null && hostTaskMan.GetTaskCompleteCount(wingConfig.unlock_task_id) < wingConfig.unlock_task_cnt)
			{
				UnlockCondition1.gameObject.SetActive(true);
				UnlockBtn.gameObject.SetActive(false);
				UETaskDef.UETask taskTempByID2 = UEGlobal.GetTaskMan().GetTaskTempByID(wingConfig.unlock_task_id);
				if (taskTempByID2 != null)
				{
					UnlockCondition1.text = string.Format(UEGlobal.GetString("WING_UNLOCK_TASK"), UEGlobal.GetTaskMan().GetTaskNameStringByID(taskTempByID2.taskName, wingConfig.unlock_task_id));
				}
			}
			else
			{
				UnlockCondition1.gameObject.SetActive(false);
				UnlockBtn.gameObject.SetActive(true);
			}
		}
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		for (int k = 0; k < lstWing.Count; k++)
		{
			if (lstWing[k].tid == id)
			{
				UnlockStageLabel.text = UEHostWing.GetWingStageString(lstWing[k].level);
				UnlockStageLabel.gameObject.SetActive(true);
				break;
			}
		}
		mNowPage = 1;
		mCurSelWingID = id;
	}

	public void UpgradeSet(UEHostWing.WingInfo.UnLock info)
	{
		LockedRoot.SetActive(false);
		ReinforceRoot.SetActive(true);
		BreakRoot.SetActive(false);
		OkRoot.SetActive(false);
		if (SwitchShapeBtn != null)
		{
			SwitchShapeBtn.gameObject.SetActive(false);
		}
		WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(info.id);
		if (upgradeConfigByID == null)
		{
			return;
		}
		if (GoldLabelUpgrade != null)
		{
			GoldLabelUpgrade.text = upgradeConfigByID.up_need_money.ToString();
		}
		int num = 0;
		for (int i = 0; i < upgradeConfigByID.attr_item.Length; i++)
		{
			if (upgradeConfigByID.attr_item[i].is_open_attr > 0 && num < AttrRootUpgrade.Count)
			{
				AttrRootUpgrade[num].gameObject.SetActive(true);
				AttrNameUpgrade[num].text = UEGlobal.GetString(string.Format("WING_ATTR{0}", i + 1));
				if (i < 8)
				{
					AttrBaseUpgrade[num].text = upgradeConfigByID.attr_item[i].attr_base.ToString();
					AttrValueUpgrade[num].text = string.Format("+{0}", info.attrValue[i]);
				}
				else
				{
					float num2 = (float)upgradeConfigByID.attr_item[i].attr_base / 20f;
					float num3 = (float)info.attrValue[i] / 20f;
					AttrBaseUpgrade[num].text = string.Format("{0}%", num2.ToString("0.##"));
					AttrValueUpgrade[num].text = string.Format("+{0}%", num3.ToString("0.##"));
				}
				AttrProgressBarUpgrade[num].value = (float)info.attrValue[i] / (float)upgradeConfigByID.attr_item[i].attr_max_num;
				num++;
			}
		}
		if (num < AttrRootUpgrade.Count)
		{
			for (int j = num; j < AttrRootUpgrade.Count; j++)
			{
				if (AttrRootUpgrade[j] != null)
				{
					AttrRootUpgrade[j].gameObject.SetActive(false);
				}
			}
		}
		if (mWing.IsAttrFull(mCurSelWingID))
		{
			if (UpgradeBtn != null)
			{
				UpgradeBtn.SetEnable(false);
			}
		}
		else if (UpgradeBtn != null)
		{
			UpgradeBtn.SetEnable(true);
		}
		mNowPage = 2;
		mCurSelWingID = info.id;
		UpdateUpgradeItemInfo();
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		for (int k = 0; k < lstWing.Count; k++)
		{
			if (lstWing[k].tid == info.id)
			{
				UpgradeStageLabel.text = UEHostWing.GetWingStageString(lstWing[k].level);
				UpgradeStageLabel.gameObject.SetActive(true);
				break;
			}
		}
		for (int l = 0; l < cellData.Count; l++)
		{
			uint activeTimeStamp = mWing.GetActiveTimeStamp((uint)cellData[l].wingID);
			if (cellData[l].wingID == UEGlobal.GetHostPlayer().WingID && (mWing.CanCurWingBeCalled(cellData[l].wingID) || activeTimeStamp != 0))
			{
				cellData[l].isActive = true;
			}
			else
			{
				cellData[l].isActive = false;
			}
			if (activeTimeStamp != 0)
			{
				cellData[l].isTimeActive = true;
			}
		}
		SetLimitActiveShow(mCurSelWingID);
	}

	public void OKSet(UEHostWing.WingInfo.UnLock info, bool bFirstWing = false)
	{
		LockedRoot.SetActive(false);
		ReinforceRoot.SetActive(false);
		BreakRoot.SetActive(false);
		OkRoot.SetActive(true);
		if (SwitchShapeBtn != null)
		{
			SwitchShapeBtn.gameObject.SetActive(true);
		}
		WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(info.id);
		if (upgradeConfigByID == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < upgradeConfigByID.attr_item.Length; i++)
		{
			if (upgradeConfigByID.attr_item[i].is_open_attr > 0 && num < AttrRootUpgrade.Count)
			{
				AttrRootOK[num].gameObject.SetActive(true);
				AttrNameOK[num].text = UEGlobal.GetString(string.Format("WING_ATTR{0}", i + 1));
				if (i < 8)
				{
					AttrValueOK[num].text = string.Format("{0}", upgradeConfigByID.attr_item[i].attr_max_num + upgradeConfigByID.attr_item[i].attr_base);
				}
				else
				{
					float num2 = (float)(upgradeConfigByID.attr_item[i].attr_max_num + upgradeConfigByID.attr_item[i].attr_base) / 20f;
					AttrValueOK[num].text = string.Format("{0}%", num2.ToString("0.##"));
				}
				num++;
			}
		}
		if (num < AttrRootUpgrade.Count)
		{
			for (int j = num; j < AttrRootUpgrade.Count; j++)
			{
				if (AttrRootOK[j] != null)
				{
					AttrRootOK[j].gameObject.SetActive(false);
				}
			}
		}
		if (UEGlobal.GetHostPlayer().WingID != 0 && SwitchShapeBtn != null && (info.id == UEGlobal.GetHostPlayer().WingID || bFirstWing))
		{
			SwitchShapeBtn.SetEnable(false);
			SwitchLabel.text = UEGlobal.GetString("WING_SWITCH_ACTIVE");
			for (int k = 0; k < cellData.Count; k++)
			{
				if (cellData[k].wingID == UEGlobal.GetHostPlayer().WingID)
				{
					cellData[k].isActive = true;
				}
				else
				{
					cellData[k].isActive = false;
				}
			}
		}
		for (int l = 0; l < cellData.Count; l++)
		{
			uint activeTimeStamp = mWing.GetActiveTimeStamp((uint)cellData[l].wingID);
			if (cellData[l].wingID == UEGlobal.GetHostPlayer().WingID && (mWing.CanCurWingBeCalled(cellData[l].wingID) || activeTimeStamp != 0))
			{
				cellData[l].isActive = true;
			}
			else
			{
				cellData[l].isActive = false;
			}
			if (activeTimeStamp != 0)
			{
				cellData[l].isTimeActive = true;
			}
		}
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		for (int m = 0; m < lstWing.Count; m++)
		{
			if (lstWing[m].tid == info.id)
			{
				if (OKStageLabel != null)
				{
					OKStageLabel.text = UEHostWing.GetWingStageString(lstWing[m].level);
					OKStageLabel.gameObject.SetActive(true);
				}
				break;
			}
		}
		SetLimitActiveShow(mCurSelWingID);
		mNowPage = 4;
	}

	public void BreakSet(UEHostWing.WingInfo.UnLock info)
	{
		LockedRoot.SetActive(false);
		ReinforceRoot.SetActive(false);
		BreakRoot.SetActive(true);
		OkRoot.SetActive(false);
		if (SwitchShapeBtn != null)
		{
			SwitchShapeBtn.gameObject.SetActive(false);
		}
		if (BreakItemIcon != null)
		{
			BreakItemIcon.gameObject.SetActive(true);
		}
		WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(info.id);
		if (upgradeConfigByID != null)
		{
			if (Bless != null)
			{
				Bless.text = string.Format(UEGlobal.GetString("WING_BLESS"), info.bless);
			}
			if (BlessBar != null && !FireEffect)
			{
				BlessBar.value = (float)info.bless / 100f;
			}
			mLastBless = (float)info.bless / 100f;
			if (SwitchShapeBtn != null)
			{
				SwitchShapeBtn.gameObject.SetActive(false);
			}
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(upgradeConfigByID.active_need_item_id) : 0);
			int active_need_item_num = upgradeConfigByID.active_need_item_num;
			DATA_TYPE dt;
			MINION_MATERIAL_ESSENCE mINION_MATERIAL_ESSENCE = UEGlobal.GetDataMan().GetData(upgradeConfigByID.active_need_item_id, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
			if (mINION_MATERIAL_ESSENCE != null)
			{
				UEUITools.SetSpriteName(BreakItemIcon, UIUtility.GetIconName(mINION_MATERIAL_ESSENCE.item_prop.icon_path));
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}/{1}", num, active_need_item_num);
			if (BreakStone != null)
			{
				BreakStone.text = stringBuilder.ToString();
			}
			if (num < active_need_item_num && UEGlobal.GetItemPrice((int)upgradeConfigByID.active_need_item_id) > 0)
			{
				BuyBreakStone.gameObject.SetActive(true);
			}
			else
			{
				BuyBreakStone.gameObject.SetActive(false);
			}
			uint active_need_money = upgradeConfigByID.active_need_money;
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendFormat("{0}", active_need_money);
			if (BreakGoldLabel != null)
			{
				BreakGoldLabel.text = stringBuilder2.ToString();
			}
			if (LimitTimeObj != null)
			{
				LimitTimeObj.SetActive(false);
			}
			if (LimitTimeActiveBtn != null)
			{
				LimitTimeActiveBtn.gameObject.SetActive(false);
			}
			mNowPage = 3;
			mCurSelWingID = info.id;
		}
	}

	public void OnUnlockClick()
	{
		UEC2SCmd.CmdWingUnlock((uint)mCurSelWingID);
	}

	public void OnUpgradeClick()
	{
		if ((AutoUpgradeCheckBox != null && AutoUpgradeCheckBox.IsChecked()) || mWaitForBuyItem)
		{
			return;
		}
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(18);
			if (coolTime != null && coolTime.CurTime <= 0)
			{
				UpgradeChecked(true);
			}
		}
	}

	public void OnBreakClick()
	{
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(19);
			if (coolTime != null && coolTime.CurTime <= 0)
			{
				UEC2SCmd.CmdWingBreak((uint)mCurSelWingID);
			}
		}
	}

	public void UpdateSwitchBtn(int id)
	{
		if (id != mCurSelWingID)
		{
			return;
		}
		SwitchShapeBtn.SetEnable(false);
		for (int i = 0; i < cellData.Count; i++)
		{
			if (cellData[i].wingID == UEGlobal.GetHostPlayer().WingID)
			{
				cellData[i].isActive = true;
			}
			else
			{
				cellData[i].isActive = false;
			}
		}
		UpdateLeftScroll();
	}

	public void UpdateLeftScroll()
	{
		if (ScrollView != null && cellData != null)
		{
			int curSelectIndex = GetCurSelectIndex();
			ScrollView.Init(cellData.Count, OnCreateScrollCell, OnSelectCell);
			ScrollView.UpdateView(curSelectIndex);
			ScrollView.ScrollToCell(curSelectIndex);
		}
	}

	public int GetCurSelectIndex()
	{
		InitDisplayData(cachedDisPlayType);
		if (cellData != null)
		{
			for (int i = 0; i < cellData.Count; i++)
			{
				if (mCurSelWingID == cellData[i].wingID)
				{
					return i;
				}
			}
		}
		return 0;
	}

	public void UpdateTimeLimitBtn(uint id)
	{
		uint activeTimeStamp = mWing.GetActiveTimeStamp(id);
		if (id == mCurSelWingID && activeTimeStamp != 0)
		{
			LimitTimeActiveBtn.SetEnable(false);
			LimitActiveTitleLabel.gameObject.SetActive(false);
			LimitActiveContentLabel.gameObject.SetActive(true);
			UpdateTimeStamp(id);
			for (int i = 0; i < cellData.Count; i++)
			{
				if (cellData[i].wingID == id)
				{
					cellData[i].isTimeActive = true;
					break;
				}
			}
			UpdateLeftScroll();
		}
		else
		{
			if (id != mCurSelWingID || activeTimeStamp != 0)
			{
				return;
			}
			LimitTimeActiveBtn.gameObject.SetActive(false);
			LimitTimeObj.SetActive(false);
			UpdateTimeStamp(id);
			for (int j = 0; j < cellData.Count; j++)
			{
				if (cellData[j].wingID == id)
				{
					cellData[j].isTimeActive = false;
					break;
				}
			}
			UpdateLeftScroll();
		}
	}

	public void FastBuyCallBack()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(mCurSelWingID);
			WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
			if (upgradeConfigByID != null && mNowPage == 3)
			{
				dlgGeneralItemBuy.InitData(upgradeConfigByID.active_need_item_id);
			}
		}
	}

	private void RefreshData(WingCell cell)
	{
		if (cell.state == WING_STATE.WING_STATE_LOCKED)
		{
			LockedSet(cell.wingID);
		}
		else
		{
			UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(cell.wingID);
			if (unlockInfo == null)
			{
				return;
			}
			if (unlockInfo.state == WING_STATE.WING_STATE_BREAK)
			{
				BreakSet(unlockInfo);
			}
			else if (unlockInfo.state == WING_STATE.WING_STATE_UPGRADE)
			{
				UpgradeSet(unlockInfo);
			}
			else if (unlockInfo.state == WING_STATE.WING_STATE_OK)
			{
				OKSet(unlockInfo);
			}
		}
		UEMonoTools.DestroyAllChildren(EffectNode, false);
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan == null || !(EffectNode != null) || JINGYANEFFECT == null)
		{
			return;
		}
		mBreakEffectNodeBegin = UEMonoTools.NewGameObject();
		mBreakEffectNodeBegin.transform.parent = EffectNode.transform;
		mBreakEffectNodeBegin.transform.localPosition = Vector3.zero;
		mBreakEffectNodeBegin.transform.localScale = new Vector3(1f, 1f, 1f);
		mBreakEffectNodeBegin.layer = 16;
		uIMan.AddEffect(JINGYANEFFECT, mBreakEffectNodeBegin.transform);
		mBreakEffectNodeBegin.SetActive(false);
		if (mBreakLoopEffectNode != null)
		{
			if (mNowPage == 3)
			{
				mBreakLoopEffectNode.SetActive(true);
			}
			else
			{
				mBreakLoopEffectNode.SetActive(false);
			}
		}
	}

	public void UpdateViewPort()
	{
		if (!(WingViewPort != null))
		{
			return;
		}
		for (int i = 0; i < mWingXml.Count; i++)
		{
			if (mWingXml[i].tid == mCurSelWingID)
			{
				WingViewPort.SetWingID(mCurSelWingID, mWingXml[i].scale, mWingXml[i].yOffset);
				break;
			}
		}
	}

	public void FireBreakEffect()
	{
		UEUITools.PlayTween(this, 3);
	}

	public void EffectFly(int bless)
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			uIMan.AddEffect(BLESSEFFECT, EffectNodeBar.transform);
			EffectNodeBar.SetActive(false);
			FireEffect = true;
			mBreakEffectNodeBegin.SetActive(true);
			mBreakEffectNodeEnd.transform.localPosition = new Vector3((mLastBless - 0.5f) * (float)BlessBar.foregroundWidget.width + BlessBar.transform.localPosition.x, BlessBar.transform.localPosition.y, 0f);
			Vector3 position = mBreakEffectNodeBegin.transform.position;
			Vector3 position2 = mBreakEffectNodeEnd.transform.position;
			Vector3 vector = position2 - position;
			UEUITools.MoveOnRandomBezier(v3: new Vector3(0.5f * vector.x + position.x, position.y, 0f), v4: new Vector3(position2.x, position.y + 0.5f * vector.y, 0f), obj: mBreakEffectNodeBegin, fromPos: position, toPos: position2, flyTime: 0.25f);
			mFlyBegin = Time.realtimeSinceStartup;
			mBreakEffectNodeEndSecond.transform.localPosition = new Vector3(((float)bless / 100f - 0.5f) * (float)BlessBar.foregroundWidget.width + BlessBar.transform.localPosition.x, BlessBar.transform.localPosition.y, 0f);
			mBlessDelta = ((float)bless / 100f - mLastBless) / 0.2f;
		}
	}

	public void UITweenPlay(int nowID, int preID = 0)
	{
		UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(nowID);
		UEHostWing.WingInfo.UnLock unlockInfo2 = mWing.GetUnlockInfo(preID);
		if (unlockInfo != null && unlockInfo.state == WING_STATE.WING_STATE_BREAK)
		{
			BreakRoot.SetActive(true);
			UEUITools.ResetTween(this, 9, true);
			UEUITools.PlayTween(this, 9);
			if (mBreakLoopEffectNode != null)
			{
				mBreakLoopEffectNode.SetActive(true);
			}
		}
		else if (unlockInfo2 != null && unlockInfo2.state == WING_STATE.WING_STATE_BREAK && (unlockInfo == null || (unlockInfo != null && unlockInfo.state != WING_STATE.WING_STATE_BREAK)))
		{
			UEUITools.PlayTween(this, 9, false);
			if (mBreakLoopEffectNode != null)
			{
				mBreakLoopEffectNode.SetActive(false);
			}
		}
	}

	public void LimitTimeActive()
	{
		LimitTimeActiveBtn.SetEnable(false);
		if (mWing.BeAcitveTimeLimit(mCurSelWingID))
		{
			UEC2SCmd.CmdWingTimeLimitActive((uint)mCurSelWingID);
		}
		else
		{
			OnSwitchShapeClick();
		}
	}

	public void OnSwitchShapeClick()
	{
		SwitchShapeBtn.SetEnable(false);
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.HostWing.RequestWing(1, mCurSelWingID);
		}
	}

	public void SetLimitActiveShow(int wingID)
	{
		if (LockedRoot.activeSelf && UnlockBtn.gameObject.activeSelf)
		{
			LimitTimeActiveBtn.gameObject.SetActive(false);
			LimitTimeObj.SetActive(false);
			return;
		}
		LimitTimeActiveBtn.gameObject.SetActive(false);
		LimitTimeObj.SetActive(false);
		LimitActiveContentLabel.gameObject.SetActive(false);
		uint time_limit_active_task_tid = UEDataUtil.GetWingConfig((uint)wingID).time_limit_active[0].time_limit_active_task_tid;
		uint time_limit_active_task_cnt = UEDataUtil.GetWingConfig((uint)wingID).time_limit_active[0].time_limit_active_task_cnt;
		uint time_limit = UEDataUtil.GetWingConfig((uint)wingID).time_limit;
		uint time_limit_active_task_tid2 = UEDataUtil.GetWingConfig((uint)wingID).time_limit_active[1].time_limit_active_task_tid;
		uint time_limit_active_task_cnt2 = UEDataUtil.GetWingConfig((uint)wingID).time_limit_active[1].time_limit_active_task_cnt;
		uint time_limit2 = UEDataUtil.GetWingConfig((uint)wingID).time_limit;
		bool flag = false;
		if (time_limit_active_task_tid != 0)
		{
			UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID(time_limit_active_task_tid);
			if (taskTempByID == null)
			{
				return;
			}
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (hostTaskMan == null)
			{
				return;
			}
			if (hostTaskMan.GetTaskCompleteCount(time_limit_active_task_tid) >= time_limit_active_task_cnt)
			{
				flag = true;
			}
		}
		bool flag2 = false;
		if (time_limit_active_task_tid2 != 0)
		{
			UETaskDef.UETask taskTempByID2 = UEGlobal.GetTaskMan().GetTaskTempByID(time_limit_active_task_tid2);
			if (taskTempByID2 == null)
			{
				return;
			}
			UEHostTask hostTaskMan2 = UEGlobal.GetHostTaskMan();
			if (hostTaskMan2 == null)
			{
				return;
			}
			if (hostTaskMan2.GetTaskCompleteCount(time_limit_active_task_tid2) >= time_limit_active_task_cnt2)
			{
				flag2 = true;
			}
		}
		else
		{
			flag2 = true;
		}
		bool flag3 = flag && flag2;
		uint activeTimeStamp = mWing.GetActiveTimeStamp((uint)wingID);
		int num = -1;
		for (int i = 0; i < cellData.Count; i++)
		{
			if (cellData[i].isActive)
			{
				num = i;
				break;
			}
		}
		if (mWing.CanCurWingBeCalled(wingID))
		{
			return;
		}
		if (flag3 && (mNowPage == 1 || mNowPage == 2) && wingID == mCurSelWingID && activeTimeStamp == 0 && !mWing.CanCurWingBeCalled(wingID) && !mWing.BeInTimeLimitActiveList(wingID))
		{
			LimitTimeActiveBtn.gameObject.SetActive(true);
			LimitTimeActiveBtn.SetEnable(true);
			LimitTimeObj.gameObject.SetActive(true);
			LimitActiveTitleLabel.gameObject.SetActive(true);
			LimitActiveTitleLabel.text = string.Format(UEGlobal.GetString("WING_TIMELIMITTITLE"), time_limit);
		}
		else if (flag3 && (mNowPage == 1 || mNowPage == 2) && wingID == mCurSelWingID && activeTimeStamp != 0 && !mWing.CanCurWingBeCalled(wingID) && mWing.BeInTimeLimitActiveList(wingID))
		{
			LimitTimeActiveBtn.gameObject.SetActive(true);
			if (num >= 0 && cellData[num].wingID == wingID)
			{
				LimitTimeActiveBtn.SetEnable(false);
			}
			else
			{
				LimitTimeActiveBtn.SetEnable(true);
			}
			LimitTimeObj.gameObject.SetActive(true);
			LimitActiveTitleLabel.gameObject.SetActive(false);
			LimitActiveContentLabel.gameObject.SetActive(true);
			UpdateTimeStamp((uint)wingID);
		}
		else if (mNowPage == 3)
		{
			LimitTimeObj.gameObject.SetActive(false);
		}
	}

	public void UpdateTimeStamp(uint id)
	{
		uint activeTimeStamp = mWing.GetActiveTimeStamp(id);
		int num = (int)activeTimeStamp - UEGlobal.GetGame().GetCurServStampTime();
		if (num > 0)
		{
			mCounter = new UECounter();
			mCounter.period = (uint)(num * 1000);
			mCounter.Reset();
		}
	}

	public void Select(uint id)
	{
		if (id == 0 || cellData == null)
		{
			return;
		}
		for (int i = 0; i < cellData.Count; i++)
		{
			if (cellData[i].wingID == id)
			{
				ScrollView.SelectCell(i);
			}
		}
	}

	public void UpgradeHover()
	{
		UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(mCurSelWingID);
		if (unlockInfo == null)
		{
		}
	}

	public void BreakHover()
	{
		UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(mCurSelWingID);
		if (unlockInfo != null)
		{
			uint active_need_item_id = mWing.GetUpgradeConfigByID(unlockInfo.id).active_need_item_id;
			UIUtility.ShowIvtrItemHover(active_need_item_id);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (FireEffect)
		{
			if (Time.realtimeSinceStartup - mFlyBegin > 0.25f && Time.realtimeSinceStartup - mFlyBegin <= 0.45f)
			{
				mProgressInrc = true;
				mFireSecond = true;
			}
			else if (Time.realtimeSinceStartup - mFlyBegin > 0.45f)
			{
				mProgressInrc = false;
				mFireSecond = false;
				if (mBreakEffectNodeBegin != null)
				{
					mBreakEffectNodeBegin.SetActive(false);
					mBreakEffectNodeBegin.transform.position = EffectNode.transform.position;
					BlessBar.value = mLastBless;
				}
			}
			else
			{
				mProgressInrc = false;
			}
			if (mProgressInrc)
			{
				BlessBar.value += mBlessDelta * Time.deltaTime;
				if (mFireSecond)
				{
					iTween.MoveTo(mBreakEffectNodeBegin, mBreakEffectNodeEndSecond.transform.position, 0.2f);
					if (EffectNodeBar != null)
					{
						EffectNodeBar.SetActive(true);
					}
				}
			}
		}
		if (mFireBreak && Time.realtimeSinceStartup - mFireBreakTime > 2f)
		{
			UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(mCurSelWingID);
			if (unlockInfo != null && !mWing.IsAttrFull(mCurSelWingID))
			{
				UpgradeSet(unlockInfo);
			}
			UpdateViewPort();
			UpdateLeftScroll();
			RefreshGold();
			mFireBreak = false;
			mFireBreakTime = 0f;
		}
		if (UpgradeBtn.IsShow())
		{
			UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
			if (coolTimeMan != null)
			{
				bool flag = false;
				UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(18);
				if (coolTime != null && coolTime.CurTime == 0)
				{
					flag = true;
				}
				if (UpgradeBtn.IsEnable() != flag)
				{
					UpgradeBtn.SetEnable(flag);
				}
			}
		}
		if (BreakBtn.IsShow())
		{
			UEHostCoolTime coolTimeMan2 = UEGlobal.GetCoolTimeMan();
			if (coolTimeMan2 != null)
			{
				bool flag2 = false;
				UEHostCoolTime.CoolTime coolTime2 = coolTimeMan2.GetCoolTime(19);
				if (coolTime2 != null && coolTime2.CurTime == 0)
				{
					flag2 = true;
				}
				if (BreakBtn.IsEnable() != flag2)
				{
					BreakBtn.SetEnable(flag2);
				}
			}
		}
		if (mCounter != null && !mCounter.IsFull())
		{
			mCounter.IncCounter(UEGlobal.GetTickTime());
			int second = (int)((mCounter.period - mCounter.counter) / 1000);
			LimitActiveContentLabel.text = string.Format(UEGlobal.GetString("WING_TIMELIMITCONTENT"), UIUtility.TimeToString(second));
		}
		else if (mCounter != null && mCounter.IsFull())
		{
			LimitTimeActiveBtn.gameObject.SetActive(false);
			LimitTimeObj.SetActive(false);
		}
		if (((AutoUpgradeCheckBox != null && AutoUpgradeCheckBox.IsChecked()) || mWaitForBuyItem) && UEEngineRoot.RealTime.RealTime - mLastAutoUpgrade > WINGAUTOUPGRADETIME)
		{
			UpgradeChecked(true);
		}
	}

	public void RefreshGold()
	{
		DlgMinionMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMinionMain>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.RefreshGold();
		}
	}

	public void ShowMsgTip(int type)
	{
		switch (type)
		{
		case 1:
			UEGlobal.ShowNotify(UEGlobal.GetString("WING_BREAK_FAIL"), DlgTipMan.MessageType.SUCCES);
			break;
		case 3:
			UEGlobal.ShowNotify(UEGlobal.GetString("WING_BREAK_SUCCEED"), DlgTipMan.MessageType.SPECIAL);
			break;
		case 4:
			UEGlobal.ShowNotify(UEGlobal.GetString("WING_UPGRADE_SUCCEED"), DlgTipMan.MessageType.SUCCES);
			break;
		case 5:
			UEGlobal.ShowNotify(UEGlobal.GetString("WING_UNLOCK_SUCCEED"), DlgTipMan.MessageType.SPECIAL);
			break;
		}
	}

	public void StopLoopEffect()
	{
		if (EffectNode != null)
		{
			mBreakLoopEffectNode.SetActive(false);
			UIManager uIMan = UEGlobal.GetUIMan();
			if (uIMan != null)
			{
				PlayTweenBack();
				ShowMsgTip(3);
				mFireBreakTime = Time.realtimeSinceStartup;
				mFireBreak = true;
			}
		}
	}

	public void UpgradeChecked(bool tryUpgrade)
	{
		UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(mCurSelWingID);
		if (unlockInfo == null)
		{
			return;
		}
		WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
		if (upgradeConfigByID == null)
		{
			return;
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)mCurSelWingID);
		if (wingConfig == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null || AutoUpgradeCheckBox == null)
		{
			return;
		}
		if (!tryUpgrade)
		{
			ResetAutoSign();
		}
		else if (unlockInfo.state == WING_STATE.WING_STATE_BREAK)
		{
			if (AutoUpgradeCheckBox != null)
			{
				AutoUpgradeCheckBox.SetChecked(false, false);
			}
			mLastAutoUpgrade = 0f;
		}
		else
		{
			if (unlockInfo.state == WING_STATE.WING_STATE_BREAK)
			{
				return;
			}
			float num = 0f;
			if (mWaitForUpgrade)
			{
				num = Time.realtimeSinceStartup - mUpgradeTime;
				if (num >= mBuyItemTimeOut)
				{
					ResetAutoSign();
					if (AutoUpgradeCheckBox != null)
					{
						AutoUpgradeCheckBox.SetChecked(false, false);
					}
				}
				return;
			}
			bool flag = false;
			if (SubstituteItemCheckBox != null && AutoBuyCheckBox != null && SubstituteItemCheckBox.IsChecked() && !AutoBuyCheckBox.IsChecked())
			{
				flag = true;
			}
			if (!wingConfig.is_use_substitue)
			{
				flag = false;
			}
			if (upgradeConfigByID.up_req_item == null || upgradeConfigByID.up_req_item.Length < unlockInfo.item_index || upgradeConfigByID.up_req_item.Length <= 0)
			{
				return;
			}
			int tid = ((!flag) ? upgradeConfigByID.up_req_item[unlockInfo.item_index].up_req_item_tid : upgradeConfigByID.up_req_item[unlockInfo.item_index].up_star_req_substitute_tid);
			int num2 = ((!flag) ? upgradeConfigByID.up_req_item[unlockInfo.item_index].up_req_item_num : upgradeConfigByID.up_req_item[unlockInfo.item_index].up_star_req_substitute_num);
			int num3 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)tid) : 0);
			if (mWaitForBuyItem)
			{
				if (!flag && num3 < num2)
				{
					num = Time.realtimeSinceStartup - mBuyItemTime;
					if (num >= mBuyItemTimeOut)
					{
						mBuyItemTime = 0f;
						mWaitForBuyItem = false;
						if (AutoUpgradeCheckBox != null)
						{
							AutoUpgradeCheckBox.SetChecked(false, false);
						}
					}
					return;
				}
				mBuyItemTime = 0f;
				mWaitForBuyItem = false;
			}
			if (!hostTreasure.CheckMoney(upgradeConfigByID.up_need_money))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("WING_UPGRADE_MONEY_LESS"));
				AutoUpgradeCheckBox.SetChecked(false, false);
				mLastAutoUpgrade = 0f;
			}
			else if (UEGlobal.GetHostPackSet() != null && num3 < num2)
			{
				if (!flag)
				{
					int num4 = upgradeConfigByID.up_req_item[unlockInfo.item_index].up_req_item_num - num3;
					int itemPrice = UEGlobal.GetItemPrice(upgradeConfigByID.up_req_item[unlockInfo.item_index].up_req_item_tid);
					if (itemPrice > 0 && AutoBuyCheckBox != null && AutoBuyCheckBox.IsChecked())
					{
						long unbindcost = 0L;
						int num5 = num4 * itemPrice;
						if (itemPrice > 0 && hostTreasure.CheckCash(num5, ref unbindcost, true, true) && UEGlobal.GetHostPackSet().CheckPackRoom(1, 0, 0, true))
						{
							UEC2SCmd.CmdFastShopping((uint)upgradeConfigByID.up_req_item[unlockInfo.item_index].up_req_item_tid, num4);
							mWaitForBuyItem = true;
							mBuyItemTime = Time.realtimeSinceStartup;
						}
						else
						{
							AutoUpgradeCheckBox.SetChecked(false, false);
						}
					}
					else
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("WING_UPGRADE_ITEM_LESS"));
						AutoUpgradeCheckBox.SetChecked(false, false);
						mLastAutoUpgrade = 0f;
					}
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("WING_UPGRADE_SUBSTITUTE_ITEM_LESS"));
					AutoUpgradeCheckBox.SetChecked(false, false);
					mLastAutoUpgrade = 0f;
				}
			}
			else
			{
				mWaitForUpgrade = true;
				mUpgradeTime = Time.realtimeSinceStartup;
				UEC2SCmd.CmdWingUpgrade((uint)mCurSelWingID, flag);
				mLastAutoUpgrade = UEEngineRoot.RealTime.RealTime;
			}
		}
	}

	private void ResetAutoSign()
	{
		mWaitForUpgrade = false;
		mUpgradeTime = 0f;
		mWaitForBuyItem = false;
		mBuyItemTime = 0f;
	}

	public void PlayTweenBack()
	{
		UEUITools.PlayTween(this, 9, false);
		UEUITools.PlayTween(this, 10);
	}

	public void FireCellTween()
	{
		UEUITools.PlayTween(IvtrItemLst[mCurItemIndex], 1);
		UEUITools.PlayTween(MateriaRoot, 2);
		if (ItemEffectNodeLst[mCurItemIndex] != null)
		{
			UEMonoTools.DestroyAllChildren(ItemEffectNodeLst[mCurItemIndex], false);
		}
		UEGlobal.AddUIEffect(RANDEFFECT, ItemEffectNodeLst[mCurItemIndex].transform);
	}

	public void UpgradeBack(int index)
	{
		mWaitForUpgrade = false;
		FireUpgradeEffect(index);
	}

	private void FireUpgradeEffect(int index)
	{
		if (ProgressBarEffectNodeUpgrade[index] != null)
		{
			UEMonoTools.DestroyAllChildren(ProgressBarEffectNodeUpgrade[index], false);
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			uIMan.AddEffect(PROGRESSEFFECT_NODE, ProgressBarEffectNodeUpgrade[index].transform);
			ProgressBarEffectNodeUpgrade[index].transform.localPosition = new Vector3((AttrProgressBarUpgrade[index].value - 0.5f) * (float)AttrProgressBarUpgrade[index].foregroundWidget.width, 1f, 0f);
			if (AttrProgressBarUpgrade[index].value > 0f)
			{
				uIMan.AddEffect(PROGRESSEFFECT_VALUE, ProgressBarEffectNodeUpgrade[index].transform);
			}
		}
	}

	public void OnItemCallBack(DlgGridCell cell, int index)
	{
		if (mWing == null)
		{
			return;
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)mCurSelWingID);
		WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
		if (upgradeConfigByID != null && wingConfig != null && SubstituteItemCheckBox != null && upgradeConfigByID.up_req_item != null && index >= 0 && index < upgradeConfigByID.up_req_item.Length)
		{
			uint num = 0u;
			num = (uint)((!wingConfig.is_use_substitue || !SubstituteItemCheckBox.IsChecked()) ? upgradeConfigByID.up_req_item[index].up_req_item_tid : upgradeConfigByID.up_req_item[index].up_star_req_substitute_tid);
			if (num != 0)
			{
				UIUtility.ShowIvtrItemHover(num);
			}
		}
	}

	public void FastBuyCallBackItem1()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
			if (upgradeConfigByID != null)
			{
				uint up_req_item_tid = (uint)upgradeConfigByID.up_req_item[0].up_req_item_tid;
				dlgGeneralItemBuy.InitData(up_req_item_tid);
			}
		}
	}

	public void FastBuyCallBackItem2()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
			if (upgradeConfigByID != null)
			{
				uint up_req_item_tid = (uint)upgradeConfigByID.up_req_item[1].up_req_item_tid;
				dlgGeneralItemBuy.InitData(up_req_item_tid);
			}
		}
	}

	public void FastBuyCallBackItem3()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
			if (upgradeConfigByID != null)
			{
				uint up_req_item_tid = (uint)upgradeConfigByID.up_req_item[2].up_req_item_tid;
				dlgGeneralItemBuy.InitData(up_req_item_tid);
			}
		}
	}

	public void FastBuyCallBackItem4()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
			if (upgradeConfigByID != null)
			{
				uint up_req_item_tid = (uint)upgradeConfigByID.up_req_item[3].up_req_item_tid;
				dlgGeneralItemBuy.InitData(up_req_item_tid);
			}
		}
	}

	public void FastBuyCallBackItem5()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
			if (upgradeConfigByID != null)
			{
				uint up_req_item_tid = (uint)upgradeConfigByID.up_req_item[4].up_req_item_tid;
				dlgGeneralItemBuy.InitData(up_req_item_tid);
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		for (int i = 0; i < cellData.Count; i++)
		{
			if (cellData[i].wingID == mCurSelWingID)
			{
				RefreshData(cellData[i]);
				break;
			}
		}
	}

	public int GetFirstCanDo()
	{
		int result = 0;
		if (cellData != null)
		{
			bool flag = false;
			for (int num = cellData.Count - 1; num >= 0; num--)
			{
				if (cellData[num] != null)
				{
					UEHostWing.WingInfo.UnLock wingInfo = mWing.GetWingInfo(cellData[num].wingID);
					if (wingInfo != null && (wingInfo.state == WING_STATE.WING_STATE_BREAK || wingInfo.state == WING_STATE.WING_STATE_UPGRADE))
					{
						result = num;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				for (int num2 = cellData.Count - 1; num2 >= 0; num2--)
				{
					if (cellData[num2] != null)
					{
						UEHostWing.WingInfo.UnLock wingInfo2 = mWing.GetWingInfo(cellData[num2].wingID);
						if (wingInfo2 != null && wingInfo2.state != WING_STATE.WING_STATE_LOCKED && wingInfo2.state != WING_STATE.WING_STATE_UNKNOWN)
						{
							result = num2;
							break;
						}
					}
				}
			}
		}
		return result;
	}

	public void OnHelpBtnClicked()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgWingHelp>();
	}

	private void InitAutoBuyAndSubstituteItem()
	{
		if (AutoBuyNode != null)
		{
			AutoBuyNode.gameObject.SetActive(false);
		}
		if (SimpleTreasure != null)
		{
			SimpleTreasure.Show(false);
		}
		if (AutoBuyCheckBox != null)
		{
			AutoBuyCheckBox.SetChecked(false, false);
		}
		if (SubstituteItemCheckBox != null)
		{
			SubstituteItemCheckBox.SetChecked(false, false);
			SubstituteItemCheckBox.Show(false);
		}
	}

	private void OnAutoBuyChecked(bool isCheck)
	{
		if (isCheck)
		{
			if (SimpleTreasure != null)
			{
				SimpleTreasure.Show(true);
			}
			if (SubstituteItemCheckBox != null)
			{
				SubstituteItemCheckBox.SetChecked(false, false);
				SubstituteItemCheckBox.Show(false);
			}
		}
		else
		{
			if (SimpleTreasure != null)
			{
				SimpleTreasure.Show(false);
			}
			if (SubstituteItemCheckBox != null)
			{
				bool isShow = false;
				if (mCurSelWingID > 0)
				{
					WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)mCurSelWingID);
					if (wingConfig != null && wingConfig.is_use_substitue)
					{
						isShow = true;
					}
				}
				SubstituteItemCheckBox.SetChecked(false, false);
				SubstituteItemCheckBox.Show(isShow);
			}
		}
		UpdateUpgradeItemInfo();
	}

	private void OnSubstituteItemChecked(bool isCheck)
	{
		if (isCheck)
		{
			if (AutoBuyCheckBox != null)
			{
				AutoBuyCheckBox.Show(false);
				AutoBuyCheckBox.SetChecked(false, false);
			}
			if (SimpleTreasure != null)
			{
				SimpleTreasure.Show(false);
			}
		}
		else if (AutoBuyCheckBox != null)
		{
			AutoBuyCheckBox.Show(true);
			AutoBuyCheckBox.SetChecked(false, false);
		}
		UpdateUpgradeItemInfo();
	}

	private void RefreshAutoBuyAndSubstituteItemState()
	{
		if (mCurSelWingID <= 0 || mWing == null)
		{
			return;
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)mCurSelWingID);
		if (wingConfig == null)
		{
			return;
		}
		WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
		if (upgradeConfigByID == null)
		{
			return;
		}
		UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(mCurSelWingID);
		if (unlockInfo == null)
		{
			return;
		}
		if (SubstituteItemCheckBox != null)
		{
			if (wingConfig.is_use_substitue)
			{
				SubstituteItemCheckBox.SetChecked(false, false);
				SubstituteItemCheckBox.Show(true);
			}
			else
			{
				SubstituteItemCheckBox.SetChecked(false, false);
				SubstituteItemCheckBox.Show(false);
			}
		}
		if (SimpleTreasure != null)
		{
			SimpleTreasure.Show(false);
		}
		if (AutoBuyCheckBox != null)
		{
			AutoBuyCheckBox.SetChecked(false, false);
			AutoBuyCheckBox.Show(true);
		}
	}

	private void UpdateUpgradeItemInfo()
	{
		bool flag = false;
		if (IvtrItemLst == null || IvtrItemLstTween == null || ItemChooseLst == null || mCurSelWingID <= 0 || mWing == null)
		{
			return;
		}
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)mCurSelWingID);
		if (wingConfig == null)
		{
			return;
		}
		WING_UPGRADE_CONFIG upgradeConfigByID = mWing.GetUpgradeConfigByID(mCurSelWingID);
		if (upgradeConfigByID == null)
		{
			return;
		}
		UEHostWing.WingInfo.UnLock unlockInfo = mWing.GetUnlockInfo(mCurSelWingID);
		if (unlockInfo == null)
		{
			return;
		}
		if (!wingConfig.is_use_substitue)
		{
			flag = false;
		}
		else if (SubstituteItemCheckBox != null && AutoBuyCheckBox != null)
		{
			flag = SubstituteItemCheckBox.IsChecked() && !AutoBuyCheckBox.IsChecked();
		}
		for (int i = 0; i < ItemChooseLst.Count; i++)
		{
			ItemChooseLst[i].SetActive(false);
		}
		if (flag)
		{
			int num = 0;
			for (int j = 0; j < IvtrItemLst.Count; j++)
			{
				if (!(IvtrItemLst[j] != null) || upgradeConfigByID.up_req_item == null || upgradeConfigByID.up_req_item.Length <= j || upgradeConfigByID.up_req_item[j] == null || upgradeConfigByID.up_req_item[j].up_star_req_substitute_tid <= 0)
				{
					continue;
				}
				IvtrItemLst[j].SetItem((uint)upgradeConfigByID.up_req_item[j].up_star_req_substitute_tid);
				if (IvtrItemLstTween.Count > j && IvtrItemLstTween[j] != null)
				{
					IvtrItemLstTween[j].SetItem((uint)upgradeConfigByID.up_req_item[j].up_star_req_substitute_tid);
				}
				int num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)upgradeConfigByID.up_req_item[j].up_star_req_substitute_tid) : 0);
				if (ItemNumLst != null && ItemNumLst.Count > j && ItemNumLst[j] != null)
				{
					ItemNumLst[j].text = string.Format("[b]{0}/{1}", num2, (uint)upgradeConfigByID.up_req_item[j].up_star_req_substitute_num);
				}
				IvtrItemLst[j].GetComponent<UIWidget>().alpha = 0.3f;
				if (BuyItemBtns != null && BuyItemBtns.Count > j && j >= 0 && BuyItemBtns[j] != null)
				{
					BuyItemBtns[j].gameObject.SetActive(false);
				}
				int itemPrice = UEGlobal.GetItemPrice(upgradeConfigByID.up_req_item[j].up_req_item_tid);
				if (unlockInfo.item_index == j)
				{
					if (ItemChooseLst != null && ItemChooseLst.Count > unlockInfo.item_index && ItemChooseLst[j] != null)
					{
						ItemChooseLst[unlockInfo.item_index].SetActive(true);
					}
					IvtrItemLst[j].GetComponent<UIWidget>().alpha = 1f;
					mCurItemIndex = unlockInfo.item_index;
					if (itemPrice > 0)
					{
						if (AutoBuyNode != null)
						{
							AutoBuyNode.SetActive(true);
						}
					}
					else if (AutoBuyNode != null)
					{
						AutoBuyNode.SetActive(false);
					}
				}
				num++;
			}
			if (num >= IvtrItemLst.Count)
			{
				return;
			}
			for (int k = num; k < IvtrItemLst.Count; k++)
			{
				if (IvtrItemLst[k] != null)
				{
					IvtrItemLst[k].gameObject.SetActive(false);
				}
			}
			return;
		}
		int num3 = 0;
		for (int l = 0; l < IvtrItemLst.Count; l++)
		{
			if (!(IvtrItemLst[l] != null) || upgradeConfigByID.up_req_item == null || upgradeConfigByID.up_req_item.Length <= l || upgradeConfigByID.up_req_item[l] == null || upgradeConfigByID.up_req_item[l].up_req_item_tid <= 0)
			{
				continue;
			}
			IvtrItemLst[l].SetItem((uint)upgradeConfigByID.up_req_item[l].up_req_item_tid);
			if (IvtrItemLstTween.Count > l && IvtrItemLstTween[l] != null)
			{
				IvtrItemLstTween[l].SetItem((uint)upgradeConfigByID.up_req_item[l].up_req_item_tid);
			}
			int num4 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)upgradeConfigByID.up_req_item[l].up_req_item_tid) : 0);
			if (ItemNumLst != null && ItemNumLst.Count > l && ItemNumLst[l] != null)
			{
				ItemNumLst[l].text = string.Format("[b]{0}/{1}", num4, (uint)upgradeConfigByID.up_req_item[l].up_req_item_num);
			}
			IvtrItemLst[l].GetComponent<UIWidget>().alpha = 0.3f;
			int itemPrice2 = UEGlobal.GetItemPrice(upgradeConfigByID.up_req_item[l].up_req_item_tid);
			if (num4 < upgradeConfigByID.up_req_item[l].up_req_item_num && itemPrice2 > 0)
			{
				BuyItemBtns[l].gameObject.SetActive(true);
			}
			else
			{
				BuyItemBtns[l].gameObject.SetActive(false);
			}
			if (unlockInfo.item_index == l)
			{
				if (ItemChooseLst != null && ItemChooseLst.Count > unlockInfo.item_index && ItemChooseLst[l] != null)
				{
					ItemChooseLst[unlockInfo.item_index].SetActive(true);
				}
				IvtrItemLst[l].GetComponent<UIWidget>().alpha = 1f;
				mCurItemIndex = unlockInfo.item_index;
				if (itemPrice2 > 0)
				{
					if (AutoBuyNode != null)
					{
						AutoBuyNode.SetActive(true);
					}
				}
				else if (AutoBuyNode != null)
				{
					AutoBuyNode.SetActive(false);
				}
			}
			num3++;
		}
		if (num3 >= IvtrItemLst.Count)
		{
			return;
		}
		for (int m = num3; m < IvtrItemLst.Count; m++)
		{
			if (IvtrItemLst[m] != null)
			{
				IvtrItemLst[m].gameObject.SetActive(false);
			}
		}
	}
}
