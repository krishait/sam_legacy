using System.Collections.Generic;
using System.Text;
using UEEngine;
using UnityEngine;

public class DlgMount : DlgPanel
{
	public enum MOUNTPROGRESS
	{
		MOUNTPROGRESS_DEFAULT = 0,
		MOUNTPROGRESS_FOUR = 1,
		MOUNTPROGRESS_SHINE = 2,
		MOUNTPROGRESS_NOSHINE = 3
	}

	public enum PageState
	{
		Locked = 1,
		Reinforce = 2,
		Break = 3,
		UpFull = 4
	}

	public DlgScrollView ScrollView;

	public DlgGridView StarGridView;

	public DlgScrollView MountEquipPropScrollView;

	public DlgGridView MountEquipSlotGridView;

	public DlgSimpleTabView tabSwitchView;

	public DlgMountEquipSelect mountEquipSelectTip;

	public DlgButton ButtonLottery;

	public DlgButton AttrBtn;

	public DlgButton SwitchShapeBtn;

	public UILabel SwitchLabel;

	public DlgButton UpgradeBtn;

	public DlgButton UnlockBtn;

	public DlgButton BreakBtn;

	public DlgCheckBox AutoUpgradeCheckBox;

	public List<GameObject> LockedGroup;

	public List<GameObject> ReinforceGroup;

	public List<GameObject> BreakGroup;

	public List<GameObject> UpFullGroup;

	public GameObject NoMountEquipTip;

	public UILabel BattleNum;

	public UILabel MountUpgradeStone;

	public UILabel MountBreakStone;

	public UILabel MountGold;

	public UILabel UpgradeStoneTitle;

	public UILabel BreakGoldLabel;

	public UILabel Bless;

	public UILabel UpgradeTitle;

	public GameObject EffectNode;

	public DlgButton BuyUpgradeStone;

	public DlgButton BuyBreakStone;

	public GameObject BlessProgressbar;

	public DlgMountViewPort MountViewPort;

	public GameObject ModelRoot;

	private float mLastAutoUpgrade;

	public UISprite UpgradeItemIcon;

	public UISprite BreakItemIcon;

	public DlgGridView unlockGirdView;

	public const int unlockCellMaxNum = 3;

	public List<GameObject> ProgressRoot;

	public List<UILabel> ProgressRootLabel1;

	public List<UILabel> ProgressRootSprite1;

	public List<UILabel> ProgressRootLabel2;

	public List<UILabel> ProgressRootSprite2;

	public List<UILabel> ProgressRootLabel3;

	public List<UILabel> ProgressRootSprite3;

	public UIProgressBar ProgressBar;

	public GameObject AttrRoot;

	public GameObject EffectNodeProgressBar;

	public GameObject GradeTipRoot;

	public GameObject AttrAddListRoot;

	public GameObject UpgradeEffectNode;

	public DlgButton LimitTimeActiveBtn;

	public GameObject LimitTimeObj;

	public UILabel LimitActiveTitleLabel;

	public UILabel LimitActiveContentLabel;

	public DlgButton UpgradeItemBtn;

	public DlgButton BreakItemBtn;

	public DlgButton HelpBtn;

	public string BREAKLOOPEFFECT = string.Empty;

	public string BREAKEFFECT = string.Empty;

	public GameObject BreakEffectNode;

	public DlgContainer AttributeTitleNode;

	public DlgTabView AttributeTabView;

	public DlgScrollView BreakAttributeView;

	public const int fullStarTweenID = 9;

	public const int BreakOkTweenID = 10;

	public float MOUNTAUTOUPGRADETIME = 0.2f;

	public PageState mNowPage;

	public int mCurSelMountID;

	private int mCurSelectCell;

	private UEHostMount mMount;

	private UEMountMan mountMan;

	private GameObject mUpragdeEffectNode;

	private const string UPGRADEEFFECT = "Effect&UI&Prefabs&UI_ZuoQiShengJi";

	private List<GameObject> mEffectList = new List<GameObject>();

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

	private string BLESSEFFECT = "Effect&UI&Prefabs&UI_JingDuTiao";

	private bool mFireBreak;

	private float mFireBreakTime;

	private UECounter mCounter;

	private UECounter mCounterForRedPoint;

	private UECounter mCounterForBless;

	private float mLastBless;

	private List<MountCell> typeMountData = new List<MountCell>();

	private MountDisPlayType cachedDisPlayType = MountDisPlayType.All;

	public bool FireEffect { get; set; }

	public DlgMount()
	{
		FireEffect = false;
		mLastBless = 0f;
	}

	public override void OnInit()
	{
		base.OnInit();
		InitUIConfig();
	}

	private void InitUIConfig()
	{
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
		mCounterForBless = new UECounter();
		mCounterForBless.period = 1000u;
		mCounterForBless.pause = false;
		mountMan = UEGlobal.GetMountMan();
		if (mountMan == null)
		{
			return;
		}
		mMount = UEGlobal.GetHostMount();
		if (mMount == null)
		{
			return;
		}
		if (ButtonLottery != null)
		{
			ButtonLottery.SetOnClickCallback(OnButtonLotteryClick);
		}
		if (AttrBtn != null)
		{
			AttrBtn.SetOnClickCallback(OnAttrClick);
		}
		if (SwitchShapeBtn != null)
		{
			SwitchShapeBtn.SetOnClickCallback(OnSwitchShapeClick);
		}
		if (BreakBtn != null)
		{
			BreakBtn.SetOnClickCallback(OnBreakClick);
		}
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(OnUnlockClick);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(OnUpgradeClick);
		}
		if (AutoUpgradeCheckBox != null)
		{
			AutoUpgradeCheckBox.SetOnCheckCallback(OnAutoUpgradeChecked);
		}
		if (BuyUpgradeStone != null)
		{
			BuyUpgradeStone.SetOnClickCallback(FastBuyCallBack);
		}
		if (BuyBreakStone != null)
		{
			BuyBreakStone.SetOnClickCallback(FastBuyCallBack);
		}
		if (LimitTimeActiveBtn != null)
		{
			LimitTimeActiveBtn.SetOnClickCallback(LimitTimeActive);
		}
		if (UpgradeItemBtn != null)
		{
			UpgradeItemBtn.SetOnClickCallback(UpgradeHover);
		}
		if (BreakItemBtn != null)
		{
			BreakItemBtn.SetOnClickCallback(BreakHover);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpBtnHandler);
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && EffectNode != null && JINGYANEFFECT != null)
		{
			mBreakEffectNodeBegin = UEMonoTools.NewGameObject();
			mBreakEffectNodeBegin.transform.parent = EffectNode.transform;
			mBreakEffectNodeBegin.transform.localPosition = Vector3.zero;
			mBreakEffectNodeBegin.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeBegin.layer = 16;
			mBreakEffectNodeEnd = UEMonoTools.NewGameObject();
			mBreakEffectNodeEnd.transform.parent = ProgressBar.transform;
			mBreakEffectNodeEnd.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEnd.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEnd.layer = 16;
			mBreakEffectNodeEndSecond = UEMonoTools.NewGameObject();
			mBreakEffectNodeEndSecond.transform.parent = ProgressBar.transform;
			mBreakEffectNodeEndSecond.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEndSecond.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEndSecond.layer = 16;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MOUNT))
			{
				uIMan.AddEffect(JINGYANEFFECT, mBreakEffectNodeBegin.transform);
			}
			mBreakLoopEffectNode = UEMonoTools.NewGameObject();
			mBreakLoopEffectNode.transform.parent = UpgradeEffectNode.transform;
			mBreakLoopEffectNode.transform.localPosition = Vector3.zero;
			mBreakLoopEffectNode.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakLoopEffectNode.layer = 16;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MOUNT))
			{
				uIMan.AddEffect(BREAKLOOPEFFECT, mBreakLoopEffectNode.transform);
			}
			mBreakEffectNodeBegin.SetActive(false);
			mBreakLoopEffectNode.SetActive(false);
		}
	}

	public void InitDisPlayDataAndPanel(MountDisPlayType disPlayType = MountDisPlayType.All)
	{
		FireEffect = false;
		mLastBless = 0f;
		mCurSelMountID = 0;
		mCurSelectCell = 0;
		RefreshCacheData(disPlayType);
		if (typeMountData == null)
		{
			return;
		}
		int count = typeMountData.Count;
		int num = GetFirstCanDo();
		if (!(ScrollView != null))
		{
			return;
		}
		ScrollView.Init(count, OnCreateScrollCell, OnSelectCell);
		if (count > 0)
		{
			if (num < 0)
			{
				num = 0;
			}
			if (num >= count)
			{
				ScrollView.UpdateView(count - 1);
				ScrollView.ScrollToCell(count - 1);
			}
			else
			{
				ScrollView.UpdateView(num);
				ScrollView.ScrollToCell(num);
			}
		}
		else
		{
			ScrollView.Init(0, null);
			ScrollView.UpdateView();
		}
	}

	public void UpdateScrollView(int index)
	{
		if (typeMountData == null)
		{
			return;
		}
		int count = typeMountData.Count;
		if (ScrollView != null && count > 0)
		{
			if (index < 0)
			{
				index = 0;
			}
			if (index >= count)
			{
				ScrollView.UpdateView(count - 1);
				ScrollView.ScrollToCell(count - 1);
			}
			else
			{
				ScrollView.UpdateView(index);
				ScrollView.ScrollToCell(index);
			}
		}
	}

	private void RefreshCacheData(MountDisPlayType disPlayType = MountDisPlayType.All)
	{
		if (mountMan == null || mountMan.cellData == null)
		{
			return;
		}
		mountMan.DataRefresh();
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		if (lstMount == null)
		{
			return;
		}
		cachedDisPlayType = disPlayType;
		List<MountCell> cellData = mountMan.cellData;
		typeMountData.Clear();
		MountCell mountCell = null;
		UIDataMount uIDataMount = null;
		if (disPlayType == MountDisPlayType.All)
		{
			int i = 0;
			for (int count = cellData.Count; i < count; i++)
			{
				typeMountData.Add(cellData[i]);
			}
			return;
		}
		int j = 0;
		for (int count2 = cellData.Count; j < count2; j++)
		{
			mountCell = cellData[j];
			if (mountCell == null)
			{
				continue;
			}
			int k = 0;
			for (int count3 = lstMount.Count; k < count3; k++)
			{
				uIDataMount = lstMount[k];
				if (uIDataMount.tid == mountCell.mountID && disPlayType == (MountDisPlayType)uIDataMount.disPlayType)
				{
					typeMountData.Add(cellData[j]);
				}
			}
		}
	}

	public int GetFirstCanDo()
	{
		int result = 0;
		bool flag = false;
		for (int num = typeMountData.Count - 1; num >= 0; num--)
		{
			if (typeMountData[num] != null)
			{
				UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(typeMountData[num].mountID);
				if (unlockMountInfo != null && (!mMount.IsMountStarFull(unlockMountInfo) || (mMount.IsMountStarFull(unlockMountInfo) && mMount.GetMountMaxStage(unlockMountInfo.MountID) != unlockMountInfo.MountLevel)))
				{
					result = num;
					flag = true;
					break;
				}
			}
		}
		return result;
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgMountCell dlgMountCell = item as DlgMountCell;
		if (dlgMountCell != null && mountMan != null && index >= 0 && typeMountData != null && typeMountData.Count > index)
		{
			dlgMountCell.Init(index, typeMountData[index]);
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		int num = mCurSelMountID;
		FireEffect = false;
		if (typeMountData == null || index < 0 || typeMountData.Count <= index || typeMountData[index] == null)
		{
			return;
		}
		SetCurMountID(typeMountData[index].mountID);
		RefreshData(typeMountData[index], num);
		if (num != mCurSelMountID)
		{
			UpdateViewPort();
		}
		if (mMount != null)
		{
			if (SwitchShapeBtn.gameObject.activeSelf && typeMountData[index].mountID != mMount.ActiveMount)
			{
				SwitchShapeBtn.SetEnable(true);
				SwitchLabel.text = UEGlobal.GetString("MOUNT_SWITCH_NOTACTIVE");
			}
			else if (SwitchShapeBtn.gameObject.activeSelf && typeMountData[index].mountID == mMount.ActiveMount)
			{
				SwitchShapeBtn.SetEnable(false);
				SwitchLabel.text = UEGlobal.GetString("MOUNT_SWITCH_ACTIVE");
				mountMan.SetCellData();
				mountMan.SetCellData(typeMountData);
			}
			mCurSelectCell = index;
			if (AutoUpgradeCheckBox != null && AutoUpgradeCheckBox.IsChecked())
			{
				AutoUpgradeCheckBox.SetChecked(false, false);
			}
			SetLimitActiveShow(mCurSelMountID);
			UpdateTimeStamp((uint)mCurSelMountID);
		}
	}

	private void OnInitGridCell(DlgGridCell cell, int cellIndex)
	{
		DlgMountUnlockCell dlgMountUnlockCell = cell as DlgMountUnlockCell;
		if (dlgMountUnlockCell != null)
		{
			dlgMountUnlockCell.Init(mCurSelMountID);
		}
	}

	private void SetSwitchShapeBtn(UEHostMount.MountInfo.UnLockMount data = null)
	{
		if (data != null && (mNowPage == PageState.Reinforce || mNowPage == PageState.Break || mNowPage == PageState.UpFull))
		{
			if (mMount != null && data.MountLevel >= UEDataUtil.GetMountConfig((uint)data.MountID).unlock_stage && SwitchShapeBtn != null)
			{
				SwitchShapeBtn.gameObject.SetActive(true);
				if (data.MountID == mMount.ActiveMount)
				{
					SwitchShapeBtn.SetEnable(false);
					SwitchLabel.text = UEGlobal.GetString("MOUNT_SWITCH_ACTIVE");
					mountMan.SetCellData();
					mountMan.SetCellData(typeMountData);
				}
				else
				{
					SwitchShapeBtn.SetEnable(true);
					SwitchLabel.text = UEGlobal.GetString("MOUNT_SWITCH_NOTACTIVE");
				}
			}
			else
			{
				SwitchShapeBtn.gameObject.SetActive(false);
			}
		}
		else
		{
			SwitchShapeBtn.gameObject.SetActive(false);
		}
	}

	private void ClearPage()
	{
		for (int i = 0; i < LockedGroup.Count; i++)
		{
			if (LockedGroup[i] != null)
			{
				LockedGroup[i].SetActive(false);
			}
		}
		for (int j = 0; j < ReinforceGroup.Count; j++)
		{
			if (ReinforceGroup[j] != null)
			{
				ReinforceGroup[j].SetActive(false);
			}
		}
		for (int k = 0; k < BreakGroup.Count; k++)
		{
			if (BreakGroup[k] != null)
			{
				BreakGroup[k].SetActive(false);
			}
		}
		for (int l = 0; l < UpFullGroup.Count; l++)
		{
			if (UpFullGroup[l] != null)
			{
				UpFullGroup[l].SetActive(false);
			}
		}
	}

	private void SwitchPage(PageState state)
	{
		if (mNowPage == state)
		{
			return;
		}
		mNowPage = state;
		ClearPage();
		switch (mNowPage)
		{
		case PageState.Locked:
		{
			for (int l = 0; l < LockedGroup.Count; l++)
			{
				if (LockedGroup[l] != null)
				{
					LockedGroup[l].SetActive(true);
				}
			}
			break;
		}
		case PageState.Reinforce:
		{
			for (int j = 0; j < ReinforceGroup.Count; j++)
			{
				if (ReinforceGroup[j] != null)
				{
					ReinforceGroup[j].SetActive(true);
				}
			}
			break;
		}
		case PageState.Break:
		{
			for (int k = 0; k < BreakGroup.Count; k++)
			{
				if (BreakGroup[k] != null)
				{
					BreakGroup[k].SetActive(true);
				}
			}
			break;
		}
		case PageState.UpFull:
		{
			for (int i = 0; i < UpFullGroup.Count; i++)
			{
				if (UpFullGroup[i] != null)
				{
					UpFullGroup[i].SetActive(true);
				}
			}
			break;
		}
		}
	}

	private void LockedSet(int mountID)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		SwitchPage(PageState.Locked);
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet != null)
		{
			if (unlockGirdView != null)
			{
				unlockGirdView.Init(3, OnInitGridCell);
				unlockGirdView.UpdateView(0);
			}
			int usingUnlockCells = 0;
			UnlockBtn.active = mountMan.CanUnlock(mountID, out usingUnlockCells);
		}
	}

	private void UpgradeSet(UEHostMount.MountInfo.UnLockMount data)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		SwitchPage(PageState.Reinforce);
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = mMount.GetMountStageConfigByLevel(data.MountID, data.MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return;
		}
		if (mMount.IsMountStarFull(data))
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
		int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mountStageConfigByLevel.up_star_need_item_id) : 0);
		int up_star_need_item_num = mountStageConfigByLevel.up_star_need_item_num;
		DATA_TYPE dt;
		MINION_MATERIAL_ESSENCE mINION_MATERIAL_ESSENCE = UEGlobal.GetDataMan().GetData((uint)mountStageConfigByLevel.up_star_need_item_id, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
		if (UpgradeItemIcon != null && mINION_MATERIAL_ESSENCE != null)
		{
			UEUITools.SetSpriteName(UpgradeItemIcon, UIUtility.GetIconName(mINION_MATERIAL_ESSENCE.item_prop.icon_path));
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}/{1}", num, up_star_need_item_num);
		if (MountUpgradeStone != null)
		{
			MountUpgradeStone.text = stringBuilder.ToString();
		}
		if (num < up_star_need_item_num && UEGlobal.GetItemPrice(mountStageConfigByLevel.up_star_need_item_id) > 0)
		{
			BuyUpgradeStone.gameObject.SetActive(true);
		}
		else
		{
			BuyUpgradeStone.gameObject.SetActive(false);
		}
		uint up_star_need_money = mountStageConfigByLevel.up_star_need_money;
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendFormat("{0}", up_star_need_money);
		if (MountGold != null)
		{
			MountGold.text = stringBuilder2.ToString();
		}
		int battleNum = mMount.GetBattleNum(data.MountID);
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.AppendFormat("+{0}", battleNum.ToString());
		if (BattleNum != null)
		{
			BattleNum.text = stringBuilder3.ToString();
		}
		UEUITools.ResetTween(AttrAddListRoot, 9, true, true);
		SetLimitActiveShow(mCurSelMountID);
	}

	private void BreakSet(UEHostMount.MountInfo.UnLockMount data)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		SwitchPage(PageState.Break);
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = mMount.GetMountStageConfigByLevel(data.MountID, data.MountLevel);
		if (mountStageConfigByLevel != null)
		{
			if (Bless != null)
			{
				Bless.text = string.Format(UEGlobal.GetString("MOUNT_BLESS"), data.Bless);
			}
			if (ProgressBar != null && !FireEffect)
			{
				ProgressBar.value = (float)data.Bless / 100f;
			}
			mLastBless = (float)data.Bless / 100f;
			int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(mountStageConfigByLevel.break_next_need_item_id) : 0);
			int break_next_need_item_num = mountStageConfigByLevel.break_next_need_item_num;
			DATA_TYPE dt;
			MINION_MATERIAL_ESSENCE mINION_MATERIAL_ESSENCE = UEGlobal.GetDataMan().GetData(mountStageConfigByLevel.break_next_need_item_id, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
			if (mINION_MATERIAL_ESSENCE != null)
			{
				UEUITools.SetSpriteName(BreakItemIcon, UIUtility.GetIconName(mINION_MATERIAL_ESSENCE.item_prop.icon_path));
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}/{1}", num, break_next_need_item_num);
			if (MountBreakStone != null)
			{
				MountBreakStone.text = stringBuilder.ToString();
			}
			if (num < break_next_need_item_num && UEGlobal.GetItemPrice((int)mountStageConfigByLevel.break_next_need_item_id) > 0)
			{
				BuyBreakStone.gameObject.SetActive(true);
			}
			else
			{
				BuyBreakStone.gameObject.SetActive(false);
			}
			uint break_next_need_money = mountStageConfigByLevel.break_next_need_money;
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendFormat("{0}", break_next_need_money);
			if (BreakGoldLabel != null)
			{
				BreakGoldLabel.text = stringBuilder2.ToString();
			}
			RefreshBlessConter();
			SetLimitActiveShow(mCurSelMountID);
		}
	}

	private void upFull(UEHostMount.MountInfo.UnLockMount data)
	{
		if (mountMan != null && mMount != null)
		{
			SwitchPage(PageState.UpFull);
			if (tabSwitchView != null)
			{
				tabSwitchView.Init(OnSelectSwitchCell);
				tabSwitchView.UpdateView(0);
			}
			UEUITools.ResetTween(AttrAddListRoot, 9, true, true);
			int battleNum = mMount.GetBattleNum(data.MountID);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("+{0}", battleNum.ToString());
			if (BattleNum != null)
			{
				BattleNum.text = stringBuilder.ToString();
			}
		}
	}

	public void UpdatePage(UEHostMount.MountInfo.UnLockMount data, int mountId = 0)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		if (data == null)
		{
			LockedSet(mountId);
		}
		else
		{
			if (mMount.IsMountStarFull(data))
			{
				if (mMount.GetMountMaxStage(data.MountID) == data.MountLevel)
				{
					upFull(data);
				}
				else
				{
					BreakSet(data);
				}
			}
			else
			{
				UpgradeSet(data);
			}
			SetCurMountID(data.MountID);
			SetProgressLabel(data.MountID);
		}
		DlgMountEquipSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgMountEquipSelect>();
		if (dialog != null)
		{
			dialog.Hide();
		}
		DlgMountViewPort dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMountViewPort>();
		if (dialog2 != null)
		{
			dialog2.Show();
		}
		SetSwitchShapeBtn(data);
	}

	public void UpdateView()
	{
		if (ScrollView != null && ScrollView.CurSelectlIndex != -1)
		{
			ScrollView.ReselectCurCell();
		}
	}

	public void OnButtonLotteryClick()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		if (specialIDConfig.mount_equip_unlock_level <= UEGlobal.GetHostPlayerLevel())
		{
			DlgLottery dlgLottery = UEGlobal.GetUIMan().OpenDialog<DlgLottery>();
			if (dlgLottery != null)
			{
				dlgLottery.ShowLotteryType(DlgLottery.SHOW_LOTTERY_TYPE.MOUNT);
			}
		}
		else
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_UNLOCK_LEVEL"), specialIDConfig.mount_equip_unlock_level));
		}
	}

	public void OnAttrClick()
	{
	}

	public void OnSwitchShapeClick()
	{
		UEHostUser hostUser = UEGlobal.GetHostUser();
		if (hostUser != null)
		{
			hostUser.HostMount.RequestMount(2, mCurSelMountID);
		}
	}

	public void OnUpgradeClick()
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan == null)
		{
			return;
		}
		UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(13);
		if (coolTime == null || coolTime.CurTime > 0)
		{
			return;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo == null)
		{
			return;
		}
		if (mMount.CheckMountUpStarCondition(mCurSelMountID, unlockMountInfo.MountLevel) == UEHostMount.MountCheckResult.MCR_HOST_LEVEL_LOWER)
		{
			MOUNT_STAGE_CONFIG mountStageConfigByLevel = mMount.GetMountStageConfigByLevel(mCurSelMountID, unlockMountInfo.MountLevel);
			if (mountStageConfigByLevel != null)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_UPGRADE_LEVEL_LOWER"), mountStageConfigByLevel.break_next_req_level));
			}
		}
		else
		{
			UEC2SCmd.CmdMountUpgrade(mCurSelMountID);
		}
	}

	public void OnBreakClick()
	{
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(14);
			if (coolTime != null && coolTime.CurTime <= 0)
			{
				UEC2SCmd.CmdMountBreak(mCurSelMountID);
			}
		}
	}

	public void OnAutoUpgradeChecked(bool isChecked)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = mMount.GetMountStageConfigByLevel(mCurSelMountID, unlockMountInfo.MountLevel);
		if (mountStageConfigByLevel == null)
		{
			return;
		}
		if (mMount.CheckMountUpStarCondition(mCurSelMountID, unlockMountInfo.MountLevel) == UEHostMount.MountCheckResult.MCR_HOST_LEVEL_LOWER)
		{
			AutoUpgradeCheckBox.SetChecked(false, false);
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_UPGRADE_LEVEL_LOWER"), mountStageConfigByLevel.break_next_req_level));
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null || AutoUpgradeCheckBox == null || !isChecked)
		{
			return;
		}
		if (mMount.IsMountStarFull(unlockMountInfo))
		{
			AutoUpgradeCheckBox.SetChecked(false, false);
			mLastAutoUpgrade = 0f;
		}
		else if (!mMount.IsMountStarFull(unlockMountInfo))
		{
			if (!hostTreasure.CheckMoney(mountStageConfigByLevel.up_star_need_money))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_UPGRADE_MONEY_LESS"));
				AutoUpgradeCheckBox.SetChecked(false, false);
				mLastAutoUpgrade = 0f;
			}
			else if (hostPackSet.GetItemNum((uint)mountStageConfigByLevel.up_star_need_item_id) < mountStageConfigByLevel.up_star_need_item_num)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_UPGRADE_ITEM_LESS"));
				AutoUpgradeCheckBox.SetChecked(false, false);
				mLastAutoUpgrade = 0f;
			}
			else
			{
				UEC2SCmd.CmdMountUpgrade(mCurSelMountID);
				mLastAutoUpgrade = UEEngineRoot.RealTime.RealTime;
			}
		}
	}

	public void OnUnlockClick()
	{
		UEC2SCmd.CmdMountUnlock(mCurSelMountID);
	}

	public void OnCreateStarGridCell(DlgGridCell item, int index)
	{
		DlgMountStarCell dlgMountStarCell = item as DlgMountStarCell;
		if (dlgMountStarCell != null && mountMan.mStarsCells.Count > 0 && mountMan.mStarsCells.Count > index && index >= 0)
		{
			dlgMountStarCell.Init(index, mountMan.mStarsCells[index]);
		}
	}

	public void OnCreateBreakAttributeCell(DlgGridCell cell, int index)
	{
		DlgBreakAttributeCell dlgBreakAttributeCell = cell as DlgBreakAttributeCell;
		if (dlgBreakAttributeCell != null && mountMan != null)
		{
			dlgBreakAttributeCell.Init(mountMan.BreakAttributeCells[index]);
		}
	}

	public void OnSelectSwitchCell(DlgGridCell cell, int index)
	{
		if (StarGridView != null && MountEquipPropScrollView != null)
		{
			StarGridView.Show(index == 0);
			MountEquipPropScrollView.Show(index == 1);
		}
	}

	private void SetAttributeTitleText()
	{
		// Claude: the title label in the prefab has a hardcoded Chinese text and no localization key
		UILabel label = AttributeTitleNode.GetComponentInChildren<UILabel>(true);
		string text = UEGlobal.GetString("MOUNT_ATTRIBUTE_TAB0");
		if (label != null && !string.IsNullOrEmpty(text) && text != "MOUNT_ATTRIBUTE_TAB0")
		{
			label.text = text;
		}
	}

	public void RefreshAttributeView(int id, bool isShow)
	{
		if (isShow)
		{
			RefreshStarCells(id);
			bool flag = RefreshBreakAttributeCells(id);
			if (!(AttributeTabView != null) || !(AttributeTitleNode != null))
			{
				return;
			}
			if (flag)
			{
				AttributeTabView.Show();
				AttributeTitleNode.Show(false);
				string[] array = new string[2];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = UEGlobal.GetString("MOUNT_ATTRIBUTE_TAB" + i);
				}
				AttributeTabView.Init(array, OnSelectAttributeCell);
				int defaultSelectedIndex = ((AttributeTabView.CurSelectlIndex != -1) ? AttributeTabView.CurSelectlIndex : 0);
				AttributeTabView.UpdateView(defaultSelectedIndex);
			}
			else
			{
				AttributeTabView.Show(false);
				AttributeTitleNode.Show(true);
				SetAttributeTitleText();
				if (MountEquipPropScrollView != null)
				{
					MountEquipPropScrollView.Show(false);
				}
			}
		}
		else
		{
			if (AttributeTabView != null)
			{
				AttributeTabView.Show(false);
			}
			if (AttributeTitleNode != null)
			{
				AttributeTitleNode.Show(false);
			}
			if (BreakAttributeView != null)
			{
				BreakAttributeView.Show(false);
			}
			if (MountEquipPropScrollView != null)
			{
				MountEquipPropScrollView.Show(false);
			}
		}
	}

	private void OnSelectAttributeCell(DlgGridCell cell, int index)
	{
		if (StarGridView != null)
		{
			StarGridView.Show(index == 0);
		}
		if (BreakAttributeView != null)
		{
			BreakAttributeView.Show(index == 1);
		}
		if (MountEquipPropScrollView != null)
		{
			MountEquipPropScrollView.Show(index == 2);
		}
	}

	public void RefreshStarCells(int id)
	{
		if (mountMan != null && mountMan.mStarsCells != null && StarGridView != null)
		{
			mountMan.SetCellStarInfo(id);
			StarGridView.Clear();
			StarGridView.Init(mountMan.mStarsCells.Count, OnCreateStarGridCell);
			StarGridView.UpdateView();
		}
	}

	public bool RefreshBreakAttributeCells(int id)
	{
		if (mountMan != null && mountMan.BreakAttributeCells != null && BreakAttributeView != null)
		{
			mountMan.SetBreakAttributeCellInfo(id);
			BreakAttributeView.Clear();
			BreakAttributeView.Init(mountMan.BreakAttributeCells.Count, OnCreateBreakAttributeCell);
			BreakAttributeView.UpdateView();
			return mountMan.BreakAttributeCells.Count != 0;
		}
		return false;
	}

	public void RefreshMountEquipCells(int id)
	{
		if (mountMan != null && MountEquipPropScrollView != null && NoMountEquipTip != null)
		{
			mountMan.SetMountEquipProp(id);
			MountEquipPropScrollView.Clear();
			MountEquipPropScrollView.Init(mountMan.ShowPropsList.Count, OnCreateMountequipCell);
			MountEquipPropScrollView.UpdateView();
			NoMountEquipTip.gameObject.SetActive(mountMan.ShowPropsList.Count <= 0);
		}
	}

	public void OnCreateMountequipCell(DlgGridCell item, int index)
	{
		if (item._cellComponents != null && item._cellComponents.Length > 0)
		{
			UILabel cellComponent = item.GetCellComponent<UILabel>(0);
			if (cellComponent != null && mountMan != null && mountMan.ShowPropsList.Count > index)
			{
				cellComponent.text = mountMan.ShowPropsList[index];
			}
		}
	}

	public void RefeshMountEquipSlot(int id)
	{
		if (mountMan != null && MountEquipSlotGridView != null)
		{
			MountEquipSlotGridView.Clear();
			int slotCount = (mMount != null && mMount.GetMountEquipSlotQuilty(id) != null) ? mMount.GetMountEquipSlotQuilty(id).Count : 5;
			MountEquipSlotGridView.Init(slotCount, OnCreateMountEquipSlotCell, OnSelectMountEquipSlotCell);
			MountEquipSlotGridView.UpdateView();
		}
	}

	public void OnCreateMountEquipSlotCell(DlgGridCell item, int index)
	{
		DlgMountEquipSlotItem component = item.GetComponent<DlgMountEquipSlotItem>();
		if (!(component != null) || mMount.GetMountEquipSlotQuilty(mCurSelMountID) == null || mMount.GetMountEquipSlotQuilty(mCurSelMountID).Count <= index)
		{
			return;
		}
		component.Init(index, (int)mMount.GetMountEquipSlotQuilty(mCurSelMountID)[index]);
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo != null)
		{
			if (unlockMountInfo.MountEquipId[index] <= 0)
			{
				item.ShowRedPoint(mountMan.CanEquipInMountAboutSlot(mCurSelMountID, false));
			}
			else
			{
				item.ShowRedPoint(false);
			}
			component.SetGemId((uint)unlockMountInfo.MountEquipId[index]);
		}
		else
		{
			item.ShowRedPoint(false);
			component.SetGemId(0u);
		}
		component.SetInlayFlag(mountMan.CanEquipInMountAboutSlot(mCurSelMountID, false));
		component.SetUnlayClickHandler(UnlayHandler);
	}

	private void UnlayHandler(int slot)
	{
		UEC2SCmd.MountUnLoadEquip(mCurSelMountID, slot);
	}

	public void OnSelectMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mountMan.CanEquipInMountAboutSlot(mCurSelMountID))
		{
			DlgMountEquipSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgMountEquipSelect>();
			if (dialog != null)
			{
				dialog.Init(index, mCurSelMountID);
				dialog.Show();
			}
		}
	}

	private void RefreshData(MountCell cell, int preID = 0)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		if (cell.islock)
		{
			UpdatePage(null, cell.mountID);
		}
		else
		{
			UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(cell.mountID);
			if (unlockMountInfo == null)
			{
				return;
			}
			UpdatePage(unlockMountInfo);
		}
		UITweenPlay(cell.mountID, preID);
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
		if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MOUNT))
		{
			uIMan.AddEffect(JINGYANEFFECT, mBreakEffectNodeBegin.transform);
		}
		mBreakEffectNodeBegin.SetActive(false);
		if (mBreakLoopEffectNode != null)
		{
			if (mNowPage == PageState.Break && !cell.isMaxStage)
			{
				mBreakLoopEffectNode.SetActive(true);
			}
			else
			{
				mBreakLoopEffectNode.SetActive(false);
			}
		}
	}

	public void SetCurMountID(int id)
	{
		mCurSelMountID = id;
		RefeshMountEquipSlot(id);
		if (mMount.GetUnlockMountInfo(id) != null)
		{
			RefreshAttributeView(id, true);
			RefreshMountEquipCells(id);
		}
		else
		{
			RefreshAttributeView(id, false);
		}
	}

	public void UpdateLeftScroll()
	{
		if (ScrollView != null)
		{
			mountMan.SetCellData(true);
			RefreshCacheData(cachedDisPlayType);
			mountMan.SetCellData(typeMountData, true);
			ScrollView.Init(typeMountData.Count, OnCreateScrollCell, OnSelectCell);
			ScrollView.UpdateView(GetCurSelectIndex());
		}
	}

	public void UpdateCurLeftScroll()
	{
		DlgGridCell cell = ScrollView.GetCell(mCurSelectCell);
		if (cell != null)
		{
			DlgMountCell dlgMountCell = cell as DlgMountCell;
			if (dlgMountCell != null && typeMountData != null && typeMountData.Count > mCurSelectCell && mCurSelectCell >= 0 && typeMountData[mCurSelectCell] != null)
			{
				dlgMountCell.Init(mCurSelectCell, typeMountData[mCurSelectCell]);
			}
		}
	}

	public int GetCurSelectIndex()
	{
		if (typeMountData != null)
		{
			for (int i = 0; i < typeMountData.Count; i++)
			{
				if (typeMountData[i] != null && mCurSelMountID == typeMountData[i].mountID)
				{
					return i;
				}
			}
		}
		return 0;
	}

	public void UpdateViewPort()
	{
		if (!(MountViewPort != null))
		{
			return;
		}
		for (int i = 0; i < mountMan.mMountXmlData.Count; i++)
		{
			if (mountMan.mMountXmlData[i].tid == mCurSelMountID)
			{
				MountViewPort.SetMountID(mCurSelMountID, mountMan.mMountXmlData[i].scale, mountMan.mMountXmlData[i].yOffset);
				break;
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
		if (mCounterForBless != null && mCounterForBless.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			RefreshBlessConter();
			mCounterForBless.Reset();
		}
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
					ProgressBar.value = mLastBless;
				}
			}
			else
			{
				mProgressInrc = false;
			}
			if (mProgressInrc)
			{
				ProgressBar.value += mBlessDelta * Time.deltaTime;
				if (mFireSecond)
				{
					iTween.MoveTo(mBreakEffectNodeBegin, mBreakEffectNodeEndSecond.transform.position, 0.2f);
					if (EffectNodeProgressBar != null)
					{
						EffectNodeProgressBar.SetActive(true);
					}
				}
			}
		}
		if (mFireBreak && Time.realtimeSinceStartup - mFireBreakTime > 2f)
		{
			UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
			if (unlockMountInfo != null && !mMount.IsMountStarFull(unlockMountInfo))
			{
				UpdatePage(unlockMountInfo);
			}
			UpdateViewPort();
			UpdateCurLeftScroll();
			mFireBreak = false;
			mFireBreakTime = 0f;
		}
		if (UpgradeBtn.IsShow())
		{
			UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
			if (coolTimeMan != null)
			{
				bool flag = false;
				UEHostCoolTime.CoolTime coolTime = coolTimeMan.GetCoolTime(13);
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
				UEHostCoolTime.CoolTime coolTime2 = coolTimeMan2.GetCoolTime(14);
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
			LimitActiveContentLabel.text = string.Format(UEGlobal.GetString("MOUNT_TIMELIMITCONTENT"), UIUtility.TimeToString(second));
		}
		else if (mCounter != null && mCounter.IsFull())
		{
			LimitTimeActiveBtn.gameObject.SetActive(false);
			LimitTimeObj.SetActive(false);
		}
		if (AutoUpgradeCheckBox != null && AutoUpgradeCheckBox.IsChecked() && UEEngineRoot.RealTime.RealTime - mLastAutoUpgrade > MOUNTAUTOUPGRADETIME)
		{
			OnAutoUpgradeChecked(true);
		}
	}

	public void ShowMsgTip(int type)
	{
		switch (type)
		{
		case 1:
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_BREAK_FAIL"), DlgTipMan.MessageType.SUCCES);
			break;
		case 2:
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_UPGRADE_FAIL"));
			break;
		case 3:
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_BREAK_SUCCEED"), DlgTipMan.MessageType.SPECIAL);
			break;
		case 4:
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_UPGRADE_SUCCEED"), DlgTipMan.MessageType.SUCCES);
			break;
		case 5:
			UEGlobal.ShowNotify(UEGlobal.GetString("MOUNT_UNLOCK_SUCCEED"), DlgTipMan.MessageType.SPECIAL);
			break;
		}
	}

	public void UpdateSwitchBtn(int id)
	{
		if (id == mCurSelMountID)
		{
			SwitchShapeBtn.SetEnable(false);
			SwitchLabel.text = UEGlobal.GetString("MOUNT_SWITCH_ACTIVE");
			UpdateLeftScroll();
		}
	}

	public void UpdateTimeLimitBtn(uint id)
	{
		if (mountMan != null && mMount != null)
		{
			uint activeTimeStamp = mMount.GetActiveTimeStamp(id);
			if (id == mCurSelMountID && activeTimeStamp != 0)
			{
				LimitTimeActiveBtn.SetEnable(false);
				LimitActiveTitleLabel.gameObject.SetActive(false);
				LimitActiveContentLabel.gameObject.SetActive(true);
				UpdateTimeStamp(id);
				mountMan.SetCellData();
				mountMan.SetCellData(typeMountData);
				UpdateLeftScroll();
			}
			else if (id == mCurSelMountID && activeTimeStamp == 0)
			{
				LimitTimeActiveBtn.gameObject.SetActive(false);
				LimitTimeObj.SetActive(false);
				UpdateTimeStamp(id);
				UpdateLeftScroll();
			}
		}
	}

	public void FireUpgradeEffect(int index)
	{
		UEUITools.PlayTween(this, 2);
		List<DlgGridCell> cellList = StarGridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgMountStarCell component = cellList[i].GetComponent<DlgMountStarCell>();
			if (component != null && component.Data.index == index)
			{
				component.FreeEffect();
				component.FireStarEffect();
			}
		}
	}

	public void FireBreakEffect()
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && BreakEffectNode != null)
		{
			UEMonoTools.DestroyAllChildren(BreakEffectNode, false);
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MOUNT))
			{
				uIMan.AddEffect(BREAKEFFECT, BreakEffectNode.transform);
			}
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

	public void PlayTweenBack()
	{
		UEUITools.PlayTween(this, 9, false);
		UEUITools.PlayTween(this, 10);
	}

	public void SetProgressLabel(int mountID)
	{
		MOUNTPROGRESS mountShineResult = GetMountShineResult();
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mCurSelMountID);
		if (mountConfig == null)
		{
			return;
		}
		switch (mountShineResult)
		{
		case MOUNTPROGRESS.MOUNTPROGRESS_FOUR:
		{
			ProgressRoot[0].SetActive(false);
			ProgressRoot[1].SetActive(false);
			ProgressRoot[2].SetActive(true);
			if (mNowPage == PageState.Locked)
			{
				ProgressRootSprite3[0].gameObject.SetActive(true);
				ProgressRootSprite3[2].gameObject.SetActive(true);
				ProgressRootSprite3[4].gameObject.SetActive(true);
				ProgressRootSprite3[6].gameObject.SetActive(true);
				ProgressRootSprite3[1].gameObject.SetActive(false);
				ProgressRootSprite3[3].gameObject.SetActive(false);
				ProgressRootSprite3[5].gameObject.SetActive(false);
				ProgressRootSprite3[7].gameObject.SetActive(false);
				ProgressRootLabel3[0].gameObject.SetActive(true);
				ProgressRootLabel3[2].gameObject.SetActive(true);
				ProgressRootLabel3[4].gameObject.SetActive(true);
				ProgressRootLabel3[6].gameObject.SetActive(true);
				ProgressRootLabel3[1].gameObject.SetActive(false);
				ProgressRootLabel3[3].gameObject.SetActive(false);
				ProgressRootLabel3[5].gameObject.SetActive(false);
				ProgressRootLabel3[7].gameObject.SetActive(false);
				ProgressRootSprite3[0].text = "1";
				ProgressRootSprite3[2].text = mountConfig.unlock_stage.ToString();
				ProgressRootSprite3[4].text = mountConfig.activate_effect_stage.ToString();
				ProgressRootSprite3[6].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				break;
			}
			ProgressRootSprite3[0].gameObject.SetActive(false);
			ProgressRootSprite3[1].gameObject.SetActive(true);
			ProgressRootLabel3[0].gameObject.SetActive(false);
			ProgressRootLabel3[1].gameObject.SetActive(true);
			UEHostMount.MountInfo.UnLockMount unlockMountInfo2 = mMount.GetUnlockMountInfo(mCurSelMountID);
			if (unlockMountInfo2 != null)
			{
				if (unlockMountInfo2.MountLevel == mMount.GetMountMaxStage(mCurSelMountID))
				{
					ProgressRootSprite3[2].gameObject.SetActive(false);
					ProgressRootSprite3[4].gameObject.SetActive(false);
					ProgressRootSprite3[6].gameObject.SetActive(false);
					ProgressRootLabel3[2].gameObject.SetActive(false);
					ProgressRootLabel3[4].gameObject.SetActive(false);
					ProgressRootLabel3[6].gameObject.SetActive(false);
					ProgressRootSprite3[3].gameObject.SetActive(true);
					ProgressRootSprite3[5].gameObject.SetActive(true);
					ProgressRootSprite3[7].gameObject.SetActive(true);
					ProgressRootLabel3[3].gameObject.SetActive(true);
					ProgressRootLabel3[5].gameObject.SetActive(true);
					ProgressRootLabel3[7].gameObject.SetActive(true);
					ProgressRootSprite3[1].text = "1";
					ProgressRootSprite3[3].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite3[5].text = mountConfig.activate_effect_stage.ToString();
					ProgressRootSprite3[7].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
				else if (unlockMountInfo2.MountLevel >= mountConfig.activate_effect_stage)
				{
					ProgressRootSprite3[2].gameObject.SetActive(false);
					ProgressRootSprite3[4].gameObject.SetActive(false);
					ProgressRootSprite3[6].gameObject.SetActive(true);
					ProgressRootLabel3[2].gameObject.SetActive(false);
					ProgressRootLabel3[4].gameObject.SetActive(false);
					ProgressRootLabel3[6].gameObject.SetActive(true);
					ProgressRootSprite3[3].gameObject.SetActive(true);
					ProgressRootSprite3[5].gameObject.SetActive(true);
					ProgressRootSprite3[7].gameObject.SetActive(false);
					ProgressRootLabel3[3].gameObject.SetActive(true);
					ProgressRootLabel3[5].gameObject.SetActive(true);
					ProgressRootLabel3[7].gameObject.SetActive(false);
					ProgressRootSprite3[1].text = "1";
					ProgressRootSprite3[3].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite3[5].text = mountConfig.activate_effect_stage.ToString();
					ProgressRootSprite3[6].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
				else if (unlockMountInfo2.MountLevel >= mountConfig.unlock_stage)
				{
					ProgressRootSprite3[2].gameObject.SetActive(false);
					ProgressRootSprite3[4].gameObject.SetActive(true);
					ProgressRootSprite3[6].gameObject.SetActive(true);
					ProgressRootLabel3[2].gameObject.SetActive(false);
					ProgressRootLabel3[4].gameObject.SetActive(true);
					ProgressRootLabel3[6].gameObject.SetActive(true);
					ProgressRootSprite3[3].gameObject.SetActive(true);
					ProgressRootSprite3[5].gameObject.SetActive(false);
					ProgressRootSprite3[7].gameObject.SetActive(false);
					ProgressRootLabel3[3].gameObject.SetActive(true);
					ProgressRootLabel3[5].gameObject.SetActive(false);
					ProgressRootLabel3[7].gameObject.SetActive(false);
					ProgressRootSprite3[1].text = "1";
					ProgressRootSprite3[3].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite3[4].text = mountConfig.activate_effect_stage.ToString();
					ProgressRootSprite3[6].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
				else
				{
					ProgressRootSprite3[2].gameObject.SetActive(true);
					ProgressRootSprite3[4].gameObject.SetActive(true);
					ProgressRootSprite3[6].gameObject.SetActive(true);
					ProgressRootLabel3[2].gameObject.SetActive(true);
					ProgressRootLabel3[4].gameObject.SetActive(true);
					ProgressRootLabel3[6].gameObject.SetActive(true);
					ProgressRootSprite3[3].gameObject.SetActive(false);
					ProgressRootSprite3[5].gameObject.SetActive(false);
					ProgressRootSprite3[7].gameObject.SetActive(false);
					ProgressRootLabel3[3].gameObject.SetActive(false);
					ProgressRootLabel3[5].gameObject.SetActive(false);
					ProgressRootLabel3[7].gameObject.SetActive(false);
					ProgressRootSprite3[1].text = "1";
					ProgressRootSprite3[2].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite3[4].text = mountConfig.activate_effect_stage.ToString();
					ProgressRootSprite3[6].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
			}
			break;
		}
		case MOUNTPROGRESS.MOUNTPROGRESS_NOSHINE:
		{
			ProgressRoot[0].SetActive(true);
			ProgressRoot[1].SetActive(false);
			ProgressRoot[2].SetActive(false);
			if (mNowPage == PageState.Locked)
			{
				ProgressRootSprite1[0].gameObject.SetActive(true);
				ProgressRootSprite1[2].gameObject.SetActive(true);
				ProgressRootSprite1[4].gameObject.SetActive(true);
				ProgressRootSprite1[1].gameObject.SetActive(false);
				ProgressRootSprite1[3].gameObject.SetActive(false);
				ProgressRootSprite1[5].gameObject.SetActive(false);
				ProgressRootLabel1[0].gameObject.SetActive(true);
				ProgressRootLabel1[2].gameObject.SetActive(true);
				ProgressRootLabel1[4].gameObject.SetActive(true);
				ProgressRootLabel1[1].gameObject.SetActive(false);
				ProgressRootLabel1[3].gameObject.SetActive(false);
				ProgressRootLabel1[5].gameObject.SetActive(false);
				ProgressRootSprite1[0].text = "1";
				ProgressRootSprite1[2].text = mountConfig.unlock_stage.ToString();
				ProgressRootSprite1[4].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				break;
			}
			ProgressRootSprite1[0].gameObject.SetActive(false);
			ProgressRootSprite1[1].gameObject.SetActive(true);
			ProgressRootLabel1[0].gameObject.SetActive(false);
			ProgressRootLabel1[1].gameObject.SetActive(true);
			UEHostMount.MountInfo.UnLockMount unlockMountInfo3 = mMount.GetUnlockMountInfo(mCurSelMountID);
			if (unlockMountInfo3 != null)
			{
				if (unlockMountInfo3.MountLevel == mMount.GetMountMaxStage(mCurSelMountID))
				{
					ProgressRootSprite1[2].gameObject.SetActive(false);
					ProgressRootSprite1[4].gameObject.SetActive(false);
					ProgressRootLabel1[2].gameObject.SetActive(false);
					ProgressRootLabel1[4].gameObject.SetActive(false);
					ProgressRootSprite1[3].gameObject.SetActive(true);
					ProgressRootSprite1[5].gameObject.SetActive(true);
					ProgressRootLabel1[3].gameObject.SetActive(true);
					ProgressRootLabel1[5].gameObject.SetActive(true);
					ProgressRootSprite1[1].text = "1";
					ProgressRootSprite1[3].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite1[5].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
				else if (unlockMountInfo3.MountLevel >= mountConfig.unlock_stage)
				{
					ProgressRootSprite1[2].gameObject.SetActive(false);
					ProgressRootSprite1[4].gameObject.SetActive(true);
					ProgressRootLabel1[2].gameObject.SetActive(false);
					ProgressRootLabel1[4].gameObject.SetActive(true);
					ProgressRootSprite1[3].gameObject.SetActive(true);
					ProgressRootSprite1[5].gameObject.SetActive(false);
					ProgressRootLabel1[3].gameObject.SetActive(true);
					ProgressRootLabel1[5].gameObject.SetActive(false);
					ProgressRootSprite1[1].text = "1";
					ProgressRootSprite1[3].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite1[4].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
				else
				{
					ProgressRootSprite1[2].gameObject.SetActive(true);
					ProgressRootSprite1[4].gameObject.SetActive(true);
					ProgressRootLabel1[2].gameObject.SetActive(true);
					ProgressRootLabel1[4].gameObject.SetActive(true);
					ProgressRootSprite1[3].gameObject.SetActive(false);
					ProgressRootSprite1[5].gameObject.SetActive(false);
					ProgressRootLabel1[3].gameObject.SetActive(false);
					ProgressRootLabel1[5].gameObject.SetActive(false);
					ProgressRootSprite1[1].text = "1";
					ProgressRootSprite1[2].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite1[4].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
			}
			break;
		}
		case MOUNTPROGRESS.MOUNTPROGRESS_SHINE:
		{
			ProgressRoot[0].SetActive(false);
			ProgressRoot[1].SetActive(true);
			ProgressRoot[2].SetActive(false);
			if (mNowPage == PageState.Locked)
			{
				ProgressRootSprite2[0].gameObject.SetActive(true);
				ProgressRootSprite2[2].gameObject.SetActive(true);
				ProgressRootSprite2[4].gameObject.SetActive(true);
				ProgressRootSprite2[1].gameObject.SetActive(false);
				ProgressRootSprite2[3].gameObject.SetActive(false);
				ProgressRootSprite2[5].gameObject.SetActive(false);
				ProgressRootLabel2[0].gameObject.SetActive(true);
				ProgressRootLabel2[2].gameObject.SetActive(true);
				ProgressRootLabel2[4].gameObject.SetActive(true);
				ProgressRootLabel2[1].gameObject.SetActive(false);
				ProgressRootLabel2[3].gameObject.SetActive(false);
				ProgressRootLabel2[5].gameObject.SetActive(false);
				ProgressRootSprite2[0].text = "1";
				ProgressRootSprite2[2].text = mountConfig.unlock_stage.ToString();
				ProgressRootSprite2[4].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				break;
			}
			ProgressRootSprite2[0].gameObject.SetActive(false);
			ProgressRootSprite2[1].gameObject.SetActive(true);
			ProgressRootLabel2[0].gameObject.SetActive(false);
			ProgressRootLabel2[1].gameObject.SetActive(true);
			UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
			if (unlockMountInfo != null)
			{
				if (unlockMountInfo.MountLevel == mMount.GetMountMaxStage(mCurSelMountID))
				{
					ProgressRootSprite2[2].gameObject.SetActive(false);
					ProgressRootSprite2[4].gameObject.SetActive(false);
					ProgressRootLabel2[2].gameObject.SetActive(false);
					ProgressRootLabel2[4].gameObject.SetActive(false);
					ProgressRootSprite2[3].gameObject.SetActive(true);
					ProgressRootSprite2[5].gameObject.SetActive(true);
					ProgressRootLabel2[3].gameObject.SetActive(true);
					ProgressRootLabel2[5].gameObject.SetActive(true);
					ProgressRootSprite2[1].text = "1";
					ProgressRootSprite2[3].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite2[5].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
				else if (unlockMountInfo.MountLevel >= mountConfig.unlock_stage)
				{
					ProgressRootSprite2[2].gameObject.SetActive(false);
					ProgressRootSprite2[4].gameObject.SetActive(true);
					ProgressRootLabel2[2].gameObject.SetActive(false);
					ProgressRootLabel2[4].gameObject.SetActive(true);
					ProgressRootSprite2[3].gameObject.SetActive(true);
					ProgressRootSprite2[5].gameObject.SetActive(false);
					ProgressRootLabel2[3].gameObject.SetActive(true);
					ProgressRootLabel2[5].gameObject.SetActive(false);
					ProgressRootSprite2[1].text = "1";
					ProgressRootSprite2[3].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite2[4].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
				else
				{
					ProgressRootSprite2[2].gameObject.SetActive(true);
					ProgressRootSprite2[4].gameObject.SetActive(true);
					ProgressRootLabel2[2].gameObject.SetActive(true);
					ProgressRootLabel2[4].gameObject.SetActive(true);
					ProgressRootSprite2[3].gameObject.SetActive(false);
					ProgressRootSprite2[5].gameObject.SetActive(false);
					ProgressRootLabel2[3].gameObject.SetActive(false);
					ProgressRootLabel2[5].gameObject.SetActive(false);
					ProgressRootSprite2[1].text = "1";
					ProgressRootSprite2[2].text = mountConfig.unlock_stage.ToString();
					ProgressRootSprite2[4].text = mMount.GetMountMaxStage(mCurSelMountID).ToString();
				}
			}
			break;
		}
		}
	}

	public void FastBuyCallBack()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (!(dlgGeneralItemBuy != null))
		{
			return;
		}
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		MOUNT_STAGE_CONFIG mountStageConfigByLevel = mMount.GetMountStageConfigByLevel(mCurSelMountID, unlockMountInfo.MountLevel);
		if (mountStageConfigByLevel != null)
		{
			if (mNowPage == PageState.Reinforce)
			{
				dlgGeneralItemBuy.InitData((uint)mountStageConfigByLevel.up_star_need_item_id);
			}
			else if (mNowPage == PageState.Break)
			{
				dlgGeneralItemBuy.InitData(mountStageConfigByLevel.break_next_need_item_id);
			}
		}
	}

	public void LimitTimeActive()
	{
		if (mountMan != null && mMount != null)
		{
			LimitTimeActiveBtn.SetEnable(false);
			if (mMount.BeAcitveTimeLimit(mCurSelMountID))
			{
				UEC2SCmd.CmdMountTimeLimitActive((uint)mCurSelMountID);
			}
			else
			{
				OnSwitchShapeClick();
			}
		}
	}

	public void RefreshItemNum()
	{
		if (MountUpgradeStone.gameObject.activeSelf)
		{
			UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
			if (unlockMountInfo != null)
			{
				MOUNT_STAGE_CONFIG mountStageConfigByLevel = mMount.GetMountStageConfigByLevel(mCurSelMountID, unlockMountInfo.MountLevel);
				if (mountStageConfigByLevel != null)
				{
					int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mountStageConfigByLevel.up_star_need_item_id) : 0);
					int up_star_need_item_num = mountStageConfigByLevel.up_star_need_item_num;
					MountUpgradeStone.text = string.Format("{0}/{1}", num, up_star_need_item_num);
				}
			}
		}
		else if (MountBreakStone.gameObject.activeSelf)
		{
			UEHostMount.MountInfo.UnLockMount unlockMountInfo2 = mMount.GetUnlockMountInfo(mCurSelMountID);
			MOUNT_STAGE_CONFIG mountStageConfigByLevel2 = mMount.GetMountStageConfigByLevel(mCurSelMountID, unlockMountInfo2.MountLevel);
			if (mountStageConfigByLevel2 != null)
			{
				int num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum(mountStageConfigByLevel2.break_next_need_item_id) : 0);
				int break_next_need_item_num = mountStageConfigByLevel2.break_next_need_item_num;
				MountBreakStone.text = string.Format("{0}/{1}", num2, break_next_need_item_num);
			}
		}
	}

	public MOUNTPROGRESS GetMountShineResult()
	{
		MOUNTPROGRESS result = MOUNTPROGRESS.MOUNTPROGRESS_DEFAULT;
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mCurSelMountID);
		if (mountConfig == null)
		{
			return result;
		}
		if (mountConfig.activate_effect_stage != 0 && mountConfig.activate_effect_stage == mMount.GetMountMaxStage(mCurSelMountID))
		{
			return MOUNTPROGRESS.MOUNTPROGRESS_SHINE;
		}
		if (mountConfig.activate_effect_stage != 0)
		{
			return MOUNTPROGRESS.MOUNTPROGRESS_FOUR;
		}
		return MOUNTPROGRESS.MOUNTPROGRESS_NOSHINE;
	}

	public void EffectFly(int bless)
	{
		UEUITools.PlayTween(this, 3);
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MOUNT))
			{
				uIMan.AddEffect(BLESSEFFECT, EffectNodeProgressBar.transform);
			}
			EffectNodeProgressBar.SetActive(false);
			FireEffect = true;
			mBreakEffectNodeBegin.SetActive(true);
			mBreakEffectNodeEnd.transform.localPosition = new Vector3((mLastBless - 0.5f) * (float)ProgressBar.foregroundWidget.width + ProgressBar.transform.localPosition.x, ProgressBar.transform.localPosition.y, 0f);
			Vector3 position = mBreakEffectNodeBegin.transform.position;
			Vector3 position2 = mBreakEffectNodeEnd.transform.position;
			Vector3 vector = position2 - position;
			UEUITools.MoveOnRandomBezier(v3: new Vector3(0.5f * vector.x + position.x, position.y, 0f), v4: new Vector3(position2.x, position.y + 0.5f * vector.y, 0f), obj: mBreakEffectNodeBegin, fromPos: position, toPos: position2, flyTime: 0.25f);
			mFlyBegin = Time.realtimeSinceStartup;
			mBreakEffectNodeEndSecond.transform.localPosition = new Vector3(((float)bless / 100f - 0.5f) * (float)ProgressBar.foregroundWidget.width + ProgressBar.transform.localPosition.x, ProgressBar.transform.localPosition.y, 0f);
			mBlessDelta = ((float)bless / 100f - mLastBless) / 0.2f;
		}
	}

	public void UITweenPlay(int nowID, int preID = 0)
	{
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(nowID);
		UEHostMount.MountInfo.UnLockMount unlockMountInfo2 = mMount.GetUnlockMountInfo(preID);
		if (unlockMountInfo != null && mMount.IsMountStarFull(unlockMountInfo) && mMount.GetMountMaxStage(unlockMountInfo.MountID) != unlockMountInfo.MountLevel && (unlockMountInfo2 == null || (unlockMountInfo2 != null && !mMount.IsMountStarFull(unlockMountInfo2)) || (unlockMountInfo2 != null && mMount.IsMountStarFull(unlockMountInfo2) && mMount.GetMountMaxStage(unlockMountInfo2.MountID) == unlockMountInfo2.MountLevel)))
		{
			UEUITools.PlayTween(this, 9);
			if (mBreakLoopEffectNode != null)
			{
				mBreakLoopEffectNode.SetActive(true);
			}
		}
		else if (unlockMountInfo2 != null && mMount.IsMountStarFull(unlockMountInfo2) && mMount.GetMountMaxStage(unlockMountInfo2.MountID) != unlockMountInfo2.MountLevel && (unlockMountInfo == null || (unlockMountInfo != null && !mMount.IsMountStarFull(unlockMountInfo)) || (unlockMountInfo != null && mMount.IsMountStarFull(unlockMountInfo) && mMount.GetMountMaxStage(unlockMountInfo.MountID) == unlockMountInfo.MountLevel)))
		{
			UEUITools.PlayTween(this, 9, false);
			if (mBreakLoopEffectNode != null)
			{
				mBreakLoopEffectNode.SetActive(false);
			}
		}
	}

	public void SetLimitActiveShow(int mountID)
	{
		if (mountMan == null || mMount == null)
		{
			return;
		}
		if (UnlockBtn.gameObject.activeSelf)
		{
			LimitTimeActiveBtn.gameObject.SetActive(false);
			LimitTimeObj.SetActive(false);
			return;
		}
		mountMan.SetCellData();
		mountMan.SetCellData(typeMountData);
		LimitTimeActiveBtn.gameObject.SetActive(false);
		LimitTimeObj.SetActive(false);
		LimitActiveContentLabel.gameObject.SetActive(false);
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)mountID);
		if (mountConfig == null)
		{
			return;
		}
		uint time_limit_active_task_tid = mountConfig.time_limit_active_task_tid;
		uint time_limit_active_task_cnt = mountConfig.time_limit_active_task_cnt;
		uint time_limit = mountConfig.time_limit;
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
		uint activeTimeStamp = mMount.GetActiveTimeStamp((uint)mountID);
		int num = -1;
		if (typeMountData != null)
		{
			for (int i = 0; i < typeMountData.Count; i++)
			{
				if (typeMountData[i] != null && typeMountData[i].isActive)
				{
					num = i;
					break;
				}
			}
		}
		if (mMount.CanCurMountBeCalled(mountID) || !flag || (mNowPage != PageState.Locked && mNowPage != PageState.Reinforce && mNowPage != PageState.Break) || mountID != mCurSelMountID || mMount.CanCurMountBeCalled(mountID))
		{
			return;
		}
		if (!mMount.BeInTimeLimitActiveList(mountID) && activeTimeStamp == 0)
		{
			LimitTimeActiveBtn.gameObject.SetActive(true);
			LimitTimeActiveBtn.SetEnable(true);
			LimitTimeObj.gameObject.SetActive(true);
			LimitActiveTitleLabel.gameObject.SetActive(true);
			LimitActiveTitleLabel.text = string.Format(UEGlobal.GetString("MOUNT_TIMELIMITTITLE"), time_limit);
		}
		else if (mMount.BeInTimeLimitActiveList(mountID) && activeTimeStamp != 0)
		{
			LimitTimeActiveBtn.gameObject.SetActive(true);
			if (num >= 0 && typeMountData != null && typeMountData.Count > num && typeMountData[num].mountID == mountID)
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
			UpdateTimeStamp((uint)mountID);
		}
	}

	public void UpdateTimeStamp(uint id)
	{
		uint activeTimeStamp = mMount.GetActiveTimeStamp(id);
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
		if (id == 0 || typeMountData == null)
		{
			return;
		}
		for (int i = 0; i < typeMountData.Count; i++)
		{
			if (typeMountData[i] != null && typeMountData[i].mountID == id)
			{
				ScrollView.SelectAndScrollToCell(i);
				UpdateView();
			}
		}
	}

	public void UpgradeHover()
	{
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo != null)
		{
			int up_star_need_item_id = mMount.GetMountStageConfigByLevel(unlockMountInfo.MountID, unlockMountInfo.MountLevel).up_star_need_item_id;
			UIUtility.ShowIvtrItemHover((uint)up_star_need_item_id);
		}
	}

	public void BreakHover()
	{
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo != null)
		{
			uint break_next_need_item_id = mMount.GetMountStageConfigByLevel(unlockMountInfo.MountID, unlockMountInfo.MountLevel).break_next_need_item_id;
			UIUtility.ShowIvtrItemHover(break_next_need_item_id);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (typeMountData == null)
		{
			return;
		}
		for (int i = 0; i < typeMountData.Count; i++)
		{
			if (typeMountData[i] != null && typeMountData[i].mountID == mCurSelMountID)
			{
				RefreshData(typeMountData[i]);
				break;
			}
		}
	}

	private void HelpBtnHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMountHelp>();
	}

	private void CheckRedPoint()
	{
		if (ButtonLottery != null && UEGlobal.GetLottery() != null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				ButtonLottery.ShowRedPoint(specialIDConfig.mount_equip_unlock_level <= UEGlobal.GetHostPlayerLevel() && UEGlobal.GetLottery().CanFreeLotteryMount(), DlgButton.RedPointType.Yellow);
			}
		}
	}

	private void RefreshBlessConter()
	{
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mEffectList = null;
	}
}
